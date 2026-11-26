"""
QUÉ HACE
  Lee el guion de voces (Tools/Voces/guion_voces.json, lo exporta Unity con Fragmento > Voces > 1. Exportar guion)
  y pide a Deepgram el audio de cada frase con la voz de su personaje. Guarda los MP3 en Assets/Audio/Voces con el
  id de la frase como nombre. Solo genera las frases que aún no tienen audio (o cuya voz cambió en VOCES), así
  que repetirlo no gasta créditos.
  Los coros (los cuatro hermanos, "La voz") son UNA sola voz: se genera una vez y ffmpeg (rubberband) hace cuatro
  copias con distinto tono SIN cambiar la duración, con desfases de milisegundos, y las mezcla en un único audio.
  Así suenan como varias personas pero sincronizadas (con modelos distintos cada uno hacía sus pausas).

POR QUÉ EXISTE
  La clave de Deepgram no debe entrar en Unity ni en el repositorio: vive en el .env de la raíz (ignorado por git).
  Este script es lo único que la usa.

CÓMO SE USA
  python Tools/Voces/generar_voces.py            genera lo que falta
  python Tools/Voces/generar_voces.py --simular  muestra qué generaría y cuántos caracteres gastaría
  python Tools/Voces/generar_voces.py --rehacer adan_1a2b3c4d5e   vuelve a generar esas frases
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
SALIDA = os.path.join(RAIZ, "Assets", "Audio", "Voces")

# Coros: (tono en semitonos, retraso en ms, volumen, posición estéreo -1..1) de cada copia de la voz.
# Semitonos positivos = más agudo (más joven). La duración no cambia: todas terminan a la vez.
CORO_NINOS = [(3.0, 0, 0.42, -0.5), (5.0, 18, 0.34, 0.45), (1.5, 30, 0.34, -0.1), (6.5, 10, 0.30, 0.6)]
CORO_SUSURRO = [(2.0, 0, 0.45, 0.0), (4.0, 22, 0.30, -0.5), (0.5, 35, 0.30, 0.5), (5.5, 15, 0.25, 0.2)]

# Reparto (elegido escuchando muestras). expressivity: -2 calmado ... 2 animado (solo voces Flux).
VOCES = {
    "adan": {"modelo": "flux-eduardo-es", "expresividad": -1},
    "madre": {"modelo": "aura-2-gloria-es"},
    "padre": {"modelo": "flux-duvan-es", "expresividad": -1},
    # Una sola voz de mujer que, más aguda, suena a niña; cuatro copias = los cuatro hermanos.
    "hermanos": {"modelo": "flux-cecilia-es", "expresividad": 2, "coro": CORO_NINOS},
    "narrador": {"modelo": "flux-valentina-es", "expresividad": -1},
    # "Aún no quieres irte…": la misma voz, calmada, en un coro suave.
    "lavoz": {"modelo": "flux-cecilia-es", "expresividad": -1, "coro": CORO_SUSURRO},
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


def tareas_de(linea):
    """(archivo, voz) que necesita una frase."""
    voz = VOCES.get(linea["speaker"])
    return [(linea["id"], voz)] if voz else []


def main():
    parser = argparse.ArgumentParser(description="Genera las voces del juego con Deepgram.")
    parser.add_argument("--simular", action="store_true", help="no llama a la API; solo cuenta")
    parser.add_argument("--rehacer", nargs="*", default=[], help="ids de frases a regenerar")
    argumentos = parser.parse_args()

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
