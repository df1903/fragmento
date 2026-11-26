using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Guarda el tamaño de lo que muestra una cámara de evento (la caja que ocupa la columna, la flor o la escalera
///   ya terminada) para que <see cref="CameraEventShot"/> lo encuadre entero, mirando hacia su parte alta.
///
/// POR QUÉ EXISTE
///   Lo que brota del suelo empieza oculto: en juego no se puede medir su tamaño final. Antes la cámara miraba a la
///   base del objeto desde una distancia fija y, si era alto, solo se veían sus "patas". El constructor de escenas
///   lo mide en su estado final y lo deja anotado aquí.
///
/// CÓMO SE USA
///   Lo crea FragmentoSceneBuilder.ConfigureEvent en un hijo "Foco de camara" del evento, colocado en el centro de
///   la caja; ese hijo pasa a ser el "Camera Focus" del evento. "Subject" es el objeto del evento: la cámara no lo
///   cuenta como obstáculo.
/// </summary>
public class CameraFocusFrame : MonoBehaviour
{
    [SerializeField] private Vector3 size = Vector3.one;
    [SerializeField] private Transform subject;

    /// <summary>Tamaño (en metros) de la caja que hay que encuadrar.</summary>
    public Vector3 Size => size;

    /// <summary>Objeto del evento (no tapa su propia cámara).</summary>
    public Transform Subject => subject;

    public void Setup(Vector3 frameSize, Transform eventSubject)
    {
        size = frameSize;
        subject = eventSubject;
    }
}
