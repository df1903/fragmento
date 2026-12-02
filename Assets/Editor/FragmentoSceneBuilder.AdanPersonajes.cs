using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Prepara los modelos 3D de Adán con una sola textura: el extranjero (Adan_Extranjero.fbx, nivel 7), el niño
///   (Adan_Nino.fbx, nivel 8) y el del salto (Adan_Salto.fbx, nivel 9). Los importa como Humanoid, extrae su textura, crea su material URP y los monta como
///   cuerpo visible del jugador.
///
/// POR QUÉ EXISTE
///   Cada etapa de la vida de Adán tiene su cuerpo: en el pueblo es un extranjero sin rostro, en la casa un
///   niño y en el salto final, él mismo con su rostro.
///   Su esqueleto es de Mixamo, así que reutilizan las animaciones y el Adan_Locomotion.controller de Adán.
///
/// CÓMO SE USA
///   CreateHumanKaelPrefab llama a BuildAdanCharacterVisual al construir "Kael_Nivel7", "Kael_Nivel8" y "Kael_Nivel9". Para cambiar
///   un modelo basta con sustituir su .fbx (con esqueleto Mixamo), borrar su carpeta Textures_ y regenerar el nivel.
/// </summary>
public static partial class FragmentoSceneBuilder
{
    // modelName: nombre del .fbx sin extensión. folderSuffix: sufijo de sus carpetas (Textures_X, Materials_X).
    private static Animator BuildAdanCharacterVisual(Transform visualParent, string modelName, string folderSuffix, float targetHeight)
    {
        PrepareAdanManiquiAssets(); // animaciones y controlador compartidos
        string fbxPath = AdanModelFolder + "/" + modelName + ".fbx";
        Material material = PrepareAdanCharacterMaterial(fbxPath, modelName, folderSuffix);
        return BuildHumanoidCharacterVisual(visualParent, fbxPath, modelName, r =>
        {
            Material[] mats = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = material;
            }
            return mats;
        }, targetHeight);
    }

    private static Material PrepareAdanCharacterMaterial(string fbxPath, string modelName, string folderSuffix)
    {
        string texturesFolder = AdanModelFolder + "/Textures_" + folderSuffix;
        string materialsFolder = AdanModelFolder + "/Materials_" + folderSuffix;
        if (!File.Exists(fbxPath))
        {
            throw new System.Exception("Fragmento: no se encontró el modelo en " + fbxPath);
        }

        EnsureFolder(texturesFolder);
        EnsureFolder(materialsFolder);
        EnsureHumanoidModelImport(fbxPath, configureClipLoop: false, loopTime: false);

        string[] textures = AssetDatabase.FindAssets("t:Texture2D", new[] { texturesFolder });
        if (textures.Length == 0)
        {
            ((ModelImporter)AssetImporter.GetAtPath(fbxPath)).ExtractTextures(texturesFolder);
            AssetDatabase.Refresh();
            textures = AssetDatabase.FindAssets("t:Texture2D", new[] { texturesFolder });
        }
        if (textures.Length == 0)
        {
            throw new System.Exception("Fragmento: " + fbxPath + " no trae ninguna textura incrustada.");
        }

        // El FBX trae una sola textura de color (marcada como emisión): aquí se usa como color base, sin brillo propio.
        Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(textures[0]));
        string path = materialsFolder + "/" + modelName + ".mat";
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(urpLit);
            AssetDatabase.CreateAsset(material, path);
        }

        material.shader = urpLit;
        material.SetTexture("_BaseMap", albedo);
        material.SetColor("_BaseColor", Color.white);
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Smoothness", 0.2f);
        EditorUtility.SetDirty(material);
        return material;
    }
}
