using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Construye la escena de interludio Intro_Nivel05.unity sobre fondo negro puro entre Nivel 4 ("Las Raíces")
///   y Nivel 5 ("La Sombra"): una presencia tenue de la Conciencia flotando en el centro y sus tres líneas con
///   el sistema de voz del juego (sin blips) antes de cargar Nivel05_Bosque.unity.
///
/// POR QUÉ EXISTE
///   Separar el interludio en su propia escena mantiene intacta la carga directa de Nivel05_Bosque en las
///   pruebas PlayMode y marca el giro de tono antes de entrar a "La Sombra".
///
/// CÓMO SE USA
///   Menú Fragmento > Construir Intro Nivel 5, o por consola BuildIntroNivel05AndNivel04FromCommandLine.
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string IntroNivel05ScenePath = "Assets/Scenes/Intro_Nivel05.unity";

    [MenuItem("Fragmento/Construir Intro Nivel 5")]
    public static void BuildIntroNivel05()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Fragmento: sal del modo Play antes de construir el interludio de Nivel 5.");
            return;
        }

        EnsureFolder(MaterialsFolder);
        EnsureFolder(SettingsFolder);
        EnsureFolder(ScenesFolder);

        Materials materials = CreateMaterials();
        VolumeProfile volumeProfile = CreateVolumeProfile();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Fondo y luz ambiente completamente negros.
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;
        RenderSettings.fog = false;

        // Cámara fija sobre negro puro.
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -5.5f);
        cameraObject.transform.LookAt(Vector3.zero);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.fieldOfView = 45f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 50f;
        cameraObject.AddComponent<AudioListener>();

        UniversalAdditionalCameraData urpData = cameraObject.AddComponent<UniversalAdditionalCameraData>();
        urpData.renderPostProcessing = true;
        urpData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        urpData.antialiasingQuality = AntialiasingQuality.High;

        CreateGlobalVolume(volumeProfile);

        // Presencia sutil de la Conciencia en el centro (más calma y tenue que en Nivel 1).
        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "Presencia de la Conciencia";
        orb.transform.position = new Vector3(0f, 0.55f, 0f);
        orb.transform.localScale = Vector3.one * 0.55f;
        orb.GetComponent<Renderer>().sharedMaterial = materials.Kael;
        Object.DestroyImmediate(orb.GetComponent<Collider>());

        GameObject orbLightObject = new GameObject("Luz de la Conciencia");
        orbLightObject.transform.SetParent(orb.transform, false);
        Light orbLight = orbLightObject.AddComponent<Light>();
        orbLight.type = LightType.Point;
        orbLight.color = new Color(0.55f, 0.85f, 1f);
        orbLight.range = 5.5f;
        orbLight.intensity = 1.6f;
        orbLight.shadows = LightShadows.None;

        // Reproductor de voces (librería compartida, sin blips).
        CreateVoicePlayer();

        // Canvas de diálogos y fundido a negro.
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        if (font == null)
        {
            throw new System.Exception("Faltan los recursos esenciales de TextMeshPro.");
        }

        GameObject canvasObject = new GameObject("Intro HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject dialogueHolder = new GameObject("Dialogo", typeof(RectTransform), typeof(CanvasGroup));
        dialogueHolder.transform.SetParent(canvasObject.transform, false);
        SetRect(dialogueHolder.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -210f), new Vector2(1380f, 220f));

        TextMeshProUGUI dialogueText = CreateText("Texto", dialogueHolder.transform, font, 42f, TextAlignmentOptions.Center);
        SetRect(dialogueText.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        dialogueText.color = new Color(0.92f, 0.96f, 1f, 1f);
        dialogueText.text = "";

        GameObject hintHolder = new GameObject("Ayuda continuar", typeof(RectTransform), typeof(CanvasGroup));
        hintHolder.transform.SetParent(canvasObject.transform, false);
        SetRect(hintHolder.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f), new Vector2(0f, 56f), new Vector2(800f, 48f));

        TextMeshProUGUI hintText = CreateText("Texto ayuda", hintHolder.transform, font, 24f, TextAlignmentOptions.Center);
        SetRect(hintText.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        hintText.color = new Color(0.75f, 0.85f, 0.95f, 0.85f);
        SetPrompt(hintText, "Clic  ·  {continuar}  ·  {confirmar}");

        GameObject fadeObject = new GameObject("Fundido", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        fadeObject.transform.SetParent(canvasObject.transform, false);
        SetRect(fadeObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Image fadeImage = fadeObject.GetComponent<Image>();
        fadeImage.color = Color.black;
        fadeImage.raycastTarget = false;

        IntroNivel01Sequence sequence = canvasObject.AddComponent<IntroNivel01Sequence>();
        sequence.Setup(
            orb.transform,
            orbLight,
            dialogueText,
            dialogueHolder.GetComponent<CanvasGroup>(),
            hintHolder.GetComponent<CanvasGroup>(),
            fadeObject.GetComponent<CanvasGroup>(),
            new[]
            {
                "Ya sabes quién eras...",
                "Pero... ¿ya sabes quién eres realmente?",
                "Lo siento, Adán. De verdad lo siento... pero tienes que recordarlo.",
            },
            Path.GetFileNameWithoutExtension(Nivel05ScenePath),
            useVoice: true,
            dialogueSpeaker: DialogueSpeaker.Conciencia);

        EditorSceneManager.SaveScene(scene, IntroNivel05ScenePath);
        RegisterScenesInBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Fragmento: interludio Nivel 5 construido en " + IntroNivel05ScenePath);
    }

    /// <summary>Punto de entrada por consola para regenerar Intro_Nivel05 y Nivel04_Jardin (Fase 4C-2).</summary>
    public static void BuildIntroNivel05AndNivel04FromCommandLine()
    {
        BuildIntroNivel05();
        BuildNivel4();
    }
}
