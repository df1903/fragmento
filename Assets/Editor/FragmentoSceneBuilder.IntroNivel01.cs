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
///   Construye la escena introductoria Intro_Nivel01.unity: fondo negro puro, la esfera de luz del Nivel 1
///   flotando en el centro y los cinco diálogos iniciales con efecto máquina de escribir + blip estilo Undertale
///   antes de cargar Nivel01_Santuario.unity.
///
/// POR QUÉ EXISTE
///   Separar la introducción en su propia escena mantiene intacta la carga directa de Nivel01_Santuario en todas
///   las pruebas PlayMode y permite entrar al juego con un momento íntimo sobre negro tras pulsar "Jugar".
///
/// CÓMO SE USA
///   Menú Fragmento > Construir Intro Nivel 1, o por consola BuildIntroAndMenuFromCommandLine.
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string IntroNivel01ScenePath = "Assets/Scenes/Intro_Nivel01.unity";

    [MenuItem("Fragmento/Construir Intro Nivel 1")]
    public static void BuildIntroNivel01()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Fragmento: sal del modo Play antes de construir la intro.");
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

        // Cámara fija centrada en la esfera sobre negro puro.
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

        // Esfera de luz (protagonista de Nivel 1) flotando suavemente sobre el centro.
        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "Esfera de conciencia";
        orb.transform.position = new Vector3(0f, 0.35f, 0f);
        orb.transform.localScale = Vector3.one * 0.95f;
        orb.GetComponent<Renderer>().sharedMaterial = materials.Kael;
        Object.DestroyImmediate(orb.GetComponent<Collider>());

        GameObject orbLightObject = new GameObject("Luz de la esfera");
        orbLightObject.transform.SetParent(orb.transform, false);
        Light orbLight = orbLightObject.AddComponent<Light>();
        orbLight.type = LightType.Point;
        orbLight.color = new Color(0.55f, 0.92f, 1f);
        orbLight.range = 6f;
        orbLight.intensity = 2.6f;
        orbLight.shadows = LightShadows.None;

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
            new Vector2(0.5f, 0.5f), new Vector2(0f, -245f), new Vector2(1300f, 160f));

        TextMeshProUGUI dialogueText = CreateText("Texto", dialogueHolder.transform, font, 44f, TextAlignmentOptions.Center);
        SetRect(dialogueText.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        dialogueText.color = new Color(0.92f, 0.97f, 1f, 1f);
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
                "¿Estás ahí...?",
                "Sé que me escuchas...",
                "...",
                "Tengo una idea.",
                "Vamos a repararte.",
            },
            Path.GetFileNameWithoutExtension(ScenePath));

        EditorSceneManager.SaveScene(scene, IntroNivel01ScenePath);
        RegisterScenesInBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Fragmento: intro construida en " + IntroNivel01ScenePath);
    }

    /// <summary>Punto de entrada por consola para regenerar Intro_Nivel01 y MenuInicio (Fase B).</summary>
    public static void BuildIntroAndMenuFromCommandLine()
    {
        BuildIntroNivel01();
        BuildMainMenu();
    }
}
