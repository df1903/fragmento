using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Genera el Nivel 9, "El Salto de Fe" (Nivel09_SaltoDeFe.unity): el último nivel. Adán sube una última vez por
///   el edificio del que cayó: una plaza suspendida en el vacío, una portería, un andamio, el ala este, la terraza
///   del cuerpo bajo, la góndola de los limpiacristales, un balcón y, arriba, la azotea. Desde ella se ven en el
///   horizonte ocho islas-maqueta con los recuerdos de los niveles anteriores. El séptimo fragmento flota en el aire,
///   bajo la azotea: hay que saltar para atraparlo en la caída.
///
/// POR QUÉ EXISTE
///   Cierre del arco narrativo (NARRATIVA_NIVELES.md, Nivel 9): ascenso vertical y salto al vacío. Esta es la base
///   (Fase 3A). La secuencia de diálogos en caída libre, el fundido a blanco y los créditos llegan en la Fase 3B;
///   mientras tanto, al atrapar el fragmento aparece una isla de luz con el núcleo y el portal.
///
/// CÓMO SE USA
///   Menú Fragmento > Construir Nivel 9. La escena se SOBRESCRIBE.
///   Recorrido: plaza > escalera de la portería > andamio > ala este > escalera de la torre > terraza > góndola >
///   balcón > escalera > azotea > cornisa del salto > fragmento en el aire > isla de luz (núcleo y portal).
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string Nivel09ScenePath = "Assets/Scenes/Nivel09_SaltoDeFe.unity";
    private const string Nivel09AllSkyMaterialPath = "Assets/AllSkyFree/Overcast Low/AllSky_Overcast4_Low.mat";

    private static RealMaterials saltoReal;
    private static CityMaterials saltoCity;

    // Punto desde el que se contempla el panorama (ojos de Adán en la azotea).
    private static readonly Vector3 SaltoViewpoint = new Vector3(0f, 49.7f, 12f);

    // Fragmento 7: suspendido en el aire, delante de la cornisa del salto y 9 m bajo la azotea.
    private static readonly Vector3 SaltoFreeFallFragment = new Vector3(0f, 39f, 29.5f);
    private const float SaltoFreeFallRadius = 4f;

    [MenuItem("Fragmento/Construir Nivel 9")]
    public static void BuildNivel9()
    {
        BuildThemedLevel(CreateNivel9Theme);
    }

    /// <summary>Punto de entrada por consola para regenerar únicamente el Nivel 9.</summary>
    public static void BuildNivel9FromCommandLine()
    {
        BuildNivel9();
    }

    /// <summary>Punto de entrada por consola para regenerar los niveles de la Fase 4H (4, 5, 6, 7 y 9).</summary>
    public static void BuildFase4HFromCommandLine()
    {
        BuildNivel4();
        BuildNivel5();
        BuildNivel6();
        BuildNivel7();
        BuildNivel9();
    }

    /// <summary>Punto de entrada por consola para regenerar Niveles 5, 6, 7 y 9 tras limpieza y cielo AllSky.</summary>
    public static void BuildLimpiezaYAllSkyFromCommandLine()
    {
        BuildNivel5();
        BuildNivel6();
        BuildNivel7();
        BuildNivel9();
    }

    private static LevelTheme CreateNivel9Theme(Materials materials)
    {
        saltoReal = CreateRealMaterials(new Color(0.6f, 0.7f, 0.55f), new Color(0.6f, 0.75f, 0.55f));
        saltoCity = CreateCityMaterials();
        materials.Ruin = saltoCity.Roof;
        materials.Stone = saltoCity.Roof;
        materials.StoneTop = saltoCity.Roof;
        materials.PlatformOff = saltoCity.Steel;
        materials.PlatformOn = saltoCity.CraneYellow;

        return new LevelTheme
        {
            ScenePath = Nivel09ScenePath,
            VolumePath = SettingsFolder + "/Nivel09_PerfilVolumen.asset",
            NextScenePath = "",
            FilePrefix = "N9_",
            KaelPrefabName = "Kael_Nivel9",
            Appearance = PlayerAppearance.Ciudad,
            LevelHints = new[]
            {
                "Conozco esta calle... y conozco este edificio. No sé por qué volví aquí.",
            },
            LevelHintSpeakers = new[]
            {
                DialogueSpeaker.Adan,
            },
            FragmentFiles = new[] { "Escalera", "Andamio", "Ala", "Terraza", "Balcon", "Azotea", "Nucleo" },
            FragmentTitles = new[]
            {
                "Fragmento de la Escalera", "Fragmento del Andamio", "Fragmento del Ala Este", "Fragmento de la Terraza",
                "Fragmento del Balcón", "Fragmento de la Azotea", "Fragmento del Núcleo",
            },
            FragmentMessages = new[]
            {
                "Ahora lo recuerdo... Aquel día también subí por aquí. Tenía la cabeza hecha un caos, recordándolo todo al mismo tiempo.",
                "Me sentía miserable. Cada golpe, cada noche solo en la ciudad y la muerte de mi mamá me habían dejado completamente vacío.",
                "Sentía que la vida ya no valía nada. Las adversidades me consumían, me pasaban por encima... ya no podía con todo.",
                "Solo subí porque pensé que arriba, por fin, todo iba a dejar de doler.",
                "Llegué al borde y me lancé... sin pensar en cómo sería la vista a mitad de camino. Ojalá la hubiera visto antes de saltar.",
                "Mira... ahí está toda mi vida. Incluso después de tanto dolor, todo esto es parte de mí... A pesar de todo, sigo siendo yo.",
                "No quiero terminar así... quiero volver a intentarlo.",
            },
            FragmentSpeakers = new[]
            {
                DialogueSpeaker.Adan,
                DialogueSpeaker.Adan,
                DialogueSpeaker.Adan,
                DialogueSpeaker.Adan,
                DialogueSpeaker.Adan,
                DialogueSpeaker.Adan,
                DialogueSpeaker.Adan,
            },
            FragmentSequences = new[]
            {
                null,
                null,
                new[]
                {
                    new DialogueLine(DialogueSpeaker.Adan, "Sentía que la vida ya no valía nada. Las adversidades me consumían, me pasaban por encima... ya no podía con todo."),
                    new DialogueLine(DialogueSpeaker.Conciencia, "Cuando pierdes el porqué, cualquier peso te termina venciendo."),
                },
                null,
                null,
                new[]
                {
                    new DialogueLine(DialogueSpeaker.Adan, "Mira... ahí está toda mi vida. Incluso después de tanto dolor, todo esto es parte de mí... A pesar de todo, sigo siendo yo."),
                    new DialogueLine(DialogueSpeaker.Conciencia, "Te dije que iba a tardar... pero por fin te reconstruiste."),
                    new DialogueLine(DialogueSpeaker.Conciencia, "Dejaste de preguntarle a la vida por qué te dolía tanto y empezaste a escuchar lo que todavía te pide. Salta, pero esta vez sin huir."),
                },
                new[]
                {
                    new DialogueLine(DialogueSpeaker.Adan, "No quiero terminar así... quiero volver a intentarlo."),
                    new DialogueLine(DialogueSpeaker.Conciencia, "Te quitaron casi todo, Adán... menos lo único que nadie puede arrebatarte: elegir cómo enfrentas lo que te rompió."),
                },
            },
            EventIds = new[] { "escalera_1", "andamio_2", "escalera_3", "gondola_4", "escalera_5", "salto_6", "nucleo_7" },
            Growth = saltoCity.Steel,
            Accent = saltoCity.WindowLit,
            Background = new Color(0.88f, 0.90f, 0.93f),
            FogColor = new Color(0.90f, 0.91f, 0.94f),
            FogDensity = 0.0014f,
            SunColor = Color.white,
            SunIntensity = 1.1f,
            SunEuler = new Vector3(145.54f, -160f, 0f),
            AmbientSky = new Color(0.36f, 0.3f, 0.44f),
            AmbientEquator = new Color(0.3f, 0.24f, 0.3f),
            AmbientGround = new Color(0.08f, 0.07f, 0.1f),
            ZoneLightColor = Color.white,
            VolumeFilter = new Color(1f, 0.95f, 0.97f),
            KillY = -30f,
            Spawn = new Vector3(0f, 0.05f, -30f),
            Zones = new ZoneInfo[0],
            RespawnAtCheckpoint = true,
            CreateKael = m => CreateHumanKaelPrefab(m, saltoReal, "Kael_Nivel9", PlayerAppearance.Ciudad),
            TuneVolume = profile => TuneRealVolume(profile, 6f, -6f, 0.1f, 260f),
            BuildLayout = BuildSaltoDeFeLayout,
            AfterHud = CreateSaltoFinalCredits,
        };
    }

    // Sustituye EndScreen por el fundido a blanco y los créditos finales de cierre abierto (FinalCredits).
    private static void CreateSaltoFinalCredits(GameObject canvas)
    {
        if (canvas == null)
        {
            return;
        }

        Object.DestroyImmediate(canvas.GetComponent<EndScreen>());
        Transform oldPanel = canvas.transform.Find("Pantalla final");
        if (oldPanel != null)
        {
            Object.DestroyImmediate(oldPanel.gameObject);
        }

        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        GameObject panelObject = new GameObject("Creditos finales", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        panelObject.transform.SetParent(canvas.transform, false);
        SetRect(panelObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        panelObject.GetComponent<Image>().color = new Color(1f, 0.99f, 0.96f, 1f);

        TextMeshProUGUI line = CreateText("Linea", panelObject.transform, font, 58f, TextAlignmentOptions.Center);
        SetRect(line.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(1600f, 420f));
        line.color = new Color(0.20f, 0.17f, 0.14f);
        line.text = "";

        TextMeshProUGUI hint = CreateText("Volver", panelObject.transform, font, 34f, TextAlignmentOptions.Center);
        SetRect(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 90f), new Vector2(1600f, 80f));
        hint.color = new Color(0.38f, 0.33f, 0.28f);
        SetPrompt(hint, "Pulsa {continuar} para volver al menú", true);

        FinalCredits credits = canvas.AddComponent<FinalCredits>();
        credits.SetAppendAttemptsLine(true); // frase final: "Lo intentaste N veces. Y sigues aquí."
        credits.Setup(panelObject.GetComponent<CanvasGroup>(), line, hint, new[]
        {
            "No importa lo que esperabas de la vida,\nsino lo que la vida todavía espera de ti.",
            "Incluso cuando parece que te lo quitaron todo,\nsiempre queda una última libertad: elegir cómo responder.",
            "¿Estás ahí...?\nEn el silencio después del salto, solo queda un latido y las ganas de quedarse.",
            "Gracias por acompañar a Adán.",
        });

        WireFallMemories(canvas);

        Transform restartOverlay = canvas.transform.Find("Transicion reinicio");
        if (restartOverlay != null)
        {
            restartOverlay.SetAsLastSibling();
        }
    }

    private static void BuildSaltoDeFeLayout(LevelContext context)
    {
        Transform level = context.Level;
        Materials materials = context.Materials;
        RealMaterials real = saltoReal;
        CityMaterials city = saltoCity;
        System.Random rng = new System.Random(9);

        // Cielo AllSky Free claro/luminoso con shader Skybox válido y cámaras en modo Skybox.
        Material allSky = AssetDatabase.LoadAssetAtPath<Material>(Nivel09AllSkyMaterialPath);
        if (allSky != null)
        {
            RenderSettings.skybox = allSky;
        }
        else
        {
            Debug.LogWarning("Fragmento: no se encontró el skybox AllSky Free en " + Nivel09AllSkyMaterialPath);
        }

        foreach (Camera cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            cam.clearFlags = CameraClearFlags.Skybox;
        }

        // ================= PLAZA SUSPENDIDA =================
        CreateRealBlock("Plaza", level, new Vector3(0f, -0.5f, -12.5f), new Vector3(60f, 1f, 65f), city.Sidewalk);
        CreateRealBlock("Borde de la plaza", level, new Vector3(0f, -2.5f, -12.5f), new Vector3(61f, 3f, 66f), city.Rubble, false);
        float[,] lamps = { { -10f, -36f }, { 10f, -36f }, { -14f, -12f }, { 18f, -16f } };
        for (int i = 0; i < lamps.GetLength(0); i++)
        {
            Vector3 foot = new Vector3(lamps[i, 0], 0f, lamps[i, 1]);
            CreateRealBlock("Farola", level, foot + Vector3.up * 2.5f, new Vector3(0.18f, 5f, 0.18f), city.Steel, false);
            NoShadow(CreateVisualPart("Lampara", level, PrimitiveType.Sphere, foot + Vector3.up * 5.1f, Vector3.one * 0.5f, Vector3.zero, real.Flame));
            CreateZoneLight(level, foot + Vector3.up * 4.8f, new Color(1f, 0.7f, 0.4f), 14f, 3f);
        }
        CreateCar(level, "Coche aparcado 1", new Vector3(-20f, 0f, -26f), 90f, city.CarPaints[0], city);
        CreateCar(level, "Coche aparcado 2", new Vector3(22f, 0f, -34f), 85f, city.CarPaints[2], city);
        CreateRealBlock("Banco de la plaza", level, new Vector3(-16f, 0.4f, -22f), new Vector3(3f, 0.8f, 0.9f), real.DarkPlanks);

        // ================= EL EDIFICIO =================
        // Cuerpo bajo (24 x 20, hasta 24 m): su azotea es la terraza que rodea la torre por el sur y el este.
        CreateCityBuilding(level, "Cuerpo bajo", Rect.MinMaxRect(-12f, 0f, 12f, 20f), 24f, city.Facade, city, 0, rng);
        // Torre (16 x 16, de 24 a 48 m). Sin pretil al norte (la cornisa del salto) ni al sur (llega la escalera).
        GameObject tower = CreateCityBuilding(level, "Torre", Rect.MinMaxRect(-8f, 4f, 8f, 20f), 24f, city.Facade, city, 4 | 8, rng);
        tower.transform.position += Vector3.up * 24f;
        // Portería (a la que sube la primera escalera) y ala este.
        CreateCityBuilding(level, "Porteria", Rect.MinMaxRect(2f, -6f, 10f, 0f), 6f, city.Brick, city, 0, rng);
        CreateCityBuilding(level, "Ala este", Rect.MinMaxRect(12f, 8f, 20f, 20f), 12f, city.FacadeWarm, city, 0, rng);
        CreateRealBlock("Portal del edificio", level, new Vector3(-4f, 2f, -0.1f), new Vector3(4f, 4f, 0.3f), city.CarGlass, false);
        CreateRealBlock("Marquesina", level, new Vector3(-4f, 4.2f, -1f), new Vector3(6f, 0.25f, 2f), city.Steel, false);

        // Balcón voladizo de la torre (y 36.6) con ménsulas.
        CreateRealBlock("Balcon de la torre", level, new Vector3(-4f, 36.4f, 0f), new Vector3(8f, 0.4f, 8f), city.Roof);
        CreateRealBlock("Baranda del balcon", level, new Vector3(-7.85f, 37.1f, 0f), new Vector3(0.15f, 1f, 8f), city.Steel);
        for (int i = 0; i < 3; i++)
        {
            NoShadow(CreateVisualPart("Mensula", level, PrimitiveType.Cube, new Vector3(-7f + i * 3f, 35.2f, 1.5f), new Vector3(0.3f, 2f, 5f), new Vector3(-25f, 0f, 0f), city.Steel));
        }

        // ================= FRAGMENTOS =================
        context.Fragment(1, new Vector3(-8f, 1.3f, -18f));    // plaza
        context.Fragment(2, new Vector3(6f, 7.3f, -3f));      // azotea de la portería
        context.Fragment(3, new Vector3(16f, 13.3f, 14f));    // azotea del ala este
        context.Fragment(4, new Vector3(10f, 25.3f, 2f));     // terraza del cuerpo bajo
        context.Fragment(5, new Vector3(-5f, 37.9f, -1f));    // balcón de la torre
        context.Fragment(6, new Vector3(0f, 49.3f, 10f));     // azotea
        context.Fragment(7, SaltoFreeFallFragment);           // en el aire, bajo la azotea

        // El fragmento de la caída tiene un trigger generoso: atraparlo al vuelo debe ser cómodo.
        GameObject freeFall = GameObject.Find("Fragmento 7");
        freeFall.GetComponent<SphereCollider>().radius = SaltoFreeFallRadius;
        Light freeFallLight = freeFall.GetComponentInChildren<Light>();
        freeFallLight.range = 14f;
        freeFallLight.intensity = 6f;

        // 1. Escalera de mano de la portería (de la plaza a su azotea, 6 m).
        GameObject ladder1 = CreateClimb(level, "Escalera de la porteria", new Vector3(6f, 0f, -6f), 6f, Vector3.back, true, real);
        GameObject ladder1Event = CreateActivator("Escalera de la porteria que aparece", "escalera_1", ladder1);

        // 2. Andamio: tablones que suben de la portería al ala este rodeando la esquina sureste.
        GameObject scaffold = CreateStepChain("Andamio", "andamio_2", real.Planks, new Vector3(2.6f, 0.4f, 2.6f), new[]
        {
            new Vector3(12.5f, 7.2f, -3.5f),
            new Vector3(15.5f, 8.4f, -3.5f),
            new Vector3(16f, 9.6f, -0.5f),
            new Vector3(16f, 10.8f, 2.5f),
            new Vector3(16f, 12f, 5.5f),
        });
        for (int i = 0; i < 5; i++)
        {
            Transform plank = scaffold.transform.GetChild(i);
            NoShadow(CreateVisualPart("Puntal", plank, PrimitiveType.Cube, new Vector3(0f, -3f, 0f), new Vector3(0.12f, 6f, 0.12f), Vector3.zero, city.Steel));
        }

        // 3. Escalera de la torre: del ala este (12 m) a la terraza del cuerpo bajo (24 m).
        GameObject ladder2 = CreateClimb(level, "Escalera de la torre", new Vector3(12f, 12f, 12f), 12f, Vector3.right, true, real);
        GameObject ladder2Event = CreateActivator("Escalera de la torre que aparece", "escalera_3", ladder2);

        // 4. Góndola de los limpiacristales: sube de la terraza (24 m) al balcón (36.6 m).
        GameObject gondola = CreateMovingPlatform("Gondola", "gondola_4", new Vector3(2f, 24.3f, -2f), new Vector3(0f, 12f, 0f), materials);
        gondola.transform.SetParent(level, true);
        CreateRealBlock("Cable de la gondola", level, new Vector3(0.4f, 42f, -2f), new Vector3(0.06f, 36f, 0.06f), city.Steel, false);
        CreateRealBlock("Cable de la gondola", level, new Vector3(3.6f, 42f, -2f), new Vector3(0.06f, 36f, 0.06f), city.Steel, false);
        CreateRealBlock("Pescante", level, new Vector3(2f, 49.5f, 0f), new Vector3(4.4f, 0.3f, 8f), city.CraneYellow, false);

        // 5. Última escalera: del balcón a la azotea.
        GameObject ladder3 = CreateClimb(level, "Escalera de la azotea", new Vector3(-4f, 36.6f, 4f), 11.4f, Vector3.back, true, real);
        GameObject ladder3Event = CreateActivator("Escalera de la azotea que aparece", "escalera_5", ladder3);

        // 6. Cornisa del salto, haz de luz guía y aro que marca dónde está el fragmento en el aire.
        Material glow = GetOrCreateMaterial("SaltoCornisa", new Color(0.95f, 0.9f, 0.8f), new Color(1f, 0.85f, 0.6f), 1.5f, 0.4f);
        Material beamMaterial = GetOrCreateTransparentMaterial("SaltoHazGuia", "Universal Render Pipeline/Lit", new Color(1f, 0.92f, 0.75f, 0.12f), new Color(1f, 0.85f, 0.6f), 1.2f, true);
        GameObject ledge = CreateRealBlock("Cornisa del salto", level, new Vector3(0f, 47.8f, 22f), new Vector3(3f, 0.4f, 4f), glow);
        GameObject guideBeam = CreateVisualPart("Haz de luz guia", level, PrimitiveType.Cylinder, new Vector3(SaltoFreeFallFragment.x, 34f, SaltoFreeFallFragment.z), new Vector3(1.4f, 26f, 1.4f), Vector3.zero, beamMaterial);
        NoShadow(guideBeam);
        GameObject catchRing = CreateVisualPart("Aro del salto", level, PrimitiveType.Cylinder, SaltoFreeFallFragment, new Vector3(SaltoFreeFallRadius * 2f, 0.02f, SaltoFreeFallRadius * 2f), Vector3.zero, beamMaterial);
        NoShadow(catchRing);
        GameObject jumpEvent = CreateActivator("Cornisa del salto que aparece", "salto_6", ledge, guideBeam, catchRing);
        CreateMotes("Estela de luz", level, SaltoFreeFallFragment + Vector3.down * 6f, new Vector3(2f, 20f, 2f), materials.Star, new Color(1.6f, 1.4f, 1f, 0.6f), 200, 30f, 0.1f, 0.3f);

        // 7. Caída libre continua al vacío (60 s) tras atrapar el 7.º fragmento: sin isla ni suelo debajo.
        GameObject fallingMotes = new GameObject("Motas de caida libre");
        fallingMotes.transform.SetParent(level, false);
        CreateMotes("Brillo ascendente", fallingMotes.transform, Vector3.zero, new Vector3(24f, 28f, 24f), materials.Star, new Color(1.5f, 1.35f, 1f, 0.65f), 260, 45f, 0.12f, 0.45f);
        foreach (ParticleSystem ps in fallingMotes.GetComponentsInChildren<ParticleSystem>(true))
        {
            ParticleSystem.MainModule main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
        }

        GameObject fallFinaleObject = new GameObject("Secuencia de caida final");
        fallFinaleObject.transform.SetParent(level, false);
        fallFinaleObject.transform.position = SaltoFreeFallFragment;
        FallFinaleSequence fallFinale = fallFinaleObject.AddComponent<FallFinaleSequence>();
        fallFinale.Setup(60f, -13f, fallingMotes.transform);
        fallFinale.SetMemoryCinematic(BuildFallMemories(level, materials, real, city)); // recuerdos durante la caída (Nivel09Recuerdos.cs)
        SetEventId(fallFinale, "nucleo_7");

        ConfigureEvent(ladder1Event, ladder1.transform, real.Flame);
        ConfigureEvent(scaffold, scaffold.transform.GetChild(2), real.Flame);
        ConfigureEvent(ladder2Event, ladder2.transform, real.Flame);
        ConfigureEvent(gondola, gondola.transform, real.Flame);
        ConfigureEvent(ladder3Event, ladder3.transform, real.Flame);
        ConfigureEvent(jumpEvent, ledge.transform, real.Flame);

        // ================= CHECKPOINTS =================
        CreateCheckpoint("Checkpoint porteria", new Vector3(6f, 8f, -3f), new Vector3(8f, 4f, 6f), new Vector3(4f, 6.05f, -4.5f));
        CreateCheckpoint("Checkpoint ala este", new Vector3(16f, 14f, 14f), new Vector3(8f, 4f, 12f), new Vector3(16f, 12.05f, 10f));
        CreateCheckpoint("Checkpoint terraza", new Vector3(6f, 26f, 2f), new Vector3(12f, 4f, 4f), new Vector3(4f, 24.05f, 2f));
        CreateCheckpoint("Checkpoint balcon", new Vector3(-4f, 38.6f, 0f), new Vector3(8f, 4f, 8f), new Vector3(-6f, 36.65f, -2f));
        CreateCheckpoint("Checkpoint azotea", new Vector3(0f, 50f, 12f), new Vector3(16f, 4f, 16f), new Vector3(0f, 48.05f, 8f));

        // ================= CIUDAD EN EL VACÍO =================
        // Rascacielos vecinos que suben desde muy abajo y una ciudad lejana en el fondo: vértigo.
        float[,] neighbours = { { -48f, -20f, 14f, 18f, 120f }, { 46f, -8f, 16f, 14f, 128f }, { -44f, 24f, 12f, 12f, 112f }, { 50f, 30f, 14f, 16f, 118f } };
        for (int i = 0; i < neighbours.GetLength(0); i++)
        {
            float x = neighbours[i, 0], z = neighbours[i, 1], w = neighbours[i, 2], d = neighbours[i, 3], h = neighbours[i, 4];
            GameObject neighbour = CreateCityBuilding(level, "Rascacielos vecino " + (i + 1), Rect.MinMaxRect(x - w / 2f, z - d / 2f, x + w / 2f, z + d / 2f), h, i % 2 == 0 ? city.Facade : city.FacadeWarm, city, 15, rng);
            neighbour.transform.position += Vector3.down * 90f;
        }
        Transform farCity = new GameObject("Ciudad lejana").transform;
        farCity.SetParent(level, false);
        for (int i = 0; i < 70; i++)
        {
            float x = Mathf.Lerp(-260f, 260f, (float)rng.NextDouble());
            float z = Mathf.Lerp(-200f, 320f, (float)rng.NextDouble());
            if (Mathf.Abs(x) < 70f && z > -80f && z < 80f)
            {
                continue;
            }

            float h = 20f + (float)rng.NextDouble() * 45f;
            float w = 10f + (float)rng.NextDouble() * 14f;
            NoShadow(CreateRealBlock("Edificio lejano", farCity, new Vector3(x, -110f + h / 2f, z), new Vector3(w, h, w), i % 3 == 0 ? city.FacadeWarm : city.Facade, false));
        }
        CreateMotes("Polvo del vacio", level, new Vector3(0f, 20f, 20f), new Vector3(140f, 60f, 140f), materials.Star, new Color(1.2f, 1f, 1.3f, 0.35f), 300, 20f, 0.08f, 0.02f);

        // ================= PANORAMA: LOS OCHO RECUERDOS =================
        BuildMemoryPanorama(level, city, materials);

        // ================= CAMINO (para las pruebas) =================
        CreateFlatPathMarkers(level, new[]
        {
            new[] { new Vector3(0f, 0f, -30f), new Vector3(-6f, 0f, -20f), new Vector3(6f, 0f, -10f), new Vector3(6f, 0f, -7.2f) },
            new[] { new Vector3(3f, 6f, -5f), new Vector3(9f, 6f, -1f) },
            new[] { new Vector3(14f, 12f, 9f), new Vector3(18f, 12f, 19f) },
            new[] { new Vector3(10f, 24f, 18f), new Vector3(10f, 24f, 2f) },
            new[] { new Vector3(10f, 24f, 2f), new Vector3(-10f, 24f, 2f) },
            new[] { new Vector3(-7f, 36.6f, -3f), new Vector3(-1f, 36.6f, 3f) },
            new[] { new Vector3(-6f, 48f, 6f), new Vector3(6f, 48f, 18f) },
            new[] { new Vector3(0f, 48f, 20.5f), new Vector3(0f, 48f, 23.5f) },
        });
    }

    // Ocho islas-maqueta en un arco frente a la azotea (de oeste a este, en el orden del viaje de Adán).
    // Son solo decorado: ninguna pieza tiene collider.
    // Al recoger el fragmento de la azotea (salto_6) se encienden y flotan en orden (PanoramaAwakening).
    private static void BuildMemoryPanorama(Transform level, CityMaterials city, Materials materials)
    {
        Transform panorama = new GameObject("Panorama de recuerdos").transform;
        panorama.SetParent(level, false);

        Material rock = GetOrCreateMaterial("SaltoMaquetaRoca", new Color(0.22f, 0.2f, 0.26f), null, 0f, 0.15f);
        Material turf = GetOrCreateMaterial("SaltoMaquetaSuelo", new Color(0.5f, 0.47f, 0.55f), null, 0f, 0.2f);
        string[] names =
        {
            "Santuario", "Cavernas", "Observatorio", "Granja y cascada",
            "Bosque del padre", "Ciudad", "Pueblo", "Casa anhelada y patio",
        };
        Color[] glows =
        {
            new Color(1f, 0.8f, 0.45f), new Color(0.4f, 0.8f, 1f), new Color(0.6f, 0.65f, 1f), new Color(0.6f, 0.85f, 1f),
            new Color(1f, 0.3f, 0.2f), new Color(1f, 0.85f, 0.6f), new Color(1f, 0.75f, 0.45f), new Color(1f, 0.8f, 0.6f),
        };

        Transform[] islandRoots = new Transform[names.Length];
        Renderer[] baseRenderers = new Renderer[names.Length];
        Light[] glowLights = new Light[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            float angle = Mathf.Lerp(-62f, 62f, i / 7f) * Mathf.Deg2Rad;
            float distance = 135f + (i % 2) * 18f;
            Vector3 center = SaltoViewpoint + new Vector3(Mathf.Sin(angle) * distance, 0f, Mathf.Cos(angle) * distance);
            center.y = 24f + (i % 3) * 5f;

            Transform island = new GameObject("Maqueta " + (i + 1) + " - " + names[i]).transform;
            island.SetParent(panorama, false);
            island.position = center;

            // Base con material propio y emisión a negro: PanoramaAwakening la enciende con el color de la isla.
            Material islandBase = GetOrCreateMaterial("SaltoMaquetaBase" + (i + 1), new Color(0.5f, 0.47f, 0.55f), Color.black, 0f, 0.2f);
            GameObject baseObject = CreateVisualPart("Isla", island, PrimitiveType.Cylinder, new Vector3(0f, -0.5f, 0f), new Vector3(28f, 0.5f, 28f), Vector3.zero, islandBase);
            islandRoots[i] = island;
            baseRenderers[i] = baseObject.GetComponent<Renderer>();
            CreateVisualPart("Raiz", island, PrimitiveType.Sphere, new Vector3(0f, -6f, 0f), new Vector3(26f, 11f, 26f), Vector3.zero, rock);
            CreateVisualPart("Raiz baja", island, PrimitiveType.Sphere, new Vector3(1.5f, -12f, -1f), new Vector3(12f, 9f, 12f), Vector3.zero, rock);

            switch (i)
            {
                case 0: BuildMaquetaSantuario(island); break;
                case 1: BuildMaquetaCavernas(island, rock, materials); break;
                case 2: BuildMaquetaObservatorio(island, materials); break;
                case 3: BuildMaquetaGranja(island); break;
                case 4: BuildMaquetaBosque(island); break;
                case 5: BuildMaquetaCiudad(island, city); break;
                case 6: BuildMaquetaPueblo(island); break;
                default: BuildMaquetaCasa(island); break;
            }

            CreateZoneLight(island, center + Vector3.up * 10f, glows[i], 34f, 2.5f);

            // Luz bajo la isla (apagada): ilumina la roca desde abajo cuando la isla despierta.
            GameObject glowObject = new GameObject("Luz de despertar");
            glowObject.transform.SetParent(island, false);
            glowObject.transform.localPosition = new Vector3(0f, -4f, 0f);
            Light glow = glowObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = glows[i];
            glow.range = 30f;
            glow.intensity = 0f;
            glow.shadows = LightShadows.None;
            glow.enabled = false;
            glowLights[i] = glow;

            // La maqueta mira hacia la azotea.
            Vector3 toViewer = SaltoViewpoint - center;
            toViewer.y = 0f;
            island.rotation = Quaternion.LookRotation(toViewer.normalized, Vector3.up);
        }

        panorama.gameObject.AddComponent<PanoramaAwakening>().Setup(islandRoots, baseRenderers, glowLights, glows);
    }

    // 1. Santuario: anillo de pilares, un núcleo de luz y un arco de entrada.
    private static void BuildMaquetaSantuario(Transform island)
    {
        Material stone = GetOrCreateMaterial("SaltoMaquetaPiedra", new Color(0.62f, 0.6f, 0.68f), null, 0f, 0.2f);
        Material light = GetOrCreateMaterial("SaltoMaquetaSantuario", new Color(1f, 0.8f, 0.45f), new Color(1f, 0.75f, 0.3f), 2.2f, 0.4f);
        for (int p = 0; p < 6; p++)
        {
            float a = p * Mathf.PI * 2f / 6f;
            CreateVisualPart("Pilar", island, PrimitiveType.Cube, new Vector3(Mathf.Cos(a) * 8f, 4f, Mathf.Sin(a) * 8f), new Vector3(1.2f, 8f, 1.2f), Vector3.zero, stone);
            CreateVisualPart("Llama del pilar", island, PrimitiveType.Sphere, new Vector3(Mathf.Cos(a) * 8f, 8.6f, Mathf.Sin(a) * 8f), Vector3.one * 0.9f, Vector3.zero, light);
        }
        CreateVisualPart("Pedestal", island, PrimitiveType.Cylinder, new Vector3(0f, 0.8f, 0f), new Vector3(4f, 0.8f, 4f), Vector3.zero, stone);
        CreateVisualPart("Nucleo", island, PrimitiveType.Sphere, new Vector3(0f, 4f, 0f), Vector3.one * 3f, Vector3.zero, light);
        CreateVisualPart("Arco izquierdo", island, PrimitiveType.Cube, new Vector3(-2.5f, 3f, 11f), new Vector3(1f, 6f, 1f), Vector3.zero, stone);
        CreateVisualPart("Arco derecho", island, PrimitiveType.Cube, new Vector3(2.5f, 3f, 11f), new Vector3(1f, 6f, 1f), Vector3.zero, stone);
        CreateVisualPart("Dintel", island, PrimitiveType.Cube, new Vector3(0f, 6.4f, 11f), new Vector3(6f, 0.8f, 1f), Vector3.zero, stone);
    }

    // 2. Cavernas: bóveda de roca, picos de cristal y las torretas de cristal que disparaban (con sus proyectiles).
    private static void BuildMaquetaCavernas(Transform island, Material rock, Materials materials)
    {
        Material turretCrystal = GetOrCreateMaterial("SaltoMaquetaTorreta", new Color(0.6f, 0.05f, 0.2f), new Color(1f, 0.1f, 0.3f), 2.5f, 0.7f);
        Material shot = GetOrCreateMaterial("SaltoMaquetaProyectil", new Color(1f, 0.3f, 0.4f), new Color(1f, 0.15f, 0.3f), 4f, 0.5f);
        Vector3[] turrets = { new Vector3(6f, 0f, 5f), new Vector3(-7f, 0f, 7f), new Vector3(9f, 0f, -6f) };
        Vector3[] aims = { new Vector3(-1f, 0f, 0.4f), new Vector3(1f, 0f, -0.3f), new Vector3(-0.6f, 0f, 1f) };
        for (int t = 0; t < turrets.Length; t++)
        {
            Vector3 foot = turrets[t];
            CreateVisualPart("Torreta base", island, PrimitiveType.Cylinder, foot + new Vector3(0f, 0.9f, 0f), new Vector3(2.2f, 0.9f, 2.2f), Vector3.zero, rock);
            CreateVisualPart("Torreta cristal", island, PrimitiveType.Cube, foot + new Vector3(0f, 2.8f, 0f), new Vector3(1.3f, 2.4f, 1.3f), new Vector3(0f, 45f, 0f), turretCrystal);
            CreateVisualPart("Torreta punta", island, PrimitiveType.Sphere, foot + new Vector3(0f, 4.3f, 0f), Vector3.one * 1.1f, Vector3.zero, shot);
            Vector3 aim = aims[t].normalized;
            for (int b = 1; b <= 3; b++)
            {
                CreateVisualPart("Proyectil", island, PrimitiveType.Sphere, foot + new Vector3(0f, 4.3f, 0f) + aim * (b * 2.4f), Vector3.one * (0.75f - b * 0.12f), Vector3.zero, shot);
            }
        }

        Material crystal = GetOrCreateMaterial("SaltoMaquetaCristal", new Color(0.3f, 0.8f, 1f), new Color(0.3f, 0.8f, 1f), 2.4f, 0.85f);
        CreateVisualPart("Boveda", island, PrimitiveType.Sphere, new Vector3(-4f, 2f, -3f), new Vector3(14f, 10f, 12f), Vector3.zero, rock);
        CreateVisualPart("Boca", island, PrimitiveType.Sphere, new Vector3(-2f, 1.5f, 2f), new Vector3(6f, 5f, 3f), Vector3.zero, GetOrCreateMaterial("SaltoMaquetaSombra", new Color(0.03f, 0.03f, 0.05f), null, 0f, 0f));
        float[,] spikes = { { 5f, 3f, 7f, 10f }, { 8f, -2f, 5f, -15f }, { 3f, 8f, 4.5f, 20f }, { 9f, 6f, 3.5f, 30f }, { -9f, 8f, 4f, -25f }, { 1f, -8f, 5.5f, 12f } };
        for (int s = 0; s < spikes.GetLength(0); s++)
        {
            float h = spikes[s, 2];
            CreateVisualPart("Cristal", island, PrimitiveType.Cube, new Vector3(spikes[s, 0], h / 2f, spikes[s, 1]), new Vector3(1.4f, h, 1.4f), new Vector3(spikes[s, 3] * 0.4f, 45f, spikes[s, 3]), crystal);
        }
    }

    // 3. Observatorio: torre cilíndrica con cúpula y arcos.
    // Con el haz rojo que barría el suelo (girando) y la columna de levitación del nivel 3.
    private static void BuildMaquetaObservatorio(Transform island, Materials materials)
    {
        Material beamRed = GetOrCreateMaterial("SaltoMaquetaHaz", new Color(1f, 0.15f, 0.1f), new Color(1f, 0.1f, 0.05f), 3.5f, 0.5f);
        Material pillar = GetOrCreateMaterial("SaltoMaquetaPilarHaz", new Color(0.4f, 0.4f, 0.5f), null, 0f, 0.3f);
        Material lift = GetOrCreateTransparentMaterial("SaltoMaquetaLevitacion", "Universal Render Pipeline/Lit", new Color(0.55f, 0.7f, 1f, 0.22f), new Color(0.5f, 0.65f, 1f), 1.6f, true);

        Vector3 beamCenter = new Vector3(-8f, 0f, -7f);
        CreateVisualPart("Pilar del haz", island, PrimitiveType.Cylinder, beamCenter + new Vector3(0f, 0.9f, 0f), new Vector3(1.2f, 0.9f, 1.2f), Vector3.zero, pillar);
        Transform beamPivot = CreatePivot("Haz giratorio", island, beamCenter + new Vector3(0f, 0.5f, 0f));
        CreateVisualPart("Haz", beamPivot, PrimitiveType.Cube, new Vector3(0f, 0f, 3.2f), new Vector3(0.35f, 0.35f, 6.4f), Vector3.zero, beamRed);
        Spinner beamSpin = beamPivot.gameObject.AddComponent<Spinner>();
        SerializedObject spin = new SerializedObject(beamSpin);
        Property(spin, "axis").vector3Value = Vector3.up;
        Property(spin, "degreesPerSecond").floatValue = 60f;
        spin.ApplyModifiedPropertiesWithoutUndo();

        Vector3 liftCenter = new Vector3(8f, 0f, -6f);
        CreateVisualPart("Columna de levitacion", island, PrimitiveType.Cylinder, liftCenter + new Vector3(0f, 6f, 0f), new Vector3(4f, 6f, 4f), Vector3.zero, lift);
        CreateVisualPart("Plataforma flotante", island, PrimitiveType.Cylinder, liftCenter + new Vector3(0f, 8f, 0f), new Vector3(2.4f, 0.2f, 2.4f), Vector3.zero, pillar);
        CreateMotes("Motas de levitacion", island, island.position + liftCenter + new Vector3(0f, 6f, 0f), new Vector3(3.5f, 11f, 3.5f), materials.Star, new Color(1f, 1.2f, 1.8f, 0.7f), 60, 12f, 0.25f, 1.2f);

        Material wall = GetOrCreateMaterial("SaltoMaquetaMuro", new Color(0.7f, 0.68f, 0.75f), null, 0f, 0.25f);
        Material dome = GetOrCreateMaterial("SaltoMaquetaCupula", new Color(0.75f, 0.78f, 0.9f), new Color(0.4f, 0.5f, 0.9f), 0.7f, 0.6f);
        CreateVisualPart("Torre", island, PrimitiveType.Cylinder, new Vector3(0f, 4f, 0f), new Vector3(9f, 4f, 9f), Vector3.zero, wall);
        CreateVisualPart("Cupula", island, PrimitiveType.Sphere, new Vector3(0f, 8f, 0f), new Vector3(9f, 7f, 9f), Vector3.zero, dome);
        CreateVisualPart("Rendija", island, PrimitiveType.Cube, new Vector3(0f, 9.5f, 3.2f), new Vector3(1.2f, 3.5f, 2.5f), new Vector3(-30f, 0f, 0f), GetOrCreateMaterial("SaltoMaquetaSombra", new Color(0.03f, 0.03f, 0.05f), null, 0f, 0f));
        CreateVisualPart("Telescopio", island, PrimitiveType.Cylinder, new Vector3(0f, 11f, 3f), new Vector3(0.8f, 2.4f, 0.8f), new Vector3(55f, 0f, 0f), wall);
        for (int a = 0; a < 3; a++)
        {
            float x = -9f + a * 9f;
            CreateVisualPart("Arco pilar", island, PrimitiveType.Cube, new Vector3(x - 1.5f, 2.5f, 10f), new Vector3(0.8f, 5f, 0.8f), Vector3.zero, wall);
            CreateVisualPart("Arco pilar", island, PrimitiveType.Cube, new Vector3(x + 1.5f, 2.5f, 10f), new Vector3(0.8f, 5f, 0.8f), Vector3.zero, wall);
            CreateVisualPart("Arco", island, PrimitiveType.Cube, new Vector3(x, 5.2f, 10f), new Vector3(3.8f, 0.6f, 0.8f), Vector3.zero, wall);
        }
    }

    // 4. Granja y cascada: granero rojo, campo y agua que cae por el borde de la isla.
    private static void BuildMaquetaGranja(Transform island)
    {
        Material barn = GetOrCreateMaterial("SaltoMaquetaGranero", new Color(0.62f, 0.16f, 0.1f), null, 0f, 0.3f);
        Material roof = GetOrCreateMaterial("SaltoMaquetaTejado", new Color(0.3f, 0.22f, 0.18f), null, 0f, 0.2f);
        Material field = GetOrCreateMaterial("SaltoMaquetaCampo", new Color(0.35f, 0.58f, 0.25f), null, 0f, 0.2f);
        Material water = GetOrCreateMaterial("SaltoMaquetaAgua", new Color(0.35f, 0.65f, 0.95f), new Color(0.25f, 0.55f, 0.95f), 1.2f, 0.9f);
        CreateVisualPart("Campo", island, PrimitiveType.Cube, new Vector3(-3f, 0.05f, 2f), new Vector3(16f, 0.1f, 14f), Vector3.zero, field);
        CreateVisualPart("Granero", island, PrimitiveType.Cube, new Vector3(-5f, 3f, -3f), new Vector3(8f, 6f, 6f), Vector3.zero, barn);
        GameObject barnRoof = CreateMeshObject("Tejado del granero", island, BuildGableRoofMesh(8f, 6f, 3f, 0.5f), Vector3.zero, false, roof);
        barnRoof.transform.localPosition = new Vector3(-5f, 6f, -3f);
        barnRoof.transform.localRotation = Quaternion.identity;
        CreateVisualPart("Silo", island, PrimitiveType.Cylinder, new Vector3(1f, 4f, -5f), new Vector3(3f, 4f, 3f), Vector3.zero, roof);
        CreateVisualPart("Rio", island, PrimitiveType.Cube, new Vector3(7f, 0.1f, 2f), new Vector3(4f, 0.15f, 20f), Vector3.zero, water);
        CreateVisualPart("Cascada", island, PrimitiveType.Cube, new Vector3(7f, -7f, 13.6f), new Vector3(4f, 14f, 0.4f), Vector3.zero, water);
    }

    // 5. Bosque del padre: árboles oscuros apretados y dos ojos rojos entre ellos.
    private static void BuildMaquetaBosque(Transform island)
    {
        Material bark = GetOrCreateMaterial("SaltoMaquetaCorteza", new Color(0.12f, 0.09f, 0.08f), null, 0f, 0.1f);
        Material leaves = GetOrCreateMaterial("SaltoMaquetaBosque", new Color(0.07f, 0.15f, 0.1f), null, 0f, 0.1f);
        Material eyes = GetOrCreateMaterial("SaltoMaquetaOjos", new Color(1f, 0.15f, 0.05f), new Color(1f, 0.15f, 0.05f), 4f, 0.3f);
        float[,] trees = { { -8f, -5f, 9f }, { -3f, -8f, 11f }, { 3f, -6f, 10f }, { 8f, -3f, 8f }, { -6f, 3f, 8f }, { 0f, 1f, 12f }, { 6f, 5f, 9f }, { -2f, 8f, 7f } };
        for (int t = 0; t < trees.GetLength(0); t++)
        {
            float h = trees[t, 2];
            Vector3 foot = new Vector3(trees[t, 0], 0f, trees[t, 1]);
            CreateVisualPart("Tronco", island, PrimitiveType.Cylinder, foot + Vector3.up * h * 0.3f, new Vector3(0.7f, h * 0.3f, 0.7f), Vector3.zero, bark);
            CreateVisualPart("Copa", island, PrimitiveType.Cube, foot + Vector3.up * h * 0.7f, new Vector3(3.2f, h * 0.55f, 3.2f), new Vector3(0f, t * 23f, 0f), leaves);
        }
        CreateVisualPart("Ojo", island, PrimitiveType.Sphere, new Vector3(-0.5f, 1.4f, 6f), Vector3.one * 0.5f, Vector3.zero, eyes);
        CreateVisualPart("Ojo", island, PrimitiveType.Sphere, new Vector3(0.5f, 1.4f, 6f), Vector3.one * 0.5f, Vector3.zero, eyes);
    }

    // 6. Ciudad: torres con ventanas encendidas y un reflector que barre el cielo.
    private static void BuildMaquetaCiudad(Transform island, CityMaterials city)
    {
        float[,] towers = { { -7f, -4f, 14f }, { -2f, -7f, 20f }, { 4f, -3f, 16f }, { 8f, 4f, 10f }, { -6f, 5f, 9f }, { 1f, 4f, 12f } };
        for (int t = 0; t < towers.GetLength(0); t++)
        {
            float h = towers[t, 2];
            CreateVisualPart("Torre", island, PrimitiveType.Cube, new Vector3(towers[t, 0], h / 2f, towers[t, 1]), new Vector3(4f, h, 4f), Vector3.zero, city.Facade);
            for (float y = 2f; y < h - 1f; y += 3f)
            {
                CreateVisualPart("Ventana encendida", island, PrimitiveType.Cube, new Vector3(towers[t, 0], y, towers[t, 1] + 2.02f), new Vector3(1.6f, 0.9f, 0.04f), Vector3.zero, city.WindowLit);
            }
        }
        GameObject beam = CreateMeshObject("Reflector", island, BuildConeMesh(26f, 4f), Vector3.zero, false, city.Beam);
        beam.transform.localPosition = new Vector3(-2f, 20.5f, -7f);
        beam.transform.localRotation = Quaternion.Euler(-60f, 20f, 0f);
    }

    // 7. Pueblo: casitas con tejado a dos aguas y la iglesia con su campanario.
    private static void BuildMaquetaPueblo(Transform island)
    {
        Material plaster = GetOrCreateMaterial("SaltoMaquetaAldea", new Color(0.8f, 0.75f, 0.65f), null, 0f, 0.2f);
        Material tiles = GetOrCreateMaterial("SaltoMaquetaTejas", new Color(0.45f, 0.2f, 0.15f), null, 0f, 0.2f);
        Material bell = GetOrCreateMaterial("SaltoMaquetaCampana", new Color(0.9f, 0.7f, 0.35f), new Color(1f, 0.7f, 0.3f), 1.5f, 0.6f);
        float[,] houses = { { 7f, 5f }, { 9f, -3f }, { -8f, 6f }, { 2f, 9f } };
        for (int h = 0; h < houses.GetLength(0); h++)
        {
            Vector3 c = new Vector3(houses[h, 0], 0f, houses[h, 1]);
            CreateVisualPart("Casa", island, PrimitiveType.Cube, c + Vector3.up * 1.75f, new Vector3(4f, 3.5f, 4f), Vector3.zero, plaster);
            GameObject roof = CreateMeshObject("Tejado", island, BuildGableRoofMesh(4f, 4f, 2f, 0.3f), Vector3.zero, false, tiles);
            roof.transform.localPosition = c + Vector3.up * 3.5f;
            roof.transform.localRotation = Quaternion.identity;
        }
        CreateVisualPart("Nave de la iglesia", island, PrimitiveType.Cube, new Vector3(-3f, 3f, -3f), new Vector3(6f, 6f, 10f), Vector3.zero, plaster);
        GameObject naveRoof = CreateMeshObject("Tejado de la nave", island, BuildGableRoofMesh(6f, 10f, 3f, 0.4f), Vector3.zero, false, tiles);
        naveRoof.transform.localPosition = new Vector3(-3f, 6f, -3f);
        naveRoof.transform.localRotation = Quaternion.identity;
        CreateVisualPart("Campanario", island, PrimitiveType.Cube, new Vector3(-3f, 7f, 3.5f), new Vector3(3f, 14f, 3f), Vector3.zero, plaster);
        CreateVisualPart("Campana", island, PrimitiveType.Sphere, new Vector3(-3f, 12.5f, 5.05f), Vector3.one * 1.2f, Vector3.zero, bell);
        CreateVisualPart("Chapitel", island, PrimitiveType.Cube, new Vector3(-3f, 15f, 3.5f), new Vector3(2.2f, 2.2f, 2.2f), new Vector3(45f, 0f, 45f), tiles);
    }

    // 8. Casa anhelada y patio: casa de colores, un roble grande y flores.
    private static void BuildMaquetaCasa(Transform island)
    {
        Material walls = GetOrCreateMaterial("SaltoMaquetaCasa", new Color(0.95f, 0.62f, 0.7f), null, 0f, 0.3f);
        Material roof = GetOrCreateMaterial("SaltoMaquetaTejadoCasa", new Color(0.8f, 0.22f, 0.2f), null, 0f, 0.3f);
        Material window = GetOrCreateMaterial("SaltoMaquetaVentanaCasa", new Color(1f, 0.85f, 0.5f), new Color(1f, 0.75f, 0.4f), 1.8f, 0.4f);
        Material grass = GetOrCreateMaterial("SaltoMaquetaCesped", new Color(0.4f, 0.7f, 0.3f), null, 0f, 0.2f);
        Material bark = GetOrCreateMaterial("SaltoMaquetaRoble", new Color(0.35f, 0.24f, 0.15f), null, 0f, 0.1f);
        Material leaves = GetOrCreateMaterial("SaltoMaquetaCopa", new Color(0.3f, 0.6f, 0.25f), null, 0f, 0.15f);
        Material flower = GetOrCreateMaterial("SaltoMaquetaFlor", new Color(1f, 0.85f, 0.2f), new Color(1f, 0.8f, 0.2f), 1.2f, 0.3f);
        CreateVisualPart("Cesped", island, PrimitiveType.Cube, new Vector3(0f, 0.05f, 4f), new Vector3(22f, 0.1f, 14f), Vector3.zero, grass);
        CreateVisualPart("Casa", island, PrimitiveType.Cube, new Vector3(-3f, 3f, -4f), new Vector3(10f, 6f, 7f), Vector3.zero, walls);
        GameObject houseRoof = CreateMeshObject("Tejado", island, BuildGableRoofMesh(10f, 7f, 3.5f, 0.5f), Vector3.zero, false, roof);
        houseRoof.transform.localPosition = new Vector3(-3f, 6f, -4f);
        houseRoof.transform.localRotation = Quaternion.identity;
        for (int w = 0; w < 3; w++)
        {
            CreateVisualPart("Ventana", island, PrimitiveType.Cube, new Vector3(-6.5f + w * 3.5f, 3.2f, -0.45f), new Vector3(1.6f, 1.6f, 0.1f), Vector3.zero, window);
        }
        CreateVisualPart("Tronco del roble", island, PrimitiveType.Cylinder, new Vector3(7f, 4f, 3f), new Vector3(1.4f, 4f, 1.4f), Vector3.zero, bark);
        CreateVisualPart("Copa del roble", island, PrimitiveType.Sphere, new Vector3(7f, 10f, 3f), new Vector3(9f, 7f, 9f), Vector3.zero, leaves);
        for (int f = 0; f < 7; f++)
        {
            CreateVisualPart("Flor", island, PrimitiveType.Sphere, new Vector3(-8f + f * 2.4f, 0.6f, 8f + (f % 2) * 1.5f), Vector3.one * 0.9f, Vector3.zero, flower);
        }
    }
}
