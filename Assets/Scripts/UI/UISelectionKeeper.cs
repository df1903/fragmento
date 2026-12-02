using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Mantiene siempre un botón seleccionado en los menús para que el mando y las flechas sigan funcionando. Si la
///   selección se pierde (clic en el fondo, el ratón se fue del botón, se cerró un panel), en cuanto llega una
///   pulsación de navegación del mando o del teclado vuelve a seleccionar el último botón válido, o el preferido.
///   Además, al pasar el ratón por un botón lo selecciona: así nunca hay dos botones "encendidos" a la vez.
///
/// POR QUÉ EXISTE
///   En el menú de inicio, tras mover el ratón o hacer clic fuera, el mando dejaba de responder: el módulo de UI
///   envía la navegación al objeto seleccionado y la selección se había quedado vacía.
///
/// CÓMO SE USA
///   Uno por Canvas de menú (inicio, selector de niveles, pausa). "Preferred" es el botón al que volver si el
///   último seleccionado ya no está activo. Lo añade el constructor de escena.
/// </summary>
public class UISelectionKeeper : MonoBehaviour
{
    [SerializeField] private GameObject preferred;

    private GameObject lastSelected;

    public void Setup(GameObject preferredSelection)
    {
        preferred = preferredSelection;
    }

    /// <summary>Cambia el botón preferido (al abrir otro panel, p. ej. el selector de niveles).</summary>
    public void SetPreferred(GameObject preferredSelection)
    {
        preferred = preferredSelection;
        lastSelected = null;
    }

    private void Update()
    {
        EventSystem events = EventSystem.current;
        if (events == null)
        {
            return;
        }

        GameObject current = events.currentSelectedGameObject;
        if (IsUsable(current))
        {
            lastSelected = current;
        }

        SelectHovered(events);

        if (IsUsable(events.currentSelectedGameObject) || !NavigationPressed())
        {
            return;
        }

        GameObject target = IsUsable(lastSelected) ? lastSelected : (IsUsable(preferred) ? preferred : FirstUsable());
        if (target != null)
        {
            events.SetSelectedGameObject(target);
        }
    }

    // El botón bajo el ratón pasa a ser el seleccionado (solo si el ratón se movió: no roba la selección del mando).
    private void SelectHovered(EventSystem events)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || mouse.delta.ReadValue().sqrMagnitude < 1f)
        {
            return;
        }

        PointerEventData pointer = new PointerEventData(events) { position = mouse.position.ReadValue() };
        var hits = new System.Collections.Generic.List<RaycastResult>();
        events.RaycastAll(pointer, hits);
        foreach (RaycastResult hit in hits)
        {
            Selectable selectable = hit.gameObject.GetComponentInParent<Selectable>();
            if (selectable != null && IsUsable(selectable.gameObject))
            {
                if (events.currentSelectedGameObject != selectable.gameObject)
                {
                    events.SetSelectedGameObject(selectable.gameObject);
                }
                return;
            }
        }
    }

    private static bool NavigationPressed()
    {
        Gamepad pad = Gamepad.current;
        if (pad != null && (pad.dpad.ReadValue().sqrMagnitude > 0.25f || pad.leftStick.ReadValue().sqrMagnitude > 0.25f
            || pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame))
        {
            return true;
        }

        Keyboard keyboard = Keyboard.current;
        return keyboard != null && (keyboard.upArrowKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame
            || keyboard.leftArrowKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame
            || keyboard.wKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame
            || keyboard.dKey.wasPressedThisFrame || keyboard.tabKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame);
    }

    private static bool IsUsable(GameObject candidate)
    {
        if (candidate == null || !candidate.activeInHierarchy)
        {
            return false;
        }

        Selectable selectable = candidate.GetComponent<Selectable>();
        return selectable != null && selectable.IsInteractable();
    }

    private static GameObject FirstUsable()
    {
        foreach (Selectable selectable in Selectable.allSelectablesArray)
        {
            if (IsUsable(selectable.gameObject))
            {
                return selectable.gameObject;
            }
        }

        return null;
    }
}
