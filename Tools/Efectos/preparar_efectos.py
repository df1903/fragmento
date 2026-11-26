"""
QUÉ HACE
  Convierte los sonidos descargados (Kenney, CC0; Wikimedia Commons, dominio público) en los efectos del juego:
  recorta, normaliza el volumen y los guarda en Assets/Audio/Efectos con nombres en español.

POR QUÉ EXISTE
  Para que cada recorte (dónde empieza el trueno, qué parte de la lluvia hace de bucle) quede escrito y se pueda
  repetir. El origen y la licencia de cada archivo están en CREDITS.md.

CÓMO SE USA
  python Tools/Efectos/preparar_efectos.py <carpeta con las descargas>
  La carpeta debe tener: impact-sounds/, sci-fi-sounds/, rpg-audio/ (zips de Kenney descomprimidos) y commons/
  (wolf_howls.ogg, rain_ezwa.ogg, rain_thunder_caesar.ogg, rain_thunder_ezwa.ogg). Requiere ffmpeg.
"""

import glob
import os
import subprocess
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SALIDA = os.path.join(RAIZ, "Assets", "Audio", "Efectos")


def buscar(origen, patron):
    encontrados = sorted(glob.glob(os.path.join(origen, "**", patron), recursive=True))
    if not encontrados:
        sys.exit("No se encontró %s en %s" % (patron, origen))
    return encontrados[0]


def convertir(entrada, nombre, inicio=None, fin=None, sonoridad=-18.0, filtros="", fundido_salida=0.0):
    """Recorta [inicio, fin], aplica filtros, normaliza a "sonoridad" LUFS y guarda en OGG mono."""
    cadena = []
    if filtros:
        cadena.append(filtros)
    cadena.append("loudnorm=I=%.1f:TP=-1.5:LRA=11" % sonoridad)
    if fundido_salida > 0 and inicio is not None and fin is not None:
        cadena.append("afade=t=out:st=%.2f:d=%.2f" % (fin - inicio - fundido_salida, fundido_salida))
    cadena.append("afade=t=in:d=0.02")
    orden = ["ffmpeg", "-y", "-loglevel", "error"]
    if inicio is not None:
        orden += ["-ss", "%.2f" % inicio]
    if fin is not None:
        orden += ["-to", "%.2f" % fin]
    orden += ["-i", entrada, "-af", ",".join(cadena), "-ac", "1", "-ar", "44100", "-c:a", "libvorbis", "-q:a", "5",
              os.path.join(SALIDA, nombre + ".ogg")]
    subprocess.run(orden, check=True)
    print("ok", nombre)


def main():
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    origen = sys.argv[1]
    os.makedirs(SALIDA, exist_ok=True)

    # Pasos (Kenney Impact Sounds): cinco variantes por superficie.
    for superficie, kenney in (("Hierba", "grass"), ("Duro", "concrete"), ("Madera", "wood"), ("Alfombra", "carpet")):
        for i in range(5):
            convertir(buscar(origen, "footstep_%s_00%d.ogg" % (kenney, i)), "Pasos_%s_%d" % (superficie, i), sonoridad=-24)

    # Láser de las torretas (Kenney Sci-fi Sounds).
    for i in range(3):
        convertir(buscar(origen, "laserSmall_00%d.ogg" % i), "Laser_%d" % i, sonoridad=-22)

    # Pulso de luz (F) y fragmento recogido.
    convertir(buscar(origen, "forceField_000.ogg"), "Pulso", sonoridad=-22)
    convertir(buscar(origen, "impactBell_heavy_000.ogg"), "Fragmento", sonoridad=-22)

    # Árbol que cae: crujido de madera (Kenney RPG Audio) y golpe sordo (madera pesada, más grave).
    convertir(buscar(origen, "creak1.ogg"), "Arbol_Cruje", sonoridad=-20, filtros="asetrate=44100*0.8,aresample=44100")
    convertir(buscar(origen, "impactWood_heavy_002.ogg"), "Arbol_Golpe", sonoridad=-16,
              filtros="asetrate=44100*0.55,aresample=44100,lowpass=f=1800")

    commons = os.path.join(origen, "commons")
    # Lluvia: tramo estable (sin el arranque) para un bucle; volumen bajo, es ambiente.
    convertir(os.path.join(commons, "rain_ezwa.ogg"), "Lluvia_Bucle", 18.0, 40.0, sonoridad=-30)
    # Truenos: el estallido de la grabación de Caesar y dos retumbos de la de ezwa (más ganancia: están lejos).
    convertir(os.path.join(commons, "rain_thunder_caesar.ogg"), "Trueno_0", 2.0, 14.0, sonoridad=-19, fundido_salida=3.0)
    convertir(os.path.join(commons, "rain_thunder_ezwa.ogg"), "Trueno_1", 2.5, 14.0, sonoridad=-21, fundido_salida=3.0)
    convertir(os.path.join(commons, "rain_thunder_ezwa.ogg"), "Trueno_2", 46.0, 53.0, sonoridad=-22, fundido_salida=2.0)
    # Aullidos de lobo (U.S. Fish and Wildlife Service).
    convertir(os.path.join(commons, "wolf_howls.ogg"), "Lobo_Aullido_0", 0.0, 6.0, sonoridad=-20, fundido_salida=1.0)
    convertir(os.path.join(commons, "wolf_howls.ogg"), "Lobo_Aullido_1", 13.0, 19.5, sonoridad=-20, fundido_salida=1.0)


if __name__ == "__main__":
    main()
