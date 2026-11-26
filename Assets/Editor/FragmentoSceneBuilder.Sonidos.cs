using UnityEditor;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Efectos de sonido del juego: carga los clips de Assets/Audio/Efectos (los prepara Tools/Efectos/
///   preparar_efectos.py a partir de sonidos CC0 de Kenney y de dominio público de Wikimedia Commons) y añade a cada
///   objeto que hace ruido su SfxSource (pasos de Kael, lluvia, truenos, árbol que cae, láser, lobos, fragmento y
///   Pulso de luz).
///
/// POR QUÉ EXISTE
///   Un solo sitio con los nombres de los clips y los volúmenes y distancias de cada sonido. Todas las fuentes son
///   SfxSource, que bajan solas cuando habla una voz.
///
/// CÓMO SE USA
///   Lo llaman las piezas del constructor (CreateHumanKaelPrefab, CreateRain, CreateShadowWolf...). Si falta un clip,
///   el objeto se construye igual, sin ese sonido (con un aviso en la consola).
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string SfxFolder = "Assets/Audio/Efectos";

    private static AudioClip Sfx(string name)
    {
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxFolder + "/" + name + ".ogg");
        if (clip == null)
        {
            Debug.LogWarning("Fragmento: falta el efecto " + SfxFolder + "/" + name + ".ogg (ver Tools/Efectos/preparar_efectos.py).");
        }
        return clip;
    }

    // "Pasos_Hierba", 5 -> Pasos_Hierba_0 ... Pasos_Hierba_4
    private static AudioClip[] SfxSet(string prefix, int count)
    {
        var clips = new System.Collections.Generic.List<AudioClip>();
        for (int i = 0; i < count; i++)
        {
            AudioClip clip = Sfx(prefix + "_" + i);
            if (clip != null)
            {
                clips.Add(clip);
            }
        }
        return clips.ToArray();
    }

    // spatial: el sonido sale del objeto y se apaga a "maxDistance" metros; si no, se oye igual en todas partes.
    private static SfxSource AddSfxSource(GameObject target, float volume, bool spatial, float maxDistance, AudioClip loop = null)
    {
        target.AddComponent<AudioSource>();
        SfxSource sfx = target.AddComponent<SfxSource>();
        sfx.Setup(volume, spatial, maxDistance, loop);
        return sfx;
    }

    // Pasos de Kael humano según el suelo (ver Footsteps).
    private static void AddFootsteps(GameObject kael)
    {
        SfxSource sfx = AddSfxSource(kael, 0.55f, false, 20f);
        kael.AddComponent<Footsteps>().Setup(sfx, SfxSet("Pasos_Hierba", 5), SfxSet("Pasos_Duro", 5), SfxSet("Pasos_Madera", 5), SfxSet("Pasos_Alfombra", 5));
    }

    // Campana al recoger un fragmento y zumbido del Pulso de luz (ver GameSounds).
    private static void CreateGameSounds()
    {
        GameObject sounds = new GameObject("Sonidos del juego");
        AddSfxSource(sounds, 0.8f, false, 30f);
        sounds.AddComponent<GameSounds>().Setup(Sfx("Fragmento"), Sfx("Pulso"));
    }

    // Crujido al empezar a caer y golpe al tocar el suelo (árbol-puente del bosque, regla de la habitación).
    private static void AddFallSounds(FallingTreeBridge fall, float volume)
    {
        fall.SetSounds(AddSfxSource(fall.gameObject, volume, true, 60f), Sfx("Arbol_Cruje"), Sfx("Arbol_Golpe"));
    }
}
