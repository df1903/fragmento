using UnityEngine;
using UnityEngine.UI;

/// <summary>Animación de fondo de un menú (pausa o inicio).</summary>
public enum AmbienceMode
{
    /// <summary>Neón: el borde del panel late y unas motas flotan (Santuario).</summary>
    Neon,
    /// <summary>Motas de luz que suben despacio (cavernas, casa, salto).</summary>
    Motas,
    /// <summary>Estrellas quietas que titilan (observatorio, menú de inicio).</summary>
    Estrellas,
    /// <summary>Lluvia que cae en diagonal (el pueblo de la madre).</summary>
    Lluvia,
    /// <summary>Un haz de reflector que barre la pantalla (la ciudad que juzga).</summary>
    Barrido,
    /// <summary>Luciérnagas que se encienden y apagan (la granja, el bosque).</summary>
    Luciernagas,
}

/// <summary>
/// QUÉ HACE
///   Anima el fondo de un menú con la atmósfera del nivel: lluvia, motas, estrellas, luciérnagas, un haz de
///   reflector o el latido de un borde de neón. Crea sus propias piezas (imágenes de UI) al empezar.
///
/// POR QUÉ EXISTE
///   El menú de pausa debe sentirse parte del nivel. Con tiempo real (unscaledDeltaTime), porque en la pausa
///   Time.timeScale vale 0.
///
/// CÓMO SE USA
///   En un RectTransform a pantalla completa, detrás del panel. "Mode" elige la animación; "Tint" el color de las
///   piezas; "Glow" (opcional) es el borde de neón que late. Solo se anima mientras está activado (PauseMenu lo
///   activa al pausar).
/// </summary>
public class PauseAmbience : MonoBehaviour
{
    [SerializeField] private AmbienceMode mode = AmbienceMode.Motas;
    [SerializeField] private Color tint = Color.white;
    [SerializeField] private int count = 50;
    [SerializeField] private Outline glow;

    private RectTransform area;
    private RectTransform[] pieces = new RectTransform[0];
    private Image[] images = new Image[0];
    private Vector2[] seeds = new Vector2[0];
    private float time;
    private Color glowBase;

    public AmbienceMode Mode => mode;

    public void Setup(AmbienceMode ambienceMode, Color color, int pieceCount, Outline neonBorder)
    {
        mode = ambienceMode;
        tint = color;
        count = pieceCount;
        glow = neonBorder;
    }

    private void Awake()
    {
        area = (RectTransform)transform;
        if (glow != null)
        {
            glowBase = glow.effectColor;
        }

        int total = mode == AmbienceMode.Barrido ? 1 : count;
        pieces = new RectTransform[total];
        images = new Image[total];
        seeds = new Vector2[total];
        for (int i = 0; i < total; i++)
        {
            GameObject piece = new GameObject("Pieza", typeof(RectTransform), typeof(Image));
            piece.transform.SetParent(transform, false);
            RectTransform rect = (RectTransform)piece.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            Image image = piece.GetComponent<Image>();
            image.raycastTarget = false;
            image.color = tint;
            pieces[i] = rect;
            images[i] = image;
            seeds[i] = new Vector2(Random.value, Random.value);
            rect.sizeDelta = PieceSize(i);
        }
    }

    private Vector2 PieceSize(int i)
    {
        float r = Mathf.Lerp(0.6f, 1.4f, seeds[i].y);
        switch (mode)
        {
            case AmbienceMode.Lluvia: return new Vector2(2f, 34f * r);
            case AmbienceMode.Barrido: return new Vector2(260f, 4000f);
            case AmbienceMode.Estrellas: return Vector2.one * 4f * r;
            case AmbienceMode.Luciernagas: return Vector2.one * 7f * r;
            default: return Vector2.one * 6f * r;
        }
    }

    private void Update()
    {
        time += Time.unscaledDeltaTime;
        Vector2 size = area.rect.size;
        if (size.x < 1f)
        {
            return;
        }

        for (int i = 0; i < pieces.Length; i++)
        {
            Vector2 s = seeds[i];
            float x = (s.x - 0.5f) * size.x;
            Vector2 position;
            float alpha;
            switch (mode)
            {
                case AmbienceMode.Lluvia:
                {
                    // Cae deprisa en diagonal y vuelve a empezar arriba.
                    float fall = Mathf.Repeat(s.y + time * (0.7f + s.y * 0.5f), 1f);
                    position = new Vector2(x - fall * 120f, (0.5f - fall) * size.y * 1.1f);
                    alpha = 0.35f + 0.3f * s.y;
                    pieces[i].localRotation = Quaternion.Euler(0f, 0f, 12f);
                    break;
                }
                case AmbienceMode.Barrido:
                {
                    // Un haz ancho que va y viene como un reflector.
                    float sweep = Mathf.Sin(time * 0.6f);
                    position = new Vector2(sweep * size.x * 0.55f, 0f);
                    alpha = 0.12f + 0.05f * Mathf.Sin(time * 3f);
                    pieces[i].localRotation = Quaternion.Euler(0f, 0f, sweep * 18f);
                    break;
                }
                case AmbienceMode.Estrellas:
                {
                    position = new Vector2(x, (s.y - 0.5f) * size.y);
                    alpha = 0.25f + 0.65f * Mathf.Abs(Mathf.Sin(time * (0.6f + s.x * 1.8f) + s.y * 9f));
                    break;
                }
                case AmbienceMode.Luciernagas:
                {
                    float drift = time * 0.03f;
                    position = new Vector2(x + Mathf.Sin(time * 0.5f + s.y * 7f) * 40f,
                        (Mathf.Repeat(s.y + drift, 1f) - 0.5f) * size.y);
                    float blink = Mathf.Sin(time * (0.8f + s.x) + s.y * 12f);
                    alpha = Mathf.Clamp01(blink) * 0.9f;
                    break;
                }
                default: // Motas y Neon
                {
                    float rise = Mathf.Repeat(s.y + time * (0.02f + s.x * 0.03f), 1f);
                    position = new Vector2(x + Mathf.Sin(time * 0.7f + s.y * 6f) * 25f, (rise - 0.5f) * size.y);
                    alpha = Mathf.Sin(rise * Mathf.PI) * (0.4f + 0.4f * s.x);
                    break;
                }
            }

            pieces[i].anchoredPosition = position;
            Color c = tint;
            c.a = tint.a * alpha;
            images[i].color = c;
        }

        if (glow != null)
        {
            // Latido del neón: el borde brilla y se apaga suavemente.
            Color c = glowBase;
            c.a = glowBase.a * (0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(time * 2.4f)));
            glow.effectColor = c;
        }
    }
}
