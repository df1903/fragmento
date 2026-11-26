using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Pinta una imagen de la interfaz con un degradado entre dos colores (horizontal o vertical), multiplicando el
///   color de cada vértice.
///
/// POR QUÉ EXISTE
///   El menú de inicio usa un velo oscuro que se desvanece hacia la derecha (para leer el título sobre el fondo
///   animado) y botones de cristal con brillo arriba. Así no hace falta crear texturas de degradado.
///
/// CÓMO SE USA
///   En un objeto con Image. "From" es el color del borde izquierdo (o inferior) y "To" el del derecho (o superior).
/// </summary>
[RequireComponent(typeof(Graphic))]
public class UIGradient : BaseMeshEffect
{
    [SerializeField] private Color from = Color.black;
    [SerializeField] private Color to = new Color(0f, 0f, 0f, 0f);
    [SerializeField] private bool vertical;

    public void Setup(Color start, Color end, bool isVertical)
    {
        from = start;
        to = end;
        vertical = isVertical;
        if (graphic != null)
        {
            graphic.SetVerticesDirty();
        }
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0)
        {
            return;
        }

        var vertices = new List<UIVertex>();
        vh.GetUIVertexStream(vertices);
        float min = float.MaxValue, max = float.MinValue;
        foreach (UIVertex v in vertices)
        {
            float c = vertical ? v.position.y : v.position.x;
            min = Mathf.Min(min, c);
            max = Mathf.Max(max, c);
        }

        float span = Mathf.Max(0.0001f, max - min);
        for (int i = 0; i < vertices.Count; i++)
        {
            UIVertex v = vertices[i];
            float t = ((vertical ? v.position.y : v.position.x) - min) / span;
            v.color = (Color32)((Color)v.color * Color.Lerp(from, to, t));
            vertices[i] = v;
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(vertices);
    }
}
