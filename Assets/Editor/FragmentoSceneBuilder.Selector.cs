using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Selector de niveles del menú de inicio: un botón "Niveles" abre una cuadrícula con los nueve niveles en orden
///   (miniatura, número y título). Las miniaturas se generan fotografiando cada escena desde lo alto del inicio.
///
/// POR QUÉ EXISTE
///   Para presentar el juego (o retomar un nivel concreto) sin tener que jugar todo desde el principio. Todos los
///   niveles están desbloqueados.
///
/// CÓMO SE USA
///   Fragmento > Capturar miniaturas de niveles (con los niveles ya generados) y después Construir Menu de Inicio.
///   BuildAllLevelsFromCommandLine hace las dos cosas al final. Los niveles 1 y 5 entran por su introducción.
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string ThumbnailFolder = "Assets/UI/Miniaturas";

    // Escena que carga cada tarjeta (el 1 y el 5 tienen introducción propia) y la escena que se fotografía.
    private static readonly (string load, string photo)[] SelectableLevels =
    {
        ("Intro_Nivel01", ScenePath),
        ("Nivel02_Cavernas", Nivel02ScenePath),
        ("Nivel03_Observatorio", Nivel03ScenePath),
        ("Nivel04_Jardin", Nivel04ScenePath),
        ("Intro_Nivel05", Nivel05ScenePath),
        ("Nivel06_Ciudad", Nivel06ScenePath),
        ("Nivel07_Aldea", Nivel07ScenePath),
        ("Nivel08_Hogar", Nivel08ScenePath),
        ("Nivel09_SaltoDeFe", Nivel09ScenePath),
    };

    /// <summary>Por consola: vuelve a fotografiar los niveles y reconstruye el menú con las fotos nuevas.</summary>
    public static void CaptureThumbnailsAndMenuFromCommandLine()
    {
        CaptureLevelThumbnails();
        BuildMainMenu();
    }

    private static string ThumbnailPath(int levelNumber) => ThumbnailFolder + "/Nivel" + levelNumber.ToString("00") + ".png";

    [MenuItem("Fragmento/Capturar miniaturas de niveles")]
    public static void CaptureLevelThumbnails()
    {
        EnsureFolder("Assets/UI");
        EnsureFolder(ThumbnailFolder);
        for (int i = 0; i < SelectableLevels.Length; i++)
        {
            string scenePath = SelectableLevels[i].photo;
            if (!File.Exists(scenePath))
            {
                Debug.LogWarning("Sin miniatura: no existe " + scenePath);
                continue;
            }

            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            CaptureThumbnail(ThumbnailPath(i + 1));
        }

        AssetDatabase.Refresh();
        Debug.Log("Fragmento: miniaturas de niveles en " + ThumbnailFolder);
    }

    // Foto desde detrás y por encima del punto de inicio de Kael, mirando hacia donde avanza el nivel.
    private static void CaptureThumbnail(string path)
    {
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        Vector3 start = player != null ? player.transform.position : Vector3.zero;

        GameObject cameraObject = new GameObject("Camara miniatura");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 62f;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 900f;
        Camera main = Camera.main;
        if (main != null)
        {
            camera.clearFlags = main.clearFlags;
            camera.backgroundColor = main.backgroundColor;
        }

        // En interiores (la casa del nivel 8) la cámara se queda bajo el techo y más cerca de las paredes.
        float height = 9f, back = 13f;
        if (Physics.Raycast(start + Vector3.up * 1.5f, Vector3.up, out RaycastHit ceiling, 12f, ~0, QueryTriggerInteraction.Ignore))
        {
            height = Mathf.Clamp(ceiling.distance + 1.5f - 0.6f, 1.8f, 9f);
        }
        if (Physics.Raycast(start + Vector3.up * height, Vector3.back, out RaycastHit wall, back + 1f, ~0, QueryTriggerInteraction.Ignore))
        {
            back = Mathf.Max(1f, wall.distance - 0.6f);
        }

        cameraObject.transform.position = start + new Vector3(0f, height, -back);
        cameraObject.transform.LookAt(start + new Vector3(0f, Mathf.Min(1.5f, height * 0.5f), 22f));

        RenderTexture target = new RenderTexture(640, 360, 24, RenderTextureFormat.ARGB32);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        Texture2D image = new Texture2D(640, 360, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, 640, 360), 0, 0);
        image.Apply();
        RenderTexture.active = previous;
        camera.targetTexture = null;

        File.WriteAllBytes(path, image.EncodeToPNG());
        Object.DestroyImmediate(image);
        Object.DestroyImmediate(target);
        Object.DestroyImmediate(cameraObject); // la escena no se guarda: la cámara no queda en ella
    }

    // Panel del selector (oculto al inicio) con 3 × 3 tarjetas y "Volver". Devuelve los botones para MainMenu.
    private static CanvasGroup CreateLevelSelect(Transform root, TMP_FontAsset font, out Button[] cards, out string[] scenes, out Button back)
    {
        GameObject panel = new GameObject("Selector de niveles", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        panel.transform.SetParent(root, false);
        SetRect(panel.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        panel.GetComponent<Image>().color = new Color(0.01f, 0.01f, 0.04f, 0.93f);
        CanvasGroup group = panel.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        TextMeshProUGUI title = CreateText("Titulo", panel.transform, font, 64f, TextAlignmentOptions.Center);
        SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(1200f, 90f));
        title.text = "NIVELES";
        title.characterSpacing = 14f;
        title.fontStyle = FontStyles.Bold;
        title.color = MenuAccent;

        // Contenedor de la cuadrícula: centrado algo por debajo del título y encogido si la pantalla es baja.
        GameObject grid = new GameObject("Cuadricula", typeof(RectTransform));
        grid.transform.SetParent(panel.transform, false);
        SetRect(grid.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 5f), new Vector2(1310f, 730f));
        grid.AddComponent<FitToParent>().Setup(new Vector2(60f, 330f)); // título arriba, Volver y ayuda abajo

        cards = new Button[SelectableLevels.Length];
        scenes = new string[SelectableLevels.Length];
        // Cabe entre el título (arriba) y el botón Volver (abajo) sin taparse: 3 filas de 230 px con 20 de hueco.
        const float cardW = 410f, cardH = 230f, gapX = 36f, gapY = 20f;
        for (int i = 0; i < SelectableLevels.Length; i++)
        {
            int col = i % 3, row = i / 3;
            Vector2 position = new Vector2((col - 1) * (cardW + gapX), (1 - row) * (cardH + gapY));
            LevelPresentation info = LevelPresentationFor(SelectableLevels[i].photo);
            cards[i] = CreateLevelCard(grid.transform, font, i + 1, info != null ? info.LevelTitle : "", position, new Vector2(cardW, cardH));
            scenes[i] = SelectableLevels[i].load;
        }

        // Navegación explícita en cuadrícula (el mando no se escapa del panel).
        for (int i = 0; i < cards.Length; i++)
        {
            int col = i % 3, row = i / 3;
            Navigation nav = new Navigation { mode = Navigation.Mode.Explicit };
            if (col > 0) nav.selectOnLeft = cards[i - 1];
            if (col < 2 && i + 1 < cards.Length) nav.selectOnRight = cards[i + 1];
            if (row > 0) nav.selectOnUp = cards[i - 3];
            nav.selectOnDown = i + 3 < cards.Length ? cards[i + 3] : null;
            cards[i].navigation = nav;
        }

        back = CreateGlassButton(panel.transform, "Boton volver", "Volver", font, Vector2.zero);
        RectTransform backRect = (RectTransform)back.transform;
        backRect.anchorMin = backRect.anchorMax = backRect.pivot = new Vector2(0.5f, 0f);
        backRect.anchoredPosition = new Vector2(0f, 30f);
        backRect.sizeDelta = new Vector2(320f, 70f);
        for (int i = 6; i < cards.Length; i++)
        {
            Navigation nav = cards[i].navigation;
            nav.selectOnDown = back;
            cards[i].navigation = nav;
        }
        back.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = cards[7] };

        TextMeshProUGUI hint = CreateText("Ayuda", panel.transform, font, 24f, TextAlignmentOptions.Right);
        SetRect(hint.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-60f, 50f), new Vector2(700f, 40f));
        SetPrompt(hint, "{confirmar} jugar   ·   {atras} volver");
        hint.color = new Color(MenuText.r, MenuText.g, MenuText.b, 0.6f);
        return group;
    }

    // Tarjeta: miniatura del nivel, franja oscura con "NIVEL n" y el título; se ilumina el borde al elegirla.
    private static Button CreateLevelCard(Transform parent, TMP_FontAsset font, int number, string levelTitle, Vector2 position, Vector2 size)
    {
        GameObject card = new GameObject("Nivel " + number, typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
        card.transform.SetParent(parent, false);
        SetRect(card.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, size);
        Image frame = card.GetComponent<Image>();
        frame.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        frame.type = Image.Type.Sliced;
        frame.color = Color.white;
        Outline outline = card.GetComponent<Outline>();
        outline.effectColor = new Color(MenuAccent.r, MenuAccent.g, MenuAccent.b, 0.7f);
        outline.effectDistance = new Vector2(2f, 2f);

        Button button = card.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.25f, 0.26f, 0.33f, 1f);
        colors.highlightedColor = MenuAccent;
        colors.selectedColor = MenuAccent;
        colors.pressedColor = Color.white;
        colors.fadeDuration = 0.1f;
        button.colors = colors;

        GameObject photoObject = new GameObject("Miniatura", typeof(RectTransform), typeof(Image));
        photoObject.transform.SetParent(card.transform, false);
        SetRect(photoObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-10f, -10f));
        Image photo = photoObject.GetComponent<Image>();
        photo.raycastTarget = false;
        Sprite thumbnail = LoadUiSprite(ThumbnailPath(number));
        photo.sprite = thumbnail;
        photo.color = thumbnail != null ? Color.white : new Color(0.08f, 0.09f, 0.15f, 1f);

        GameObject band = new GameObject("Franja", typeof(RectTransform), typeof(Image));
        band.transform.SetParent(card.transform, false);
        SetRect(band.GetComponent<RectTransform>(), Vector2.zero, new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 5f), new Vector2(-10f, 78f));
        band.GetComponent<Image>().color = new Color(0f, 0f, 0.02f, 0.72f);
        band.GetComponent<Image>().raycastTarget = false;

        TextMeshProUGUI label = CreateText("Texto", band.transform, font, 30f, TextAlignmentOptions.Left);
        SetRect(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(10f, 0f), new Vector2(-40f, 0f));
        label.text = "<size=70%><color=#FFCC7A>NIVEL " + number + "</color></size>\n" + levelTitle;
        label.color = MenuText;
        label.lineSpacing = -10f;
        return button;
    }
}
