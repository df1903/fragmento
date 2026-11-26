using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Etiqueta con un nombre ("Mamá", "Padre") sobre la cabeza de una figura de los recuerdos. Siempre mira a la
///   cámara, aunque la figura esté de espaldas o se mueva.
///
/// POR QUÉ EXISTE
///   Las figuras de los recuerdos son siluetas de luz o de sombra: sin un nombre, el jugador no siempre sabe quién
///   es quién.
///
/// CÓMO SE USA
///   En el objeto del texto (TextMeshPro 3D), hijo de la figura. "Text" es el nombre (lo usa también la prueba).
///   Como es hija de la figura, si la figura se encoge o se desvanece, la etiqueta también.
/// </summary>
public class MemoryLabel : MonoBehaviour
{
    [SerializeField] private string text = "";

    public string Text => text;

    public void Setup(string label) => text = label;

    private void LateUpdate()
    {
        Camera view = Camera.main;
        if (view == null)
        {
            return;
        }

        // El texto se lee de frente cuando su eje Z apunta en la misma dirección que mira la cámara.
        transform.rotation = Quaternion.LookRotation(transform.position - view.transform.position, Vector3.up);
    }
}
