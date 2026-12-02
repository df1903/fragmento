using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;

/// <summary>
/// QUÉ HACE
///   Crea el TMP Sprite Asset "IconosBotones" a partir del atlas Assets/UI/Iconos/IconosBotones.png (teclas del
///   teclado y botones del mando de Xbox, pack CC0 "Input Prompts" de Kenney) y lo deja como sprite asset por
///   defecto de TextMeshPro. Así cualquier texto puede escribir <sprite name="xb_x">.
///
/// POR QUÉ EXISTE
///   InputPrompts sustituye las fichas de acción ({luz}, {saltar}…) por esos sprites según el dispositivo. Crear el
///   asset por código (y no a mano) mantiene la regla del proyecto: todo lo generado sale del constructor.
///
/// CÓMO SE USA
///   Lo llaman los constructores de escena (EnsureButtonIcons) antes de crear textos. Cada celda del atlas mide
///   128 px; IconCells lista el nombre de cada celda en orden (filas de arriba abajo, de izquierda a derecha).
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string IconAtlasPath = "Assets/UI/Iconos/IconosBotones.png";
    private const string IconSpriteAssetPath = "Assets/UI/Iconos/IconosBotones.asset";
    private const int IconCell = 128;
    private const int IconColumns = 5;

    private static readonly string[] IconCells =
    {
        "kb_f", "kb_shift", "kb_space", "kb_esc", "kb_enter",
        "kb_q", "kb_e", "kb_move", "kb_mouse_right", "kb_w",
        "xb_a", "xb_b", "xb_x", "xb_y", "xb_rt",
        "xb_lt", "xb_move", "xb_camera", "xb_menu", "xb_dpad",
    };

    // Texto de interfaz con fichas de botón: se escribe ya con iconos de teclado y PromptLabel lo cambia en juego.
    private static void SetPrompt(TMP_Text text, string template, bool tintKeys = false)
    {
        EnsureButtonIcons();
        text.text = InputPrompts.Display(template, false, tintKeys);
        text.gameObject.AddComponent<PromptLabel>().SetTemplate(template, tintKeys);
    }

    // Carga un PNG de la interfaz como Sprite (ajusta su importación la primera vez). Null si no existe.
    private static Sprite LoadUiSprite(string path)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null)
        {
            return null;
        }

        if (importer.textureType != TextureImporterType.Sprite || importer.mipmapEnabled)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static TMP_SpriteAsset iconsAsset;

    // Una vez por ejecución del constructor (el asset no cambia entre escenas).
    private static TMP_SpriteAsset EnsureButtonIcons()
    {
        if (iconsAsset != null)
        {
            return iconsAsset;
        }

        iconsAsset = BuildButtonIcons();
        return iconsAsset;
    }

    private static TMP_SpriteAsset BuildButtonIcons()
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(IconAtlasPath);
        if (importer == null)
        {
            Debug.LogWarning("No se encontró el atlas de iconos " + IconAtlasPath + ": los textos mostrarán nombres de teclas.");
            return null;
        }

        // npotScale = None: el atlas mide 640 × 512 y Unity lo reescalaba a 512 × 512 (potencia de dos), con lo que
        // los rectángulos de cada icono caían a caballo entre dos iconos.
        if (importer.textureType != TextureImporterType.Default || importer.mipmapEnabled || importer.textureCompression != TextureImporterCompression.Uncompressed
            || !importer.alphaIsTransparency || importer.npotScale != TextureImporterNPOTScale.None)
        {
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.textureType = TextureImporterType.Default;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }

        Texture2D atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(IconAtlasPath);
        TMP_SpriteAsset spriteAsset = AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>(IconSpriteAssetPath);
        if (spriteAsset == null)
        {
            spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
            AssetDatabase.CreateAsset(spriteAsset, IconSpriteAssetPath);
        }

        // Versión primero: sin ella TMP cree que es un asset antiguo y lo intenta "actualizar" al leer sus tablas.
        SerializedObject versioned = new SerializedObject(spriteAsset);
        versioned.FindProperty("m_Version").stringValue = "1.1.0";
        versioned.ApplyModifiedPropertiesWithoutUndo();

        spriteAsset.spriteSheet = atlas;
        if (spriteAsset.material == null)
        {
            Material material = new Material(Shader.Find("TextMeshPro/Sprite"));
            material.name = "IconosBotones Material";
            AssetDatabase.AddObjectToAsset(material, spriteAsset);
            spriteAsset.material = material;
        }
        spriteAsset.material.SetTexture(ShaderUtilities.ID_MainTex, atlas);

        int rows = Mathf.CeilToInt(IconCells.Length / (float)IconColumns);
        List<TMP_SpriteGlyph> glyphs = spriteAsset.spriteGlyphTable;
        List<TMP_SpriteCharacter> characters = spriteAsset.spriteCharacterTable;
        glyphs.Clear();
        characters.Clear();
        for (int i = 0; i < IconCells.Length; i++)
        {
            int x = (i % IconColumns) * IconCell;
            int y = (rows - 1 - i / IconColumns) * IconCell; // el atlas se lee desde abajo
            // El icono baja un poco respecto a la línea base para quedar centrado con el texto.
            TMP_SpriteGlyph glyph = new TMP_SpriteGlyph((uint)i, new GlyphMetrics(IconCell, IconCell, 0f, IconCell * 0.8f, IconCell), new GlyphRect(x, y, IconCell, IconCell), 1f, 0);
            glyphs.Add(glyph);
            TMP_SpriteCharacter character = new TMP_SpriteCharacter(0xFFFE, glyph) { name = IconCells[i], scale = 1.25f };
            characters.Add(character);
        }

        spriteAsset.hashCode = TMP_TextUtilities.GetSimpleHashCode(spriteAsset.name);
        spriteAsset.UpdateLookupTables();
        EditorUtility.SetDirty(spriteAsset);

        // Sprite asset por defecto de TextMeshPro: así no hace falta asignarlo texto por texto.
        TMP_Settings settings = TMP_Settings.instance;
        if (settings != null)
        {
            SerializedObject tmpSettings = new SerializedObject(settings);
            tmpSettings.FindProperty("m_defaultSpriteAsset").objectReferenceValue = spriteAsset;
            tmpSettings.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
        }

        AssetDatabase.SaveAssets();
        return spriteAsset;
    }
}

// ------------------------------------------------------------------ Panel de controles y barra del Pulso
public static partial class FragmentoSceneBuilder
{
    // Controles de cada nivel (fichas de InputPrompts) y, solo donde hace falta de verdad (lobos, reflectores, Ecos),
    // un consejo. Lo muestra ControlsPanel a la izquierda.
    private static string[] ControlHintsFor(int levelNumber)
    {
        const string Tip = "<color=#FFE9A8>Consejo:</color> ";
        switch (levelNumber)
        {
            case 1: return new[] { "{mover}  Moverse", "{saltar}  Saltar", "{camara}  Girar la cámara" };
            case 2: return new[] { "{mover}  Moverse", "{saltar}  Saltar", "{camara}  Girar la cámara" };
            case 3: return new[] { "{mover}  Moverse", "{saltar}  Saltar", "{camara}  Girar la cámara" };
            case 4: return new[] { "{mover}  Moverse", "{saltar}  Saltar", "{camara}  Girar la cámara" };
            case 5: return new[] { "{luz}  Onda de luz: aturde a los lobos", "{correr}  Correr (te oyen aunque estés en la hierba)", "{saltar}  Saltar", Tip + "en la hierba alta los lobos no te ven si caminas." };
            case 6: return new[] { "{luz}  Ciega reflectores y drones", "{correr}  Correr", "{saltar}  Saltar", Tip + "aléjate de los reflectores u ocúltate tras coches y muros." };
            case 7: return new[] { "{luz}  Detiene a los Ecos y enciende faroles", "{camara}  Gira la cámara para vigilarlos", "{saltar}  Saltar", Tip + "los Ecos solo se mueven cuando no los miras." };
            case 8: return new[] { "{correr}  Correr", "{saltar}  Saltar", "{luz}  Pulso de luz" };
            case 9: return new[] { "{saltar}  Saltar", "{correr}  Correr", "{luz}  Pulso de luz" };
            default: return new string[0];
        }
    }

    // Panel compacto arriba a la izquierda, bajo los contadores.
    private static void CreateControlsPanel(Transform canvas, string[] lines, Color accent)
    {
        if (lines == null || lines.Length == 0)
        {
            return;
        }

        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        GameObject panel = new GameObject("Panel de controles", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
        panel.transform.SetParent(canvas, false);
        panel.transform.SetAsFirstSibling(); // bajo el resto del HUD (mensajes, fundidos de reinicio y de final)
        float height = 26f + lines.Length * 40f;
        SetRect(panel.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -168f), new Vector2(560f, height));
        UnityEngine.UI.Image background = panel.GetComponent<UnityEngine.UI.Image>();
        background.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        background.type = UnityEngine.UI.Image.Type.Sliced;
        background.color = new Color(0.02f, 0.03f, 0.06f, 0.45f);
        background.raycastTarget = false;

        TextMeshProUGUI text = CreateText("Controles", panel.transform, font, 25f, TextAlignmentOptions.TopLeft);
        SetRect(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 1f), new Vector2(18f, -12f), new Vector2(-30f, -20f));
        text.color = new Color(0.9f, 0.95f, 1f, 0.92f);
        text.lineSpacing = 18f;
        text.raycastTarget = false;
        SetPrompt(text, string.Join("\n", lines));
        panel.AddComponent<ControlsPanel>().Setup(panel.GetComponent<CanvasGroup>());
    }

    // Barra segmentada abajo a la izquierda con el icono del Pulso delante.
    private static void CreateLightPulseMeter(Transform canvas)
    {
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        Sprite box = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        GameObject root = new GameObject("Barra del Pulso", typeof(RectTransform));
        root.transform.SetParent(canvas, false);
        SetRect(root.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(40f, 40f), new Vector2(330f, 48f));
        root.transform.SetAsFirstSibling();

        TextMeshProUGUI icon = CreateText("Icono", root.transform, font, 30f, TextAlignmentOptions.Left);
        SetRect(icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(60f, 48f));
        icon.raycastTarget = false;
        SetPrompt(icon, "{luz}");

        GameObject glowObject = new GameObject("Neon", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        glowObject.transform.SetParent(root.transform, false);
        SetRect(glowObject.GetComponent<RectTransform>(), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(56f, 0f), new Vector2(272f, 34f));
        UnityEngine.UI.Image glow = glowObject.GetComponent<UnityEngine.UI.Image>();
        glow.sprite = box;
        glow.type = UnityEngine.UI.Image.Type.Sliced;
        glow.raycastTarget = false;

        const int count = 16;
        UnityEngine.UI.Image[] segments = new UnityEngine.UI.Image[count];
        for (int i = 0; i < count; i++)
        {
            GameObject segment = new GameObject("Segmento " + (i + 1), typeof(RectTransform), typeof(UnityEngine.UI.Image));
            segment.transform.SetParent(root.transform, false);
            SetRect(segment.GetComponent<RectTransform>(), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(62f + i * 16.5f, 0f), new Vector2(13f, 22f));
            segments[i] = segment.GetComponent<UnityEngine.UI.Image>();
            segments[i].raycastTarget = false;
        }

        root.AddComponent<LightPulseMeter>().Setup(segments, glow);
    }
}
