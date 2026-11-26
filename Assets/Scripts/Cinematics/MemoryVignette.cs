using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Base de las animaciones de un recuerdo de la caída final (Nivel 9). <see cref="FallMemoryCinematic"/> busca
///   estos componentes en la escena de cada recuerdo y les va diciendo en qué punto del recuerdo estamos (de 0 a 1).
///
/// POR QUÉ EXISTE
///   La animación depende del PROGRESO del recuerdo y no del reloj: si el recuerdo se detiene esperando a que el
///   jugador tome la mano, el progreso también se detiene y todo queda congelado en el mismo instante. Así cada
///   animación se escribe una vez y vale para recuerdos de cualquier duración.
///
/// CÓMO SE USA
///   Crear una clase hija y sobrescribir lo que haga falta:
///     - BeginMemory():        al empezar el recuerdo (estado inicial).
///     - UpdateMemory(p):      cada fotograma, con p de 0 a 1.
///     - OnHandTaken():        el jugador tomó la mano (solo en recuerdos con interacción).
///     - EndMemory():          al terminar el recuerdo.
///   Ponerla en la escena del recuerdo (la raíz o cualquier hijo). Ejemplos: <see cref="MemoryFade"/>, <see cref="FigureReach"/>.
/// </summary>
public abstract class MemoryVignette : MonoBehaviour
{
    public virtual void BeginMemory() { }

    public virtual void UpdateMemory(float progress) { }

    public virtual void OnHandTaken() { }

    public virtual void EndMemory() { }
}
