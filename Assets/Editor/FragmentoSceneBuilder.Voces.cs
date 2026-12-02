using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Las voces del juego, en tres pasos:
///   1. "Exportar guion": abre las escenas de los niveles, reúne cada frase que el jugador puede leer (pistas de
///      inicio, mensajes de los fragmentos, frases de los recuerdos del nivel 9, avisos del juego), decide quién la
///      dice y la escribe en Tools/Voces/guion_voces.json.
///   2. Tools/Voces/generar_voces.py (fuera de Unity) pide a Deepgram el audio de cada frase nueva.
///   3. "Construir librería": carga los audios de Assets/Audio/Voces y llena Assets/Data/LibreriaVoces.asset con
///      la voz de cada frase.
///
/// POR QUÉ EXISTE
///   Los textos están repartidos por el constructor y los scripts; leerlos de las escenas ya construidas
///   garantiza que la voz dice exactamente lo que sale en pantalla. El reparto de personajes vive aquí, en un sitio.
///
/// CÓMO SE USA
///   Menú Fragmento > Voces, o por consola: ExportVoiceScriptFromCommandLine y BuildVoiceLibraryFromCommandLine.
///   Las escenas no hay que regenerarlas para cambiar las voces: su VoicePlayer apunta a la librería.
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string VoiceFolder = "Assets/Audio/Voces";
    private const string VoiceLibraryPath = DataFolder + "/LibreriaVoces.asset";
    private const string VoiceScriptPath = "Tools/Voces/guion_voces.json";

    // Quién habla. El modelo de Deepgram de cada uno está en Tools/Voces/generar_voces.py.
    private const string SpeakerAdan = "adan";           // Adán cuando habla en primera persona
    private const string SpeakerMadre = "madre";
    private const string SpeakerPadre = "padre";
    private const string SpeakerHermanos = "hermanos";   // los cuatro a la vez, con una sola voz
    private const string SpeakerNarrador = "narrador";   // la conciencia (voz de mujer que guía a Adán), pistas y avisos

    // Frases que dicen los scripts del juego (no el constructor). Si se cambia el texto allí, cambiarlo aquí.
    private static readonly string[,] FixedVoiceLines =
    {
        { "Faro encendido. Aquí reaparecerás.", SpeakerNarrador },                               // Beacon
        { "¡La Sombra del Olvido sube! Corre escaleras arriba, hacia la luz.", SpeakerNarrador }, // RisingShadow
        { "Aún no quieres irte.", SpeakerNarrador },                                             // PlayerPowerUp
        { "Aún no quieres irte… vuelve a intentarlo", SpeakerNarrador },                         // LivesManager
    };

    // En los recuerdos, las frases "Recuerdo" las dice quien protagoniza el recuerdo (NARRATIVA_NIVELES.md).
    private static readonly Dictionary<string, string> MemorySpeakers = new Dictionary<string, string>
    {
        { "La madre", SpeakerMadre },
        { "Los hermanos", SpeakerHermanos },
        { "El padre se va", SpeakerPadre },
        { "La voz", SpeakerMadre }, // "Sabemos que aún no quieres irte.": la familia entera, con la voz de la madre
    };

    [System.Serializable]
    private class VoiceScriptLine
    {
        public string id;
        public string speaker;
        public string text;
        public string source;
    }

    [System.Serializable]
    private class VoiceScript
    {
        public List<VoiceScriptLine> lines = new List<VoiceScriptLine>();
    }

    [MenuItem("Fragmento/Voces/1. Exportar guion")]
    public static void ExportVoiceScript()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        var script = new VoiceScript();
        var seen = new Dictionary<string, VoiceScriptLine>();

        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (!buildScene.enabled || !File.Exists(buildScene.path))
            {
                continue;
            }

            EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Single);
            string level = Path.GetFileNameWithoutExtension(buildScene.path);

            // Escenas sin reproductor de voces (el nivel 1 solo usa el blip): sus frases no necesitan audio.
            if (Object.FindFirstObjectByType<VoicePlayer>(FindObjectsInactive.Include) == null)
            {
                continue;
            }

            foreach (LevelHint hint in Object.FindObjectsByType<LevelHint>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                // Las pistas las dice la conciencia, salvo las marcadas como de Adán (primera persona).
                SerializedObject serializedHint = new SerializedObject(hint);
                SerializedProperty hints = serializedHint.FindProperty("hints");
                SerializedProperty speakers = serializedHint.FindProperty("speakers");
                for (int i = 0; i < hints.arraySize; i++)
                {
                    var hintSpeaker = i < speakers.arraySize ? (DialogueSpeaker)speakers.GetArrayElementAtIndex(i).enumValueIndex : DialogueSpeaker.Default;
                    AddVoiceLine(script, seen, hints.GetArrayElementAtIndex(i).stringValue, SpeakerIdFor(hintSpeaker), level + " / pista");
                }
            }

            var fragments = new List<Fragment>(Object.FindObjectsByType<Fragment>(FindObjectsInactive.Include, FindObjectsSortMode.None));
            fragments.Sort((a, b) => (a.Data != null ? a.Data.Id : 0).CompareTo(b.Data != null ? b.Data.Id : 0));
            foreach (Fragment fragment in fragments)
            {
                if (fragment.Data == null)
                {
                    continue;
                }

                if (fragment.Data.HasSequence)
                {
                    foreach (DialogueLine line in fragment.Data.SequenceLines)
                    {
                        AddVoiceLine(script, seen, line.text, SpeakerIdFor(line.speaker), level + " / fragmento " + fragment.Data.Id);
                    }
                }
                else
                {
                    AddVoiceLine(script, seen, fragment.Data.Message, SpeakerIdFor(fragment.Data.Speaker), level + " / fragmento " + fragment.Data.Id);
                }
            }

            foreach (FallMemoryCinematic cinematic in Object.FindObjectsByType<FallMemoryCinematic>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                for (int b = 0; b < cinematic.BeatCount; b++)
                {
                    MemoryBeat beat = cinematic.GetBeat(b);
                    if (beat.lines == null)
                    {
                        continue;
                    }

                    foreach (MemoryLine line in beat.lines)
                    {
                        string speaker = SpeakerNarrador; // MemoryVoice.Conciencia
                        if (line.voice == MemoryVoice.Recuerdo && !MemorySpeakers.TryGetValue(beat.name, out speaker))
                        {
                            Debug.LogWarning("Fragmento: el recuerdo '" + beat.name + "' no tiene personaje en MemorySpeakers; su frase queda sin voz: " + line.text);
                            continue;
                        }

                        AddVoiceLine(script, seen, line.text, speaker, level + " / recuerdo " + beat.name);
                    }
                }
            }

            // La frase de cierre de cada portal ("ya puedes continuar"), distinta en cada nivel.
            foreach (ExitPortal portal in Object.FindObjectsByType<ExitPortal>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                AddVoiceLine(script, seen, portal.ClosingMessage, SpeakerNarrador, level + " / portal");
            }

            foreach (FallFinaleSequence finale in Object.FindObjectsByType<FallFinaleSequence>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                SerializedProperty messages = new SerializedObject(finale).FindProperty("fallMessages");
                for (int i = 0; i < messages.arraySize; i++)
                {
                    AddVoiceLine(script, seen, messages.GetArrayElementAtIndex(i).stringValue, SpeakerNarrador, level + " / caída");
                }
            }

            foreach (IntroNivel01Sequence intro in Object.FindObjectsByType<IntroNivel01Sequence>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!intro.UseVoiceInsteadOfBlip || intro.Lines == null)
                {
                    continue;
                }

                string speaker = SpeakerIdFor(intro.Speaker);
                foreach (string line in intro.Lines)
                {
                    AddVoiceLine(script, seen, line, speaker, level + " / interludio");
                }
            }
        }

        for (int i = 0; i < FixedVoiceLines.GetLength(0); i++)
        {
            AddVoiceLine(script, seen, FixedVoiceLines[i, 0], FixedVoiceLines[i, 1], "scripts del juego");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(VoiceScriptPath));
        File.WriteAllText(VoiceScriptPath, JsonUtility.ToJson(script, true), new UTF8Encoding(false));
        Debug.Log("Fragmento: guion de voces exportado en " + VoiceScriptPath + " (" + script.lines.Count + " frases).");
    }

    private static string SpeakerIdFor(DialogueSpeaker speaker)
    {
        switch (speaker)
        {
            case DialogueSpeaker.Adan: return SpeakerAdan;
            case DialogueSpeaker.Mama: return SpeakerMadre;
            case DialogueSpeaker.Padre: return SpeakerPadre;
            default: return SpeakerNarrador;
        }
    }

    private static void AddVoiceLine(VoiceScript script, Dictionary<string, VoiceScriptLine> seen, string text, string speaker, string source)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        string normalized = VoiceLibrary.Normalize(text);
        if (seen.TryGetValue(normalized, out VoiceScriptLine existing))
        {
            if (existing.speaker != speaker)
            {
                Debug.LogWarning("Fragmento: '" + normalized + "' aparece con dos personajes (" + existing.speaker + " y " + speaker + "); se queda " + existing.speaker + ".");
            }
            return;
        }

        var line = new VoiceScriptLine { id = VoiceId(speaker, normalized), speaker = speaker, text = normalized, source = source };
        seen[normalized] = line;
        script.lines.Add(line);
    }

    // Id estable: personaje + resumen del texto. Si cambia el texto o el personaje, cambia el id y se genera de nuevo.
    private static string VoiceId(string speaker, string text)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(speaker + "|" + text));
            var builder = new StringBuilder(speaker + "_");
            for (int i = 0; i < 5; i++)
            {
                builder.Append(hash[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }

    [MenuItem("Fragmento/Voces/2. Construir librería")]
    public static void BuildVoiceLibrary()
    {
        if (!File.Exists(VoiceScriptPath))
        {
            Debug.LogError("Fragmento: no existe " + VoiceScriptPath + ". Primero Fragmento > Voces > 1. Exportar guion.");
            return;
        }

        AssetDatabase.Refresh(); // importa los audios nuevos que dejó generar_voces.py
        VoiceScript script = JsonUtility.FromJson<VoiceScript>(File.ReadAllText(VoiceScriptPath, Encoding.UTF8));
        var entries = new List<VoiceEntry>();
        var missing = new List<string>();
        foreach (VoiceScriptLine line in script.lines)
        {
            VoiceLayer[] layers = VoiceLayersFor(line);
            if (layers == null)
            {
                missing.Add(line.id);
                continue;
            }

            entries.Add(new VoiceEntry { text = line.text, speaker = line.speaker, layers = layers });
        }

        VoiceLibrary library = LoadOrCreateVoiceLibrary();
        library.SetEntries(entries);
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();

        Debug.Log("Fragmento: librería de voces con " + entries.Count + " frases" +
                  (missing.Count > 0 ? "; faltan " + missing.Count + " audios (ejecutar Tools/Voces/generar_voces.py): " + string.Join(", ", missing) : "."));
    }

    // Capas de cada personaje (una por frase). Null si falta el audio.
    private static VoiceLayer[] VoiceLayersFor(VoiceScriptLine line)
    {
        AudioClip clip = LoadVoiceClip(line.id);
        if (clip == null)
        {
            return null;
        }

        // El padre es una voz adulta: un poco más grave.
        float pitch = line.speaker == SpeakerPadre ? 0.92f : 1f;
        return new[] { new VoiceLayer { clip = clip, pitch = pitch, volume = 1f } };
    }

    private static AudioClip LoadVoiceClip(string id)
    {
        foreach (string extension in new[] { ".mp3", ".wav", ".ogg" })
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(VoiceFolder + "/" + id + extension);
            if (clip != null)
            {
                return clip;
            }
        }
        return null;
    }

    private static VoiceLibrary LoadOrCreateVoiceLibrary()
    {
        VoiceLibrary library = AssetDatabase.LoadAssetAtPath<VoiceLibrary>(VoiceLibraryPath);
        if (library == null)
        {
            EnsureFolder(DataFolder);
            library = ScriptableObject.CreateInstance<VoiceLibrary>();
            AssetDatabase.CreateAsset(library, VoiceLibraryPath);
        }
        return library;
    }

    // Reproductor de voces de la escena (ver VoicePlayer). Usa la librería compartida: no hace falta reconstruir
    // la escena cuando cambian las voces.
    private static void CreateVoicePlayer()
    {
        GameObject voices = new GameObject("Voces");
        voices.AddComponent<VoicePlayer>().Setup(LoadOrCreateVoiceLibrary());
    }

    /// <summary>Punto de entrada por consola: exporta el guion de voces (requiere las escenas construidas).</summary>
    public static void ExportVoiceScriptFromCommandLine()
    {
        ExportVoiceScript();
    }

    /// <summary>Punto de entrada por consola: llena la librería con los audios de Assets/Audio/Voces.</summary>
    public static void BuildVoiceLibraryFromCommandLine()
    {
        BuildVoiceLibrary();
    }
}
