using UnityEngine;

/// <summary>Hablante de una línea de diálogo en fragmentos (permite diferenciar voz y etiqueta visual).</summary>
public enum DialogueSpeaker
{
    Default,
    Conciencia,
    Adan,
    Mama,
    Padre,
}

/// <summary>Línea individual dentro de un diálogo secuencial de fragmento.</summary>
[System.Serializable]
public struct DialogueLine
{
    public DialogueSpeaker speaker;
    [TextArea] public string text;

    public DialogueLine(DialogueSpeaker speaker, string text)
    {
        this.speaker = speaker;
        this.text = text;
    }
}

/// <summary>
/// QUÉ HACE
///   Guarda los datos de un fragmento (número, nombre, mensaje, hablante, secuencia opcional, evento que dispara, color)
///   en un archivo del proyecto (ScriptableObject), no dentro del código.
///
/// POR QUÉ EXISTE
///   Para separar datos de lógica: cambiar el nombre o el evento de un fragmento no obliga a tocar scripts,
///   y el Inspector permite ver y editar los 7 fragmentos sin programar.
///
/// CÓMO SE USA
///   Los archivos viven en Assets/Data/ (los crea Fragmento > Construir Escena).
///   Para crear uno a mano: clic derecho en Project > Create > Fragmento > Datos de Fragmento.
///   Cada <see cref="Fragment"/> en la escena apunta a uno de estos archivos.
/// </summary>
[CreateAssetMenu(fileName = "Fragmento_", menuName = "Fragmento/Datos de Fragmento")]
public class FragmentData : ScriptableObject
{
    [Tooltip("Número del fragmento (1 a 7). Debe ser único: el contador lo usa para no contar dos veces el mismo.")]
    [SerializeField] private int id = 1;

    [Tooltip("Nombre que se muestra al jugador.")]
    [SerializeField] private string displayName = "Fragmento";

    [Tooltip("Hablante principal del mensaje (Default = sin etiqueta).")]
    [SerializeField] private DialogueSpeaker speaker = DialogueSpeaker.Default;

    [Tooltip("Texto corto que aparece en pantalla al absorberlo.")]
    [SerializeField, TextArea] private string message = "";

    [Tooltip("Opcional: si tiene líneas, se reproducen en secuencia con pausa natural en lugar de un único mensaje.")]
    [SerializeField] private DialogueLine[] sequenceLines = new DialogueLine[0];

    [Tooltip("Id del evento de mundo que se dispara. Debe coincidir con el Event Id de un WorldEventBase de la escena.")]
    [SerializeField] private string eventId = "";

    [Tooltip("Color de la luz del fragmento.")]
    [SerializeField] private Color color = Color.white;

    public int Id => id;
    public string DisplayName => displayName;
    public DialogueSpeaker Speaker => speaker;
    public string Message => message;
    public DialogueLine[] SequenceLines => sequenceLines;
    public bool HasSequence => sequenceLines != null && sequenceLines.Length > 0;
    public string EventId => eventId;
    public Color Color => color;
}
