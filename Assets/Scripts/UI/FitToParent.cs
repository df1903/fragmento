using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Encoge (nunca agranda) un bloque de interfaz para que quepa en su padre dejando unos márgenes, sea cual sea la
///   proporción de la pantalla.
///
/// POR QUÉ EXISTE
///   La cuadrícula del selector de niveles mide lo mismo siempre, pero en ventanas más bajas que 16:9 (la vista
///   Game del Editor, portátiles 16:10) la última fila quedaba fuera de la pantalla y debajo del botón Volver.
///
/// CÓMO SE USA
///   En el RectTransform del bloque (anclado al centro). "Margin" es el espacio libre en píxeles de referencia
///   (x a cada lado, y arriba y abajo en total).
/// </summary>
[ExecuteAlways]
public class FitToParent : MonoBehaviour
{
    [SerializeField] private Vector2 margin = new Vector2(80f, 260f);

    public void Setup(Vector2 freeSpace)
    {
        margin = freeSpace;
    }

    private void LateUpdate()
    {
        RectTransform rect = (RectTransform)transform;
        RectTransform parent = rect.parent as RectTransform;
        if (parent == null || rect.rect.width <= 0f || rect.rect.height <= 0f)
        {
            return;
        }

        float scale = Mathf.Min(1f, (parent.rect.width - margin.x * 2f) / rect.rect.width, (parent.rect.height - margin.y) / rect.rect.height);
        rect.localScale = Vector3.one * Mathf.Max(0.3f, scale);
    }
}
