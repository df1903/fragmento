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
        public int LevelNumber;
        public string Represents;  // lo que el nivel representa en la historia (tarjeta de inicio)
        public string Mood;
        public Color Overlay, Panel, Accent, Text;
        public AmbienceMode Ambience;
        public Color AmbienceTint;
        public int AmbienceCount = 45;
        public bool Neon;
        public string Music;
        public float MusicVolume = 0.5f;
        // Visibilidad (el juego se presenta en una sala iluminada): luz ambiente mínima y luz de luna suave.
        public Color AmbientFloor = Color.black;
        public float MoonIntensity;
        public Color MoonColor = new Color(0.72f, 0.8f, 1f); // fría por defecto; cálida en la casa (relleno de interior)
        public string PortalLine = ""; // lo que dice la narradora cuando ya se puede cruzar el portal (ExitPortal)
    }

    // La tabla: un tema por nivel, a partir de su atmósfera (NARRATIVA_NIVELES.md).
    private static LevelPresentation LevelPresentationFor(string scenePath)
    {
        switch (scenePath)
        {
            case ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Neón", LevelTitle = "La Puerta del Olvido", LevelNumber = 1, Mood = "Respira. El vacío también sabe esperar.",
                    Overlay = new Color(0.01f, 0.015f, 0.05f, 0.86f), Panel = new Color(0.02f, 0.04f, 0.09f, 0.92f),
                    Accent = new Color(0.35f, 0.95f, 1f), Text = new Color(0.85f, 0.97f, 1f),
                    Ambience = AmbienceMode.Neon, AmbienceTint = new Color(0.4f, 0.95f, 1f, 0.8f), AmbienceCount = 40, Neon = true,
                    PortalLine = "La luz te reconoce. Ya puedes seguir.",
                    Music = "Nivel01_CalmAmbient1.mp3", MusicVolume = 0.45f,
                    AmbientFloor = new Color(0.34f, 0.37f, 0.5f), MoonIntensity = 0.75f,
                };
            case Nivel02ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Cristal", LevelTitle = "El Primer Eco", LevelNumber = 2, Mood = "La melodía sigue sonando en la penumbra.",
                    Overlay = new Color(0.01f, 0.04f, 0.05f, 0.86f), Panel = new Color(0.02f, 0.07f, 0.08f, 0.92f),
                    Accent = new Color(0.3f, 0.85f, 0.85f), Text = new Color(0.82f, 0.96f, 0.95f),
                    Ambience = AmbienceMode.Motas, AmbienceTint = new Color(0.5f, 1f, 0.95f, 0.7f), AmbienceCount = 45,
                    PortalLine = "El eco se apaga. Sigue la luz.",
                    Music = "Nivel02_CathedralInTheForest.ogg", MusicVolume = 0.55f,
                    AmbientFloor = new Color(0.36f, 0.41f, 0.46f), MoonIntensity = 0.85f,
                };
            case Nivel03ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Estrellas", LevelTitle = "La Noche Serena", LevelNumber = 3, Mood = "Las estrellas pueden esperarte un momento.",
                    Overlay = new Color(0.01f, 0.01f, 0.04f, 0.88f), Panel = new Color(0.03f, 0.03f, 0.09f, 0.92f),
                    Accent = new Color(0.75f, 0.8f, 1f), Text = new Color(0.9f, 0.92f, 1f),
                    Ambience = AmbienceMode.Estrellas, AmbienceTint = new Color(0.9f, 0.92f, 1f, 0.9f), AmbienceCount = 90,
                    PortalLine = "Las estrellas te abren paso. Adelante.",
                    Music = "Nivel03_YoiyamiCoreTheme.mp3", MusicVolume = 0.5f,
                    AmbientFloor = new Color(0.37f, 0.4f, 0.54f), MoonIntensity = 0.9f,
                };
            case Nivel04ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Granja", LevelTitle = "Las Raíces", LevelNumber = 4, Mood = "El río sigue corriendo mientras descansas.",
                    Overlay = new Color(0.04f, 0.05f, 0.02f, 0.82f), Panel = new Color(0.09f, 0.1f, 0.05f, 0.92f),
                    Accent = new Color(0.95f, 0.82f, 0.45f), Text = new Color(0.98f, 0.95f, 0.85f),
                    Ambience = AmbienceMode.Luciernagas, AmbienceTint = new Color(1f, 0.9f, 0.5f, 0.9f), AmbienceCount = 35,
                    PortalLine = "Las raíces ya no te retienen. Continúa.",
                    Music = "Nivel04_CalmTrackLoop.ogg", MusicVolume = 0.5f,
                    AmbientFloor = new Color(0.22f, 0.22f, 0.2f), MoonIntensity = 0f,
                };
            case Nivel05ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Bosque", LevelTitle = "La Sombra", LevelNumber = 5, Mood = "Aquí las sombras no te alcanzan.",
                    Overlay = new Color(0.01f, 0.03f, 0.015f, 0.88f), Panel = new Color(0.03f, 0.05f, 0.035f, 0.94f),
                    Accent = new Color(0.9f, 0.28f, 0.22f), Text = new Color(0.85f, 0.9f, 0.85f),
                    Ambience = AmbienceMode.Luciernagas, AmbienceTint = new Color(0.75f, 1f, 0.45f, 0.8f), AmbienceCount = 30,
                    PortalLine = "El bosque te deja pasar.",
                    Music = "Nivel05_DarkForestTheme.mp3", MusicVolume = 0.5f,
                    AmbientFloor = new Color(0.58f, 0.6f, 0.68f), MoonIntensity = 1.6f,
                };
            case Nivel06ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Asfalto", LevelTitle = "Bajo las Luces", LevelNumber = 6, Mood = "Por un momento, nadie te mira.",
                    Overlay = new Color(0.03f, 0.03f, 0.035f, 0.9f), Panel = new Color(0.07f, 0.07f, 0.08f, 0.95f),
                    Accent = new Color(1f, 0.78f, 0.35f), Text = new Color(0.92f, 0.9f, 0.86f),
                    Ambience = AmbienceMode.Barrido, AmbienceTint = new Color(1f, 0.9f, 0.6f, 0.6f), AmbienceCount = 1,
                    PortalLine = "Las luces ya no te buscan. Adelante.",
                    Music = "Nivel06_Insistent.ogg", MusicVolume = 0.45f,
                    AmbientFloor = new Color(0.58f, 0.59f, 0.7f), MoonIntensity = 1.6f,
                };
            case Nivel07ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Lluvia", LevelTitle = "El Extranjero", LevelNumber = 7, Mood = "Llueve. Puedes quedarte un poco más con ella.",
                    Overlay = new Color(0.05f, 0.06f, 0.08f, 0.9f), Panel = new Color(0.08f, 0.09f, 0.11f, 0.95f),
                    Accent = new Color(0.62f, 0.68f, 0.76f), Text = new Color(0.8f, 0.83f, 0.88f),
                    Ambience = AmbienceMode.Lluvia, AmbienceTint = new Color(0.7f, 0.78f, 0.9f, 0.45f), AmbienceCount = 90,
                    PortalLine = "La lluvia amaina. Ya puedes seguir tu camino.",
                    Music = "Nivel07_LonelyVillageLluvia.ogg", MusicVolume = 0.55f,
                    AmbientFloor = new Color(0.58f, 0.6f, 0.68f), MoonIntensity = 1.6f,
                };
            case Nivel08ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Hogar", LevelTitle = "Mi Hogar", LevelNumber = 8, Mood = "La casa te guarda el sitio.",
                    Overlay = new Color(0.18f, 0.1f, 0.12f, 0.8f), Panel = new Color(0.3f, 0.17f, 0.2f, 0.92f),
                    Accent = new Color(1f, 0.8f, 0.55f), Text = new Color(1f, 0.95f, 0.9f),
                    Ambience = AmbienceMode.Motas, AmbienceTint = new Color(1f, 0.9f, 0.7f, 0.8f), AmbienceCount = 40,
                    PortalLine = "La casa te deja ir. Ya puedes continuar.",
                    Music = "Nivel08_ForgetMeNotLoop.ogg", MusicVolume = 0.5f,
                    AmbientFloor = new Color(0.46f, 0.42f, 0.38f), MoonIntensity = 0.9f, MoonColor = new Color(1f, 0.9f, 0.76f),
                };
            case Nivel09ScenePath:
                return new LevelPresentation
                {
                    ThemeName = "Salto", LevelTitle = "El Salto de Fe", LevelNumber = 9, Mood = "Todavía estás aquí.",
                    Overlay = new Color(0.1f, 0.07f, 0.13f, 0.85f), Panel = new Color(0.16f, 0.11f, 0.2f, 0.92f),
                    Accent = new Color(1f, 0.93f, 0.8f), Text = new Color(1f, 0.97f, 0.94f),
                    Ambience = AmbienceMode.Motas, AmbienceTint = new Color(1f, 0.97f, 0.9f, 0.85f), AmbienceCount = 50,
                    Music = "Nivel09_SirensInDarkness.mp3", MusicVolume = 0.5f,
                    AmbientFloor = new Color(0.42f, 0.4f, 0.5f), MoonIntensity = 0.8f,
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
        // Debajo de la tarjeta de inicio y de la pausa (se dibujan en orden de creación).
        CreateControlsPanel(canvas.transform, ControlHintsFor(presentation.LevelNumber), presentation.Accent);
        if (Object.FindFirstObjectByType<LightPulse>() != null)
        {
            CreateLightPulseMeter(canvas.transform);
        }
        CreateLevelIntroCard(canvas, presentation);
        CreatePauseMenu(canvas, presentation);
        CreateMusicPlayer(presentation.Music, presentation.MusicVolume);
        CreateVoicePlayer();
        CreateGameSounds();
        ApplyVisibility(presentation);

        ExitPortal portal = Object.FindFirstObjectByType<ExitPortal>();
        if (portal != null)
        {
            portal.SetClosingMessage(presentation.PortalLine);
            EditorUtility.SetDirty(portal);
        }
    }

    // El juego se presenta en una sala iluminada: en los niveles de noche o en penumbra la pantalla casi no se veía.
    // Se sube la luz ambiente hasta un mínimo (sin oscurecer nada que ya fuera más claro), se aclara la niebla y se
    // añade una luz de luna suave, fría y sin sombras, que dibuja las formas sin romper la atmósfera.
    private static void ApplyVisibility(LevelPresentation presentation)
    {
        Color floor = presentation.AmbientFloor;
        RenderSettings.ambientSkyColor = MaxColor(RenderSettings.ambientSkyColor, floor);
        RenderSettings.ambientEquatorColor = MaxColor(RenderSettings.ambientEquatorColor, floor * 0.8f);
        RenderSettings.ambientGroundColor = MaxColor(RenderSettings.ambientGroundColor, floor * 0.55f);
        RenderSettings.ambientLight = MaxColor(RenderSettings.ambientLight, floor);
        RenderSettings.fogColor = MaxColor(RenderSettings.fogColor, floor * 0.45f);

        if (presentation.MoonIntensity > 0f)
        {
            GameObject moonObject = new GameObject("Luz de luna (visibilidad)");
            moonObject.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            Light moon = moonObject.AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = presentation.MoonColor;
            moon.intensity = presentation.MoonIntensity;
            moon.shadows = LightShadows.None;
        }
    }

    private static Color MaxColor(Color a, Color b)
    {
        return new Color(Mathf.Max(a.r, b.r), Mathf.Max(a.g, b.g), Mathf.Max(a.b, b.b), 1f);
    }

    // Tarjeta de presentación a pantalla completa al empezar el nivel (LevelIntroCard), con los colores del tema y un
    // blanco encima que se desvanece: el nivel "sale" del destello del portal anterior.
    private static void CreateLevelIntroCard(GameObject canvas, LevelPresentation theme)
    {
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        GameObject cardObject = new GameObject("Tarjeta del nivel", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        cardObject.transform.SetParent(canvas.transform, false);
        SetRect(cardObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Image background = cardObject.GetComponent<Image>();
        Color overlay = theme.Overlay;
        overlay.a = 0.97f;
        background.color = overlay;
        background.raycastTarget = false;

        GameObject ambienceObject = new GameObject("Ambiente", typeof(RectTransform));
        ambienceObject.transform.SetParent(cardObject.transform, false);
        SetRect(ambienceObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        ambienceObject.AddComponent<PauseAmbience>().Setup(theme.Ambience, theme.AmbienceTint, theme.AmbienceCount, null);

        TextMeshProUGUI number = CreateText("Numero", cardObject.transform, font, 34f, TextAlignmentOptions.Center);
        SetRect(number.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(1600f, 60f));
        number.text = "NIVEL " + theme.LevelNumber;
        number.characterSpacing = 20f;
        number.color = theme.Accent;

        TextMeshProUGUI title = CreateText("Titulo", cardObject.transform, font, 96f, TextAlignmentOptions.Center);
        SetRect(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(1700f, 130f));
        title.text = theme.LevelTitle;
        title.fontStyle = FontStyles.Bold;
        title.color = theme.Text;
        title.textWrappingMode = TextWrappingModes.NoWrap;
        title.enableAutoSizing = true;
        title.fontSizeMin = 56f;
        title.fontSizeMax = 96f;

        GameObject line = new GameObject("Linea", typeof(RectTransform), typeof(Image));
        line.transform.SetParent(cardObject.transform, false);
        SetRect(line.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -50f), new Vector2(420f, 3f));
        Image lineImage = line.GetComponent<Image>();
        lineImage.color = theme.Accent;
        lineImage.raycastTarget = false;

        GameObject hintObject = new GameObject("Continuar", typeof(RectTransform), typeof(CanvasGroup));
        hintObject.transform.SetParent(cardObject.transform, false);
        SetRect(hintObject.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(1200f, 60f));
        TextMeshProUGUI hint = CreateText("Texto", hintObject.transform, font, 32f, TextAlignmentOptions.Center);
        SetRect(hint.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        SetPrompt(hint, "Pulsa {continuar} para continuar");
        hint.color = theme.Accent;

        GameObject whiteObject = new GameObject("Blanco de entrada", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        whiteObject.transform.SetParent(canvas.transform, false);
        SetRect(whiteObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Image whiteImage = whiteObject.GetComponent<Image>();
        whiteImage.color = new Color(1f, 0.99f, 0.96f, 1f);
        whiteImage.raycastTarget = false;

        canvas.AddComponent<LevelIntroCard>().Setup(cardObject.GetComponent<CanvasGroup>(), whiteObject.GetComponent<CanvasGroup>(),
            hintObject.GetComponent<CanvasGroup>(), title);
    }

    private static void CreateEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        // Un clic en el fondo no borra la selección: si no, el mando se quedaba sin botón al que navegar.
        eventSystem.AddComponent<InputSystemUIInputModule>().deselectOnBackgroundClick = false;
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
        SetPrompt(hint, "{pausa} para continuar");
        hint.color = moodColor;

        // Aviso antes de salir: se pierde el progreso del nivel.
        GameObject confirmObject = new GameObject("Aviso salir", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(Outline));
        confirmObject.transform.SetParent(root.transform, false);
        SetRect(confirmObject.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 420f));
        Color confirmColor = Color.Lerp(theme.Panel, Color.black, 0.3f);
        confirmColor.a = 0.98f;
        confirmObject.GetComponent<Image>().color = confirmColor;
        confirmObject.GetComponent<Outline>().effectColor = new Color(theme.Accent.r, theme.Accent.g, theme.Accent.b, 0.9f);
        confirmObject.GetComponent<Outline>().effectDistance = new Vector2(3f, 3f);
        TextMeshProUGUI warning = CreateText("Aviso", confirmObject.transform, font, 36f, TextAlignmentOptions.Center);
        SetRect(warning.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(820f, 190f));
        warning.text = "¿Volver al menú?\n<size=75%>Si sales, perderás el progreso que llevas en este nivel.</size>";
        warning.color = theme.Text;
        Button stay = CreateMenuButton(confirmObject.transform, "Boton cancelar", "Seguir jugando", font, new Vector2(-230f, -270f), theme.Accent, theme.Text, theme.Panel);
        Button leave = CreateMenuButton(confirmObject.transform, "Boton salir", "Salir", font, new Vector2(230f, -270f), theme.Accent, theme.Text, theme.Panel);
        ((RectTransform)stay.transform).sizeDelta = new Vector2(400f, 84f);
        ((RectTransform)leave.transform).sizeDelta = new Vector2(400f, 84f);
        // Navegación explícita: izquierda/derecha entre los dos botones del aviso (sin escaparse a la pausa).
        Navigation stayNav = new Navigation { mode = Navigation.Mode.Explicit, selectOnRight = leave };
        Navigation leaveNav = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = stay };
        stay.navigation = stayNav;
        leave.navigation = leaveNav;
        CanvasGroup confirmGroup = confirmObject.GetComponent<CanvasGroup>();
        confirmGroup.alpha = 0f;
        confirmGroup.interactable = false;
        confirmGroup.blocksRaycasts = false;

        PauseMenu menu = canvas.AddComponent<PauseMenu>();
        menu.Setup(group, resume, toMenu, ambience, theme.ThemeName);
        menu.SetupConfirm(confirmGroup, leave, stay);
        canvas.AddComponent<UISelectionKeeper>().Setup(resume.gameObject);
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

    private static readonly Color MenuVoid = new Color(0.02f, 0.02f, 0.06f);
    private static readonly Color MenuAccent = new Color(1f, 0.8f, 0.48f);
    private static readonly Color MenuText = new Color(0.9f, 0.95f, 1f);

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

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.2f, 0.18f, 0.32f);
        RenderSettings.ambientEquatorColor = new Color(0.12f, 0.12f, 0.2f);
        RenderSettings.ambientGroundColor = new Color(0.05f, 0.05f, 0.08f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = MenuVoid;
        RenderSettings.fogDensity = 0.018f;

        // Cámara que flota despacio y sigue un poco al ratón.
        CreateMainCamera();
        Camera camera = Camera.main;
        camera.transform.position = new Vector3(0f, 1f, -9f);
        camera.backgroundColor = MenuVoid;
        camera.gameObject.AddComponent<MenuCameraDrift>().Setup(new Vector3(1.2f, 0.7f, 3f), new Vector3(0.8f, 0.35f, 0.4f));
        CreateGlobalVolume(CreateVolumeProfile(SettingsFolder + "/Menu_PerfilVolumen.asset"));

        GameObject sunObject = new GameObject("Luz de luna del menu");
        sunObject.transform.rotation = Quaternion.Euler(35f, -40f, 0f);
        Light sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(0.6f, 0.65f, 1f);
        sun.intensity = 0.3f;
        sun.shadows = LightShadows.None;

        BuildMenuNebula(materials);
        CreateStars(materials.Star);
        BuildMenuFragment(materials);
        BuildMenuIsland("Isla 1", new Vector3(-7f, -1.5f, 14f), 1.4f, 0f, materials);
        BuildMenuIsland("Isla 2", new Vector3(8.5f, -2.5f, 18f), 1.8f, 1.7f, materials);
        BuildMenuIsland("Isla 3", new Vector3(-2f, -4.8f, 24f), 2.2f, 3.1f, materials);
        BuildMenuIsland("Isla 4", new Vector3(4.5f, 3.8f, 26f), 1f, 4.4f, materials);
        CreateMotes("Motas del menu", null, new Vector3(0f, 0.5f, 6f), new Vector3(22f, 10f, 12f), materials.Star, new Color(1f, 0.9f, 0.7f, 0.35f), 120, 12f, 0.05f, 0.08f);

        BuildMenuInterface();
        CreateEventSystem();
        CreateMusicPlayer("Menu_BuddingOfConsciousness.mp3", 0.55f);

        EditorSceneManager.SaveScene(scene, MenuScenePath);
        RegisterScenesInBuildSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("Fragmento: menú de inicio construido en " + MenuScenePath);
    }

    // Nebulosa: grandes manchas de luz suave (violeta, turquesa y ámbar) que derivan muy despacio al fondo.
    private static void BuildMenuNebula(Materials materials)
    {
        GameObject nebulaObject = new GameObject("Nebulosa");
        nebulaObject.transform.position = new Vector3(0f, 2f, 34f);
        ParticleSystem nebula = nebulaObject.AddComponent<ParticleSystem>();
        nebula.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = nebula.main;
        main.loop = true;
        main.prewarm = true;
        main.duration = 20f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(30f, 45f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.03f, 0.12f);
        main.startSize = new ParticleSystem.MinMaxCurve(10f, 24f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.maxParticles = 45;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        Gradient tints = new Gradient();
        tints.SetKeys(
            new[] { new GradientColorKey(new Color(0.32f, 0.16f, 0.6f), 0f), new GradientColorKey(new Color(0.1f, 0.35f, 0.5f), 0.5f), new GradientColorKey(new Color(0.45f, 0.22f, 0.12f), 1f) },
            new[] { new GradientAlphaKey(0.06f, 0f), new GradientAlphaKey(0.06f, 1f) });
        main.startColor = new ParticleSystem.MinMaxGradient(tints) { mode = ParticleSystemGradientMode.RandomColor };

        ParticleSystem.EmissionModule emission = nebula.emission;
        emission.rateOverTime = 2f;
        ParticleSystem.ShapeModule shape = nebula.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(46f, 18f, 8f);
        ParticleSystem.RotationOverLifetimeModule rotation = nebula.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-0.05f, 0.05f);
        ParticleSystem.ColorOverLifetimeModule fade = nebula.colorOverLifetime;
        fade.enabled = true;
        Gradient life = new Gradient();
        life.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
        fade.color = life;
        ParticleSystemRenderer renderer = nebulaObject.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = materials.Star;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        nebula.Play();
    }

    // El fragmento de luz que flota a la derecha del título, con dos anillos de cuentas que giran y un remolino.
    private static void BuildMenuFragment(Materials materials)
    {
        Transform heart = new GameObject("Fragmento del menu").transform;
        heart.position = new Vector3(3.3f, 0.8f, 1.5f);
        heart.localScale = Vector3.one * 1.2f;
        heart.gameObject.AddComponent<FloatBob>().Setup(0.25f, 5f, 28f, 0f);
        NoShadow(CreateVisualPart("Cristal", heart, PrimitiveType.Cube, Vector3.zero, Vector3.one * 1.1f, new Vector3(45f, 0f, 45f), materials.Fragment));
        NoShadow(CreateVisualPart("Nucleo", heart, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.55f, Vector3.zero, materials.Core));
        NoShadow(CreateVisualPart("Halo", heart, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 2.2f, Vector3.zero, materials.Halo));

        float[] radius = { 1.8f, 2.5f };
        Vector3[] tilt = { new Vector3(72f, 0f, 18f), new Vector3(105f, 35f, 0f) };
        float[] speed = { 26f, -17f };
        Material[] beadMaterial = { materials.Fragment, materials.Kael };
        for (int r = 0; r < 2; r++)
        {
            Transform ringTilt = CreatePivot("Anillo " + (r + 1), heart, Vector3.zero);
            ringTilt.localRotation = Quaternion.Euler(tilt[r]);
            Transform ring = CreatePivot("Giro", ringTilt, Vector3.zero);
            int beads = r == 0 ? 18 : 26;
            for (int i = 0; i < beads; i++)
            {
                float a = i * Mathf.PI * 2f / beads;
                NoShadow(CreateVisualPart("Cuenta", ring, PrimitiveType.Sphere, new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius[r], Vector3.one * (r == 0 ? 0.09f : 0.06f), Vector3.zero, beadMaterial[r]));
            }

            Spinner spin = ring.gameObject.AddComponent<Spinner>();
            SerializedObject spinSerialized = new SerializedObject(spin);
            Property(spinSerialized, "axis").vector3Value = Vector3.up;
            Property(spinSerialized, "degreesPerSecond").floatValue = speed[r];
            spinSerialized.ApplyModifiedPropertiesWithoutUndo();
        }

        GameObject swirlObject = new GameObject("Remolino");
        swirlObject.transform.SetParent(heart, false);
        swirlObject.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
        ParticleSystem swirl = swirlObject.AddComponent<ParticleSystem>();
        swirl.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = swirl.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.12f);
        main.startColor = new Color(2.4f, 1.7f, 0.9f, 1f);
        main.maxParticles = 220;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        ParticleSystem.EmissionModule emission = swirl.emission;
        emission.rateOverTime = 35f;
        ParticleSystem.ShapeModule shape = swirl.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 2.1f;
        shape.radiusThickness = 0.4f;
        ParticleSystem.VelocityOverLifetimeModule velocity = swirl.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.orbitalZ = new ParticleSystem.MinMaxCurve(0.6f);
        velocity.z = new ParticleSystem.MinMaxCurve(0.15f);
        swirlObject.GetComponent<ParticleSystemRenderer>().sharedMaterial = materials.Star;
        swirl.Play();

        GameObject lightObject = new GameObject("Luz del fragmento");
        lightObject.transform.SetParent(heart, false);
        lightObject.transform.localPosition = new Vector3(0f, 0.4f, -1.2f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.78f, 0.45f);
        light.range = 12f;
        light.intensity = 6f;
    }

    // Una isla flotante pequeña, como las del Santuario: roca, hierba, un árbol de luz y un cristal que brilla.
    private static void BuildMenuIsland(string name, Vector3 position, float size, float phase, Materials materials)
    {
        Material rock = GetOrCreateMaterial("MenuRoca", new Color(0.24f, 0.21f, 0.3f), null, 0f, 0.15f);
        Material grass = GetOrCreateMaterial("MenuHierba", new Color(0.14f, 0.24f, 0.23f), new Color(0.06f, 0.18f, 0.18f), 0.15f, 0.2f);
        Material leaves = GetOrCreateMaterial("MenuHojasLuz", new Color(0.35f, 0.6f, 0.58f), new Color(0.2f, 0.55f, 0.5f), 0.55f, 0.2f);

        Transform island = new GameObject(name).transform;
        island.position = position;
        island.localScale = Vector3.one * size;
        island.gameObject.AddComponent<FloatBob>().Setup(0.45f, 7f + phase, 2f, phase);
        NoShadow(CreateVisualPart("Hierba", island, PrimitiveType.Cylinder, Vector3.zero, new Vector3(3.2f, 0.12f, 3.2f), Vector3.zero, grass));
        NoShadow(CreateVisualPart("Roca", island, PrimitiveType.Sphere, new Vector3(0f, -0.85f, 0f), new Vector3(3f, 1.8f, 3f), Vector3.zero, rock));
        NoShadow(CreateVisualPart("Raiz", island, PrimitiveType.Sphere, new Vector3(0.2f, -1.8f, -0.1f), new Vector3(1.4f, 1.6f, 1.4f), Vector3.zero, rock));
        NoShadow(CreateVisualPart("Tronco", island, PrimitiveType.Cylinder, new Vector3(-0.6f, 0.6f, 0.3f), new Vector3(0.14f, 0.6f, 0.14f), Vector3.zero, rock));
        NoShadow(CreateVisualPart("Copa", island, PrimitiveType.Sphere, new Vector3(-0.6f, 1.4f, 0.3f), new Vector3(1f, 0.85f, 1f), Vector3.zero, leaves));
        NoShadow(CreateVisualPart("Cristal", island, PrimitiveType.Cube, new Vector3(0.7f, 0.35f, -0.4f), Vector3.one * 0.28f, new Vector3(45f, 20f, 45f), materials.Fragment));
        GameObject lightObject = new GameObject("Luz de la isla");
        lightObject.transform.SetParent(island, false);
        lightObject.transform.localPosition = new Vector3(0.6f, 0.9f, -0.6f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.8f, 0.5f);
        light.range = 4f * size;
        light.intensity = 0.8f;
    }

    // Interfaz: velo oscuro a la izquierda, título con brillo, línea, subtítulo, frase, botones de cristal y ayuda.
    private static void BuildMenuInterface()
    {
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        GameObject canvasObject = new GameObject("Menu", typeof(RectTransform));
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;

        // Velos: oscurecen la izquierda (donde va el texto) y el borde de abajo, sin tapar el fondo animado.
        GameObject veil = new GameObject("Velo", typeof(RectTransform), typeof(Image), typeof(UIGradient));
        veil.transform.SetParent(root, false);
        SetRect(veil.GetComponent<RectTransform>(), Vector2.zero, new Vector2(0.68f, 1f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        veil.GetComponent<Image>().raycastTarget = false;
        veil.GetComponent<UIGradient>().Setup(new Color(0.01f, 0.01f, 0.04f, 0.88f), new Color(0.01f, 0.01f, 0.04f, 0f), false);
        GameObject floor = new GameObject("Velo inferior", typeof(RectTransform), typeof(Image), typeof(UIGradient));
        floor.transform.SetParent(root, false);
        SetRect(floor.GetComponent<RectTransform>(), Vector2.zero, new Vector2(1f, 0.28f), new Vector2(0.5f, 0f), Vector2.zero, Vector2.zero);
        floor.GetComponent<Image>().raycastTarget = false;
        floor.GetComponent<UIGradient>().Setup(new Color(0f, 0f, 0.02f, 0.75f), new Color(0f, 0f, 0.02f, 0f), true);

        GameObject ambienceObject = new GameObject("Ambiente", typeof(RectTransform));
        ambienceObject.transform.SetParent(root, false);
        SetRect(ambienceObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        ambienceObject.AddComponent<PauseAmbience>().Setup(AmbienceMode.Luciernagas, new Color(1f, 0.85f, 0.55f, 0.3f), 16, null);

        // Título con brillo cálido (material propio de TextMeshPro con resplandor y sombra difusa).
        CanvasGroup titleGroup = CreateMenuGroup(root, "Grupo titulo", new Vector2(150f, 230f), new Vector2(1500f, 200f));
        TextMeshProUGUI title = CreateText("Titulo", titleGroup.transform, font, 156f, TextAlignmentOptions.Left);
        SetRect(title.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        title.text = "FRAGMENTO";
        title.fontStyle = FontStyles.Bold;
        title.characterSpacing = 16f;
        title.color = MenuAccent;
        title.fontSharedMaterial = CreateMenuTitleMaterial(font);
        // Siempre en una sola línea: si no cabe, la letra se reduce (nunca "FRAGMENT" + "O").
        title.textWrappingMode = TextWrappingModes.NoWrap;
        title.overflowMode = TextOverflowModes.Overflow;
        title.enableAutoSizing = true;
        title.fontSizeMin = 80f;
        title.fontSizeMax = 156f;

        CanvasGroup lineGroup = CreateMenuGroup(root, "Grupo linea", new Vector2(158f, 128f), new Vector2(620f, 4f));
        GameObject line = new GameObject("Linea", typeof(RectTransform), typeof(Image), typeof(UIGradient));
        line.transform.SetParent(lineGroup.transform, false);
        SetRect(line.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        line.GetComponent<Image>().raycastTarget = false;
        line.GetComponent<UIGradient>().Setup(MenuAccent, new Color(MenuAccent.r, MenuAccent.g, MenuAccent.b, 0f), false);

        CanvasGroup subtitleGroup = CreateMenuGroup(root, "Grupo subtitulo", new Vector2(158f, 70f), new Vector2(1200f, 110f));
        TextMeshProUGUI subtitle = CreateText("Subtitulo", subtitleGroup.transform, font, 42f, TextAlignmentOptions.TopLeft);
        SetRect(subtitle.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        subtitle.text = "El Restaurador de Sombras";
        subtitle.characterSpacing = 6f;
        subtitle.color = MenuText;
        subtitle.textWrappingMode = TextWrappingModes.NoWrap;
        TextMeshProUGUI tagline = CreateText("Frase", subtitleGroup.transform, font, 30f, TextAlignmentOptions.BottomLeft);
        SetRect(tagline.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        tagline.text = "Cada intento es una razón para quedarse.";
        tagline.fontStyle = FontStyles.Italic;
        tagline.color = new Color(MenuText.r, MenuText.g, MenuText.b, 0.65f);
        tagline.textWrappingMode = TextWrappingModes.NoWrap;

        CanvasGroup buttonsGroup = CreateMenuGroup(root, "Grupo botones", new Vector2(150f, -170f), new Vector2(560f, 360f));
        Button play = CreateGlassButton(buttonsGroup.transform, "Boton jugar", "Jugar", font, new Vector2(0f, 115f));
        Button levels = CreateGlassButton(buttonsGroup.transform, "Boton niveles", "Niveles", font, new Vector2(0f, 0f));
        Button quit = CreateGlassButton(buttonsGroup.transform, "Boton salir", "Salir", font, new Vector2(0f, -115f));

        CanvasGroup hintGroup = CreateMenuGroup(root, "Grupo ayuda", Vector2.zero, new Vector2(1400f, 40f));
        RectTransform hintRect = (RectTransform)hintGroup.transform;
        hintRect.anchorMin = hintRect.anchorMax = hintRect.pivot = new Vector2(0f, 0f);
        hintRect.anchoredPosition = new Vector2(158f, 48f);
        TextMeshProUGUI hint = CreateText("Ayuda", hintGroup.transform, font, 24f, TextAlignmentOptions.Left);
        SetRect(hint.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        SetPrompt(hint, "{navegar} elegir   ·   {confirmar} aceptar");
        hint.color = new Color(MenuText.r, MenuText.g, MenuText.b, 0.5f);

        // Selector de niveles (encima de todo; empieza oculto).
        CanvasGroup levelSelect = CreateLevelSelect(root, font, out Button[] cards, out string[] cardScenes, out Button back);

        MainMenu mainMenu = canvasObject.AddComponent<MainMenu>();
        mainMenu.Setup(play, quit, System.IO.Path.GetFileNameWithoutExtension(IntroNivel01ScenePath));
        mainMenu.SetupLevelSelect(levels, levelSelect, buttonsGroup, cards, cardScenes, back);
        canvasObject.AddComponent<UISelectionKeeper>().Setup(play.gameObject);
        canvasObject.AddComponent<MenuIntro>().Setup(
            new[] { titleGroup, lineGroup, subtitleGroup, buttonsGroup, hintGroup },
            new[] { 0.4f, 1.1f, 1.4f, 1.9f, 2.6f },
            title.rectTransform);
    }

    // Grupo con fundido (CanvasGroup) anclado a la izquierda y centrado en vertical.
    private static CanvasGroup CreateMenuGroup(Transform parent, string name, Vector2 position, Vector2 size)
    {
        GameObject group = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup));
        group.transform.SetParent(parent, false);
        SetRect(group.GetComponent<RectTransform>(), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), position, size);
        return group.GetComponent<CanvasGroup>();
    }

    // Botón de cristal: degradado oscuro, borde dorado tenue, texto a la izquierda y un rombo de luz que se enciende al
    // elegirlo (MenuButtonFx).
    private static Button CreateGlassButton(Transform parent, string name, string label, TMP_FontAsset font, Vector2 position)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(UIGradient), typeof(Outline), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        SetRect(buttonObject.GetComponent<RectTransform>(), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), position, new Vector2(460f, 86f));
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        buttonObject.GetComponent<UIGradient>().Setup(new Color(0.04f, 0.05f, 0.11f, 0.85f), new Color(0.14f, 0.15f, 0.27f, 0.85f), true);
        Outline outline = buttonObject.GetComponent<Outline>();
        outline.effectColor = new Color(MenuAccent.r, MenuAccent.g, MenuAccent.b, 0.55f);
        outline.effectDistance = new Vector2(1.5f, 1.5f);

        Button button = buttonObject.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.85f, 0.87f, 0.95f, 1f);
        colors.highlightedColor = new Color(1f, 0.93f, 0.78f, 1f);
        colors.selectedColor = new Color(1f, 0.93f, 0.78f, 1f);
        colors.pressedColor = new Color(1f, 0.8f, 0.5f, 1f);
        colors.colorMultiplier = 1.6f;
        colors.fadeDuration = 0.15f;
        button.colors = colors;

        GameObject indicator = new GameObject("Indicador", typeof(RectTransform), typeof(Image));
        indicator.transform.SetParent(buttonObject.transform, false);
        SetRect(indicator.GetComponent<RectTransform>(), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(38f, 0f), new Vector2(16f, 16f));
        Image diamond = indicator.GetComponent<Image>();
        diamond.color = MenuAccent;
        diamond.raycastTarget = false;
        indicator.transform.localScale = Vector3.zero;

        TextMeshProUGUI text = CreateText("Texto", buttonObject.transform, font, 40f, TextAlignmentOptions.Left);
        SetRect(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(36f, 0f), new Vector2(-90f, 0f));
        text.text = label;
        text.characterSpacing = 4f;
        text.color = MenuText;

        buttonObject.AddComponent<MenuButtonFx>().Setup(indicator.GetComponent<RectTransform>());
        return button;
    }

    // Copia del material de la fuente con resplandor y sombra difusa cálidos, guardada como asset (el original no se toca).
    private static Material CreateMenuTitleMaterial(TMP_FontAsset font)
    {
        string path = MaterialsFolder + "/MenuTituloTMP.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(font.material);
            AssetDatabase.CreateAsset(material, path);
        }

        material.CopyPropertiesFromMaterial(font.material);
        Shader full = Shader.Find("TextMeshPro/Distance Field");
        if (full != null)
        {
            material.shader = full;
        }

        material.EnableKeyword("UNDERLAY_ON");
        material.SetColor("_UnderlayColor", new Color(1f, 0.55f, 0.2f, 0.45f));
        material.SetFloat("_UnderlayDilate", 0.4f);
        material.SetFloat("_UnderlaySoftness", 0.9f);
        material.EnableKeyword("GLOW_ON");
        material.SetColor("_GlowColor", new Color(1f, 0.72f, 0.35f, 0.55f));
        material.SetFloat("_GlowOuter", 0.35f);
        material.SetFloat("_GlowPower", 0.7f);
        EditorUtility.SetDirty(material);
        return material;
    }
}
