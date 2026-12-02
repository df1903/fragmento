using UnityEditor;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Genera el Nivel 8, "La Casa Anhelada y el Patio" (Nivel08_Hogar.unity): fusión de los antiguos niveles 9 y 10.
///   El jugador comienza dentro de la casa idealizada y colorida de cuento (a escala 8 veces mayor), recorre los
///   muebles hasta activar la puerta trasera al recoger el fragmento 4, y sale al patio soleado con aspersores,
///   cama elástica, mesa de pícnic con abejas, flores gigantes y la casita del roble donde aguarda el portal.
///
/// POR QUÉ EXISTE
///   Octavo paso del arco narrativo de Adán (ADR-01): tras enfrentar la realidad del pueblo, Adán recuerda la
///   infancia de cuento que anhelaba en la casa y el patio. Conserva la mecánica de escala, los juguetes y el patio
///   soleado, cerrando con EndScreen estándar hasta enlazar con el Nivel 9 en Fase 3.
///
/// CÓMO SE USA
///   Menú Fragmento > Construir Nivel 8 (en el Editor). La escena se SOBRESCRIBE.
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string Nivel08ScenePath = "Assets/Scenes/Nivel08_Hogar.unity";

    private static RealMaterials homeReal;

    private class HomeMaterials
    {
        public Material Wallpaper, Rug, Quilt, Floor, Wood, DarkWood, Ceiling, Paper, Brass, Black, Cushion, SunBeam;
        public Material[] Toys, Covers;
    }

    private static HomeMaterials CreateHomeMaterials(RealMaterials real)
    {
        SurfaceTextures wallpaper = MakeSurface("PapelPintado", PaintWallpaper, false, 2f);
        SurfaceTextures rug = MakeSurface("Alfombra", PaintRug, false, 3f);
        SurfaceTextures quilt = MakeSurface("Colcha", PaintQuilt, false, 3f);

        HomeMaterials home = new HomeMaterials
        {
            // Todo es 8 veces más grande: las texturas se repiten 8 veces menos por metro.
            Wallpaper = GetOrCreateTexturedMaterial("CasaPapelPintado", wallpaper, Vector2.one / 12f, Color.white, 0.1f),
            Rug = GetOrCreateTexturedMaterial("CasaAlfombra", rug, new Vector2(1f / 28f, 1f / 20f), Color.white, 0.05f),
            Quilt = GetOrCreateTexturedMaterial("CasaColcha", quilt, Vector2.one / 16f, Color.white, 0.05f),
            Floor = GetOrCreateTexturedMaterialCopy("CasaParquet", real.Planks, new Color(1.1f, 0.85f, 0.6f)),
            Wood = GetOrCreateTexturedMaterialCopy("CasaMadera", real.Planks, new Color(1f, 0.78f, 0.55f)),
            DarkWood = GetOrCreateTexturedMaterialCopy("CasaMaderaOscura", real.Planks, new Color(0.55f, 0.38f, 0.26f)),
            Ceiling = GetOrCreateTexturedMaterialCopy("CasaTecho", real.Plaster, new Color(1f, 0.97f, 0.92f)),
            Cushion = GetOrCreateTexturedMaterialCopy("CasaCojin", real.Cloth, new Color(0.85f, 0.55f, 0.35f)),
            Paper = GetOrCreateMaterial("CasaPapel", new Color(0.92f, 0.88f, 0.78f), null, 0f, 0.1f),
            Brass = GetOrCreateMaterial("CasaLaton", new Color(0.75f, 0.55f, 0.25f), null, 0f, 0.8f),
            Black = GetOrCreateMaterial("CasaVinilo", new Color(0.03f, 0.03f, 0.03f), null, 0f, 0.85f),
            Toys = new[]
            {
                GetOrCreateMaterial("CasaJugueteRojo", new Color(0.75f, 0.12f, 0.1f), null, 0f, 0.6f),
                GetOrCreateMaterial("CasaJugueteAzul", new Color(0.12f, 0.3f, 0.7f), null, 0f, 0.6f),
                GetOrCreateMaterial("CasaJugueteAmarillo", new Color(0.9f, 0.7f, 0.12f), null, 0f, 0.6f),
                GetOrCreateMaterial("CasaJugueteVerde", new Color(0.2f, 0.55f, 0.25f), null, 0f, 0.6f),
            },
        };

        home.Floor.SetTextureScale("_BaseMap", Vector2.one / 16f);
        home.Wood.SetTextureScale("_BaseMap", Vector2.one / 10f);
        home.DarkWood.SetTextureScale("_BaseMap", Vector2.one / 10f);
        home.Ceiling.SetTextureScale("_BaseMap", Vector2.one / 20f);
        home.Cushion.SetTextureScale("_BaseMap", Vector2.one / 4f);
        home.Covers = new[]
        {
            GetOrCreateTexturedMaterialCopy("CasaLibroRojo", real.Cloth, new Color(0.5f, 0.1f, 0.08f)),
            GetOrCreateTexturedMaterialCopy("CasaLibroVerde", real.Cloth, new Color(0.12f, 0.3f, 0.18f)),
            GetOrCreateTexturedMaterialCopy("CasaLibroAzul", real.Cloth, new Color(0.1f, 0.16f, 0.35f)),
            GetOrCreateTexturedMaterialCopy("CasaLibroOcre", real.Cloth, new Color(0.65f, 0.45f, 0.18f)),
        };
        home.SunBeam = GetOrCreateTransparentMaterial("CasaRayoDeSol", "Universal Render Pipeline/Lit", new Color(1f, 0.85f, 0.55f, 0.05f), new Color(1f, 0.8f, 0.5f), 0.4f, true);
        return home;
    }

    [MenuItem("Fragmento/Construir Nivel 8")]
    public static void BuildNivel8()
    {
        BuildThemedLevel(CreateNivel8Theme);
    }

    public static void BuildNivel8FromCommandLine()
    {
        BuildNivel8();
    }

    public static void BuildNivel1And8FromCommandLine()
    {
        BuildScene();
        BuildNivel8();
    }

    private static LevelTheme CreateNivel8Theme(Materials materials)
    {
        homeReal = CreateRealMaterials(new Color(0.85f, 0.95f, 0.75f), new Color(0.8f, 1f, 0.75f));
        materials.Ruin = homeReal.Planks;
        materials.Stone = homeReal.Planks;
        materials.StoneTop = homeReal.Planks;

        return new LevelTheme
        {
            ScenePath = Nivel08ScenePath,
            VolumePath = SettingsFolder + "/Nivel08_PerfilVolumen.asset",
            NextScenePath = Nivel09ScenePath,
            FilePrefix = "N8_",
            KaelPrefabName = "Kael_Nivel8",
            Appearance = PlayerAppearance.Hogar,
            LevelHints = new[]
            {
                "¿Recuerdas esos días sentado frente al televisor? Tenías diez años cuando llegó a casa...",
                "Subía el volumen para no escuchar lo que pasaba al otro lado de la puerta. Y me imaginaba viviendo ahí dentro.",
                "Cruza la vía cuando el tren haya pasado y sube por los muebles hasta abrir la puerta del patio.",
            },
            LevelHintSpeakers = new[]
            {
                DialogueSpeaker.Conciencia,
                DialogueSpeaker.Adan,
                DialogueSpeaker.Default,
            },
            FragmentFiles = new[] { "Juego", "Merienda", "Cuento", "Umbral", "Patio", "Abejas", "Nucleo" },
            FragmentTitles = new[]
            {
                "Fragmento del Juego", "Fragmento de la Merienda", "Fragmento del Cuento", "Fragmento de la Puerta",
                "Fragmento del Patio", "Fragmento de las Abejas", "Fragmento del Núcleo",
            },
            FragmentMessages = new[]
            {
                "De niño me inventaba una casa así... gigante, llena de colores, donde el ruido del televisor ocultaba todo.",
                "Dibujabas mundos imposibles en tus cuadernos mientras afuera todo era diferente.",
                "Qué extraño... ¿por qué pienso en todo esto justo ahora?",
                "Siempre ponías alguna melodía para tapar el ruido de fondo. Mira, la puerta se abre... sal a tomar aire.",
                "Siento el viento en la cara...",
                "En el último segundo no buscaste el dolor... solo buscaste el único lugar donde fuiste feliz, aunque solo existiera en tu cabeza.",
                "Hace tanto viento aquí arriba... ojalá esta tarde no se acabara nunca.",
            },
            FragmentSpeakers = new[]
            {
                DialogueSpeaker.Adan,
                DialogueSpeaker.Conciencia,
                DialogueSpeaker.Adan,
                DialogueSpeaker.Conciencia,
                DialogueSpeaker.Adan,
                DialogueSpeaker.Conciencia,
                DialogueSpeaker.Adan,
            },
            FragmentSequences = new[]
            {
                null,
                null,
                null,
                null,
                null,
                null,
                new[]
                {
                    new DialogueLine(DialogueSpeaker.Adan, "Hace tanto viento aquí arriba... ojalá esta tarde no se acabara nunca."),
                    new DialogueLine(DialogueSpeaker.Conciencia, "¿Es lo último que recuerdas, verdad?"),
                },
            },
            EventIds = new[] { "bloques_1", "regla_2", "cajones_3", "puerta_patio_4", "cama_5", "flores_6", "nucleo_7" },
            EndTitle = "Mi Hogar",
            EndSubtitle = "¿Aún sientes miedo?",
            Growth = homeReal.Planks,
            Accent = homeReal.Flame,
            Background = new Color(0.55f, 0.5f, 0.42f),
            FogColor = new Color(0.6f, 0.54f, 0.46f),
            FogDensity = 0.004f,
            SunColor = new Color(1f, 0.82f, 0.6f),
            SunIntensity = 2.0f,
            SunEuler = new Vector3(26f, -110f, 0f),
            AmbientSky = new Color(0.58f, 0.5f, 0.42f),
            AmbientEquator = new Color(0.44f, 0.36f, 0.28f),
            AmbientGround = new Color(0.18f, 0.16f, 0.11f),
            ZoneLightColor = Color.white,
            VolumeFilter = new Color(1f, 0.97f, 0.93f),
            KillY = -10f,
            Spawn = new Vector3(0f, 0.05f, -21f),
            Zones = new ZoneInfo[0],
            RespawnAtCheckpoint = true,
            CreateKael = m => CreateHumanKaelPrefab(m, homeReal, "Kael_Nivel8", PlayerAppearance.Hogar),
            TuneVolume = profile => TuneRealVolume(profile, 12f, 6f, 0.35f, 48f),
            BuildLayout = BuildCasaYPatioLayout,
        };
    }

    // Bloques que crecen desde el suelo uno tras otro (CrystalGrow): cada uno con su altura y su color.
    private static GameObject CreateGrowingBlocks(string name, string eventId, Vector3[] feet, Vector3[] sizes, Material[] materials)
    {
        GameObject root = new GameObject(name);
        Transform[] pivots = new Transform[feet.Length];
        for (int i = 0; i < feet.Length; i++)
        {
            Transform pivot = CreatePivot("Bloque " + (i + 1), root.transform, Vector3.zero);
            pivot.position = feet[i];
            CreateRealBlock("Cuerpo", pivot, feet[i] + Vector3.up * sizes[i].y / 2f, sizes[i], materials[i % materials.Length]);
            pivots[i] = pivot;
        }

        CrystalGrow grow = root.AddComponent<CrystalGrow>();
        grow.SetCrystals(pivots);
        SerializedObject serialized = new SerializedObject(grow);
        Property(serialized, "eventId").stringValue = eventId;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(grow);
        return root;
    }

    // Mueble de cuatro patas con tablero (mesa, silla, banco). top = altura de la cara de arriba.
    private static void CreateFurnitureTop(Transform parent, string name, Rect footprint, float top, float thickness, float legSize, Material material)
    {
        Vector3 center = new Vector3(footprint.center.x, 0f, footprint.center.y);
        CreateRealBlock(name + " tablero", parent, center + Vector3.up * (top - thickness / 2f), new Vector3(footprint.width, thickness, footprint.height), material);
        float legHeight = top - thickness;
        for (int i = 0; i < 4; i++)
        {
            Vector3 corner = new Vector3((i % 2 == 0 ? -1f : 1f) * (footprint.width / 2f - legSize / 2f - 0.2f), legHeight / 2f, (i < 2 ? -1f : 1f) * (footprint.height / 2f - legSize / 2f - 0.2f));
            CreateRealBlock(name + " pata", parent, center + corner, new Vector3(legSize, legHeight, legSize), material);
        }
    }

    // Libros de pie en una balda: lomos de colores y alturas distintas, de xMin a xMax.
    private static void CreateBookRow(Transform parent, float xMin, float xMax, float shelfTop, float zFront, float zBack, float maxHeight, HomeMaterials home, System.Random rng)
    {
        float x = xMin;
        while (x < xMax - 0.6f)
        {
            float width = 0.6f + (float)rng.NextDouble() * 0.7f;
            width = Mathf.Min(width, xMax - x);
            float height = maxHeight * (0.65f + (float)rng.NextDouble() * 0.35f);
            CreateRealBlock("Libro", parent, new Vector3(x + width / 2f, shelfTop + height / 2f, (zFront + zBack) / 2f), new Vector3(width - 0.05f, height, zBack - zFront), home.Covers[rng.Next(home.Covers.Length)]);
            x += width;
        }
    }

    // Aspersor: base, tubo y cabeza que gira con un chorro de agua a ras de suelo.
    private static void CreateSprinkler(Transform parent, string name, Vector3 floorPosition, float length, float degreesPerSecond, HomeMaterials home, Material water, Materials materials)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.position = floorPosition;
        CreateVisualPart("Base", root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.15f, 0f), new Vector3(1.6f, 0.15f, 1.6f), Vector3.zero, home.Toys[3]);
        CreateVisualPart("Tubo", root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.6f, 0f), new Vector3(0.4f, 0.4f, 0.4f), Vector3.zero, home.Brass);

        GameObject pivot = new GameObject("Pivote");
        pivot.transform.SetParent(root.transform, false);
        NoShadow(CreateVisualPart("Chorro", pivot.transform, PrimitiveType.Cube, new Vector3(0f, 0.45f, length / 2f), new Vector3(0.35f, 0.35f, length), Vector3.zero, water));
        NoShadow(CreateVisualPart("Cabeza", pivot.transform, PrimitiveType.Cube, new Vector3(0f, 1f, 0f), new Vector3(0.5f, 0.3f, 1f), Vector3.zero, home.Brass));
        CreateMotes("Gotas", pivot.transform, root.transform.position + new Vector3(0f, 0.6f, length * 0.6f), new Vector3(1.5f, 0.6f, length * 0.8f), materials.Star, new Color(1.4f, 1.6f, 1.9f, 0.5f), 120, 40f, 0.12f, 0.6f);

        root.AddComponent<SweepingBeam>().Setup(pivot.transform, length, degreesPerSecond);
    }

    private static void BuildCasaYPatioLayout(LevelContext context)
    {
        Transform level = context.Level;
        Materials materials = context.Materials;
        RealMaterials real = homeReal;
        HomeMaterials home = CreateHomeMaterials(real);
        System.Random rng = new System.Random(8);

        ConfigureRealSky("CieloTarde", new Color(0.58f, 0.55f, 0.66f), new Color(0.38f, 0.34f, 0.28f), 1.6f, 1.2f, 0.06f);

        // Materiales del patio, a escala 8.
        Material lawn = GetOrCreateTexturedMaterialCopy("JardinCesped", real.Grass, new Color(0.75f, 0.9f, 0.6f));
        lawn.SetTextureScale("_BaseMap", Vector2.one * 0.03f);
        Material brick = GetOrCreateTexturedMaterial("JardinLadrillo", MakeSurface("Ladrillo", PaintBrick, false, 6f), new Vector2(1f / 12f, 1f / 6f), Color.white, 0.15f);
        Material soil = GetOrCreateTexturedMaterialCopy("JardinTierra", real.Dirt, new Color(0.6f, 0.5f, 0.4f));
        soil.SetTextureScale("_BaseMap", Vector2.one * 0.05f);
        Material bark = GetOrCreateTexturedMaterialCopy("JardinCorteza", real.Bark, Color.white);
        bark.SetTextureScale("_BaseMap", new Vector2(0.4f, 0.06f));
        Material water = GetOrCreateTransparentMaterial("JardinChorro", "Universal Render Pipeline/Lit", new Color(0.75f, 0.9f, 1f, 0.45f), new Color(0.5f, 0.75f, 1f), 0.5f, false);
        Material petals = GetOrCreateMaterial("JardinPetalo", new Color(0.95f, 0.93f, 0.88f), null, 0f, 0.3f);
        Material pollen = GetOrCreateMaterial("JardinPolen", new Color(1f, 0.75f, 0.15f), new Color(1f, 0.6f, 0.1f), 0.4f, 0.4f);
        Material stem = GetOrCreateMaterial("JardinTallo", new Color(0.25f, 0.5f, 0.2f), null, 0f, 0.2f);
        Material curtain = GetOrCreateTexturedMaterialCopy("CasaCortina", real.Cloth, new Color(0.85f, 0.75f, 0.55f));
        curtain.SetTextureScale("_BaseMap", Vector2.one / 4f);

        // ================= HABITACIÓN (64 x 56 m, 24 m de alto) =================
        CreateRealBlock("Suelo", level, new Vector3(0f, -0.5f, 4f), new Vector3(66f, 1f, 58f), home.Floor);
        CreateRealBlock("Pared sur", level, new Vector3(0f, 12f, -24.5f), new Vector3(66f, 24f, 1f), home.Wallpaper);
        CreateRealBlock("Pared oeste", level, new Vector3(-32.5f, 12f, 4f), new Vector3(1f, 24f, 58f), home.Wallpaper);

        // Pared norte con vano para la puerta hacia el patio (x 17..27, y 0..11).
        CreateRealBlock("Pared norte oeste", level, new Vector3(-7.75f, 12f, 32.5f), new Vector3(49.5f, 24f, 1f), home.Wallpaper);
        CreateRealBlock("Pared norte este", level, new Vector3(29.75f, 12f, 32.5f), new Vector3(5.5f, 24f, 1f), home.Wallpaper);
        CreateRealBlock("Pared norte sobre la puerta", level, new Vector3(22f, 17.5f, 32.5f), new Vector3(10f, 13f, 1f), home.Wallpaper);

        // Revestimiento exterior de ladrillo visto desde el patio y ventanas traseras.
        CreateRealBlock("Fachada norte oeste", level, new Vector3(-7.75f, 12f, 33.15f), new Vector3(49.5f, 24f, 0.3f), brick, false);
        CreateRealBlock("Fachada norte este", level, new Vector3(29.75f, 12f, 33.15f), new Vector3(5.5f, 24f, 0.3f), brick, false);
        CreateRealBlock("Fachada norte sobre la puerta", level, new Vector3(22f, 17.5f, 33.15f), new Vector3(10f, 13f, 0.3f), brick, false);
        CreateRealBlock("Marco puerta norte dintel", level, new Vector3(22f, 11.2f, 32.5f), new Vector3(10.6f, 0.4f, 1.3f), home.Wood, false);
        CreateRealBlock("Marco puerta norte oeste", level, new Vector3(16.85f, 5.5f, 32.5f), new Vector3(0.3f, 11f, 1.3f), home.Wood, false);
        CreateRealBlock("Marco puerta norte este", level, new Vector3(27.15f, 5.5f, 32.5f), new Vector3(0.3f, 11f, 1.3f), home.Wood, false);

        Material warmWindow = GetOrCreateMaterial("JardinVentanaEncendida", new Color(1f, 0.8f, 0.5f), new Color(1f, 0.7f, 0.4f), 1.2f, 0.5f);
        float[] rearWindowX = { -20f, -6f, 8f };
        for (int i = 0; i < rearWindowX.Length; i++)
        {
            CreateRealBlock("Ventana trasera", level, new Vector3(rearWindowX[i], 14f, 33.35f), new Vector3(7f, 8f, 0.1f), i % 2 == 0 ? warmWindow : home.Black, false);
            CreateRealBlock("Alfeizar trasero", level, new Vector3(rearWindowX[i], 9.8f, 33.45f), new Vector3(8f, 0.5f, 0.5f), home.Wood, false);
        }

        // Pared este con ventana (z 4..18, y 9..21).
        CreateRealBlock("Pared este bajo la ventana", level, new Vector3(32.5f, 4.5f, 4f), new Vector3(1f, 9f, 58f), home.Wallpaper);
        CreateRealBlock("Pared este sobre la ventana", level, new Vector3(32.5f, 22.5f, 4f), new Vector3(1f, 3f, 58f), home.Wallpaper);
        CreateRealBlock("Pared este sur", level, new Vector3(32.5f, 15f, -10f), new Vector3(1f, 12f, 28f), home.Wallpaper);
        CreateRealBlock("Pared este norte", level, new Vector3(32.5f, 15f, 25f), new Vector3(1f, 12f, 14f), home.Wallpaper);
        CreateRealBlock("Techo", level, new Vector3(0f, 24.5f, 4f), new Vector3(66f, 1f, 58f), home.Ceiling);

        // Rodapiés de madera.
        NoShadow(CreateRealBlock("Rodapie sur", level, new Vector3(0f, 0.6f, -23.9f), new Vector3(64f, 1.2f, 0.25f), home.DarkWood, false));
        NoShadow(CreateRealBlock("Rodapie norte oeste", level, new Vector3(-7.5f, 0.6f, 31.9f), new Vector3(49f, 1.2f, 0.25f), home.DarkWood, false));
        NoShadow(CreateRealBlock("Rodapie norte este", level, new Vector3(29.5f, 0.6f, 31.9f), new Vector3(5f, 1.2f, 0.25f), home.DarkWood, false));
        NoShadow(CreateRealBlock("Rodapie oeste", level, new Vector3(-31.9f, 0.6f, 4f), new Vector3(0.25f, 1.2f, 56f), home.DarkWood, false));
        NoShadow(CreateRealBlock("Rodapie este", level, new Vector3(31.9f, 0.6f, 4f), new Vector3(0.25f, 1.2f, 56f), home.DarkWood, false));

        // Marco de la ventana este, cortinas y motas en el sol.
        CreateRealBlock("Alfeizar", level, new Vector3(31.4f, 8.8f, 11f), new Vector3(1.4f, 0.4f, 15f), home.Wood, false);
        CreateRealBlock("Marco superior", level, new Vector3(31.8f, 21.2f, 11f), new Vector3(0.6f, 0.4f, 14.4f), home.Wood, false);
        CreateRealBlock("Parteluz", level, new Vector3(31.9f, 15f, 11f), new Vector3(0.3f, 12f, 0.3f), home.Wood, false);
        CreateRealBlock("Travesano", level, new Vector3(31.9f, 15f, 11f), new Vector3(0.3f, 0.3f, 14f), home.Wood, false);
        for (int side = 0; side < 2; side++)
        {
            float z = side == 0 ? 2.2f : 19.8f;
            for (int fold = 0; fold < 3; fold++)
            {
                CreateRealBlock("Cortina", level, new Vector3(30.8f - fold * 0.25f, 14.5f, z + (side == 0 ? -1f : 1f) * fold * 0.9f), new Vector3(0.5f, 15f, 1.1f), curtain, false).AddComponent<Sway>();
            }
        }
        CreateMotes("Polvo en el sol", level, new Vector3(22f, 10f, 11f), new Vector3(16f, 12f, 14f), materials.Star, new Color(1.6f, 1.3f, 0.9f, 0.55f), 300, 30f, 0.07f, 0.005f);

        // ================= FRAGMENTOS (4 interior + 3 patio) =================
        context.Fragment(1, new Vector3(0f, 1.38f, -8f));       // centro de la alfombra, dentro de la vía del tren
        context.Fragment(2, new Vector3(-9f, 7.3f, 21f));       // mesa de estudio
        context.Fragment(3, new Vector3(14f, 7.7f, 30f));       // repisa de la estantería
        context.Fragment(4, new Vector3(25.5f, 9.4f, -14.5f));  // sobre el plato del tocadiscos
        context.Fragment(5, new Vector3(10f, 1.3f, 54f));       // césped del patio, junto al aspersor 1
        context.Fragment(6, new Vector3(-17f, 7.3f, 71f));      // mesa de pícnic, entre las abejas
        context.Fragment(7, new Vector3(0f, 15.3f, 99f));       // casita del árbol en el roble

        // ================= ALFOMBRA Y TREN =================
        CreateRealBlock("Alfombra", level, new Vector3(0f, 0.04f, -8f), new Vector3(28f, 0.08f, 20f), home.Rug);
        const int trackPoints = 32;
        Vector3[] track = new Vector3[trackPoints];
        for (int i = 0; i < trackPoints; i++)
        {
            float angle = i * Mathf.PI * 2f / trackPoints;
            track[i] = new Vector3(Mathf.Cos(angle) * 9f, 0.08f, -8f + Mathf.Sin(angle) * 9f);
            NoShadow(CreateVisualPart("Traviesa", level, PrimitiveType.Cube, track[i] + Vector3.up * 0.04f, new Vector3(0.35f, 0.08f, 2.2f), new Vector3(0f, -angle * Mathf.Rad2Deg, 0f), home.DarkWood));
        }
        for (int rail = 0; rail < 2; rail++)
        {
            GameObject railObject = new GameObject("Rail");
            railObject.transform.SetParent(level, false);
            LineRenderer line = railObject.AddComponent<LineRenderer>();
            line.loop = true;
            line.widthMultiplier = 0.15f;
            line.sharedMaterial = home.Brass;
            line.positionCount = 64;
            for (int i = 0; i < 64; i++)
            {
                float angle = i * Mathf.PI * 2f / 64f;
                float radius = rail == 0 ? 8.4f : 9.6f;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0.2f, -8f + Mathf.Sin(angle) * radius));
            }
        }

        for (int car = 0; car < 3; car++)
        {
            Vector3[] route = new Vector3[trackPoints];
            for (int i = 0; i < trackPoints; i++)
            {
                route[i] = track[(i - car * 2 + trackPoints) % trackPoints];
            }

            GameObject wagon = new GameObject(car == 0 ? "Tren de juguete" : "Vagon " + car);
            wagon.transform.SetParent(level, false);
            Material paint = home.Toys[car % home.Toys.Length];
            CreateVisualPart("Caja", wagon.transform, PrimitiveType.Cube, new Vector3(0f, 1f, 0f), new Vector3(1.8f, 1.5f, 3f), Vector3.zero, paint);
            for (int w = 0; w < 4; w++)
            {
                CreateVisualPart("Rueda", wagon.transform, PrimitiveType.Cylinder, new Vector3(w % 2 == 0 ? -0.9f : 0.9f, 0.4f, w < 2 ? 0.9f : -0.9f), new Vector3(0.7f, 0.08f, 0.7f), new Vector3(0f, 0f, 90f), home.Black);
            }
            if (car == 0)
            {
                CreateVisualPart("Cabina", wagon.transform, PrimitiveType.Cube, new Vector3(0f, 2.2f, -0.8f), new Vector3(1.8f, 1f, 1.3f), Vector3.zero, home.Toys[2]);
                CreateVisualPart("Chimenea", wagon.transform, PrimitiveType.Cylinder, new Vector3(0f, 2.2f, 1f), new Vector3(0.5f, 0.5f, 0.5f), Vector3.zero, home.Black);
            }

            wagon.AddComponent<PathHazard>().Setup(route, true, 5f, 1.7f);
        }

        // ================= SILLA, LIBROS Y MESA =================
        CreateFurnitureTop(level, "Silla", Rect.MinMaxRect(-20f, 2f, -12f, 10f), 3.6f, 0.5f, 0.6f, home.Wood);
        CreateRealBlock("Respaldo", level, new Vector3(-19.7f, 6.3f, 6f), new Vector3(0.6f, 5.4f, 8f), home.Wood);
        CreateRealBlock("Libro sobre la silla", level, new Vector3(-16f, 4.05f, 8.9f), new Vector3(4f, 0.9f, 1.8f), home.Covers[0]);
        for (int i = 0; i < 6; i++)
        {
            GameObject book = CreateRealBlock("Libro de la pila", level, new Vector3(-16f + (i % 2) * 0.2f, 0.45f + i * 0.9f, 12f), new Vector3(4.2f - (i % 3) * 0.2f, 0.88f, 2.8f), home.Covers[i % home.Covers.Length]);
            book.transform.rotation = Quaternion.Euler(0f, (i % 3 - 1) * 3f, 0f);
        }
        CreateFurnitureTop(level, "Mesa", Rect.MinMaxRect(-22f, 14f, -6f, 26f), 6f, 0.6f, 0.8f, home.Wood);
        GameObject cup = CreateVisualPart("Taza", level, PrimitiveType.Cylinder, new Vector3(-12f, 7f, 24f), new Vector3(1.6f, 1f, 1.6f), Vector3.zero, home.Toys[1]);
        cup.AddComponent<CapsuleCollider>();
        NoShadow(CreateVisualPart("Papel", level, PrimitiveType.Cube, new Vector3(-15f, 6.02f, 17f), new Vector3(4f, 0.02f, 5.6f), new Vector3(0f, 14f, 0f), home.Paper));
        NoShadow(CreateVisualPart("Lapiz de color", level, PrimitiveType.Cylinder, new Vector3(-17f, 6.2f, 21f), new Vector3(0.4f, 2.4f, 0.4f), new Vector3(90f, 30f, 0f), home.Toys[0]));

        // Lámpara decorativa cálida sobre la mesa.
        GameObject lamp = new GameObject("Lampara de la mesa");
        lamp.transform.SetParent(level, false);
        lamp.transform.position = new Vector3(-19f, 6f, 23.5f);
        CreateVisualPart("Pie", lamp.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.15f, 0f), new Vector3(2f, 0.15f, 2f), Vector3.zero, home.Brass);
        CreateVisualPart("Columna", lamp.transform, PrimitiveType.Cylinder, new Vector3(0f, 2.2f, 0f), new Vector3(0.3f, 2f, 0.3f), Vector3.zero, home.Brass);
        CreateVisualPart("Pantalla", lamp.transform, PrimitiveType.Cylinder, new Vector3(0f, 4.6f, 0f), new Vector3(3.2f, 1f, 3.2f), Vector3.zero, curtain);
        NoShadow(CreateVisualPart("Bombilla", lamp.transform, PrimitiveType.Sphere, new Vector3(0f, 4.1f, 0f), Vector3.one * 0.9f, Vector3.zero, real.Flame));
        CreateZoneLight(lamp.transform, new Vector3(0f, 3.8f, 0f), new Color(1f, 0.78f, 0.48f), 26f, 4f);

        // Coche de cuerda que va y viene por la mesa.
        GameObject windUp = new GameObject("Coche de cuerda");
        windUp.transform.SetParent(level, false);
        CreateVisualPart("Carroceria", windUp.transform, PrimitiveType.Cube, new Vector3(0f, 0.55f, 0f), new Vector3(1.2f, 0.6f, 2f), Vector3.zero, home.Toys[0]);
        CreateVisualPart("Cabina", windUp.transform, PrimitiveType.Cube, new Vector3(0f, 1.05f, -0.2f), new Vector3(1f, 0.45f, 1f), Vector3.zero, home.Toys[2]);
        CreateVisualPart("Llave", windUp.transform, PrimitiveType.Cube, new Vector3(0f, 0.6f, -1.2f), new Vector3(0.6f, 0.4f, 0.08f), Vector3.zero, home.Brass);
        windUp.AddComponent<PathHazard>().Setup(new[] { new Vector3(-20.5f, 6f, 18.5f), new Vector3(-7.5f, 6f, 18.5f) }, false, 4.5f, 1.3f);

        // ================= ESTANTERÍA =================
        Transform shelf = new GameObject("Estanteria").transform;
        shelf.SetParent(level, false);
        CreateRealBlock("Lateral izquierdo", shelf, new Vector3(-3.8f, 8.65f, 30f), new Vector3(0.4f, 17.3f, 4f), home.DarkWood);
        CreateRealBlock("Lateral derecho", shelf, new Vector3(11.8f, 8.65f, 30.8f), new Vector3(0.4f, 17.3f, 2.4f), home.DarkWood);
        CreateRealBlock("Fondo", shelf, new Vector3(4f, 8.65f, 31.8f), new Vector3(16f, 17.3f, 0.4f), home.DarkWood);
        CreateRealBlock("Balda 1", shelf, new Vector3(6f, 6.2f, 30f), new Vector3(19.6f, 0.4f, 4f), home.Wood);
        CreateRealBlock("Balda 2", shelf, new Vector3(4f, 11.2f, 30f), new Vector3(15.2f, 0.4f, 4f), home.Wood);
        CreateRealBlock("Techo de la estanteria", shelf, new Vector3(4f, 16.7f, 30f), new Vector3(16f, 0.4f, 4f), home.Wood);
        CreateRealBlock("Escuadra de la repisa", shelf, new Vector3(15.6f, 5f, 30f), new Vector3(0.4f, 2.4f, 3f), home.DarkWood, false);
        CreateBookRow(shelf, -3.6f, 11.6f, 0f, 29.4f, 31.6f, 5.6f, home, rng);
        CreateBookRow(shelf, -3.6f, 11.4f, 6.4f, 29.6f, 31.6f, 4.4f, home, rng);
        CreateBookRow(shelf, -3.6f, 11.6f, 11.4f, 29.4f, 31.6f, 5f, home, rng);

        // Reloj de pared decorativo sobre la estantería.
        CreateRealBlock("Reloj", level, new Vector3(5f, 21.7f, 31.5f), new Vector3(5f, 4.4f, 1f), home.DarkWood, false);
        NoShadow(CreateVisualPart("Esfera", level, PrimitiveType.Cylinder, new Vector3(5f, 22f, 30.95f), new Vector3(3.4f, 0.05f, 3.4f), new Vector3(90f, 0f, 0f), home.Paper));

        // 1. Bloques de juguete hasta el asiento de la silla.
        GameObject blocks = CreateGrowingBlocks("Bloques de juguete", "bloques_1",
            new[] { new Vector3(-16f, 0f, -3.6f), new Vector3(-16f, 0f, -2f), new Vector3(-16f, 0f, -0.4f) },
            new[] { new Vector3(1.6f, 0.9f, 1.6f), new Vector3(1.6f, 1.8f, 1.6f), new Vector3(1.6f, 2.7f, 1.6f) },
            home.Toys);

        // 2. La regla: de pie en la mesa, cae hacia la balda 1.
        Vector3 rulerBase = new Vector3(-7.2f, 6.15f, 24.5f);
        Vector3 rulerDirection = new Vector3(6.2f, 0f, 5.5f).normalized;
        GameObject ruler = new GameObject("Regla");
        ruler.transform.position = rulerBase;
        ruler.transform.rotation = Quaternion.LookRotation(rulerDirection, Vector3.up);
        Transform rulerPivot = CreatePivot("Pivote", ruler.transform, Vector3.zero);
        GameObject rulerBody = CreateRealBlock("Cuerpo", rulerPivot, rulerBase, new Vector3(1.8f, 8.5f, 0.3f), home.Wood);
        rulerBody.transform.localPosition = new Vector3(0f, 4.25f, 0f);
        rulerBody.transform.localRotation = Quaternion.identity;
        for (int mark = 1; mark < 17; mark++)
        {
            NoShadow(CreateVisualPart("Marca", rulerBody.transform, PrimitiveType.Cube, new Vector3(-0.6f, -4.25f + mark * 0.5f, -0.16f), new Vector3(mark % 2 == 0 ? 0.5f : 0.25f, 0.05f, 0.02f), Vector3.zero, home.Black));
        }
        FallingTreeBridge rulerFall = ruler.AddComponent<FallingTreeBridge>();
        rulerFall.Setup(rulerPivot, 90f);
        AddFallSounds(rulerFall, 0.7f);
        SetEventId(rulerFall, "regla_2");

        // ================= CÓMODA, CAJONES Y TOCADISCOS =================
        CreateRealBlock("Comoda", level, new Vector3(24f, 3.6f, -15f), new Vector3(12f, 7.2f, 10f), home.Wood);
        float[] drawerOut = { 6f, 4.5f, 3f, 1.5f };
        GameObject[] drawerEvents = new GameObject[4];
        for (int i = 0; i < 4; i++)
        {
            float bottom = 0.2f + i * 1.5f;
            GameObject drawer = CreateRealBlock("Cajon " + (i + 1), level, new Vector3(21.25f, bottom + 0.65f, -15f), new Vector3(6.5f, 1.3f, 9f), home.DarkWood);
            NoShadow(CreateVisualPart("Tirador", drawer.transform, PrimitiveType.Sphere, new Vector3(-0.51f, 0f, 0f), new Vector3(0.05f, 0.25f, 0.06f), Vector3.zero, home.Brass));
            drawerEvents[i] = CreateMoveEvent("Cajon que se abre " + (i + 1), "cajones_3", drawer.transform, Vector3.left * drawerOut[i], Vector3.zero, 1.2f + i * 0.3f);
        }

        CreateRealBlock("Caja del tocadiscos", level, new Vector3(25.5f, 7.5f, -14.5f), new Vector3(7f, 0.6f, 7f), home.DarkWood);
        GameObject platter = CreateVisualPart("Plato", level, PrimitiveType.Cylinder, new Vector3(25.5f, 7.95f, -14.5f), new Vector3(6f, 0.15f, 6f), Vector3.zero, home.Brass);
        MeshCollider platterCollider = platter.AddComponent<MeshCollider>();
        platterCollider.convex = true;
        Rigidbody platterBody = platter.AddComponent<Rigidbody>();
        platterBody.isKinematic = true;
        platter.AddComponent<SpinningPlatform>().Setup(30f);
        NoShadow(CreateVisualPart("Disco de vinilo", platter.transform, PrimitiveType.Cylinder, new Vector3(0f, 1.05f, 0f), new Vector3(0.95f, 0.1f, 0.95f), Vector3.zero, home.Black));
        NoShadow(CreateVisualPart("Etiqueta", platter.transform, PrimitiveType.Cylinder, new Vector3(0f, 1.3f, 0f), new Vector3(0.3f, 0.1f, 0.3f), Vector3.zero, home.Toys[0]));
        CreateVisualPart("Brazo del tocadiscos", level, PrimitiveType.Cube, new Vector3(28.4f, 8.6f, -15.5f), new Vector3(0.2f, 0.2f, 4.5f), new Vector3(0f, 18f, 0f), home.Brass);

        // Peonza que da vueltas alrededor del tocadiscos.
        GameObject top = new GameObject("Peonza");
        top.transform.SetParent(level, false);
        Transform spin = CreatePivot("Giro", top.transform, Vector3.zero);
        CreateVisualPart("Cuerpo", spin, PrimitiveType.Sphere, new Vector3(0f, 0.8f, 0f), new Vector3(1.4f, 0.9f, 1.4f), Vector3.zero, home.Toys[3]);
        CreateVisualPart("Punta", spin, PrimitiveType.Cube, new Vector3(0f, 0.25f, 0f), new Vector3(0.3f, 0.5f, 0.3f), new Vector3(45f, 0f, 45f), home.Brass);
        CreateVisualPart("Mango", spin, PrimitiveType.Cylinder, new Vector3(0f, 1.45f, 0f), new Vector3(0.18f, 0.3f, 0.18f), Vector3.zero, home.DarkWood);
        spin.gameObject.AddComponent<Spinner>();
        SerializedObject topSpin = new SerializedObject(spin.GetComponent<Spinner>());
        Property(topSpin, "axis").vector3Value = Vector3.up;
        Property(topSpin, "degreesPerSecond").floatValue = 720f;
        topSpin.ApplyModifiedPropertiesWithoutUndo();
        top.AddComponent<PathHazard>().Setup(new[] { new Vector3(19.4f, 7.2f, -19.4f), new Vector3(29.6f, 7.2f, -19.4f), new Vector3(29.6f, 7.2f, -10.6f), new Vector3(19.4f, 7.2f, -10.6f) }, true, 3.5f, 1f);

        // 4. Puerta del patio en la pared norte: se hunde al recoger el fragmento 4.
        GameObject patioDoor = CreateRealBlock("Puerta del patio", level, new Vector3(22f, 5.5f, 32.5f), new Vector3(9.6f, 11f, 0.6f), home.DarkWood);
        CreateVisualPart("Picaporte", patioDoor.transform, PrimitiveType.Sphere, new Vector3(-0.36f, -0.05f, -0.6f), new Vector3(0.06f, 0.06f, 0.4f), Vector3.zero, home.Brass);
        GameObject patioDoorEvent = CreateMoveEvent("Puerta del patio que se abre", "puerta_patio_4", patioDoor.transform, new Vector3(0f, -11.5f, 0f), Vector3.zero, 2f);

        // ================= CAMA Y MUEBLES DE LA HABITACIÓN =================
        // Ubicada dejando un pasillo amplio de z 20..32.5 hasta la puerta del patio.
        CreateRealBlock("Somier", level, new Vector3(20f, 1.2f, 9f), new Vector3(16f, 2.4f, 20f), home.Wood);
        CreateRealBlock("Colchon", level, new Vector3(20f, 3.5f, 9f), new Vector3(15.6f, 2.2f, 19.6f), home.Quilt);
        CreateRealBlock("Cabecero", level, new Vector3(20f, 5f, 19.5f), new Vector3(16f, 10f, 1f), home.DarkWood);
        for (int i = 0; i < 2; i++)
        {
            GameObject pillow = CreateRealBlock("Almohada", level, new Vector3(16f + i * 8f, 5.2f, 17f), new Vector3(6.5f, 1.2f, 3f), home.Paper);
            pillow.transform.rotation = Quaternion.Euler(0f, (i == 0 ? -1f : 1f) * 4f, 0f);
        }
        GameObject bear = new GameObject("Osito");
        bear.transform.SetParent(level, false);
        bear.transform.position = new Vector3(26f, 4.6f, 15f);
        bear.transform.rotation = Quaternion.Euler(0f, -150f, 0f);
        Material fur = GetOrCreateTexturedMaterialCopy("CasaPeluche", real.Cloth, new Color(0.55f, 0.36f, 0.2f));
        CreateVisualPart("Cuerpo", bear.transform, PrimitiveType.Sphere, new Vector3(0f, 1.3f, 0f), new Vector3(2.2f, 2.6f, 2f), Vector3.zero, fur);
        CreateVisualPart("Cabeza", bear.transform, PrimitiveType.Sphere, new Vector3(0f, 3.2f, 0.1f), Vector3.one * 1.8f, Vector3.zero, fur);
        CreateVisualPart("Hocico", bear.transform, PrimitiveType.Sphere, new Vector3(0f, 3f, 0.9f), new Vector3(0.7f, 0.55f, 0.5f), Vector3.zero, home.Paper);
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -0.65f : 0.65f;
            CreateVisualPart("Oreja", bear.transform, PrimitiveType.Sphere, new Vector3(x, 4f, 0f), new Vector3(0.6f, 0.6f, 0.3f), Vector3.zero, fur);
            CreateVisualPart("Ojo", bear.transform, PrimitiveType.Sphere, new Vector3(x * 0.5f, 3.4f, 0.85f), Vector3.one * 0.2f, Vector3.zero, home.Black);
            CreateVisualPart("Pata", bear.transform, PrimitiveType.Sphere, new Vector3(x * 1.2f, 0.4f, 0.6f), new Vector3(0.8f, 0.7f, 1f), Vector3.zero, fur);
        }

        // Cojines al pie de la cama (decoración y escalones opcionales).
        CreateRealBlock("Cojin 1", level, new Vector3(20f, 0.6f, -7.5f), new Vector3(4f, 1.2f, 2.2f), home.Cushion);
        CreateRealBlock("Cojin 2", level, new Vector3(20f, 1.2f, -5.3f), new Vector3(4f, 2.4f, 2.2f), home.Toys[1]);
        CreateRealBlock("Cojin 3", level, new Vector3(20f, 1.8f, -3.1f), new Vector3(4f, 3.6f, 2.2f), home.Cushion);

        CreateRealBlock("Armario", level, new Vector3(-28.5f, 10f, -10f), new Vector3(7f, 20f, 14f), home.DarkWood);
        CreateRealBlock("Puerta del armario", level, new Vector3(-24.95f, 10f, -10f), new Vector3(0.1f, 18f, 0.3f), home.Brass, false);
        CreateRealBlock("Baul de juguetes", level, new Vector3(-26f, 2.2f, 14f), new Vector3(8f, 4.4f, 6f), home.Toys[1]);
        GameObject ball = CreateVisualPart("Pelota", level, PrimitiveType.Sphere, new Vector3(-8f, 2.2f, -18f), Vector3.one * 4.4f, Vector3.zero, home.Toys[0]);
        ball.AddComponent<SphereCollider>();
        NoShadow(CreateVisualPart("Avion de papel", level, PrimitiveType.Cube, new Vector3(6f, 0.3f, 10f), new Vector3(4f, 0.05f, 6f), new Vector3(0f, 35f, 8f), home.Paper));
        CreateRetroTv(level, new Vector3(-1f, 0f, 14f), home);
        new GameObject("Ambiente del hogar").AddComponent<HomeAmbienceController>();
        CreateRealBlock("Cuadro", level, new Vector3(-31.9f, 15f, 12f), new Vector3(0.3f, 7f, 9f), home.DarkWood, false);
        NoShadow(CreateRealBlock("Lienzo", level, new Vector3(-31.7f, 15f, 12f), new Vector3(0.1f, 6f, 8f), GetOrCreateMaterial("CasaLienzo", new Color(0.45f, 0.6f, 0.75f), null, 0f, 0.2f), false));
        CreateVisualPart("Lampara del techo", level, PrimitiveType.Sphere, new Vector3(0f, 22.5f, 4f), new Vector3(4f, 2.4f, 4f), Vector3.zero, curtain);
        CreateZoneLight(level, new Vector3(0f, 20f, 4f), new Color(1f, 0.85f, 0.65f), 55f, 5f); // la habitación se veía en penumbra

        // ================= EL PATIO SOLEADO (z >= 33) =================
        CreateRealBlock("Cesped", level, new Vector3(0f, -0.5f, 118f), new Vector3(180f, 1f, 170f), lawn);
        CreateRealBlock("Porche", level, new Vector3(22f, 0.02f, 37f), new Vector3(20f, 0.04f, 8f), home.Wood);
        NoShadow(CreateRealBlock("Felpudo", level, new Vector3(22f, 0.05f, 35.5f), new Vector3(6f, 0.02f, 3f), home.Rug, false));

        CreateSprinkler(level, "Aspersor 1", new Vector3(6f, 0f, 58f), 8f, 150f, home, water, materials);
        CreateSprinkler(level, "Aspersor 2", new Vector3(24f, 0f, 68f), 7f, -165f, home, water, materials);

        // 5. Cama elástica de juguete (aparece con el fragmento 5).
        GameObject trampoline = CreateBouncePad(level, "Cama elastica", new Vector3(-8f, 0f, 62f), 6.5f, home.Black, home.Toys[1]);
        for (int i = 0; i < 4; i++)
        {
            float angle = i * Mathf.PI / 2f + Mathf.PI / 4f;
            CreateVisualPart("Pata", trampoline.transform, PrimitiveType.Cylinder, new Vector3(Mathf.Cos(angle) * 1.1f, 0.2f, Mathf.Sin(angle) * 1.1f), new Vector3(0.12f, 0.2f, 0.12f), Vector3.zero, home.Brass);
        }
        GameObject trampolineEvent = CreateActivator("Cama elastica que aparece", "cama_5", trampoline);

        // ================= PÍCNIC Y ABEJAS =================
        CreateFurnitureTop(level, "Banco", Rect.MinMaxRect(-24f, 60f, -12f, 64f), 3.6f, 0.5f, 0.6f, home.Wood);
        CreateFurnitureTop(level, "Mesa de picnic", Rect.MinMaxRect(-24f, 65f, -12f, 75f), 6f, 0.6f, 0.8f, home.Wood);
        GameObject pot = CreateVisualPart("Maceta del banco", level, PrimitiveType.Cylinder, new Vector3(-13.2f, 4.2f, 63.2f), new Vector3(1.6f, 0.6f, 1.6f), Vector3.zero, GetOrCreateMaterial("CasaBarro", new Color(0.55f, 0.28f, 0.16f), null, 0f, 0.3f));
        pot.AddComponent<BoxCollider>();
        Material cloth = GetOrCreateTexturedMaterial("JardinMantel", MakeSurface("Colcha", PaintQuilt, false, 3f), Vector2.one / 8f, new Color(1f, 0.85f, 0.85f), 0.05f);
        NoShadow(CreateRealBlock("Mantel", level, new Vector3(-18f, 6.02f, 70f), new Vector3(11.6f, 0.04f, 9.6f), cloth, false));
        for (int i = 0; i < 2; i++)
        {
            GameObject picnicCup = CreateVisualPart("Taza de picnic", level, PrimitiveType.Cylinder, new Vector3(-14f + i * 1.8f, 6.6f, 73f), new Vector3(1.2f, 0.6f, 1.2f), Vector3.zero, home.Paper);
            picnicCup.AddComponent<CapsuleCollider>();
        }
        GameObject teapot = CreateVisualPart("Tetera", level, PrimitiveType.Sphere, new Vector3(-22f, 7.1f, 73.5f), new Vector3(2.2f, 2f, 2.2f), Vector3.zero, home.Toys[1]);
        teapot.AddComponent<SphereCollider>();

        // Abejas que vuelan en círculo sobre la mesa de pícnic.
        Vector3[] beeLoop = new Vector3[12];
        for (int i = 0; i < beeLoop.Length; i++)
        {
            float angle = i * Mathf.PI * 2f / beeLoop.Length;
            beeLoop[i] = new Vector3(-18f + Mathf.Cos(angle) * 3.5f, 6.1f, 70f + Mathf.Sin(angle) * 3.5f);
        }
        for (int b = 0; b < 2; b++)
        {
            GameObject bee = new GameObject("Abeja " + (b + 1));
            bee.transform.SetParent(level, false);
            CreateVisualPart("Cuerpo", bee.transform, PrimitiveType.Sphere, new Vector3(0f, 0.9f, 0f), new Vector3(0.7f, 0.6f, 1f), Vector3.zero, home.Toys[2]);
            CreateVisualPart("Raya", bee.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.9f, 0f), new Vector3(0.72f, 0.06f, 0.72f), new Vector3(90f, 0f, 0f), home.Black);
            NoShadow(CreateVisualPart("Ala", bee.transform, PrimitiveType.Sphere, new Vector3(0.35f, 1.3f, 0f), new Vector3(0.6f, 0.05f, 0.35f), new Vector3(0f, 0f, 20f), petals));
            NoShadow(CreateVisualPart("Ala", bee.transform, PrimitiveType.Sphere, new Vector3(-0.35f, 1.3f, 0f), new Vector3(0.6f, 0.05f, 0.35f), new Vector3(0f, 0f, -20f), petals));
            Vector3[] beeRoute = new Vector3[beeLoop.Length];
            for (int i = 0; i < beeRoute.Length; i++)
            {
                beeRoute[i] = beeLoop[(i + b * 6) % beeLoop.Length];
            }
            bee.AddComponent<PathHazard>().Setup(beeRoute, true, 4.5f, 1f);
        }

        // 6. Flores gigantes que crecen desde la mesa hacia la casita del árbol.
        Vector3[] heads =
        {
            new Vector3(-16f, 7.3f, 78.2f),
            new Vector3(-13.5f, 8.7f, 81.8f),
            new Vector3(-10.5f, 10.1f, 85.6f),
            new Vector3(-7.5f, 11.5f, 89.4f),
            new Vector3(-4.5f, 12.9f, 93.2f),
        };
        GameObject flowers = new GameObject("Flores gigantes");
        Transform[] flowerPivots = new Transform[heads.Length];
        for (int i = 0; i < heads.Length; i++)
        {
            Transform pivot = CreatePivot("Flor " + (i + 1), flowers.transform, Vector3.zero);
            pivot.position = new Vector3(heads[i].x, 0f, heads[i].z);
            // El tallo acaba 0.45 m por debajo de la cara superior de la corola: si llegara justo a "y", su tapa
            // quedaría en el mismo plano que la plataforma y parpadearía en el centro (z-fighting).
            float stemTop = heads[i].y - 0.45f;
            CreateVisualPart("Tallo", pivot, PrimitiveType.Cylinder, new Vector3(0f, stemTop / 2f, 0f), new Vector3(0.5f, stemTop / 2f, 0.5f), Vector3.zero, stem);
            GameObject corolla = CreateVisualPart("Corola", pivot, PrimitiveType.Cylinder, new Vector3(0f, heads[i].y - 0.2f, 0f), new Vector3(3.4f, 0.2f, 3.4f), Vector3.zero, pollen);
            corolla.AddComponent<BoxCollider>();
            for (int p = 0; p < 8; p++)
            {
                float angle = p * Mathf.PI / 4f;
                NoShadow(CreateVisualPart("Petalo", pivot, PrimitiveType.Sphere, new Vector3(Mathf.Cos(angle) * 2.2f, heads[i].y - 0.3f, Mathf.Sin(angle) * 2.2f), new Vector3(1.6f, 0.15f, 0.9f), new Vector3(0f, -angle * Mathf.Rad2Deg, 0f), petals));
            }
            flowerPivots[i] = pivot;
        }
        CrystalGrow flowerGrow = flowers.AddComponent<CrystalGrow>();
        flowerGrow.SetCrystals(flowerPivots);
        SetEventId(flowerGrow, "flores_6");

        // ================= ROBLE Y CASITA DEL ÁRBOL =================
        Vector3 trunkBase = new Vector3(0f, -0.3f, 121f);
        MeshBuilder oak = new MeshBuilder(), canopy = new MeshBuilder();
        AddTrunk(oak, Vector3.zero, Vector3.up, 34f, 4.5f, 2.2f, 16, 0.02f, rng);
        for (int i = 0; i < 9; i++)
        {
            float angle = i * Mathf.PI * 2f / 9f;
            AddBlob(canopy, new Vector3(Mathf.Cos(angle) * 16f, 31f + (i % 3) * 4f, Mathf.Sin(angle) * 16f), new Vector3(11f, 7f, 11f), 0.3f, 700f + i * 13f, 8);
        }
        AddBlob(canopy, new Vector3(0f, 40f, 0f), new Vector3(16f, 9f, 16f), 0.3f, 790f, 9);
        GameObject oakObject = CreateMeshObject("Roble", level, SaveMesh(oak.ToMesh(false), "RobleGigante"), trunkBase, false, bark);
        CapsuleCollider trunkCollider = oakObject.AddComponent<CapsuleCollider>();
        trunkCollider.radius = 3.6f;
        trunkCollider.height = 34f;
        trunkCollider.center = Vector3.up * 17f;
        NoShadow(CreateMeshObject("Copa del roble", level, SaveMesh(canopy.ToMesh(true), "CopaRobleGigante"), trunkBase, false, real.Leaves));

        // Casita del árbol: plataforma de 24 x 20 m a 14 m de altura (centro 0, 14, 106).
        CreateRealBlock("Suelo de la casita", level, new Vector3(0f, 13.7f, 106f), new Vector3(24f, 0.6f, 20f), home.Wood);
        CreateRealBlock("Baranda este", level, new Vector3(11.8f, 14.7f, 106f), new Vector3(0.3f, 1.4f, 20f), home.DarkWood);
        CreateRealBlock("Baranda norte", level, new Vector3(0f, 14.7f, 115.8f), new Vector3(24f, 1.4f, 0.3f), home.DarkWood);
        CreateRealBlock("Baranda oeste", level, new Vector3(-11.8f, 14.7f, 111f), new Vector3(0.3f, 1.4f, 10f), home.DarkWood);
        for (int i = 0; i < 4; i++)
        {
            Vector3 post = new Vector3(i % 2 == 0 ? -11.4f : 11.4f, 6.7f, i < 2 ? 96.6f : 115.4f);
            CreateRealBlock("Poste de la casita", level, post, new Vector3(0.8f, 13.4f, 0.8f), home.DarkWood);
        }
        Transform cabin = CreatePivot("Cabana", level, new Vector3(8.5f, 14f, 112f));
        CreateRealBlock("Pared de la cabana sur", cabin, new Vector3(8.5f, 16.5f, 108.2f), new Vector3(7.6f, 5f, 0.3f), home.Wood);
        CreateRealBlock("Pared de la cabana oeste", cabin, new Vector3(4.7f, 16.5f, 112f), new Vector3(0.3f, 5f, 7.6f), home.Wood);
        CreateMeshObject("Tejado de la cabana", cabin, BuildGableRoofMesh(8f, 8f, 3f, 0.6f), new Vector3(8.5f, 19f, 112f), false, home.Toys[0]);
        NoShadow(CreateRealBlock("Ventanuco", cabin, new Vector3(8.5f, 17f, 108.05f), new Vector3(2f, 1.6f, 0.1f), warmWindow, false));

        // 7. Núcleo y portal en la casita del árbol.
        GameObject core = CreateCoreAndPortal(materials, CoreOffset(new Vector3(0f, 14f, 106f)));

        ConfigureEvent(blocks, blocks.transform.GetChild(2), real.Flame);
        ConfigureEvent(ruler, rulerBody.transform, real.Flame);
        ConfigureEvent(drawerEvents[0], drawerEvents[0].transform, real.Flame);
        ConfigureEvent(patioDoorEvent, patioDoor.transform, real.Flame);
        ConfigureEvent(trampolineEvent, trampoline.transform, real.Flame);
        ConfigureEvent(flowers, flowerPivots[2], real.Flame);
        ConfigureEvent(core, core.transform.Find("Nucleo"), materials.Core);

        // ================= DECORADO DEL PATIO (jardinera, valla, estanque, hierba) =================
        CreateRealBlock("Jardinera", level, new Vector3(-34f, 4f, 84f), new Vector3(18f, 8f, 12f), brick);
        NoShadow(CreateRealBlock("Tierra de la jardinera", level, new Vector3(-34f, 8.02f, 84f), new Vector3(17.2f, 0.04f, 11.2f), soil, false));
        for (int i = 0; i < 4; i++)
        {
            Vector3 foot = new Vector3(-30f + (i % 2) * 2.5f, 8f, 80f + i * 2.2f);
            GameObject sprout = CreateVisualPart("Plantita", level, PrimitiveType.Sphere, foot + Vector3.up * 1f, new Vector3(2f, 2f, 2f), Vector3.zero, real.Leaves);
            NoShadow(sprout);
            sprout.AddComponent<Sway>();
        }
        GameObject ladybug = new GameObject("Mariquita mecanica");
        ladybug.transform.SetParent(level, false);
        CreateVisualPart("Caparazon", ladybug.transform, PrimitiveType.Sphere, new Vector3(0f, 0.6f, 0f), new Vector3(1.8f, 1.1f, 2.2f), Vector3.zero, home.Toys[0]);
        CreateVisualPart("Cabeza", ladybug.transform, PrimitiveType.Sphere, new Vector3(0f, 0.5f, 1.1f), Vector3.one * 0.8f, Vector3.zero, home.Black);
        ladybug.AddComponent<PathHazard>().Setup(new[] { new Vector3(-41f, 8f, 84f), new Vector3(-28f, 8f, 84f) }, false, 4f, 1.4f);

        CreateRealBlock("Valla", level, new Vector3(-46f, 7f, 82f), new Vector3(1.6f, 14f, 54f), home.Wood);
        for (float z = 56f; z < 109f; z += 2.2f)
        {
            NoShadow(CreateRealBlock("Tabla de la valla", level, new Vector3(-45.15f, 6.6f, z), new Vector3(0.1f, 13.2f, 2f), home.DarkWood, false));
        }

        // Estanque al este del patio.
        CreateWaterSheet(level, "Estanque", new Vector3(38f, 0.06f, 84f), new Vector2(24f, 26f), new Vector2(0.02f, 0.01f), real);
        GameObject pondKill = new GameObject("Estanque (ahoga)");
        pondKill.transform.SetParent(level, false);
        pondKill.transform.position = new Vector3(38f, -0.3f, 84f);
        BoxCollider pondBox = pondKill.AddComponent<BoxCollider>();
        pondBox.size = new Vector3(23f, 1f, 25f);
        pondBox.isTrigger = true;
        pondKill.AddComponent<KillZone>();
        Material pad = GetOrCreateMaterial("LagNenufar", new Color(0.2f, 0.5f, 0.3f), null, 0f, 0.3f);
        for (int i = 0; i < 10; i++)
        {
            NoShadow(CreateVisualPart("Nenufar", level, PrimitiveType.Cylinder, new Vector3(Mathf.Lerp(28f, 48f, (float)rng.NextDouble()), 0.1f, Mathf.Lerp(73f, 95f, (float)rng.NextDouble())), new Vector3(2.4f, 0.02f, 2.4f), Vector3.zero, pad));
        }
        Transform boatOrbit = CreatePivot("Barquito", level, new Vector3(38f, 0.1f, 84f));
        GameObject boat = CreateVisualPart("Casco", boatOrbit, PrimitiveType.Cube, new Vector3(6f, 0.4f, 0f), new Vector3(1.2f, 0.8f, 3f), Vector3.zero, home.Toys[0]);
        CreateVisualPart("Vela", boat.transform, PrimitiveType.Cube, new Vector3(0f, 2f, 0f), new Vector3(0.05f, 3f, 0.6f), Vector3.zero, home.Paper);
        boatOrbit.gameObject.AddComponent<Spinner>();
        SerializedObject boatSpin = new SerializedObject(boatOrbit.GetComponent<Spinner>());
        Property(boatSpin, "axis").vector3Value = Vector3.up;
        Property(boatSpin, "degreesPerSecond").floatValue = 8f;
        boatSpin.ApplyModifiedPropertiesWithoutUndo();

        // Sendero, hierba y arboleda perimetral del patio.
        Vector2[] pathRoute =
        {
            new Vector2(22f, 41f),
            new Vector2(14f, 50f),
            new Vector2(4f, 56f),
            new Vector2(-8f, 62f),
            new Vector2(-18f, 62f),
        };
        NoShadow(CreateMeshObject("Sendero de tierra", level, SaveMesh(BuildRibbonMesh(pathRoute, 4f, (x, z) => 0f, 0.03f), "SenderoJardin"), Vector3.zero, false, soil));
        for (int i = 0; i < 8; i++)
        {
            Vector2 point = Vector2.Lerp(pathRoute[0], pathRoute[2], i / 7f);
            NoShadow(CreateVisualPart("Losa del sendero", level, PrimitiveType.Cylinder, new Vector3(point.x + (i % 2 - 0.5f) * 0.8f, 0.05f, point.y), new Vector3(2.4f, 0.04f, 2.2f), Vector3.zero, real.Rock));
        }
        CreateGrassPatch(level, "Hierba alta", Rect.MinMaxRect(-75f, 34f, 75f, 145f), 7500, 2.5f, (x, z) => 0f,
            (x, z) => DistanceToPath(pathRoute, x, z) > 3f
                      && !(x > 24f && x < 52f && z > 69f && z < 99f)
                      && !(x > -26f && x < -10f && z > 58f && z < 77f)
                      && !(x > 10f && x < 34f && z > 32f && z < 43f)
                      && Vector2.Distance(new Vector2(x, z), new Vector2(6f, 58f)) > 2f
                      && Vector2.Distance(new Vector2(x, z), new Vector2(24f, 68f)) > 2f
                      && Vector2.Distance(new Vector2(x, z), new Vector2(-8f, 62f)) > 3f,
            real.GrassBlades, 100, false);

        for (int i = 0; i < 20; i++)
        {
            Vector3 foot = new Vector3(Mathf.Lerp(-60f, 60f, (float)rng.NextDouble()), 0f, Mathf.Lerp(40f, 140f, (float)rng.NextDouble()));
            if (DistanceToPath(pathRoute, foot.x, foot.z) < 5f || (foot.x > -28f && foot.x < 14f && foot.z > 55f && foot.z < 120f) || (foot.x > 24f && foot.x < 52f && foot.z > 69f && foot.z < 99f))
            {
                continue;
            }

            float tall = 6f + (float)rng.NextDouble() * 8f;
            CreateVisualPart("Tallo de flor", level, PrimitiveType.Cylinder, foot + Vector3.up * tall / 2f, new Vector3(0.4f, tall / 2f, 0.4f), Vector3.zero, stem);
            Transform bloom = CreatePivot("Flor", level, foot + Vector3.up * tall);
            NoShadow(CreateVisualPart("Centro", bloom, PrimitiveType.Sphere, Vector3.zero, new Vector3(1.4f, 0.6f, 1.4f), Vector3.zero, pollen));
            Material color = i % 3 == 0 ? petals : home.Toys[i % 3 == 1 ? 0 : 2];
            for (int p = 0; p < 6; p++)
            {
                float angle = p * Mathf.PI / 3f;
                NoShadow(CreateVisualPart("Petalo", bloom, PrimitiveType.Sphere, new Vector3(Mathf.Cos(angle) * 1.4f, 0f, Mathf.Sin(angle) * 1.4f), new Vector3(1.4f, 0.12f, 0.8f), new Vector3(0f, -angle * Mathf.Rad2Deg, 0f), color));
            }
            bloom.gameObject.AddComponent<Sway>();
        }

        TreeModel[] farOaks = CreateTreeModels("Roble", 1, 3);
        for (int i = 0; i < 16; i++)
        {
            float angle = Mathf.Lerp(0.15f, Mathf.PI - 0.15f, i / 15f);
            Vector3 foot = new Vector3(Mathf.Cos(angle) * 105f, -0.3f, 80f + Mathf.Sin(angle) * 90f);
            PlaceTree(level, farOaks, foot, 4f + (float)rng.NextDouble() * 2f, real.Bark, real.Leaves, rng, false);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            NoShadow(CreateRealBlock("Seto", level, new Vector3(side * 78f, 6f, 92f), new Vector3(6f, 12f, 124f), real.Leaves, false));
        }
        NoShadow(CreateRealBlock("Seto del fondo", level, new Vector3(0f, 6f, 154f), new Vector3(156f, 12f, 6f), real.Leaves, false));

        // ================= LAMPARITAS (refugio y reaparición) =================
        CreateBeacon(level, "Lamparita de la puerta", new Vector3(4f, 0f, -21.5f), 5f, true, "", true, real, materials);
        CreateBeacon(level, "Lamparita de la repisa", new Vector3(15.2f, 6.4f, 28.6f), 3f, false, "", true, real, materials);
        CreateBeacon(level, "Lamparita de la comoda", new Vector3(19f, 7.2f, -19.3f), 3f, false, "", true, real, materials);
        CreateBeacon(level, "Farol del porche", new Vector3(28f, 0.04f, 36.5f), 5f, false, "", true, real, materials);
        CreateBeacon(level, "Farolillo de la mesa", new Vector3(-22.5f, 6f, 66.5f), 3f, false, "", true, real, materials);

        CreateMotes("Polen del patio", level, new Vector3(0f, 10f, 80f), new Vector3(80f, 18f, 90f), materials.Star, new Color(1.6f, 1.4f, 0.9f, 0.5f), 280, 25f, 0.08f, 0.005f);

        // ================= CAMINO (para las pruebas) =================
        CreateFlatPathMarkers(level, new[]
        {
            new[] { new Vector3(0f, 0f, -21f), new Vector3(-8f, 0f, -14f), new Vector3(-16f, 0f, -5.2f) },
            new[] { new Vector3(-16f, 3.6f, 3f), new Vector3(-16f, 3.6f, 7.2f) },
            new[] { new Vector3(-16f, 6f, 14.6f), new Vector3(-10f, 6f, 20f), new Vector3(-7.6f, 6f, 23.5f) },
            new[] { new Vector3(-2f, 6.4f, 28.7f), new Vector3(11f, 6.4f, 28.7f), new Vector3(14f, 6.4f, 29.6f) },
            new[] { new Vector3(6f, 0f, 20f), new Vector3(6f, 0f, -14f), new Vector3(10.8f, 0f, -14f) },
            new[] { new Vector3(18.6f, 7.2f, -12f), new Vector3(21f, 7.2f, -11.2f) },
            new[] { new Vector3(11f, 0f, -10f), new Vector3(11f, 0f, 25f), new Vector3(22f, 0f, 28f), new Vector3(22f, 0f, 32.5f) },
            new[] { new Vector3(22f, 0.04f, 34f), new Vector3(22f, 0.04f, 39.5f) },
            new[] { new Vector3(22f, 0f, 43f), new Vector3(12f, 0f, 52f), new Vector3(-5f, 0f, 62f) },
            new[] { new Vector3(-15f, 3.6f, 61f), new Vector3(-15f, 3.6f, 63f) },
            new[] { new Vector3(-20f, 6f, 66f), new Vector3(-18f, 6f, 74f) },
            new[] { new Vector3(-7f, 14f, 99f), new Vector3(-7f, 14f, 108f) },
        });
    }

    // Televisor retro de tubo a escala gigante (x8) mirando hacia la alfombra (-Z),
    // con carcasa de madera oscura, pantalla emisiva parpadeante, diales de latón, antenas en V y audio 3D sutil.
    private static void CreateRetroTv(Transform parent, Vector3 floorPosition, HomeMaterials home)
    {
        GameObject tv = new GameObject("Televisor retro");
        tv.transform.SetParent(parent, false);
        tv.transform.position = floorPosition;

        // Patas cortas de madera oscura.
        for (int i = 0; i < 4; i++)
        {
            float sx = i % 2 == 0 ? -2.2f : 2.2f;
            float sz = i < 2 ? -1.4f : 1.4f;
            CreateVisualPart("Pata " + (i + 1), tv.transform, PrimitiveType.Cylinder, new Vector3(sx, 0.45f, sz), new Vector3(0.45f, 0.45f, 0.45f), Vector3.zero, home.DarkWood);
        }

        // Cuerpo principal sólido (con collider) en madera oscura.
        GameObject cabinet = CreateRealBlock("Carcasa", tv.transform, floorPosition + new Vector3(0f, 3.0f, 0f), new Vector3(5.6f, 4.4f, 3.8f), home.DarkWood);
        cabinet.transform.localPosition = new Vector3(0f, 3.0f, 0f);

        // Marco frontal negro alrededor de la pantalla (cara -Z).
        CreateVisualPart("Marco pantalla", tv.transform, PrimitiveType.Cube, new Vector3(-0.55f, 3.05f, -1.86f), new Vector3(3.85f, 3.35f, 0.16f), Vector3.zero, home.Black);

        // Pantalla CRT ligeramente hundida con emisión azulada-cálida suave.
        Material screenMat = GetOrCreateMaterial("CasaPantallaTv", new Color(0.55f, 0.72f, 0.88f), new Color(0.58f, 0.78f, 0.96f), 1.45f, 0.65f);
        NoShadow(CreateVisualPart("Pantalla", tv.transform, PrimitiveType.Cube, new Vector3(-0.55f, 3.05f, -1.91f), new Vector3(3.45f, 2.95f, 0.08f), Vector3.zero, screenMat));

        // Panel lateral derecho con diales/perillas en latón y rejilla de altavoz.
        CreateVisualPart("Panel diales", tv.transform, PrimitiveType.Cube, new Vector3(2.0f, 3.05f, -1.88f), new Vector3(1.05f, 3.35f, 0.12f), Vector3.zero, home.Wood);
        CreateVisualPart("Dial superior", tv.transform, PrimitiveType.Cylinder, new Vector3(2.0f, 4.05f, -1.98f), new Vector3(0.48f, 0.14f, 0.48f), new Vector3(90f, 0f, 0f), home.Brass);
        CreateVisualPart("Dial inferior", tv.transform, PrimitiveType.Cylinder, new Vector3(2.0f, 3.25f, -1.98f), new Vector3(0.48f, 0.14f, 0.48f), new Vector3(90f, 0f, 0f), home.Brass);
        for (int s = 0; s < 4; s++)
        {
            CreateVisualPart("Rejilla " + (s + 1), tv.transform, PrimitiveType.Cube, new Vector3(2.0f, 1.75f + s * 0.25f, -1.95f), new Vector3(0.75f, 0.08f, 0.05f), Vector3.zero, home.Black);
        }

        // Antenas en "V" en la parte superior.
        CreateVisualPart("Base antena", tv.transform, PrimitiveType.Cylinder, new Vector3(0f, 5.3f, 0.1f), new Vector3(0.75f, 0.15f, 0.75f), Vector3.zero, home.Black);
        CreateVisualPart("Antena izquierda", tv.transform, PrimitiveType.Cylinder, new Vector3(-0.95f, 6.75f, 0.1f), new Vector3(0.08f, 1.85f, 0.08f), new Vector3(0f, 0f, 28f), home.Brass);
        CreateVisualPart("Antena derecha", tv.transform, PrimitiveType.Cylinder, new Vector3(0.95f, 6.75f, 0.1f), new Vector3(0.08f, 1.85f, 0.08f), new Vector3(0f, 0f, -28f), home.Brass);
        CreateVisualPart("Punta izquierda", tv.transform, PrimitiveType.Sphere, new Vector3(-1.82f, 8.38f, 0.1f), Vector3.one * 0.22f, Vector3.zero, home.Brass);
        CreateVisualPart("Punta derecha", tv.transform, PrimitiveType.Sphere, new Vector3(1.82f, 8.38f, 0.1f), Vector3.one * 0.22f, Vector3.zero, home.Brass);

        // Luz tenue proyectada sobre la alfombra (-Z) con parpadeo sutil + audio 3D de estática.
        GameObject lightObject = new GameObject("Luz de la pantalla");
        lightObject.transform.SetParent(tv.transform, false);
        lightObject.transform.localPosition = new Vector3(-0.55f, 3.05f, -3.2f);
        Light screenLight = lightObject.AddComponent<Light>();
        screenLight.type = LightType.Point;
        screenLight.color = new Color(0.68f, 0.84f, 1f);
        screenLight.range = 16f;
        screenLight.intensity = 3.2f;
        screenLight.shadows = LightShadows.None;

        tv.AddComponent<RetroTvEffect>().Setup(screenLight);
    }
}
