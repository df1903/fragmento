"""
QUÉ HACE
  Lee el guion de voces (Tools/Voces/guion_voces.json, lo exporta Unity con Fragmento > Voces > 1. Exportar guion)
  y pide a Deepgram el audio de cada frase con la voz de su personaje. Guarda los MP3 en Assets/Audio/Voces con el
  id de la frase como nombre. Solo genera las frases que aún no tienen audio (o cuya voz cambió en VOCES), así
  que repetirlo no gasta créditos.
  Cada audio nuevo pasa por un "acabado" con ffmpeg: recorta el silencio del principio y del final y normaliza la
  sonoridad (loudnorm a -16 LUFS), para que todas las voces suenen igual de fuertes (la madre sonaba muy bajito).
  Un personaje puede llevar "coro": se genera una vez y ffmpeg (rubberband) hace varias copias con distinto tono
  SIN cambiar la duración, con desfases de milisegundos, y las mezcla en un único audio (ahora ninguno lo usa).

POR QUÉ EXISTE
  La clave de Deepgram no debe entrar en Unity ni en el repositorio: vive en el .env de la raíz (ignorado por git).
  Este script es lo único que la usa.

CÓMO SE USA
  python Tools/Voces/generar_voces.py            genera lo que falta
  python Tools/Voces/generar_voces.py --simular  muestra qué generaría y cuántos caracteres gastaría
  python Tools/Voces/generar_voces.py --rehacer adan_1a2b3c4d5e   vuelve a generar esas frases
  python Tools/Voces/generar_voces.py --acabar   aplica el acabado a los audios que aún no lo tienen (sin gastar créditos)
  Después: Fragmento > Voces > 2. Construir librería.
"""

import argparse
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import time
import urllib.error
import urllib.request

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GUION = os.path.join(RAIZ, "Tools", "Voces", "guion_voces.json")
REGISTRO = os.path.join(RAIZ, "Tools", "Voces", "generadas.json")  # qué voz tiene cada audio ya generado
ACABADAS = os.path.join(RAIZ, "Tools", "Voces", "acabadas.json")  # audios que ya pasaron por el acabado

# Acabado: silencio fuera en los dos extremos (con un respiro de 0.12 s al final) y sonoridad igualada.
ACABADO = ("silenceremove=start_periods=1:start_threshold=-45dB:start_silence=0.05,"
           "areverse,silenceremove=start_periods=1:start_threshold=-45dB:start_silence=0.05,areverse,"
           "loudnorm=I=-16:TP=-1.5:LRA=11,apad=pad_dur=0.12")
SALIDA = os.path.join(RAIZ, "Assets", "Audio", "Voces")

# Coros: (tono en semitonos, retraso en ms, volumen, posición estéreo -1..1) de cada copia de la voz.
# Semitonos positivos = más agudo (más joven). La duración no cambia: todas terminan a la vez.

# Reparto (elegido escuchando muestras). expressivity: -2 calmado ... 2 animado (solo voces Flux).
VOCES = {
    "adan": {"modelo": "flux-eduardo-es", "expresividad": -1},
    "madre": {"modelo": "aura-2-gloria-es"},
    # Grita: nada de la versión calmada.
    "padre": {"modelo": "flux-duvan-es", "expresividad": 2},
    # Una sola voz, alegre y distinta de la madre (gloria) y de la conciencia (valentina). El coro sonaba a miedo.
    "hermanos": {"modelo": "flux-cecilia-es", "expresividad": 2},
    # La conciencia: la mujer que guía a Adán (fragmentos, pistas, recuerdos del nivel 9, avisos y "Aún no quieres irte").
    "narrador": {"modelo": "flux-valentina-es", "expresividad": -1},
}


def leer_clave():
    ruta = os.path.join(RAIZ, ".env")
    if os.path.exists(ruta):
        with open(ruta, encoding="utf-8") as archivo:
            for linea in archivo:
                coincide = re.match(r"\s*DEEPGRAM_API_KEY\s*=\s*[\"']?([^\"'\s]+)", linea)
                if coincide:
                    return coincide.group(1)
    return os.environ.get("DEEPGRAM_API_KEY")


def url_para(voz):
    modelo = voz["modelo"]
    if modelo.startswith("flux-"):
        url = "https://api.deepgram.com/v2/speak?model=%s&encoding=mp3" % modelo
        if "expresividad" in voz:
            url += "&expressivity=%d" % voz["expresividad"]
        return url
    return "https://api.deepgram.com/v1/speak?model=%s&encoding=mp3" % modelo


def firma(voz):
    """Lo que define cómo suena un audio: si cambia, se regenera."""
    return json.dumps(voz, sort_keys=True)


def montar_coro(base, coro, destino):
    """Mezcla varias copias de "base" con distinto tono (misma duración), desfase y posición estéreo."""
    partes, etiquetas = [], []
    for i, (semitonos, retraso, volumen, pan) in enumerate(coro):
        izquierda, derecha = (1 - pan) / 2, (1 + pan) / 2
        partes.append(
            "[c%d]aformat=channel_layouts=mono,rubberband=pitch=%.5f:formant=preserved,adelay=%d,volume=%.3f,"
            "pan=stereo|c0=%.3f*c0|c1=%.3f*c0[v%d]" % (i, 2 ** (semitonos / 12.0), retraso, volumen, izquierda * 2, derecha * 2, i))
        etiquetas.append("[v%d]" % i)
    division = "[0:a]asplit=%d%s" % (len(coro), "".join("[c%d]" % i for i in range(len(coro))))
    mezcla = "%samix=inputs=%d:normalize=0:duration=longest,alimiter=limit=0.95" % ("".join(etiquetas), len(coro))
    filtro = ";".join([division] + partes + [mezcla])
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", base, "-filter_complex", filtro,
                    "-codec:a", "libmp3lame", "-q:a", "3", destino], check=True)


def generar(clave, voz, texto, destino):
    if voz.get("coro"):
        carpeta = tempfile.mkdtemp(prefix="voz_")
        try:
            base = os.path.join(carpeta, "base.mp3")
            if not pedir(clave, voz, texto, base):
                return False
            montar_coro(base, voz["coro"], destino)
            return True
        except (subprocess.CalledProcessError, FileNotFoundError) as error:
            print("  ERROR al montar el coro con ffmpeg: %s" % error)
            return False
        finally:
            shutil.rmtree(carpeta, ignore_errors=True)
    return pedir(clave, voz, texto, destino)


def pedir(clave, voz, texto, destino):
    cuerpo = json.dumps({"text": texto}, ensure_ascii=False).encode("utf-8")
    peticion = urllib.request.Request(url_para(voz), data=cuerpo, headers={
        "Authorization": "Token " + clave,
        "Content-Type": "application/json; charset=utf-8",
    })
    for intento in range(3):
        try:
            with urllib.request.urlopen(peticion, timeout=90) as respuesta:
                datos = respuesta.read()
            with open(destino, "wb") as archivo:
                archivo.write(datos)
            return True
        except urllib.error.HTTPError as error:
            detalle = error.read()[:200].decode("utf-8", "replace")
            if error.code == 429 and intento < 2:
                time.sleep(3 * (intento + 1))  # demasiadas peticiones: espera y reintenta
                continue
            print("  ERROR %d: %s" % (error.code, detalle))
            return False
        except urllib.error.URLError as error:
            print("  ERROR de red: %s" % error)
            return False
    return False


def sonoridad(ruta):
    """Sonoridad integrada (LUFS) medida con ebur128; None si no se pudo medir."""
    salida = subprocess.run(["ffmpeg", "-hide_banner", "-nostats", "-i", ruta, "-af", "ebur128", "-f", "null", "-"],
                            capture_output=True, text=True, encoding="utf-8", errors="replace").stderr
    valores = re.findall(r"^\s+I:\s+(-?[\d.]+) LUFS", salida, re.M)
    return float(valores[-1]) if valores else None


def acabar(ruta):
    """Recorta silencios y normaliza la sonoridad de un mp3 (lo reescribe). True si salió bien.
    En frases muy cortas loudnorm se queda corto: se mide el resultado y se corrige la ganancia que falte."""
    temporal = ruta + ".tmp.mp3"
    try:
        subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", ruta, "-af", ACABADO, "-ar", "44100",
                        "-codec:a", "libmp3lame", "-q:a", "3", temporal], check=True)
        os.replace(temporal, ruta)
        medida = sonoridad(ruta)
        if medida is not None and abs(medida + 16.0) > 1.0:
            ganancia = max(-12.0, min(12.0, -16.0 - medida))
            subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", ruta, "-af",
                            "volume=%.2fdB,alimiter=limit=0.89" % ganancia, "-ar", "44100",
                            "-codec:a", "libmp3lame", "-q:a", "3", temporal], check=True)
            os.replace(temporal, ruta)
        return True
    except (subprocess.CalledProcessError, FileNotFoundError) as error:
        print("  ERROR en el acabado con ffmpeg (%s): %s" % (os.path.basename(ruta), error))
        if os.path.exists(temporal):
            os.remove(temporal)
        return False


def leer_acabadas():
    if os.path.exists(ACABADAS):
        with open(ACABADAS, encoding="utf-8") as archivo:
            return set(json.load(archivo))
    return set()


def guardar_acabadas(acabadas):
    with open(ACABADAS, "w", encoding="utf-8") as archivo:
        json.dump(sorted(acabadas), archivo, ensure_ascii=False, indent=1)


def tareas_de(linea):
    """(archivo, voz) que necesita una frase."""
    voz = VOCES.get(linea["speaker"])
    return [(linea["id"], voz)] if voz else []


def main():
    parser = argparse.ArgumentParser(description="Genera las voces del juego con Deepgram.")
    parser.add_argument("--simular", action="store_true", help="no llama a la API; solo cuenta")
    parser.add_argument("--rehacer", nargs="*", default=[], help="ids de frases a regenerar")
    parser.add_argument("--acabar", action="store_true", help="solo aplica el acabado a los audios que no lo tienen")
    argumentos = parser.parse_args()

    acabadas = leer_acabadas()
    if argumentos.acabar:
        pendientes = [f for f in sorted(os.listdir(SALIDA)) if f.endswith(".mp3") and f not in acabadas]
        for nombre in pendientes:
            if acabar(os.path.join(SALIDA, nombre)):
                acabadas.add(nombre)
        guardar_acabadas(acabadas)
        print("Acabado aplicado a %d audios." % len(pendientes))
        return

    if not os.path.exists(GUION):
        sys.exit("No existe %s. Primero Fragmento > Voces > 1. Exportar guion." % GUION)
    with open(GUION, encoding="utf-8") as archivo:
        lineas = json.load(archivo)["lines"]

    clave = None if argumentos.simular else leer_clave()
    if not argumentos.simular and not clave:
        sys.exit("Falta DEEPGRAM_API_KEY en el .env de la raíz.")

    os.makedirs(SALIDA, exist_ok=True)
    registro = {}
    if os.path.exists(REGISTRO):
        with open(REGISTRO, encoding="utf-8") as archivo:
            registro = json.load(archivo)
    validos = set()
    generadas, fallidas, caracteres = 0, 0, 0
    for linea in lineas:
        tareas = tareas_de(linea)
        if not tareas:
            print("Sin voz para el personaje '%s': %s" % (linea["speaker"], linea["text"]))
            continue

        for nombre, voz in tareas:
            validos.add(nombre + ".mp3")
            destino = os.path.join(SALIDA, nombre + ".mp3")
            # Se salta si ya existe con la misma voz (un audio sin registro se da por bueno).
            if os.path.exists(destino) and linea["id"] not in argumentos.rehacer and registro.get(nombre, firma(voz)) == firma(voz):
                continue

            caracteres += len(linea["text"])
            print("%s [%s] %s" % (nombre, voz["modelo"], linea["text"]))
            if argumentos.simular:
                continue
            if generar(clave, voz, linea["text"], destino):
                generadas += 1
                if acabar(destino):
                    acabadas.add(nombre + ".mp3")
                    guardar_acabadas(acabadas)
                registro[nombre] = firma(voz)
                with open(REGISTRO, "w", encoding="utf-8") as archivo:
                    json.dump(registro, archivo, ensure_ascii=False, indent=1, sort_keys=True)
            else:
                fallidas += 1

    sobrantes = [f for f in os.listdir(SALIDA) if f.endswith(".mp3") and f not in validos]
    print()
    print("Caracteres %s: %d" % ("a enviar" if argumentos.simular else "enviados", caracteres))
    if not argumentos.simular:
        print("Audios generados: %d, fallidos: %d" % (generadas, fallidas))
    if sobrantes:
        print("Audios que ya no están en el guion (se pueden borrar a mano): %s" % ", ".join(sobrantes))
    if fallidas:
        sys.exit(1)


if __name__ == "__main__":
    main()
