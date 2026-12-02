using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// QUÉ HACE
///   Construye el Kael humano de los niveles 6 y 7: un cuerpo con articulaciones (cadera, rodillas, hombros,
///   codos, cuello), rostro, pelo, ropa y capa. Le añade la animación por script (KaelAnimator), el Pulso de
///   luz (LightPulse), correr y empujar cajas.
///
/// POR QUÉ EXISTE
///   Es el final del arco de materialización: Kael ya no es una figura de luz sino una persona. En el nivel 6
///   su piel aún brilla; en el 7 la luz solo le queda en el pecho. Cada articulación es un objeto vacío
///   ("pivote") y la pieza visible cuelga de él: girar el pivote dobla la articulación.
///
/// CÓMO SE USA
///   Lo llaman los constructores de los niveles 6 y 7 (campo CreateKael del LevelTheme). Mide 1.75 m.
///   Jerarquía: Visual > Cadera > (Muslo > Pantorrilla) x2 y Torso > (Cabeza, Brazo > Antebrazo x2, Capa).
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const float HumanKaelHeight = 1.75f;

    // Niveles 7 y 9: el modelo se ve un 20 % más grande. Solo lo visible: el CharacterController sigue midiendo
    // HumanKaelHeight para no cambiar saltos, puertas ni techos.
    private const float TallAdanVisualHeight = HumanKaelHeight * 1.2f;

    private static Transform CreatePivot(string name, Transform parent, Vector3 localPosition)
    {
        Transform pivot = new GameObject(name).transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = localPosition;
        return pivot;
    }

    // Apariencia semántica por entorno: Bosque (piel con brillo), Pueblo (capucha y zurrón),
    // Ciudad (chaqueta y halo tenue), Hogar (jersey, sin capa ni luz), Patio (pijama, sin capa ni luz).
    // canSprint/speedMultiplier: el pueblo (nivel 7) no deja correr y camina al 60 % para simular el cansancio.
    private static GameObject CreateHumanKaelPrefab(Materials materials, RealMaterials real, string prefabName, PlayerAppearance appearance, bool canSprint = true, float speedMultiplier = 1f)
    {
        bool human = appearance != PlayerAppearance.Bosque;
        bool isCity = appearance == PlayerAppearance.Ciudad;
        bool hasGlowHeart = appearance == PlayerAppearance.Bosque || appearance == PlayerAppearance.Pueblo || appearance == PlayerAppearance.Ciudad;
        bool hasCape = hasGlowHeart;
        Material skin = human ? GetOrCreateMaterial("RealPielHumana", new Color(0.82f, 0.62f, 0.5f), null, 0f, 0.35f) : real.Skin;
        Material tunic = human ? real.ClothDark : real.Cloth;
        Material cloak = human ? GetOrCreateTexturedMaterialCopy("RealCapaVerde", real.Cloth, new Color(0.16f, 0.24f, 0.16f)) : real.ClothDark;
        Material trousers = GetOrCreateTexturedMaterialCopy("RealPantalon", real.Cloth, new Color(0.17f, 0.16f, 0.2f));
        if (appearance == PlayerAppearance.Ciudad)
        {
            tunic = GetOrCreateTexturedMaterialCopy("RealChaqueta", real.Cloth, new Color(0.12f, 0.17f, 0.26f));
            cloak = tunic;
            trousers = GetOrCreateTexturedMaterialCopy("RealVaquero", real.Cloth, new Color(0.2f, 0.25f, 0.34f));
        }
        else if (appearance == PlayerAppearance.Patio)
        {
            // Pijama: acaba de despertar en el patio.
            tunic = GetOrCreateTexturedMaterialCopy("RealPijama", real.Cloth, new Color(0.5f, 0.64f, 0.85f));
            trousers = tunic;
        }
        else if (appearance == PlayerAppearance.Hogar)
        {
            tunic = GetOrCreateTexturedMaterialCopy("RealJersey", real.Cloth, new Color(0.62f, 0.2f, 0.16f));
            trousers = GetOrCreateTexturedMaterialCopy("RealPantalonCasa", real.Cloth, new Color(0.3f, 0.27f, 0.22f));
        }

        GameObject root = new GameObject("Kael");
        root.tag = "Player";

        CharacterController controller = root.AddComponent<CharacterController>();
        controller.height = HumanKaelHeight;
        controller.radius = 0.32f;
        controller.center = new Vector3(0f, HumanKaelHeight / 2f, 0f);
        controller.stepOffset = 0.35f;
        controller.slopeLimit = 50f;
        controller.skinWidth = 0.035f;

        // La raíz no gira (la cámara cuelga de ella); solo gira "Visual".
        Transform visual = CreatePivot("Visual", root.transform, Vector3.zero);

        bool isNivel5YBot = prefabName == "Kael_Nivel5";
        bool isNivel6YBot = prefabName == "Kael_Nivel6";
        bool isNivel7Extranjero = prefabName == "Kael_Nivel7";
        bool isNivel8Nino = prefabName == "Kael_Nivel8";
        bool isNivel9Salto = prefabName == "Kael_Nivel9";
        bool useHumanoidModel = isNivel5YBot || isNivel6YBot || isNivel7Extranjero || isNivel8Nino || isNivel9Salto;

        Animator yBotAnimator = null;

        if (isNivel5YBot || isNivel6YBot)
        {
            Material adanMat = isNivel5YBot ? GetAdanNivel5Material() : GetAdanNivel6Material();
            yBotAnimator = BuildAdanYBotVisual(visual, adanMat, HumanKaelHeight);
        }
        else if (isNivel7Extranjero)
        {
            yBotAnimator = BuildAdanCharacterVisual(visual, "Adan_Extranjero", "Extranjero", TallAdanVisualHeight);
        }
        else if (isNivel8Nino)
        {
            // Misma altura que el adulto: la casa es 8 veces más grande, y los saltos y la cámara ya están medidos así.
            yBotAnimator = BuildAdanCharacterVisual(visual, "Adan_Nino", "N8", HumanKaelHeight);
        }
        else if (isNivel9Salto)
        {
            yBotAnimator = BuildAdanCharacterVisual(visual, "Adan_Salto", "Salto", TallAdanVisualHeight);
        }
        else
        {
        // --- Cadera y piernas ---
        Transform hips = CreatePivot("Cadera", visual, new Vector3(0f, 0.93f, 0f));
        CreateVisualPart("Pelvis", hips, PrimitiveType.Cube, Vector3.zero, new Vector3(0.3f, 0.16f, 0.18f), Vector3.zero, trousers);
        CreateVisualPart("Faldon", hips, PrimitiveType.Cylinder, new Vector3(0f, -0.1f, 0f), new Vector3(0.37f, 0.13f, 0.27f), Vector3.zero, tunic);

        Transform[] thighs = new Transform[2], shins = new Transform[2];
        string[] sides = { "izquierdo", "derecho" };
        string[] sidesFeminine = { "izquierda", "derecha" };
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -0.085f : 0.085f;
            thighs[i] = CreatePivot("Muslo " + sides[i], hips, new Vector3(x, -0.02f, 0f));
            CreateVisualPart("Pierna", thighs[i], PrimitiveType.Capsule, new Vector3(0f, -0.21f, 0f), new Vector3(0.15f, 0.22f, 0.15f), Vector3.zero, trousers);
            shins[i] = CreatePivot("Pantorrilla " + sidesFeminine[i], thighs[i], new Vector3(0f, -0.43f, 0f));
            CreateVisualPart("Bota", shins[i], PrimitiveType.Capsule, new Vector3(0f, -0.2f, 0f), new Vector3(0.13f, 0.21f, 0.13f), Vector3.zero, real.Leather);
            CreateVisualPart("Pie", shins[i], PrimitiveType.Cube, new Vector3(0f, -0.43f, 0.05f), new Vector3(0.11f, 0.08f, 0.24f), Vector3.zero, real.Leather);
        }

        // --- Torso ---
        Transform torso = CreatePivot("Torso", hips, new Vector3(0f, 0.06f, 0f));
        CreateVisualPart("Pecho", torso, PrimitiveType.Capsule, new Vector3(0f, 0.24f, 0f), new Vector3(0.33f, 0.27f, 0.2f), Vector3.zero, tunic);
        CreateVisualPart("Cinturon", torso, PrimitiveType.Cube, new Vector3(0f, 0.02f, 0f), new Vector3(0.35f, 0.06f, 0.23f), Vector3.zero, real.Leather);
        CreateVisualPart("Cuello", torso, PrimitiveType.Cylinder, new Vector3(0f, 0.5f, 0f), new Vector3(0.09f, 0.05f, 0.09f), Vector3.zero, skin);
        // El corazón de luz: lo que queda de la luz inicial. En Hogar y Patio ya no queda.
        if (hasGlowHeart)
        {
            NoShadow(CreateVisualPart("Corazon de luz", torso, PrimitiveType.Sphere, new Vector3(0f, 0.33f, 0.09f), Vector3.one * (human ? 0.07f : 0.1f), Vector3.zero, real.Glow));
        }

        // --- Cabeza ---
        Transform head = CreatePivot("Cabeza", torso, new Vector3(0f, 0.56f, 0f));
        CreateVisualPart("Cara", head, PrimitiveType.Sphere, new Vector3(0f, 0.1f, 0f), new Vector3(0.2f, 0.24f, 0.21f), Vector3.zero, skin);
        CreateVisualPart("Pelo", head, PrimitiveType.Sphere, new Vector3(0f, 0.15f, -0.025f), new Vector3(0.225f, 0.2f, 0.23f), Vector3.zero, real.Hair);
        CreateVisualPart("Flequillo", head, PrimitiveType.Cube, new Vector3(0f, 0.2f, 0.07f), new Vector3(0.17f, 0.05f, 0.07f), new Vector3(20f, 0f, 0f), real.Hair);
        CreateVisualPart("Nariz", head, PrimitiveType.Cube, new Vector3(0f, 0.085f, 0.105f), new Vector3(0.025f, 0.05f, 0.03f), Vector3.zero, skin);
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -0.045f : 0.045f;
            CreateVisualPart("Ojo " + sides[i], head, PrimitiveType.Sphere, new Vector3(x, 0.115f, 0.092f), Vector3.one * 0.036f, Vector3.zero, human ? real.Hair : real.Glow);
            CreateVisualPart("Ceja " + sidesFeminine[i], head, PrimitiveType.Cube, new Vector3(x, 0.15f, 0.097f), new Vector3(0.05f, 0.012f, 0.02f), Vector3.zero, real.Hair);
        }

        if (appearance == PlayerAppearance.Pueblo)
        {
            CreateVisualPart("Capucha", head, PrimitiveType.Sphere, new Vector3(0f, 0.12f, -0.055f), new Vector3(0.27f, 0.3f, 0.27f), Vector3.zero, cloak);
        }

        // --- Brazos ---
        Transform[] arms = new Transform[2], forearms = new Transform[2];
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -0.2f : 0.2f;
            arms[i] = CreatePivot("Brazo " + sides[i], torso, new Vector3(x, 0.42f, 0f));
            CreateVisualPart("Manga", arms[i], PrimitiveType.Capsule, new Vector3(0f, -0.14f, 0f), new Vector3(0.1f, 0.15f, 0.1f), Vector3.zero, tunic);
            forearms[i] = CreatePivot("Antebrazo " + sides[i], arms[i], new Vector3(0f, -0.28f, 0f));
            CreateVisualPart("Antebrazo", forearms[i], PrimitiveType.Capsule, new Vector3(0f, -0.12f, 0f), new Vector3(0.085f, 0.13f, 0.085f), Vector3.zero, skin);
            CreateVisualPart("Mano", forearms[i], PrimitiveType.Sphere, new Vector3(0f, -0.27f, 0f), Vector3.one * 0.09f, Vector3.zero, skin);
        }

        // --- Capa (cuelga de los hombros y se levanta al correr) y zurrón ---
        // Ciudad: en vez de capa, el faldón de la chaqueta (más corto). Hogar/Patio: nada.
        Transform cape = null;
        if (hasCape)
        {
            cape = CreatePivot("Capa", torso, new Vector3(0f, isCity ? 0.1f : 0.46f, -0.11f));
            CreateVisualPart("Tela", cape, PrimitiveType.Cube, new Vector3(0f, isCity ? -0.14f : -0.4f, -0.02f), new Vector3(0.36f, isCity ? 0.3f : 0.8f, 0.03f), Vector3.zero, cloak);
        }

        if (appearance == PlayerAppearance.Ciudad)
        {
            // Halo tenue: un aro de luz fino sobre la cabeza, lo último de luz que queda en la ciudad.
            GameObject halo = new GameObject("Halo");
            halo.transform.SetParent(visual, false);
            halo.transform.localPosition = new Vector3(0f, 1.95f, 0f);
            LineRenderer haloLine = halo.AddComponent<LineRenderer>();
            haloLine.useWorldSpace = false;
            haloLine.loop = true;
            haloLine.widthMultiplier = 0.025f;
            haloLine.sharedMaterial = materials.Trail;
            haloLine.shadowCastingMode = ShadowCastingMode.Off;
            haloLine.startColor = new Color(0.7f, 1f, 1f);
            haloLine.endColor = new Color(0.7f, 1f, 1f);
            haloLine.positionCount = 32;
            for (int i = 0; i < 32; i++)
            {
                float angle = i * Mathf.PI * 2f / 32f;
                haloLine.SetPosition(i, new Vector3(Mathf.Cos(angle) * 0.17f, 0f, Mathf.Sin(angle) * 0.17f));
            }
            CreateVisualPart("Cuello de la chaqueta", torso, PrimitiveType.Cube, new Vector3(0f, 0.46f, -0.02f), new Vector3(0.3f, 0.08f, 0.22f), Vector3.zero, tunic);
        }

        if (appearance == PlayerAppearance.Patio)
        {
            CreateVisualPart("Cuello del pijama", torso, PrimitiveType.Cube, new Vector3(0f, 0.45f, 0.07f), new Vector3(0.22f, 0.06f, 0.08f), new Vector3(-20f, 0f, 0f), real.Cloth);
            for (int i = 0; i < 3; i++)
            {
                CreateVisualPart("Boton", torso, PrimitiveType.Sphere, new Vector3(0f, 0.36f - i * 0.11f, 0.1f), Vector3.one * 0.025f, Vector3.zero, real.Cloth);
            }
        }

        if (appearance == PlayerAppearance.Hogar)
        {
            CreateVisualPart("Cuello del jersey", torso, PrimitiveType.Cylinder, new Vector3(0f, 0.47f, 0f), new Vector3(0.16f, 0.04f, 0.16f), Vector3.zero, tunic);
        }

        if (appearance == PlayerAppearance.Pueblo)
        {
            CreateVisualPart("Zurron", torso, PrimitiveType.Cube, new Vector3(0.2f, 0f, -0.03f), new Vector3(0.1f, 0.2f, 0.18f), Vector3.zero, real.Leather);
            CreateVisualPart("Correa", torso, PrimitiveType.Cube, new Vector3(0f, 0.25f, 0.105f), new Vector3(0.46f, 0.035f, 0.01f), new Vector3(0f, 0f, 35f), real.Leather);
        }

        root.AddComponent<KaelAnimator>().Setup(hips, torso, head, thighs, shins, arms, forearms, cape);
        } // fin rama primitivas (no Y Bot)

        // --- Anillo del Pulso de luz (LineRenderer circular de radio 0.5; LightPulse lo agranda) ---
        GameObject ring = new GameObject("Anillo del Pulso");
        ring.transform.SetParent(root.transform, false);
        ring.transform.localPosition = new Vector3(0f, 0.4f, 0f);
        LineRenderer line = ring.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.widthMultiplier = 0.18f;
        line.sharedMaterial = materials.Trail;
        line.shadowCastingMode = ShadowCastingMode.Off;
        line.receiveShadows = false;
        line.startColor = new Color(0.7f, 1f, 1f);
        line.endColor = new Color(0.7f, 1f, 1f);
        const int points = 48;
        line.positionCount = points;
        for (int i = 0; i < points; i++)
        {
            float angle = i * Mathf.PI * 2f / points;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * 0.5f, 0f, Mathf.Sin(angle) * 0.5f));
        }

        // Marcador de aterrizaje en el suelo (ver GroundMarker).
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "MarcadorSuelo";
        marker.transform.SetParent(root.transform, false);
        marker.GetComponent<Renderer>().sharedMaterial = materials.Marker;
        marker.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        Object.DestroyImmediate(marker.GetComponent<Collider>());
        marker.AddComponent<GroundMarker>();

        // Luz propia: en Nivel 5 acompaña el brillo blanco del Y Bot; en Nivel 6 y Nivel 7 no lleva luz ni halo.
        Light light = null;
        if (!isNivel6YBot && !isNivel7Extranjero)
        {
            GameObject lightObject = new GameObject("Luz");
            lightObject.transform.SetParent(root.transform, false);
            // Niveles 8 y 9: la luz va por encima y detrás; pegada al pecho quemaba en blanco la cara, las manos y la camisa.
            lightObject.transform.localPosition = isNivel8Nino || isNivel9Salto ? new Vector3(0f, isNivel9Salto ? 3.05f : 2.7f, -0.9f) : new Vector3(0f, 1.3f, 0.15f);
            light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = isNivel5YBot ? Color.white : (human ? new Color(0.75f, 0.95f, 1f) : new Color(0.45f, 0.95f, 1f));
            light.range = isNivel5YBot ? 9f : (human ? 11f : 8f);
            light.intensity = isNivel5YBot ? 2.8f : ((isNivel9Salto || appearance == PlayerAppearance.Hogar || appearance == PlayerAppearance.Patio) ? 1.6f : human ? 2.6f : 3.2f);
            light.shadows = LightShadows.None;
        }

        GameObject cameraTarget = new GameObject("CameraTarget");
        cameraTarget.transform.SetParent(root.transform, false);
        cameraTarget.transform.localPosition = new Vector3(0f, 1.9f, 0f);
        cameraTarget.AddComponent<ThirdPersonCamera>();

        PlayerController player = root.AddComponent<PlayerController>();
        SerializedObject serialized = new SerializedObject(player);
        Property(serialized, "visual").objectReferenceValue = visual;
        Property(serialized, "canSprint").boolValue = canSprint;
        Property(serialized, "levelSpeedMultiplier").floatValue = speedMultiplier;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        root.AddComponent<MovingPlatformCarrier>();
        root.AddComponent<PlayerPowerUp>();
        root.AddComponent<CratePusher>();
        AddFootsteps(root);
        if (useHumanoidModel)
        {
            root.AddComponent<PlayerVisualAnimator>().Setup(yBotAnimator);
        }
        root.AddComponent<LightPulse>().Setup(ring.transform, light);

        return SavePrefab(root, prefabName);
    }

    // Copia de un material con textura pero con otro tinte (misma tela en otro color).
    private static Material GetOrCreateTexturedMaterialCopy(string name, Material source, Color tint)
    {
        Material material = GetOrCreateMaterial(name, tint, null, 0f, source.GetFloat("_Smoothness"));
        material.SetTexture("_BaseMap", source.GetTexture("_BaseMap"));
        material.SetTextureScale("_BaseMap", source.GetTextureScale("_BaseMap"));
        material.SetTexture("_BumpMap", source.GetTexture("_BumpMap"));
        material.EnableKeyword("_NORMALMAP");
        EditorUtility.SetDirty(material);
        return material;
    }
}
