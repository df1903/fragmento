using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Construye lo que rodea a los niveles: la escena del menú de inicio (MenuInicio.unity, la primera del juego),
///   el menú de pausa de cada nivel con su tema (colores, frase y animación de fondo), la música de cada escena y
///   el EventSystem que necesitan los botones.
///
/// POR QUÉ EXISTE
///   La presentación de cada nivel (pausa y música) se decide en un solo sitio: la tabla de LevelPresentationFor.
///   Así, cambiar la pista o los colores de un nivel es cambiar una línea aquí y regenerar.
///
/// CÓMO SE USA
///   Menú Fragmento > Construir Menu de Inicio. Los niveles llaman a AddLevelPresentation(ruta de su escena)
///   después de crear su HUD. La música (CC0, ver CREDITS.md) está en Assets/Audio/Musica.
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string MenuScenePath = "Assets/Scenes/MenuInicio.unity";
    private const string MusicFolder = "Assets/Audio/Musica";
    private const string FallMusicFile = "Nivel09Caida_EndingSceneOrquestal.ogg";

    // Cómo se ve la pausa de un nivel y qué música suena en él.
    private class LevelPresentation
    {
        public string ThemeName;
        public string LevelTitle;
        public string Mood;
        public Color Overlay, Panel, Accent, Text;
        public AmbienceMode Ambience;
        public Color AmbienceTint;
        public int AmbienceCount = 45;
        public bool Neon;
        public string Music;
        public float MusicVolume = 0.5f;
    }

    // La tabla: un tema por nivel, a partir de su atmósfera (NARRATIVA_NIVELES.md).
    private static LevelPresentation LevelPresentationFor(string scenePath)
    {
        switch (scenePath)
        {
            case ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Neón", LevelTitle = "El Despertar del Silencio", Mood = "Respira. El vacío también sabe esperar.",
                    Overlay = new Color(0.01f, 0.015f, 0.05f, 0.86f), Panel = new Color(0.02f, 0.04f, 0.09f, 0.92f),
                    Accent = new Color(0.35f, 0.95f, 1f), Text = new Color(0.85f, 0.97f, 1f),
                    Ambience = AmbienceMode.Neon, AmbienceTint = new Color(0.4f, 0.95f, 1f, 0.8f), AmbienceCount = 40, Neon = true,
                    Music = "Nivel01_CalmAmbient1.mp3", MusicVolume = 0.45f,
                };
            case Nivel02ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Cristal", LevelTitle = "El Primer Eco", Mood = "La melodía sigue sonando en la penumbra.",
                    Overlay = new Color(0.01f, 0.04f, 0.05f, 0.86f), Panel = new Color(0.02f, 0.07f, 0.08f, 0.92f),
                    Accent = new Color(0.3f, 0.85f, 0.85f), Text = new Color(0.82f, 0.96f, 0.95f),
                    Ambience = AmbienceMode.Motas, AmbienceTint = new Color(0.5f, 1f, 0.95f, 0.7f), AmbienceCount = 45,
                    Music = "Nivel02_CathedralInTheForest.ogg", MusicVolume = 0.55f,
                };
            case Nivel03ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Estrellas", LevelTitle = "Susurros en el Aire", Mood = "Las estrellas pueden esperarte un momento.",
                    Overlay = new Color(0.01f, 0.01f, 0.04f, 0.88f), Panel = new Color(0.03f, 0.03f, 0.09f, 0.92f),
                    Accent = new Color(0.75f, 0.8f, 1f), Text = new Color(0.9f, 0.92f, 1f),
                    Ambience = AmbienceMode.Estrellas, AmbienceTint = new Color(0.9f, 0.92f, 1f, 0.9f), AmbienceCount = 90,
                    Music = "Nivel03_YoiyamiCoreTheme.mp3", MusicVolume = 0.5f,
                };
            case Nivel04ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Granja", LevelTitle = "Las Raíces de la Granja", Mood = "El río sigue corriendo mientras descansas.",
                    Overlay = new Color(0.04f, 0.05f, 0.02f, 0.82f), Panel = new Color(0.09f, 0.1f, 0.05f, 0.92f),
                    Accent = new Color(0.95f, 0.82f, 0.45f), Text = new Color(0.98f, 0.95f, 0.85f),
                    Ambience = AmbienceMode.Luciernagas, AmbienceTint = new Color(1f, 0.9f, 0.5f, 0.9f), AmbienceCount = 35,
                    Music = "Nivel04_CalmTrackLoop.ogg", MusicVolume = 0.5f,
                };
            case Nivel05ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Bosque", LevelTitle = "La Sombra del Padre", Mood = "Aquí las sombras no te alcanzan.",
                    Overlay = new Color(0.01f, 0.03f, 0.015f, 0.88f), Panel = new Color(0.03f, 0.05f, 0.035f, 0.94f),
                    Accent = new Color(0.9f, 0.28f, 0.22f), Text = new Color(0.85f, 0.9f, 0.85f),
                    Ambience = AmbienceMode.Luciernagas, AmbienceTint = new Color(0.75f, 1f, 0.45f, 0.8f), AmbienceCount = 30,
                    Music = "Nivel05_DarkForestTheme.mp3", MusicVolume = 0.5f,
                };
            case Nivel06ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Asfalto", LevelTitle = "La Mirada del Asfalto", Mood = "Por un momento, nadie te mira.",
                    Overlay = new Color(0.03f, 0.03f, 0.035f, 0.9f), Panel = new Color(0.07f, 0.07f, 0.08f, 0.95f),
                    Accent = new Color(1f, 0.78f, 0.35f), Text = new Color(0.92f, 0.9f, 0.86f),
                    Ambience = AmbienceMode.Barrido, AmbienceTint = new Color(1f, 0.9f, 0.6f, 0.6f), AmbienceCount = 1,
                    Music = "Nivel06_Insistent.ogg", MusicVolume = 0.45f,
                };
            case Nivel07ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Lluvia", LevelTitle = "Murmullos en el Pueblo", Mood = "Llueve. Puedes quedarte un poco más con ella.",
                    Overlay = new Color(0.05f, 0.06f, 0.08f, 0.9f), Panel = new Color(0.08f, 0.09f, 0.11f, 0.95f),
                    Accent = new Color(0.62f, 0.68f, 0.76f), Text = new Color(0.8f, 0.83f, 0.88f),
                    Ambience = AmbienceMode.Lluvia, AmbienceTint = new Color(0.7f, 0.78f, 0.9f, 0.45f), AmbienceCount = 90,
                    Music = "Nivel07_LonelyVillageLluvia.ogg", MusicVolume = 0.55f,
                };
            case Nivel08ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Hogar", LevelTitle = "La Casa Anhelada y el Patio", Mood = "La casa te guarda el sitio.",
                    Overlay = new Color(0.18f, 0.1f, 0.12f, 0.8f), Panel = new Color(0.3f, 0.17f, 0.2f, 0.92f),
                    Accent = new Color(1f, 0.8f, 0.55f), Text = new Color(1f, 0.95f, 0.9f),
                    Ambience = AmbienceMode.Motas, AmbienceTint = new Color(1f, 0.9f, 0.7f, 0.8f), AmbienceCount = 40,
                    Music = "Nivel08_ForgetMeNotLoop.ogg", MusicVolume = 0.5f,
                };
            case Nivel09ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Salto", LevelTitle = "El Salto de Fe", Mood = "Todavía estás aquí.",
                    Overlay = new Color(0.1f, 0.07f, 0.13f, 0.85f), Panel = new Color(0.16f, 0.11f, 0.2f, 0.92f),
                    Accent = new Color(1f, 0.93f, 0.8f), Text = new Color(1f, 0.97f, 0.94f),
                    Ambience = AmbienceMode.Motas, AmbienceTint = new Color(1f, 0.97f, 0.9f, 0.85f), AmbienceCount = 50,
                    Music = "Nivel09_SirensInDarkness.mp3", MusicVolume = 0.5f,
                };
            default:
                return null;
        }
    }

    // ------------------------------------------------------------------ Niveles: pausa y música

    /// <summary>Pausa con el tema del nivel, su música y el EventSystem. Llamar después de crear el HUD.</summary>
    private static void AddLevelPresentation(string levelScenePath)
    {
        LevelPresentation presentation = LevelPresentationFor(levelScenePath);
        GameObject canvas = GameObject.Find("HUD");
        if (presentation == null || canvas == null)
        {
            return;
        }

        CreateEventSystem();
        CreatePauseMenu(canvas, presentation);
        CreateMusicPlayer(presentation.Music, presentation.MusicVolume);
    }

    private static void CreateEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();
    }

    private static MusicPlayer CreateMusicPlayer(string file, float volume)
    {
        AudioClip clip = LoadMusic(file);
        GameObject musicObject = new GameObject("Musica");
        MusicPlayer player = musicObject.AddComponent<MusicPlayer>();
        player.Setup(clip, volume);
        return player;
    }

    // Carga una pista y la deja lista para música: se lee del disco mientras suena (no se carga entera en memoria).
    private static AudioClip LoadMusic(string file)
    {
        if (string.IsNullOrEmpty(file))
        {
            return null;
        }

        string path = MusicFolder + "/" + file;
        AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
        if (importer == null)
        {
            Debug.LogWarning("Fragmento: no se encontró la música " + path);
            return null;
        }

        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        if (settings.loadType != AudioClipLoadType.Streaming || settings.compressionFormat != AudioCompressionFormat.Vorbis)
        {
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.6f;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = true;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    private static void CreatePauseMenu(GameObject canvas, LevelPresentation theme)
    {
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;

        GameObject root = new GameObject("Menu de pausa", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        root.transform.SetParent(canvas.transform, false);
        SetRect(root.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        root.GetComponent<Image>().color = theme.Overlay;
        CanvasGroup group = root.GetComponent<CanvasGroup>();

        // Fondo animado con la atmósfera del nivel.
        GameObject ambienceObject = new GameObject("Ambiente", typeof(RectTransform));
        ambienceObject.transform.SetParent(root.transform, false);
        SetRect(ambienceObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        // Panel central con borde del color del tema (en el Santuario, un neón que late).
        GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(Outline));
        panel.transform.SetParent(root.transform, false);
        SetRect(panel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820f, 600f));
        panel.GetComponent<Image>().color = theme.Panel;
        Outline border = panel.GetComponent<Outline>();
        Color borderColor = theme.Accent;
        borderColor.a = theme.Neon ? 1f : 0.55f;
        border.effectColor = borderColor;
        border.effectDistance = theme.Neon ? new Vector2(4f, 4f) : new Vector2(2f, 2f);

        PauseAmbience ambience = ambienceObject.AddComponent<PauseAmbience>();
        ambience.Setup(theme.Ambience, theme.AmbienceTint, theme.AmbienceCount, theme.Neon ? border : null);

        TextMeshProUGUI title = CreateText("Titulo", panel.transform, font, 76f, TextAlignmentOptions.Center);
        SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(760f, 100f));
        title.text = "PAUSA";
        title.fontStyle = FontStyles.Bold;
        title.characterSpacing = 18f;
        title.color = theme.Accent;

        TextMeshProUGUI level = CreateText("Nivel", panel.transform, font, 34f, TextAlignmentOptions.Center);
        SetRect(level.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(760f, 50f));
        level.text = theme.LevelTitle;
        level.color = theme.Text;

        TextMeshProUGUI mood = CreateText("Frase", panel.transform, font, 28f, TextAlignmentOptions.Center);
        SetRect(mood.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -205f), new Vector2(740f, 80f));
        mood.text = theme.Mood;
        mood.fontStyle = FontStyles.Italic;
        Color moodColor = theme.Text;
        moodColor.a = 0.75f;
        mood.color = moodColor;

        Button resume = CreateMenuButton(panel.transform, "Boton continuar", "Continuar", font, new Vector2(0f, -330f), theme.Accent, theme.Text, theme.Panel);
        Button toMenu = CreateMenuButton(panel.transform, "Boton menu", "Volver al menú", font, new Vector2(0f, -440f), theme.Accent, theme.Text, theme.Panel);

        TextMeshProUGUI hint = CreateText("Ayuda", panel.transform, font, 22f, TextAlignmentOptions.Center);
        SetRect(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 22f), new Vector2(760f, 40f));
        hint.text = "Esc para continuar";
        hint.color = moodColor;

        PauseMenu menu = canvas.AddComponent<PauseMenu>();
        menu.Setup(group, resume, toMenu, ambience, theme.ThemeName);
        root.transform.SetAsLastSibling(); // por encima de todo el HUD
    }

    // Botón de menú: fondo oscuro con borde del color del tema; al seleccionarlo (ratón o teclado) se ilumina.
    private static Button CreateMenuButton(Transform parent, string name, string label, TMP_FontAsset font, Vector2 position, Color accent, Color textColor, Color panelColor)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
        buttonObject.transform.SetParent(parent, false);
        SetRect(buttonObject.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), position, new Vector2(460f, 84f));
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        Outline outline = buttonObject.GetComponent<Outline>();
        outline.effectColor = new Color(accent.r, accent.g, accent.b, 0.8f);
        outline.effectDistance = new Vector2(2f, 2f);

        Button button = buttonObject.GetComponent<Button>();
        Color normal = Color.Lerp(panelColor, Color.black, 0.25f);
        normal.a = 0.95f;
        Color lit = Color.Lerp(panelColor, accent, 0.45f);
        lit.a = 1f;
        ColorBlock colors = button.colors;
        colors.normalColor = normal;
        colors.highlightedColor = lit;
        colors.selectedColor = lit;
        colors.pressedColor = Color.Lerp(lit, accent, 0.4f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.12f;
        button.colors = colors;

        TextMeshProUGUI text = CreateText("Texto", buttonObject.transform, font, 38f, TextAlignmentOptions.Center);
        SetRect(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        text.text = label;
        text.color = textColor;
        return button;
    }

    // ------------------------------------------------------------------ Menú de inicio

    [MenuItem("Fragmento/Construir Menu de Inicio")]
    public static void BuildMainMenu()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Fragmento: sal del modo Play antes de construir el menú.");
            return;
        }

        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        EnsureFolder(ScenesFolder);
        Materials materials = CreateMaterials();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.08f, 0.1f, 0.16f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = VoidColor;
        RenderSettings.fogDensity = 0.01f;

        CreateMainCamera();
        Camera camera = Camera.main;
        camera.transform.SetPositionAndRotation(new Vector3(0f, 0.6f, -7.5f), Quaternion.Euler(4f, 0f, 0f));
        camera.backgroundColor = VoidColor;
        CreateGlobalVolume(CreateVolumeProfile(SettingsFolder + "/Menu_PerfilVolumen.asset"));

        // El fragmento que late en el centro, un poco a la derecha del título.
        Transform heart = new GameObject("Fragmento del menu").transform;
        heart.position = new Vector3(2.6f, 0.4f, 0f);
        NoShadow(CreateVisualPart("Cristal", heart, PrimitiveType.Cube, Vector3.zero, Vector3.one * 0.9f, new Vector3(45f, 0f, 45f), materials.Fragment));
        NoShadow(CreateVisualPart("Halo", heart, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 1.6f, Vector3.zero, materials.Halo));
        Spinner spin = heart.gameObject.AddComponent<Spinner>();
        SerializedObject spinSerialized = new SerializedObject(spin);
        Property(spinSerialized, "axis").vector3Value = Vector3.up;
        Property(spinSerialized, "degreesPerSecond").floatValue = 25f;
        spinSerialized.ApplyModifiedPropertiesWithoutUndo();
        GameObject heartLight = new GameObject("Luz del fragmento");
        heartLight.transform.position = heart.position + new Vector3(0f, 0.5f, -1.5f);
        Light light = heartLight.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.78f, 0.4f);
        light.range = 8f;
        light.intensity = 3f;
        CreateMotes("Motas del menu", null, new Vector3(0f, 0f, 2f), new Vector3(16f, 8f, 6f), materials.Star, new Color(1.4f, 1.3f, 1f, 0.7f), 200, 25f, 0.06f, 0.08f);
        CreateStars(materials.Star);

        // Interfaz.
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        GameObject canvasObject = new GameObject("Menu", typeof(RectTransform));
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject ambienceObject = new GameObject("Ambiente", typeof(RectTransform));
        ambienceObject.transform.SetParent(canvasObject.transform, false);
        SetRect(ambienceObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        ambienceObject.AddComponent<PauseAmbience>().Setup(AmbienceMode.Estrellas, new Color(0.85f, 0.92f, 1f, 0.7f), 70, null);

        Color accent = new Color(1f, 0.78f, 0.4f);
        Color text = new Color(0.9f, 0.96f, 1f);
        TextMeshProUGUI title = CreateText("Titulo", canvasObject.transform, font, 150f, TextAlignmentOptions.Left);
        SetRect(title.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(150f, 250f), new Vector2(1100f, 190f));
        title.text = "FRAGMENTO";
        title.fontStyle = FontStyles.Bold;
        title.characterSpacing = 14f;
        title.color = accent;

        TextMeshProUGUI subtitle = CreateText("Subtitulo", canvasObject.transform, font, 40f, TextAlignmentOptions.Left);
        SetRect(subtitle.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(158f, 140f), new Vector2(1100f, 60f));
        subtitle.text = "El Restaurador de Sombras";
        subtitle.color = text;

        TextMeshProUGUI tagline = CreateText("Frase", canvasObject.transform, font, 30f, TextAlignmentOptions.Left);
        SetRect(tagline.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(158f, 80f), new Vector2(1100f, 50f));
        tagline.text = "Cada intento es una razón para quedarse.";
        tagline.fontStyle = FontStyles.Italic;
        tagline.color = new Color(text.r, text.g, text.b, 0.7f);

        Color panel = new Color(0.03f, 0.05f, 0.1f, 0.9f);
        Button play = CreateMenuButton(canvasObject.transform, "Boton jugar", "Jugar", font, Vector2.zero, accent, text, panel);
        Button quit = CreateMenuButton(canvasObject.transform, "Boton salir", "Salir", font, Vector2.zero, accent, text, panel);
        foreach (Button button in new[] { play, quit })
        {
            RectTransform rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 0.5f);
        }
        ((RectTransform)play.transform).anchoredPosition = new Vector2(158f, -80f);
        ((RectTransform)quit.transform).anchoredPosition = new Vector2(158f, -190f);

        TextMeshProUGUI hint = CreateText("Ayuda", canvasObject.transform, font, 24f, TextAlignmentOptions.Left);
        SetRect(hint.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(158f, 50f), new Vector2(1400f, 40f));
        hint.text = "Ratón, flechas o mando  ·  Enter para elegir";
        hint.color = new Color(text.r, text.g, text.b, 0.55f);

        canvasObject.AddComponent<MainMenu>().Setup(play, quit, System.IO.Path.GetFileNameWithoutExtension(ScenePath));
        CreateEventSystem();
        CreateMusicPlayer("Menu_BuddingOfConsciousness.mp3", 0.55f);

        EditorSceneManager.SaveScene(scene, MenuScenePath);
        RegisterScenesInBuildSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("Fragmento: menú de inicio construido en " + MenuScenePath);
    }
}
