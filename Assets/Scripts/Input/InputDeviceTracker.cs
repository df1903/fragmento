using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

/// <summary>
/// QUÉ HACE
///   Recuerda con qué juega la persona: mando o teclado y ratón. Mira cada evento de entrada y, cuando de verdad
///   se usa otro dispositivo (un botón, una tecla o un stick movido más allá de su zona muerta), cambia y avisa con
///   GameEvents.InputDeviceChanged.
///
/// POR QUÉ EXISTE
///   Los textos del juego muestran el icono de la tecla o del botón que toca pulsar ("Pulsa [X] para…"). Para eso
///   hay que saber qué tiene en las manos el jugador, y cambiar al momento si suelta el mando y toca el teclado.
///   El ruido (un mando apoyado con el stick algo desviado, el ratón que se mueve un píxel) no cuenta.
///
/// CÓMO SE USA
///   Es estático y se engancha solo al arrancar el juego. Leer InputDeviceTracker.UsingGamepad, o suscribirse a
///   GameEvents.InputDeviceChanged. InputPrompts lo usa para elegir los iconos.
/// </summary>
public static class InputDeviceTracker
{
    private const float StickThreshold = 0.4f;
    private const float MouseDeltaThreshold = 4f;

    /// <summary>True si lo último que se usó fue un mando.</summary>
    public static bool UsingGamepad { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Hook()
    {
        UsingGamepad = false;
        InputSystem.onEvent -= OnEvent;
        InputSystem.onEvent += OnEvent;
    }

    /// <summary>Fuerza el dispositivo (pruebas, o al empezar si solo hay un mando conectado).</summary>
    public static void Set(bool gamepad)
    {
        if (UsingGamepad == gamepad)
        {
            return;
        }

        UsingGamepad = gamepad;
        GameEvents.RaiseInputDeviceChanged(gamepad);
    }

    private static void OnEvent(InputEventPtr eventPtr, InputDevice device)
    {
        if (device == null || (!eventPtr.IsA<StateEvent>() && !eventPtr.IsA<DeltaStateEvent>()))
        {
            return;
        }

        bool isGamepad = device is Gamepad;
        if (isGamepad == UsingGamepad || !(isGamepad || device is Keyboard || device is Mouse))
        {
            return; // ya es el dispositivo actual, o es otro aparato (no cambia nada)
        }

        foreach (InputControl control in eventPtr.EnumerateChangedControls(device, 0.0001f))
        {
            if (IsDeliberate(control, eventPtr, isGamepad))
            {
                Set(isGamepad);
                return;
            }
        }
    }

    // ¿Este cambio es una acción del jugador y no ruido?
    private static bool IsDeliberate(InputControl control, InputEventPtr eventPtr, bool isGamepad)
    {
        if (control.synthetic)
        {
            return false;
        }

        bool isDelta = control.name == "delta";
        if (control.noisy && !isDelta)
        {
            return false;
        }

        float magnitude = Magnitude(control.ReadValueFromEventAsObject(eventPtr));
        if (control is ButtonControl button)
        {
            return magnitude >= button.pressPointOrDefault;
        }

        if (isGamepad)
        {
            return magnitude >= StickThreshold;
        }

        // Ratón: solo un movimiento claro (no la posición ni el scroll, que cambian solos).
        return isDelta && magnitude >= MouseDeltaThreshold;
    }

    private static float Magnitude(object value)
    {
        switch (value)
        {
            case float f: return Mathf.Abs(f);
            case Vector2 v: return v.magnitude;
            case Vector3 v3: return v3.magnitude;
            default: return 0f;
        }
    }
}
