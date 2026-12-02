using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Una capa de una frase hablada: un clip con su tono, retraso, volumen y posición estéreo.</summary>
[Serializable]
public class VoiceLayer
{
    public AudioClip clip;

    [Tooltip("Tono y velocidad (1 = normal). Más alto suena más joven; más bajo, más grave.")]
    public float pitch = 1f;

    [Tooltip("Segundos de retraso respecto a la primera capa.")]
    public float delay;

    [Range(0f, 1f)] public float volume = 1f;

    [Tooltip("Posición estéreo: -1 izquierda, 0 centro, 1 derecha.")]
    [Range(-1f, 1f)] public float pan;
}

/// <summary>Una frase del juego y cómo suena: una o varias capas (un coro son varias capas a la vez).</summary>
[Serializable]
public class VoiceEntry
{
    [TextArea] public string text;
    public string speaker;
    public VoiceLayer[] layers = new VoiceLayer[0];
}

/// <summary>
/// QUÉ HACE
///   Guarda la voz de cada frase del juego: el texto exacto (el mismo que sale en pantalla) y las capas de audio
///   que lo dicen. Una voz normal es una capa; los cuatro hermanos hablando a la vez son cuatro capas del mismo
///   clip con tonos, retrasos y posiciones distintas, para que suenen como varias personas.
///
/// POR QUÉ EXISTE
///   Los textos ya viajan por GameEvents (pistas, mensajes de fragmentos, subtítulos de los recuerdos). Buscando la
///   voz por el texto, ningún sistema tiene que saber que existen las voces: basta con esta tabla.
///
/// CÓMO SE USA
///   La llena el constructor (Fragmento > Voces > 2. Construir librería) a partir del guion y de los audios de
///   Assets/Audio/Voces. <see cref="VoicePlayer"/> la consulta con <see cref="TryGet"/>.
/// </summary>
[CreateAssetMenu(fileName = "LibreriaVoces", menuName = "Fragmento/Librería de voces")]
public class VoiceLibrary : ScriptableObject
{
    [SerializeField] private List<VoiceEntry> entries = new List<VoiceEntry>();

    private Dictionary<string, VoiceEntry> lookup;

    public int Count => entries.Count;

    /// <summary>Reemplaza todas las frases (lo usa el constructor).</summary>
    public void SetEntries(List<VoiceEntry> list)
    {
        entries = list;
        lookup = null;
    }

    /// <summary>Busca la voz de un texto. Ignora espacios de más al principio, al final y entre palabras.</summary>
    public bool TryGet(string text, out VoiceEntry entry)
    {
        entry = null;
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        if (lookup == null)
        {
            lookup = new Dictionary<string, VoiceEntry>();
            foreach (VoiceEntry item in entries)
            {
                if (item != null && !string.IsNullOrEmpty(item.text))
                {
                    lookup[Normalize(item.text)] = item;
                }
            }
        }

        return lookup.TryGetValue(Normalize(text), out entry);
    }

    /// <summary>
    /// Forma común de un texto para compararlo (también la usa el constructor al exportar el guion). Se queda con
    /// lo que se DICE (InputPrompts.Spoken): sin fichas de botón y, si hay "pantalla||voz", solo la parte hablada.
    /// </summary>
    public static string Normalize(string text)
    {
        text = InputPrompts.Spoken(text);
        return string.Join(" ", text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
    }
}
