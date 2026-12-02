using TMPro;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// QUÉ HACE
///   Construye la cinemática de recuerdos de la caída final del Nivel 9 (FallMemoryCinematic): los siete
///   recuerdos con sus textos y tiempos, sus escenas (las de paso viajan con Adán; las de corte están lejos del
///   recorrido con su propia cámara), la cámara de caída y la interfaz (destello, subtítulos y aviso de la mano).
///
/// POR QUÉ EXISTE
///   Separa la cinemática del recorrido del nivel (FragmentoSceneBuilder.Nivel09.cs), que ya es largo. Aquí está
///   todo el guion de la caída en un solo sitio: orden, duraciones, frases e interacciones. La vida de Adán pasa
///   al revés: la ciudad (nivel 6), la madre (nivel 7), el padre y los lobos (nivel 5), los hermanos y el río
///   (nivel 4), las estrellas que el nivel 3 escondía, y la voz final.
///
/// CÓMO SE USA
///   Lo llama el Nivel 9: BuildFallMemories desde BuildSaltoDeFeLayout y WireFallMemories desde
///   CreateSaltoFinalCredits (cuando ya existen Kael y el HUD). Menú Fragmento > Construir Nivel 9.
///   Convención de las escenas: se construyen mirando a -Z (hacia la cámara); los recuerdos de paso se arman en el
///   origen y en juego se colocan respecto a Adán. Ninguna pieza tiene collider.
/// </summary>
public static partial class FragmentoSceneBuilder
{
    // Las escenas de corte se construyen lejos del edificio y del recorrido de la caída.
    private static readonly Vector3 CorteMadrePosition = new Vector3(3000f, 0f, 0f);
    private static readonly Vector3 CorteEstrellasPosition = new Vector3(-3000f, 0f, 0f);
    private static readonly Vector3 CorteHermanosPosition = new Vector3(3000f, 0f, 3000f);

    private const string HandPromptMadre = "Pulsa {mano} para abrazarla";
    private const string HandPromptHermanos = "Pulsa {mano} para soltar la leña";

    // Materiales de luz de los recuerdos (se crean en BuildFallMemories).
    private static Material memoryWarm, memoryChild, memoryHand, memoryAdan, labelPlate;

    private static FallMemoryCinematic BuildFallMemories(Transform level, Materials materials, RealMaterials real, CityMaterials city)
    {
        memoryWarm = GetOrCreateMaterial("RecuerdoLuzCalida", new Color(1f, 0.88f, 0.72f), new Color(1f, 0.74f, 0.45f), 1.8f, 0.3f);
        memoryChild = GetOrCreateMaterial("RecuerdoLuzNino", new Color(0.97f, 0.94f, 0.86f), new Color(1f, 0.86f, 0.62f), 1.5f, 0.3f);
        memoryHand = GetOrCreateMaterial("RecuerdoManoLuz", new Color(1f, 0.9f, 0.7f), new Color(1f, 0.85f, 0.6f), 3f, 0.3f);
        // Adán en sus recuerdos: luz fría, distinta de la luz cálida de su familia.
        memoryAdan = GetOrCreateMaterial("RecuerdoLuzAdan", new Color(0.78f, 0.9f, 1f), new Color(0.45f, 0.75f, 1f), 1.5f, 0.3f);
        labelPlate = GetOrCreateTransparentMaterial("RecuerdoEtiquetaFondo", "Universal Render Pipeline/Unlit", new Color(0f, 0f, 0f, 0.55f), null, 0f, false);

        GameObject root = new GameObject("Cinematica de recuerdos");
        root.transform.SetParent(level, false);
        Transform scenes = root.transform;

        Transform ciudad = BuildMemoryCity(scenes, city);
        Transform madre = BuildMemoryMother(scenes, materials, real);
        CinemachineCamera madreCamera = CreateCutCamera(madre, "Camara corte - La madre", new Vector3(0.25f, 1.55f, -2.9f), new Vector3(0.05f, 1.2f, 0.8f), 50f);
        Transform padre = BuildMemoryFather(scenes, materials, real);
        Transform hermanos = BuildMemorySiblings(scenes, real);
        CinemachineCamera hermanosCamera = CreateCutCamera(hermanos, "Camara corte - Los hermanos", new Vector3(0.3f, 1.7f, -5.4f), new Vector3(0f, 0.85f, 1.1f), 52f);
        Transform estrellas = BuildMemoryStars(scenes, materials, real);
        CinemachineCamera estrellasCamera = CreateCutCamera(estrellas, "Camara corte - Las estrellas", new Vector3(0f, 1.7f, -8f), new Vector3(0f, 4.2f, 0f), 55f);
        Transform todos = BuildMemoryEveryone(scenes);

        MemoryBeat[] beats =
        {
            new MemoryBeat
            {
                name = "El salto",
                staging = MemoryStaging.Caida,
                seconds = 8f,
                lines = new[]
                {
                    new MemoryLine(1f, "El vacío ya no da vértigo cuando dejas de huir de lo que fuiste.", MemoryVoice.Conciencia),
                },
            },
            new MemoryBeat
            {
                name = "La ciudad deja de mirar",
                staging = MemoryStaging.DePaso,
                scene = ciudad,
                seconds = 13f,
                passByOffset = new Vector3(-6f, 0f, 16f),
                riseFrom = -22f,
                riseTo = 18f,
                lines = new[]
                {
                    new MemoryLine(3f, "Las luces que te juzgaban se apagan, una a una.", MemoryVoice.Conciencia),
                    new MemoryLine(8.5f, "Cada recuerdo aceptado sostiene tu caída en silencio.", MemoryVoice.Conciencia),
                },
            },
            new MemoryBeat
            {
                name = "La madre",
                staging = MemoryStaging.Corte,
                scene = madre,
                cutCamera = madreCamera,
                seconds = 14f,
                waitForHand = true,
                handAt = 0.4f,
                handPrompt = HandPromptMadre,
                lines = new[]
                {
                    new MemoryLine(1.5f, "Mi niño…", MemoryVoice.Recuerdo, 3f),
                    new MemoryLine(6.5f, "No tienes que cargar con todo tú solo.", MemoryVoice.Recuerdo, 4.5f),
                },
            },
            new MemoryBeat
            {
                name = "El padre se va",
                staging = MemoryStaging.DePaso,
                scene = padre,
                seconds = 13f,
                passByOffset = new Vector3(5f, 0f, 15f),
                riseFrom = -22f,
                riseTo = 16f,
                lines = new[]
                {
                    new MemoryLine(4f, "Los lobos ya no te persiguen. El miedo también puede quedarse atrás.", MemoryVoice.Conciencia),
                },
            },
            new MemoryBeat
            {
                name = "Los hermanos",
                staging = MemoryStaging.Corte,
                scene = hermanos,
                cutCamera = hermanosCamera,
                seconds = 16f,
                waitForHand = true,
                handAt = 0.5f,
                handPrompt = HandPromptHermanos,
                lines = new[]
                {
                    new MemoryLine(1.5f, "¡Adán! ¡Ven a jugar al río!", MemoryVoice.Recuerdo, 3.5f),
                    new MemoryLine(5f, "Deja la leña… hoy no.", MemoryVoice.Recuerdo, 4f),
                },
            },
            new MemoryBeat
            {
                name = "Las estrellas",
                staging = MemoryStaging.Corte,
                scene = estrellas,
                cutCamera = estrellasCamera,
                seconds = 14f,
                lines = new[]
                {
                    new MemoryLine(4f, "Ahí estaban. Siempre estuvieron ahí.", MemoryVoice.Conciencia),
                },
            },
            new MemoryBeat
            {
                name = "La voz",
                staging = MemoryStaging.DePaso,
                scene = todos,
                seconds = 11f,
                passByOffset = new Vector3(0f, 0f, 12f),
                riseFrom = -10f,
                riseTo = 4f,
                lines = new[]
                {
                    new MemoryLine(1.2f, "Sabemos que aún no quieres irte.", MemoryVoice.Recuerdo, 4f), // la familia, con la voz de la madre
                    new MemoryLine(6f, "Una voz tranquila permanece contigo: todavía quieres volver a abrir los ojos.", MemoryVoice.Conciencia),
                },
            },
        };

        // Los recuerdos son decorado: ningún collider (la caída no debe chocar con nada).
        foreach (Collider collider in root.GetComponentsInChildren<Collider>(true))
        {
            Object.DestroyImmediate(collider);
        }

        FallMemoryCinematic cinematic = root.AddComponent<FallMemoryCinematic>();
        cinematic.Setup(beats, null);

        // Luz de la caída: clara y cálida, muy por encima del atardecer del edificio (los recuerdos deben verse bien).
        CutAtmosphere fallLight = root.AddComponent<CutAtmosphere>();
        fallLight.Setup(new Color(0.9f, 0.85f, 0.8f), new Color(0.75f, 0.7f, 0.66f), new Color(0.5f, 0.46f, 0.42f),
            new Color(0.93f, 0.9f, 0.86f), 0.003f, 1.7f);
        cinematic.SetAtmosphere(fallLight);
        return cinematic;
    }

    // ================================================================== 1. La ciudad deja de mirar (de paso)

    // Edificios de la ciudad (nivel 6) con cuatro reflectores delante que miran hacia Adán y se apagan uno a uno.
    private static Transform BuildMemoryCity(Transform parent, CityMaterials city)
    {
        Transform root = CreateMemoryRoot(parent, "Recuerdo - La ciudad deja de mirar", Vector3.zero);
        CreateRealBlock("Acera", root, new Vector3(0f, -0.15f, 2f), new Vector3(16f, 0.3f, 9f), city.Sidewalk, false);

        float[,] towers = { { -5.5f, 5f, 3.5f, 9f }, { -1.5f, 6.5f, 3f, 12f }, { 2.5f, 5.5f, 3.5f, 8f }, { 6f, 6f, 3f, 10.5f } };
        for (int i = 0; i < towers.GetLength(0); i++)
        {
            float x = towers[i, 0], z = towers[i, 1], w = towers[i, 2], h = towers[i, 3];
            CreateRealBlock("Edificio " + (i + 1), root, new Vector3(x, h / 2f, z), new Vector3(w, h, w), i % 2 == 0 ? city.Facade : city.FacadeWarm, false);
            for (int floor = 1; floor * 2.2f < h - 0.8f; floor++)
            {
                for (int col = -1; col <= 1; col += 2)
                {
                    NoShadow(CreateVisualPart("Ventana", root, PrimitiveType.Cube, new Vector3(x + col * w * 0.22f, floor * 2.2f, z - w / 2f - 0.02f), new Vector3(0.7f, 0.9f, 0.05f), Vector3.zero, city.WindowLit));
                }
            }
        }

        var lights = new Light[4];
        var beams = new Renderer[4];
        for (int i = 0; i < 4; i++)
        {
            float x = -4.5f + i * 3f;
            CreateRealBlock("Poste del reflector " + (i + 1), root, new Vector3(x, 1.6f, 0.5f), new Vector3(0.18f, 3.2f, 0.18f), city.Steel, false);
            // La cabeza mira hacia -Z (hacia Adán) y un poco hacia abajo; el haz cuelga de ella.
            Transform head = CreatePivot("Cabeza del reflector " + (i + 1), root, new Vector3(x, 3.3f, 0.5f));
            head.localRotation = Quaternion.Euler(18f, 180f + (i - 1.5f) * 9f, 0f);
            NoShadow(CreateVisualPart("Carcasa", head, PrimitiveType.Cube, Vector3.zero, new Vector3(0.55f, 0.45f, 0.6f), Vector3.zero, city.Steel));
            NoShadow(CreateVisualPart("Lente", head, PrimitiveType.Cylinder, new Vector3(0f, 0f, 0.31f), new Vector3(0.42f, 0.02f, 0.42f), new Vector3(90f, 0f, 0f), city.WindowLit));
            GameObject beam = CreateVisualPart("Haz", head, PrimitiveType.Cylinder, new Vector3(0f, 0f, 4.3f), new Vector3(0.9f, 4f, 0.9f), new Vector3(90f, 0f, 0f), city.Beam);
            NoShadow(beam);
            beams[i] = beam.GetComponent<Renderer>();

            GameObject spotObject = new GameObject("Foco");
            spotObject.transform.SetParent(head, false);
            spotObject.transform.localPosition = new Vector3(0f, 0f, 0.35f);
            Light spot = spotObject.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.color = new Color(1f, 0.95f, 0.82f);
            spot.range = 20f;
            spot.spotAngle = 32f;
            spot.intensity = 6f;
            spot.shadows = LightShadows.None;
            lights[i] = spot;
        }

        CreateZoneLight(root, new Vector3(0f, 6f, -3f), new Color(1f, 0.9f, 0.75f), 22f, 2.5f);
        root.gameObject.AddComponent<LightsSwitchOff>().Setup(lights, beams);
        AddMemoryFade(root, 0.12f, 0.15f);
        return root;
    }

    // ================================================================== 2. La madre (corte, abrazo)

    // Habitación en penumbra con una vela. La madre abre los brazos; al pulsar, Adán entra y se abrazan; después ella
    // se deshace en luz. De perfil a la cámara: ella mira a la derecha, por donde llega él.
    private static Transform BuildMemoryMother(Transform parent, Materials materials, RealMaterials real)
    {
        Vector3 o = CorteMadrePosition;
        Transform root = CreateMemoryRoot(parent, "Recuerdo - La madre", o);

        // Caja de la habitación abierta hacia la cámara (-Z): suelo, techo, fondo y laterales.
        CreateRealBlock("Suelo", root, o + new Vector3(0f, -0.1f, 0f), new Vector3(7f, 0.2f, 7f), real.DarkPlanks, false);
        CreateRealBlock("Techo", root, o + new Vector3(0f, 3.3f, 0f), new Vector3(7f, 0.2f, 7f), real.DarkPlanks, false);
        CreateRealBlock("Pared del fondo", root, o + new Vector3(0f, 1.6f, 3.4f), new Vector3(7f, 3.4f, 0.2f), real.Plaster, false);
        CreateRealBlock("Pared izquierda", root, o + new Vector3(-3.4f, 1.6f, 0f), new Vector3(0.2f, 3.4f, 7f), real.Plaster, false);
        CreateRealBlock("Pared derecha", root, o + new Vector3(3.4f, 1.6f, 0f), new Vector3(0.2f, 3.4f, 7f), real.Plaster, false);

        // Ventana con luz de luna al fondo; la cama y la mesa a la izquierda (el camino de Adán, a la derecha, libre).
        Material moonlight = GetOrCreateMaterial("RecuerdoLuzLuna", new Color(0.55f, 0.62f, 0.85f), new Color(0.5f, 0.6f, 0.95f), 1.2f, 0.2f);
        NoShadow(CreateVisualPart("Ventana", root, PrimitiveType.Cube, new Vector3(1.6f, 1.9f, 3.28f), new Vector3(1.1f, 1.2f, 0.04f), Vector3.zero, moonlight));
        CreateRealBlock("Marco de la ventana", root, o + new Vector3(1.6f, 1.9f, 3.25f), new Vector3(0.08f, 1.25f, 0.06f), real.DarkPlanks, false);
        CreateRealBlock("Cama", root, o + new Vector3(-2.2f, 0.3f, 2.2f), new Vector3(1.6f, 0.6f, 2.2f), real.Planks, false);
        CreateRealBlock("Manta", root, o + new Vector3(-2.2f, 0.65f, 2.0f), new Vector3(1.5f, 0.12f, 1.7f), real.Cloth, false);

        CreateRealBlock("Mesa", root, o + new Vector3(-2.5f, 0.4f, 0.2f), new Vector3(0.9f, 0.8f, 0.8f), real.Planks, false);
        NoShadow(CreateVisualPart("Vela", root, PrimitiveType.Cylinder, new Vector3(-2.5f, 0.95f, 0.2f), new Vector3(0.1f, 0.15f, 0.1f), Vector3.zero, real.Plaster));
        NoShadow(CreateVisualPart("Llama", root, PrimitiveType.Sphere, new Vector3(-2.5f, 1.16f, 0.2f), new Vector3(0.06f, 0.1f, 0.06f), Vector3.zero, real.Flame));
        GameObject candleObject = new GameObject("Luz de la vela");
        candleObject.transform.SetParent(root, false);
        candleObject.transform.localPosition = new Vector3(-2.4f, 1.25f, 0.1f);
        Light candle = candleObject.AddComponent<Light>();
        candle.type = LightType.Point;
        candle.color = new Color(1f, 0.62f, 0.3f);
        candle.range = 9f;
        candle.intensity = 4.5f;
        candle.shadows = LightShadows.Soft;
        candleObject.AddComponent<CandleFlicker>();

        // La madre, de perfil, mirando hacia la derecha (+X), por donde entrará Adán.
        Transform mother = CreateMemoryFigure(root, "Madre", new Vector3(-0.35f, 0f, 0.8f), 1.65f, memoryWarm, memoryHand, false);
        mother.localRotation = Quaternion.Euler(0f, -90f, 0f);
        CreateMemoryLabel(mother, "Mamá", 1.95f, 2.2f);

        // Adán: empieza fuera de cuadro a la derecha, mirando hacia ella (-X).
        Transform adan = CreateMemoryFigure(root, "Adan", new Vector3(3.5f, 0f, 0.8f), 1.75f, memoryAdan, memoryHand, false);
        adan.localRotation = Quaternion.Euler(0f, 90f, 0f);

        CreateMotes("Luz de la madre", root, o + new Vector3(-0.35f, 1.2f, 0.8f), new Vector3(0.8f, 1.6f, 0.8f), materials.Star, new Color(1.6f, 1.25f, 0.8f, 0.8f), 160, 70f, 0.06f, 0.35f);
        ParticleSystem motes = root.Find("Luz de la madre").GetComponent<ParticleSystem>();
        ParticleSystem.MainModule motesMain = motes.main;
        motesMain.playOnAwake = false;

        GameObject glowObject = new GameObject("Resplandor de la madre");
        glowObject.transform.SetParent(root, false);
        glowObject.transform.localPosition = new Vector3(-0.2f, 1.3f, 0.5f);
        Light glow = glowObject.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.8f, 0.55f);
        glow.range = 8f;
        glow.intensity = 0f;
        glow.shadows = LightShadows.None;

        GameObject fillObject = new GameObject("Luz de relleno");
        fillObject.transform.SetParent(root, false);
        fillObject.transform.localPosition = new Vector3(0.6f, 2.4f, -1.6f);
        Light fill = fillObject.AddComponent<Light>();
        fill.type = LightType.Point;
        fill.color = new Color(1f, 0.82f, 0.62f);
        fill.range = 8f;
        fill.intensity = 1.8f;
        fill.shadows = LightShadows.None;

        // El abrazo primero (EmbraceVignette) y, un poco después, la madre se hace luz (DissolveIntoLight).
        root.gameObject.AddComponent<EmbraceVignette>().Setup(adan, new Vector3(0.2f, 0f, 0.8f),
            adan.Find("Hombro izquierdo"), adan.Find("Hombro derecho"), mother.Find("Hombro izquierdo"), mother.Find("Hombro derecho"));
        DissolveIntoLight dissolve = root.gameObject.AddComponent<DissolveIntoLight>();
        dissolve.Setup(mother, motes, glow);
        SerializedObject dissolveSerialized = new SerializedObject(dissolve);
        Property(dissolveSerialized, "delay").floatValue = 0.32f; // que se vea el abrazo antes de que ella se vaya
        dissolveSerialized.ApplyModifiedPropertiesWithoutUndo();
        root.gameObject.AddComponent<CutAtmosphere>().Setup(
            new Color(0.26f, 0.21f, 0.18f), new Color(0.18f, 0.14f, 0.12f), new Color(0.07f, 0.06f, 0.05f),
            new Color(0.1f, 0.08f, 0.07f), 0.004f, 0f);
        return root;
    }

    // ================================================================== 3. El padre se va (de paso)

    // Camino de tierra en el bosque (nivel 5): el padre se aleja de espaldas; los lobos se sientan y se hacen luciérnagas.
    private static Transform BuildMemoryFather(Transform parent, Materials materials, RealMaterials real)
    {
        Transform root = CreateMemoryRoot(parent, "Recuerdo - El padre se va", Vector3.zero);
        CreateRealBlock("Hierba", root, new Vector3(0f, -0.15f, 6f), new Vector3(14f, 0.3f, 16f), real.Grass, false);
        CreateRealBlock("Camino", root, new Vector3(0f, 0.02f, 6f), new Vector3(2f, 0.05f, 16f), real.Dirt, false);
        float[,] trunks = { { -5f, 4f, 5f }, { -4f, 10f, 6.5f }, { 4.6f, 7f, 5.5f }, { 5.5f, 12f, 7f }, { -2.8f, 13f, 6f } };
        for (int i = 0; i < trunks.GetLength(0); i++)
        {
            float h = trunks[i, 2];
            CreateVisualPart("Tronco seco " + (i + 1), root, PrimitiveType.Cylinder, new Vector3(trunks[i, 0], h / 2f, trunks[i, 1]), new Vector3(0.35f, h / 2f, 0.35f), new Vector3(0f, 0f, (i % 2 == 0 ? 4f : -5f)), real.Bark);
        }

        // El padre, de espaldas a la cámara: una sombra alta que se va por el camino. Lleva su nombre encima.
        Transform father = CreatePivot("Padre", root, new Vector3(0f, 0f, 2f));
        father.localRotation = Quaternion.Euler(0f, 180f, 0f);
        CreateMemoryFigure(father, "Silueta", Vector3.zero, 1.95f, real.Shadow, real.ShadowEye, false);
        CreateMemoryLabel(father, "Padre", 2.6f, 7f);

        float[,] wolves = { { -2.8f, 1.5f, 25f }, { 3f, 2.5f, -35f }, { -1.6f, 5f, 160f } };
        var wolfBodies = new Transform[wolves.GetLength(0)];
        for (int i = 0; i < wolfBodies.Length; i++)
        {
            Transform wolf = CreatePivot("Lobo " + (i + 1), root, new Vector3(wolves[i, 0], 0f, wolves[i, 1]));
            wolf.localRotation = Quaternion.Euler(0f, 180f + wolves[i, 2], 0f);
            CreateWolfBody(wolf, real.Shadow, real.ShadowEye);
            wolfBodies[i] = wolf;
        }

        CreateMotes("Luciernagas", root, new Vector3(0f, 1f, 3f), new Vector3(8f, 1.6f, 6f), materials.Star, new Color(1.4f, 1.5f, 0.6f, 0.9f), 120, 40f, 0.09f, 0.15f);
        ParticleSystem fireflies = root.Find("Luciernagas").GetComponent<ParticleSystem>();
        ParticleSystem.MainModule firefliesMain = fireflies.main;
        firefliesMain.playOnAwake = false;
        firefliesMain.simulationSpace = ParticleSystemSimulationSpace.Local; // viajan con el recuerdo

        CreateZoneLight(root, new Vector3(0f, 5f, -2f), new Color(1f, 0.88f, 0.7f), 22f, 3f);
        CreateZoneLight(root, new Vector3(0f, 4f, 10f), new Color(0.85f, 0.9f, 1f), 16f, 2f);
        root.gameObject.AddComponent<FatherLeaves>().Setup(father, new Vector3(0f, 0f, 13f), wolfBodies, fireflies);
        AddMemoryFade(root, 0.12f, 0.15f);
        return root;
    }

    // ================================================================== 4. Los hermanos (corte, soltar la leña)

    // La casa humilde junto al río (nivel 4), de día. Adán niño carga leña; sus cuatro hermanos llegan corriendo y lo
    // rodean. Al pulsar, lanza la leña por el aire y todos juegan.
    private static Transform BuildMemorySiblings(Transform parent, RealMaterials real)
    {
        Vector3 o = CorteHermanosPosition;
        Transform root = CreateMemoryRoot(parent, "Recuerdo - Los hermanos", o);
        CreateRealBlock("Prado", root, o + new Vector3(0f, -0.15f, 4f), new Vector3(30f, 0.3f, 24f), real.Grass, false);
        CreateWaterSheet(root, "Rio", o + new Vector3(0f, 0.03f, 6.5f), new Vector2(30f, 2.6f), new Vector2(0.15f, 0f), real);
        CreateHouse(root, "Casa del campo", o + new Vector3(4.5f, 0f, 10.5f), 4f, 3.2f, 2.5f, 1, false, real, new System.Random(4));
        CreateRealBlock("Tablon del puente", root, o + new Vector3(-3.5f, 0.12f, 6.5f), new Vector3(1.1f, 0.12f, 3f), real.Planks, false);

        // Adán niño en el centro, con el haz de leña en brazos.
        Transform child = CreateMemoryFigure(root, "Adan nino", new Vector3(0f, 0f, 0.6f), 1.15f, memoryChild, memoryHand, false);
        Transform firewood = CreatePivot("Lena", root, new Vector3(0f, 0.72f, 0.3f));
        for (int i = 0; i < 3; i++)
        {
            CreateVisualPart("Tronco " + (i + 1), firewood, PrimitiveType.Cylinder, new Vector3(0f, (i % 2) * 0.1f, (i - 1) * 0.09f), new Vector3(0.09f, 0.34f, 0.09f), new Vector3(0f, 0f, 90f), real.Bark);
        }

        // Los cuatro hermanos empiezan lejos, a los lados, y llegan corriendo a su alrededor.
        Vector3[] starts = { new Vector3(-5.5f, 0f, 2.5f), new Vector3(5.2f, 0f, 1.8f), new Vector3(-4.6f, 0f, 5f), new Vector3(4.8f, 0f, 4.8f) };
        Vector3[] targets = { new Vector3(-1.1f, 0f, 1.1f), new Vector3(1.15f, 0f, 0.9f), new Vector3(-0.55f, 0f, 2f), new Vector3(0.7f, 0f, 2.1f) };
        string[] names = { "Hermano 1", "Hermana 2", "Hermano 3", "Hermana 4" };
        float[] heights = { 1.35f, 1.25f, 1f, 0.85f };
        var siblings = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            siblings[i] = CreateMemoryFigure(root, names[i], starts[i], heights[i], memoryWarm, memoryHand, false);
        }

        CreateZoneLight(root, o + new Vector3(0f, 4f, -2f), new Color(1f, 0.9f, 0.7f), 18f, 2.5f);

        root.gameObject.AddComponent<SiblingsPlay>().Setup(child, firewood, new Vector3(1.9f, 0.1f, 0.7f), siblings, targets);
        root.gameObject.AddComponent<CutAtmosphere>().Setup(
            new Color(0.75f, 0.8f, 0.9f), new Color(0.6f, 0.62f, 0.6f), new Color(0.35f, 0.33f, 0.3f),
            new Color(0.78f, 0.84f, 0.9f), 0.006f, 1.3f);
        return root;
    }

    // ================================================================== 5. Las estrellas (corte)

    // De noche junto al río: Adán niño, de espaldas, mira cómo el cielo se llena de estrellas y sale la luna.
    private static Transform BuildMemoryStars(Transform parent, Materials materials, RealMaterials real)
    {
        Vector3 o = CorteEstrellasPosition;
        Transform root = CreateMemoryRoot(parent, "Recuerdo - Las estrellas", o);

        // Cúpula de cielo nocturno (sin luz propia del sol: material Unlit visto por dentro).
        Material night = GetOrCreateUnlitMaterial("RecuerdoCieloNoche", new Color(0.04f, 0.06f, 0.14f), true);
        NoShadow(CreateVisualPart("Cielo nocturno", root, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 150f, Vector3.zero, night));

        CreateRealBlock("Orilla", root, o + new Vector3(0f, -0.15f, 0f), new Vector3(60f, 0.3f, 20f), real.Grass, false);
        CreateWaterSheet(root, "Rio de noche", o + new Vector3(0f, 0.02f, 13f), new Vector2(80f, 6f), new Vector2(0.08f, 0f), real);
        CreateRealBlock("Orilla lejana", root, o + new Vector3(0f, -0.15f, 26f), new Vector3(80f, 0.3f, 20f), real.Grass, false);
        float[] reeds = { -5f, -3.4f, 2.8f, 4.1f, 6f };
        for (int i = 0; i < reeds.Length; i++)
        {
            NoShadow(CreateVisualPart("Junco " + (i + 1), root, PrimitiveType.Cylinder, new Vector3(reeds[i], 0.45f, 9.6f), new Vector3(0.04f, 0.45f, 0.04f), new Vector3(0f, 0f, (i - 2) * 4f), real.Shadow));
        }

        // Adán niño, de espaldas, mirando el cielo.
        Transform child = CreatePivot("Adan nino mirando el cielo", root, new Vector3(-0.8f, 0f, -2.5f));
        child.localRotation = Quaternion.Euler(0f, 180f, 0f);
        CreateMemoryFigure(child, "Silueta", Vector3.zero, 1.15f, memoryChild, memoryHand, false);

        // Estrellas que se encienden una a una: inmóviles, de vida muy larga.
        GameObject starsObject = new GameObject("Estrellas del recuerdo");
        starsObject.transform.SetParent(root, false);
        starsObject.transform.localPosition = new Vector3(0f, 0f, 10f);
        ParticleSystem stars = starsObject.AddComponent<ParticleSystem>();
        stars.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = stars.main;
        main.loop = true;
        main.duration = 6f;
        main.playOnAwake = false;
        main.startLifetime = 100000f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.7f);
        main.maxParticles = 600;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1.6f, 1.6f, 2.2f), new Color(2.4f, 2.1f, 1.6f));
        ParticleSystem.EmissionModule emission = stars.emission;
        emission.rateOverTime = 110f;
        ParticleSystem.ShapeModule shape = stars.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 60f;
        shape.radiusThickness = 0f;
        ParticleSystemRenderer starRenderer = starsObject.GetComponent<ParticleSystemRenderer>();
        starRenderer.sharedMaterial = materials.Star;
        starRenderer.renderMode = ParticleSystemRenderMode.Billboard;

        // La luna y su reflejo en el agua.
        Material moonMaterial = GetOrCreateMaterial("RecuerdoLuna", new Color(0.92f, 0.94f, 1f), new Color(0.85f, 0.9f, 1f), 2.6f, 0.2f);
        GameObject moon = CreateVisualPart("Luna", root, PrimitiveType.Sphere, new Vector3(9f, 5f, 46f), Vector3.one * 4f, Vector3.zero, moonMaterial);
        NoShadow(moon);
        GameObject reflection = CreateVisualPart("Reflejo de la luna", root, PrimitiveType.Sphere, new Vector3(9f, 0.09f, 13f), new Vector3(1.4f, 0.02f, 5f), Vector3.zero, moonMaterial);
        NoShadow(reflection);
        CreateZoneLight(root, o + new Vector3(4f, 9f, 8f), new Color(0.65f, 0.75f, 1f), 40f, 3.2f);
        CreateZoneLight(root, o + new Vector3(-0.8f, 2.5f, -4.5f), new Color(1f, 0.85f, 0.65f), 7f, 1.6f);

        CreateMotes("Luciernagas del rio", root, o + new Vector3(0f, 0.8f, 6f), new Vector3(14f, 1.2f, 6f), materials.Star, new Color(1.4f, 1.5f, 0.6f, 0.8f), 80, 18f, 0.07f, 0.1f);

        root.gameObject.AddComponent<StarsReveal>().Setup(stars, moon.transform, new Vector3(9f, 17f, 46f), reflection.transform);
        root.gameObject.AddComponent<CutAtmosphere>().Setup(
            new Color(0.22f, 0.27f, 0.45f), new Color(0.15f, 0.18f, 0.32f), new Color(0.06f, 0.07f, 0.11f),
            new Color(0.05f, 0.07f, 0.15f), 0.003f, 0f);
        return root;
    }

    // ================================================================== 6. La voz (de paso, muy cerca)

    // La madre y los cuatro hermanos, de luz, junto a Adán mientras le susurran "Aún no quieres irte…".
    private static Transform BuildMemoryEveryone(Transform parent)
    {
        Transform root = CreateMemoryRoot(parent, "Recuerdo - Todos te esperan", Vector3.zero);
        CreateMemoryFigure(root, "Madre", new Vector3(0f, 0f, 0f), 1.65f, memoryWarm, memoryHand, false);
        float[,] siblings = { { -1.4f, 0.4f, 1.35f }, { 1.3f, 0.3f, 1.25f }, { -2.6f, 0.9f, 1f }, { 2.5f, 0.8f, 0.85f } };
        for (int i = 0; i < siblings.GetLength(0); i++)
        {
            CreateMemoryFigure(root, "Hermano " + (i + 1), new Vector3(siblings[i, 0], 0f, siblings[i, 1]), siblings[i, 2], memoryWarm, memoryHand, false);
        }

        CreateZoneLight(root, new Vector3(0f, 3f, -2f), new Color(1f, 0.87f, 0.68f), 12f, 3f);
        AddMemoryFade(root, 0.3f, 0.3f);
        return root;
    }

    // ================================================================== Cámara de caída e interfaz

    // Se llama cuando ya existen Kael y el HUD: cámara de caída e interfaz de la cinemática.
    private static void WireFallMemories(GameObject canvas)
    {
        FallMemoryCinematic cinematic = Object.FindFirstObjectByType<FallMemoryCinematic>();
        PlayerController kael = Object.FindFirstObjectByType<PlayerController>();
        if (cinematic == null || kael == null || canvas == null)
        {
            return;
        }

        // Cámara de caída: detrás y un poco por encima de Adán, mirando hacia donde suben los recuerdos (norte).
        Transform target = kael.transform.Find("CameraTarget");
        GameObject cameraObject = new GameObject("Camara Caida");
        cameraObject.transform.SetParent(cinematic.transform, false);
        CinemachineCamera fallCamera = cameraObject.AddComponent<CinemachineCamera>();
        fallCamera.Follow = target;
        fallCamera.LookAt = target;
        fallCamera.Priority = 0;
        fallCamera.Lens.FieldOfView = 62f;
        fallCamera.Lens.NearClipPlane = 0.1f;
        fallCamera.Lens.FarClipPlane = 600f;
        CinemachineFollow follow = cameraObject.AddComponent<CinemachineFollow>();
        follow.FollowOffset = new Vector3(0f, 3f, -9f);
        TrackerSettings tracker = follow.TrackerSettings;
        tracker.BindingMode = BindingMode.WorldSpace;
        tracker.PositionDamping = Vector3.zero;
        follow.TrackerSettings = tracker;
        cameraObject.AddComponent<CinemachineHardLookAt>();

        cinematic.Setup(ReadBeats(cinematic), fallCamera);
        cinematic.SetFallMusic(LoadMusic(FallMusicFile)); // la música del final entra al empezar la caída

        TMP_FontAsset font = TMP_Settings.defaultFontAsset;

        // Destello blanco de los cortes (a pantalla completa, sin bloquear clics).
        GameObject flashObject = new GameObject("Destello recuerdo", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
        flashObject.transform.SetParent(canvas.transform, false);
        SetRect(flashObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Image flashImage = flashObject.GetComponent<Image>();
        flashImage.color = new Color(1f, 0.99f, 0.96f, 1f);
        flashImage.raycastTarget = false;
        CanvasGroup flashGroup = flashObject.GetComponent<CanvasGroup>();
        flashGroup.alpha = 0f;
        flashGroup.blocksRaycasts = false;

        // Subtítulos de los recuerdos (madre, hermanos): cursiva cálida, por encima del mensaje del HUD.
        GameObject subtitleObject = new GameObject("Subtitulos recuerdo", typeof(RectTransform), typeof(CanvasGroup));
        subtitleObject.transform.SetParent(canvas.transform, false);
        SetRect(subtitleObject.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 250f), new Vector2(1500f, 120f));
        CanvasGroup subtitleGroup = subtitleObject.GetComponent<CanvasGroup>();
        subtitleGroup.alpha = 0f;
        subtitleGroup.blocksRaycasts = false;
        TextMeshProUGUI subtitle = CreateText("Texto", subtitleObject.transform, font, 44f, TextAlignmentOptions.Center);
        SetRect(subtitle.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        subtitle.fontStyle = FontStyles.Italic;
        subtitle.color = new Color(1f, 0.86f, 0.62f);
        subtitle.text = "";
        subtitle.gameObject.AddComponent<SubtitleBackdrop>();

        // Aviso de "tomar la mano", algo por debajo del centro.
        GameObject promptObject = new GameObject("Aviso mano", typeof(RectTransform), typeof(CanvasGroup));
        promptObject.transform.SetParent(canvas.transform, false);
        SetRect(promptObject.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -170f), new Vector2(1400f, 90f));
        CanvasGroup promptGroup = promptObject.GetComponent<CanvasGroup>();
        promptGroup.alpha = 0f;
        promptGroup.blocksRaycasts = false;
        TextMeshProUGUI prompt = CreateText("Texto", promptObject.transform, font, 40f, TextAlignmentOptions.Center);
        SetRect(prompt.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        prompt.color = Color.white;
        prompt.text = InputPrompts.Display(HandPromptMadre, false);
        prompt.gameObject.AddComponent<SubtitleBackdrop>();

        // Durante la cinemática se ocultan los contadores y las vidas: solo quedan Adán y sus recuerdos.
        var hudToHide = new System.Collections.Generic.List<GameObject>();
        foreach (string partName in new[] { "Contador", "Intentos", "Vidas" })
        {
            Transform part = canvas.transform.Find(partName);
            if (part != null)
            {
                hudToHide.Add(part.gameObject);
            }
        }

        cinematic.SetupInterface(flashGroup, subtitleGroup, subtitle, promptGroup, prompt, hudToHide.ToArray());
    }

    // ================================================================== Utilidades

    private static MemoryBeat[] ReadBeats(FallMemoryCinematic cinematic)
    {
        MemoryBeat[] beats = new MemoryBeat[cinematic.BeatCount];
        for (int i = 0; i < beats.Length; i++)
        {
            beats[i] = cinematic.GetBeat(i);
        }
        return beats;
    }

    private static Transform CreateMemoryRoot(Transform parent, string name, Vector3 position)
    {
        Transform root = new GameObject(name).transform;
        root.SetParent(parent, false);
        root.position = position;
        return root;
    }

    private static void AddMemoryFade(Transform root, float fadeIn, float fadeOut)
    {
        root.gameObject.AddComponent<MemoryFade>().Setup(fadeIn, fadeOut, false);
    }

    // Cámara fija de un corte, hermana de la escena del recuerdo (position y lookAt relativos a la escena).
    private static CinemachineCamera CreateCutCamera(Transform memory, string name, Vector3 position, Vector3 lookAt, float fieldOfView)
    {
        GameObject cameraObject = new GameObject(name);
        cameraObject.transform.SetParent(memory.parent, false);
        Vector3 worldPosition = memory.position + position;
        cameraObject.transform.SetPositionAndRotation(worldPosition, Quaternion.LookRotation(memory.position + lookAt - worldPosition, Vector3.up));
        CinemachineCamera camera = cameraObject.AddComponent<CinemachineCamera>();
        camera.Priority = 0;
        camera.Lens.FieldOfView = fieldOfView;
        camera.Lens.NearClipPlane = 0.05f;
        camera.Lens.FarClipPlane = 600f;
        return camera;
    }

    // Material Unlit (no le afecta el sol). "bothSides" lo dibuja también por dentro: para cúpulas de cielo.
    private static Material GetOrCreateUnlitMaterial(string name, Color color, bool bothSides)
    {
        string path = MaterialsFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                throw new System.Exception("No se encontró el shader 'Universal Render Pipeline/Unlit'. ¿Está instalado URP?");
            }

            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor("_BaseColor", color);
        material.SetFloat("_Cull", bothSides ? 0f : 2f); // 0 = ambas caras, 2 = solo la de fuera
        EditorUtility.SetDirty(material);
        return material;
    }

    // Figura de luz de un recuerdo (madre, hermano...) que mira hacia la cámara (-Z). Los dos brazos cuelgan de un
    // hombro que gira ("Hombro izquierdo" / "Hombro derecho"): así se pueden animar el abrazo o el brazo tendido.
    // Con "reaches", el brazo derecho lleva una mano de luz y se tiende hacia la cámara (FigureReach).
    private static Transform CreateMemoryFigure(Transform parent, string name, Vector3 localPosition, float height, Material body, Material glow, bool reaches)
    {
        Transform root = CreatePivot(name, parent, localPosition);
        float s = height / 1.7f;
        NoShadow(CreateVisualPart("Piernas", root, PrimitiveType.Capsule, new Vector3(0f, 0.45f, 0f) * s, new Vector3(0.36f, 0.45f, 0.28f) * s, Vector3.zero, body));
        NoShadow(CreateVisualPart("Torso", root, PrimitiveType.Capsule, new Vector3(0f, 1.1f, 0f) * s, new Vector3(0.44f, 0.42f, 0.3f) * s, Vector3.zero, body));
        NoShadow(CreateVisualPart("Cabeza", root, PrimitiveType.Sphere, new Vector3(0f, 1.6f, 0f) * s, Vector3.one * 0.3f * s, Vector3.zero, body));

        Transform left = CreatePivot("Hombro izquierdo", root, new Vector3(-0.3f, 1.4f, 0f) * s);
        NoShadow(CreateVisualPart("Brazo izquierdo", left, PrimitiveType.Capsule, new Vector3(0f, -0.33f, 0f) * s, new Vector3(0.11f, 0.33f, 0.11f) * s, Vector3.zero, body));
        left.localRotation = Quaternion.Euler(0f, 0f, -6f);
        Transform shoulder = CreatePivot("Hombro derecho", root, new Vector3(0.3f, 1.4f, 0f) * s);
        NoShadow(CreateVisualPart("Brazo derecho", shoulder, PrimitiveType.Capsule, new Vector3(0f, -0.33f, 0f) * s, new Vector3(0.11f, 0.33f, 0.11f) * s, Vector3.zero, body));
        if (!reaches)
        {
            shoulder.localRotation = Quaternion.Euler(0f, 0f, 6f);
            return root;
        }

        NoShadow(CreateVisualPart("Mano", shoulder, PrimitiveType.Sphere, new Vector3(0f, -0.68f, 0f) * s, Vector3.one * 0.13f * s, Vector3.zero, glow));
        GameObject lightObject = new GameObject("Luz de la mano");
        lightObject.transform.SetParent(shoulder, false);
        lightObject.transform.localPosition = new Vector3(0f, -0.72f, 0f) * s;
        Light handLight = lightObject.AddComponent<Light>();
        handLight.type = LightType.Point;
        handLight.color = new Color(1f, 0.82f, 0.55f);
        handLight.range = 3f;
        handLight.intensity = 1.5f;
        handLight.shadows = LightShadows.None;

        // Girar +X lleva el brazo, que cuelga hacia -Y, a apuntar hacia -Z: hacia la cámara, hacia Adán.
        root.gameObject.AddComponent<FigureReach>().Setup(shoulder, new Vector3(75f, 0f, 0f), handLight);
        return root;
    }

    // Nombre sobre la cabeza de una figura ("Mamá", "Padre"): texto blanco sobre una placa oscura, siempre de cara a
    // la cámara (MemoryLabel). "size" es el tamaño de letra de TextMeshPro (10 ≈ 1 m de alto).
    private static void CreateMemoryLabel(Transform figure, string text, float height, float size)
    {
        GameObject labelObject = new GameObject("Etiqueta " + text);
        labelObject.transform.SetParent(figure, false);
        labelObject.transform.localPosition = new Vector3(0f, height, 0f);
        TextMeshPro label = labelObject.AddComponent<TextMeshPro>();
        label.font = TMP_Settings.defaultFontAsset;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.color = new Color(1f, 0.97f, 0.92f);
        label.text = text;
        float lineHeight = size * 0.13f;
        float width = text.Length * size * 0.065f + size * 0.06f;
        label.rectTransform.sizeDelta = new Vector2(width * 1.4f, lineHeight * 1.4f);

        // Placa detrás del texto (el texto mira a -Z; detrás es +Z).
        GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Quad);
        plate.name = "Placa";
        Object.DestroyImmediate(plate.GetComponent<Collider>());
        plate.transform.SetParent(labelObject.transform, false);
        plate.transform.localPosition = new Vector3(0f, 0f, 0.02f);
        plate.transform.localScale = new Vector3(width + size * 0.04f, lineHeight + size * 0.03f, 1f);
        Renderer plateRenderer = plate.GetComponent<Renderer>();
        plateRenderer.sharedMaterial = labelPlate;
        plateRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        labelObject.AddComponent<MemoryLabel>().Setup(text);
    }
}
