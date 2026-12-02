using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// QUÉ HACE
///   Configura el modelo 3D Humanoid de Adán en N5/N6 (Adan_Maniqui.fbx) y sus materiales URP, y lo que comparten
///   todos los modelos de Adán: animaciones Mixamo y AnimatorController Adan_Locomotion.controller.
///   Los modelos de N7, N8 y N9 están en FragmentoSceneBuilder.AdanPersonajes.cs.
/// </summary>
public static partial class FragmentoSceneBuilder
{
    private const string AdanModelFolder = "Assets/Art/Characters/Adan";
    private const string AdanAnimationsFolder = "Assets/Art/Animations";
    private const string AdanControllerPath = AdanAnimationsFolder + "/Adan_Locomotion.controller";
    private const string MixamoAnimsFolder = "Assets/Animations";

    private static bool adanAssetsPrepared;

    private static string ResolveAdanManiquiFbxPath()
    {
        string preferred = AdanModelFolder + "/Adan_Maniqui.fbx";
        if (File.Exists(preferred))
        {
            return preferred;
        }

        string[] guids = AssetDatabase.FindAssets("t:Model");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string fileName = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            if (fileName.Contains("adan_maniqui") || fileName == "y bot" || fileName == "y_bot" || fileName == "ybot")
            {
                return path;
            }
        }

        return preferred;
    }

    private static void PrepareAdanManiquiAssets()
    {
        if (adanAssetsPrepared)
        {
            return;
        }

        EnsureFolder(MaterialsFolder);
        EnsureFolder(AdanAnimationsFolder);

        string yBotPath = ResolveAdanManiquiFbxPath();
        EnsureHumanoidModelImport(yBotPath, configureClipLoop: false, loopTime: false);

        (string file, bool loop)[] locomotionClips =
        {
            ("Breathing Idle.fbx", true),
            ("Ch36_nonPBR@Walking.fbx", true),
            ("Ch36_nonPBR@Running.fbx", true),
            ("Ch36_nonPBR@Climbing Ladder.fbx", true),
            ("Falling Idle.fbx", true),
            ("Jumping.fbx", false),
        };

        for (int i = 0; i < locomotionClips.Length; i++)
        {
            string clipPath = MixamoAnimsFolder + "/" + locomotionClips[i].file;
            if (File.Exists(clipPath))
            {
                EnsureHumanoidModelImport(clipPath, configureClipLoop: true, loopTime: locomotionClips[i].loop);
            }
        }

        CreateOrUpdateAdanMaterials();
        CreateOrUpdateAdanLocomotionController();
        AssetDatabase.SaveAssets();
        adanAssetsPrepared = true;
    }

    private static void EnsureHumanoidModelImport(string assetPath, bool configureClipLoop, bool loopTime)
    {
        if (!File.Exists(assetPath))
        {
            return;
        }

        ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
        if (importer == null)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer == null)
            {
                return;
            }
        }

        bool dirty = false;
        if (importer.animationType != ModelImporterAnimationType.Human)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            dirty = true;
        }

        if (importer.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel)
        {
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            dirty = true;
        }

        if (configureClipLoop)
        {
            ModelImporterClipAnimation[] clips = importer.clipAnimations;
            if (clips == null || clips.Length == 0)
            {
                clips = importer.defaultClipAnimations;
            }

            if (clips != null && clips.Length > 0)
            {
                bool clipChanged = false;
                for (int i = 0; i < clips.Length; i++)
                {
                    // lockRootPositionXZ = false (Bake Into Pose XZ desactivado): Unity extrae la traslación
                    // horizontal como Root Motion y, con animator.applyRootMotion = false, la descarta (In Place).
                    // heightFromFeet = true (Based Upon: Feet) + keepOriginalPositionY = false + heightOffset = 0f:
                    // Unity apoya las plantas de los pies en y = 0 en lugar de bajar la cadera al suelo.
                    if (clips[i].loopTime != loopTime
                        || clips[i].loopPose != loopTime
                        || clips[i].lockRootPositionXZ
                        || !clips[i].lockRootHeightY
                        || !clips[i].lockRootRotation
                        || clips[i].keepOriginalPositionY
                        || !clips[i].heightFromFeet
                        || !Mathf.Approximately(clips[i].heightOffset, 0f))
                    {
                        clips[i].loopTime = loopTime;
                        clips[i].loopPose = loopTime;
                        clips[i].lockRootRotation = true;
                        clips[i].lockRootHeightY = true;
                        clips[i].keepOriginalPositionY = false;
                        clips[i].heightFromFeet = true;
                        clips[i].heightOffset = 0f;
                        clips[i].lockRootPositionXZ = false;
                        clipChanged = true;
                    }
                }

                if (clipChanged)
                {
                    importer.clipAnimations = clips;
                    dirty = true;
                }
            }
        }

        if (dirty)
        {
            importer.SaveAndReimport();
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        }
    }

    private static Material GetAdanNivel5Material()
    {
        PrepareAdanManiquiAssets();
        return AssetDatabase.LoadAssetAtPath<Material>(MaterialsFolder + "/Adan_N5_Brillo.mat");
    }

    private static Material GetAdanNivel6Material()
    {
        PrepareAdanManiquiAssets();
        return AssetDatabase.LoadAssetAtPath<Material>(MaterialsFolder + "/Adan_N6_Maniqui.mat");
    }

    private static void CreateOrUpdateAdanMaterials()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null)
        {
            throw new System.Exception("No se encontró el shader 'Universal Render Pipeline/Lit'.");
        }

        // Nivel 5: Blanco puro brillante (emisivo con bloom).
        string n5Path = MaterialsFolder + "/Adan_N5_Brillo.mat";
        Material n5 = AssetDatabase.LoadAssetAtPath<Material>(n5Path);
        if (n5 == null)
        {
            n5 = new Material(urpLit);
            AssetDatabase.CreateAsset(n5, n5Path);
        }
        n5.shader = urpLit;
        n5.SetTexture("_BaseMap", null);
        n5.SetTexture("_BumpMap", null);
        n5.DisableKeyword("_NORMALMAP");
        n5.SetColor("_BaseColor", Color.white);
        n5.SetFloat("_Metallic", 0f);
        n5.SetFloat("_Smoothness", 0.15f);
        n5.EnableKeyword("_EMISSION");
        n5.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        n5.SetColor("_EmissionColor", Color.white * 2.2f);
        EditorUtility.SetDirty(n5);

        // Nivel 6: Blanco mate/satinado uniforme tipo maniquí apagado (sin emisión).
        string n6Path = MaterialsFolder + "/Adan_N6_Maniqui.mat";
        Material n6 = AssetDatabase.LoadAssetAtPath<Material>(n6Path);
        if (n6 == null)
        {
            n6 = new Material(urpLit);
            AssetDatabase.CreateAsset(n6, n6Path);
        }
        n6.shader = urpLit;
        n6.SetTexture("_BaseMap", null);
        n6.SetTexture("_BumpMap", null);
        n6.DisableKeyword("_NORMALMAP");
        n6.SetColor("_BaseColor", new Color(0.92f, 0.92f, 0.94f, 1f));
        n6.SetFloat("_Metallic", 0f);
        n6.SetFloat("_Smoothness", 0.25f);
        n6.DisableKeyword("_EMISSION");
        n6.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        n6.SetColor("_EmissionColor", Color.black);
        EditorUtility.SetDirty(n6);
    }

    private static AnimationClip LoadMixamoClip(string fileName)
    {
        string path = MixamoAnimsFolder + "/" + fileName;
        if (!File.Exists(path))
        {
            return null;
        }

        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        for (int i = 0; i < assets.Length; i++)
        {
            if (assets[i] is AnimationClip clip && !clip.name.StartsWith("__preview__"))
            {
                return clip;
            }
        }

        return null;
    }

    private static AnimatorController CreateOrUpdateAdanLocomotionController()
    {
        if (File.Exists(AdanControllerPath))
        {
            AssetDatabase.DeleteAsset(AdanControllerPath);
        }

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(AdanControllerPath);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsClimbing", AnimatorControllerParameterType.Bool);
        controller.AddParameter("RunMultiplier", AnimatorControllerParameterType.Float);

        AnimatorControllerParameter[] parameters = controller.parameters;
        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].name == "IsGrounded")
            {
                parameters[i].defaultBool = true;
            }
            else if (parameters[i].name == "RunMultiplier")
            {
                parameters[i].defaultFloat = 1f;
            }
        }
        controller.parameters = parameters;

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        AnimationClip idleClip = LoadMixamoClip("Breathing Idle.fbx");
        AnimationClip walkSource = LoadMixamoClip("Ch36_nonPBR@Walking.fbx");
        AnimationClip runSource = LoadMixamoClip("Ch36_nonPBR@Running.fbx");
        AnimationClip climbSource = LoadMixamoClip("Ch36_nonPBR@Climbing Ladder.fbx");
        AnimationClip jumpClip = LoadMixamoClip("Jumping.fbx");
        AnimationClip fallClip = LoadMixamoClip("Falling Idle.fbx");

        AnimationClip walkClip = walkSource != null ? EnsureInPlaceClip(walkSource, "Adan_Walking_InPlace") : idleClip;
        AnimationClip runClip = runSource != null ? EnsureInPlaceClip(runSource, "Adan_Running_InPlace") : null;
        AnimationClip climbClip = climbSource != null ? EnsureInPlaceClip(climbSource, "Adan_Climbing_InPlace") : null;

        AnimatorState idleState = sm.AddState("Idle", new Vector3(260f, 120f, 0f));
        idleState.motion = idleClip;
        sm.defaultState = idleState;

        AnimatorState walkState = sm.AddState("Walk", new Vector3(520f, 120f, 0f));
        walkState.motion = walkClip;

        AddInstantTransition(idleState, walkState, 0.12f,
            ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
            ("IsGrounded", AnimatorConditionMode.If, 0f),
            ("Speed", AnimatorConditionMode.Greater, 0.1f));
        AddInstantTransition(walkState, idleState, 0.12f,
            ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
            ("IsGrounded", AnimatorConditionMode.If, 0f),
            ("Speed", AnimatorConditionMode.Less, 0.1f));

        AnimatorState runState = null;
        if (runClip != null)
        {
            runState = sm.AddState("Run", new Vector3(760f, 120f, 0f));
            runState.motion = runClip;

            AddInstantTransition(walkState, runState, 0.12f,
                ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                ("IsGrounded", AnimatorConditionMode.If, 0f),
                ("Speed", AnimatorConditionMode.Greater, 8.05f));
            AddInstantTransition(runState, walkState, 0.12f,
                ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                ("IsGrounded", AnimatorConditionMode.If, 0f),
                ("Speed", AnimatorConditionMode.Less, 7.8f));
            AddInstantTransition(runState, idleState, 0.12f,
                ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                ("IsGrounded", AnimatorConditionMode.If, 0f),
                ("Speed", AnimatorConditionMode.Less, 0.1f));
        }

        AnimatorState fallState = null;
        AnimatorState jumpState = null;
        if (jumpClip != null || fallClip != null)
        {
            fallState = sm.AddState("Fall", new Vector3(520f, 280f, 0f));
            fallState.motion = fallClip != null ? fallClip : jumpClip;

            if (jumpClip != null)
            {
                jumpState = sm.AddState("Jump", new Vector3(260f, 280f, 0f));
                jumpState.motion = jumpClip;

                AddInstantTransition(idleState, jumpState, 0.1f,
                    ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                    ("IsGrounded", AnimatorConditionMode.IfNot, 0f),
                    ("VerticalSpeed", AnimatorConditionMode.Greater, 1.5f));
                AddInstantTransition(walkState, jumpState, 0.1f,
                    ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                    ("IsGrounded", AnimatorConditionMode.IfNot, 0f),
                    ("VerticalSpeed", AnimatorConditionMode.Greater, 1.5f));
                if (runState != null)
                {
                    AddInstantTransition(runState, jumpState, 0.1f,
                        ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                        ("IsGrounded", AnimatorConditionMode.IfNot, 0f),
                        ("VerticalSpeed", AnimatorConditionMode.Greater, 1.5f));
                }

                AddInstantTransition(jumpState, fallState, 0.18f,
                    ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                    ("IsGrounded", AnimatorConditionMode.IfNot, 0f),
                    ("VerticalSpeed", AnimatorConditionMode.Less, -0.5f));
                AddInstantTransition(jumpState, idleState, 0.12f,
                    ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                    ("IsGrounded", AnimatorConditionMode.If, 0f),
                    ("Speed", AnimatorConditionMode.Less, 0.1f));
                AddInstantTransition(jumpState, walkState, 0.12f,
                    ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                    ("IsGrounded", AnimatorConditionMode.If, 0f),
                    ("Speed", AnimatorConditionMode.Greater, 0.1f));
            }

            AddInstantTransition(idleState, fallState, 0.15f,
                ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                ("IsGrounded", AnimatorConditionMode.IfNot, 0f),
                ("VerticalSpeed", AnimatorConditionMode.Less, 1.5f));
            AddInstantTransition(walkState, fallState, 0.15f,
                ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                ("IsGrounded", AnimatorConditionMode.IfNot, 0f),
                ("VerticalSpeed", AnimatorConditionMode.Less, 1.5f));
            if (runState != null)
            {
                AddInstantTransition(runState, fallState, 0.15f,
                    ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                    ("IsGrounded", AnimatorConditionMode.IfNot, 0f),
                    ("VerticalSpeed", AnimatorConditionMode.Less, 1.5f));
            }

            AddInstantTransition(fallState, idleState, 0.12f,
                ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                ("IsGrounded", AnimatorConditionMode.If, 0f),
                ("Speed", AnimatorConditionMode.Less, 0.1f));
            AddInstantTransition(fallState, walkState, 0.12f,
                ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                ("IsGrounded", AnimatorConditionMode.If, 0f),
                ("Speed", AnimatorConditionMode.Greater, 0.1f));
        }

        if (climbClip != null)
        {
            AnimatorState climbState = sm.AddState("Climb", new Vector3(400f, -20f, 0f));
            climbState.motion = climbClip;

            AddInstantTransition(idleState, climbState, 0.12f, ("IsClimbing", AnimatorConditionMode.If, 0f));
            AddInstantTransition(walkState, climbState, 0.12f, ("IsClimbing", AnimatorConditionMode.If, 0f));
            if (runState != null)
            {
                AddInstantTransition(runState, climbState, 0.12f, ("IsClimbing", AnimatorConditionMode.If, 0f));
            }
            if (jumpState != null)
            {
                AddInstantTransition(jumpState, climbState, 0.12f, ("IsClimbing", AnimatorConditionMode.If, 0f));
            }
            if (fallState != null)
            {
                AddInstantTransition(fallState, climbState, 0.12f, ("IsClimbing", AnimatorConditionMode.If, 0f));
            }

            AddInstantTransition(climbState, idleState, 0.12f,
                ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                ("IsGrounded", AnimatorConditionMode.If, 0f),
                ("Speed", AnimatorConditionMode.Less, 0.1f));
            AddInstantTransition(climbState, walkState, 0.12f,
                ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                ("IsGrounded", AnimatorConditionMode.If, 0f),
                ("Speed", AnimatorConditionMode.Greater, 0.1f));
            if (fallState != null)
            {
                AddInstantTransition(climbState, fallState, 0.12f,
                    ("IsClimbing", AnimatorConditionMode.IfNot, 0f),
                    ("IsGrounded", AnimatorConditionMode.IfNot, 0f));
            }
        }

        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void AddInstantTransition(AnimatorState from, AnimatorState to, float duration,
        params (string param, AnimatorConditionMode mode, float threshold)[] conditions)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.hasExitTime = false;
        t.exitTime = 0f;
        t.duration = duration;
        t.hasFixedDuration = true;
        for (int i = 0; i < conditions.Length; i++)
        {
            t.AddCondition(conditions[i].mode, conditions[i].threshold, conditions[i].param);
        }
    }

    // Respaldo In Place real: si el clip importado sigue teniendo traslación XZ apreciable en RootT o Hips,
    // genera un .anim con las curvas XZ horizontales aplanadas a 0.
    private static AnimationClip EnsureInPlaceClip(AnimationClip sourceClip, string outputName)
    {
        if (sourceClip == null)
        {
            return null;
        }

        string inPlacePath = AdanAnimationsFolder + "/" + outputName + ".anim";
        if (!HasHorizontalRootDrift(sourceClip, 0.25f))
        {
            if (File.Exists(inPlacePath))
            {
                AssetDatabase.DeleteAsset(inPlacePath);
            }
            return sourceClip;
        }

        AnimationClip copy = Object.Instantiate(sourceClip);
        copy.name = outputName;
        EditorCurveBinding[] bindings = AnimationUtility.GetCurveBindings(copy);
        for (int i = 0; i < bindings.Length; i++)
        {
            EditorCurveBinding binding = bindings[i];
            bool isRootXz = string.IsNullOrEmpty(binding.path) && (binding.propertyName == "RootT.x" || binding.propertyName == "RootT.z");
            bool isHipsPosXz = binding.path.EndsWith("Hips") && (binding.propertyName == "m_LocalPosition.x" || binding.propertyName == "m_LocalPosition.z");
            if (!isRootXz && !isHipsPosXz)
            {
                continue;
            }

            AnimationCurve curve = AnimationUtility.GetEditorCurve(copy, binding);
            if (curve == null || curve.length == 0)
            {
                continue;
            }

            float baseValue = curve.keys[0].value;
            AnimationCurve flat = AnimationCurve.Constant(0f, Mathf.Max(0.01f, sourceClip.length), isRootXz ? 0f : baseValue);
            AnimationUtility.SetEditorCurve(copy, binding, flat);
        }

        if (File.Exists(inPlacePath))
        {
            AssetDatabase.DeleteAsset(inPlacePath);
        }
        AssetDatabase.CreateAsset(copy, inPlacePath);
        EditorUtility.SetDirty(copy);
        return copy;
    }

    private static bool HasHorizontalRootDrift(AnimationClip clip, float thresholdMeters)
    {
        EditorCurveBinding[] bindings = AnimationUtility.GetCurveBindings(clip);
        for (int i = 0; i < bindings.Length; i++)
        {
            EditorCurveBinding b = bindings[i];
            bool isHipsPosXz = b.path.EndsWith("Hips") && (b.propertyName == "m_LocalPosition.x" || b.propertyName == "m_LocalPosition.z");
            if (!isHipsPosXz)
            {
                continue;
            }

            AnimationCurve curve = AnimationUtility.GetEditorCurve(clip, b);
            if (curve == null || curve.length < 2)
            {
                continue;
            }

            float min = float.MaxValue, max = float.MinValue;
            for (int k = 0; k < curve.length; k++)
            {
                min = Mathf.Min(min, curve.keys[k].value);
                max = Mathf.Max(max, curve.keys[k].value);
            }

            if (max - min > thresholdMeters)
            {
                return true;
            }
        }

        return false;
    }

    private static Animator BuildAdanYBotVisual(Transform visualParent, Material uniformMaterial, float targetHeight)
    {
        PrepareAdanManiquiAssets();
        string yBotPath = ResolveAdanManiquiFbxPath();
        return BuildHumanoidCharacterVisual(visualParent, yBotPath, "Adan_Maniqui", r =>
        {
            Material[] mats = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = uniformMaterial;
            }
            return mats;
        }, targetHeight);
    }

    private static Animator BuildHumanoidCharacterVisual(Transform visualParent, string fbxPath, string instanceName,
        System.Func<Renderer, Material[]> materialResolver, float targetHeight)
    {
        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
        if (modelAsset == null)
        {
            throw new System.Exception("Fragmento: no se pudo cargar el modelo en " + fbxPath);
        }

        GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
        model.name = instanceName;
        model.transform.SetParent(visualParent, false);
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;

        // Eliminar cualquier Collider o Rigidbody hijo que pudiera traer el FBX.
        foreach (Collider col in model.GetComponentsInChildren<Collider>(true))
        {
            Object.DestroyImmediate(col);
        }

        foreach (Rigidbody rb in model.GetComponentsInChildren<Rigidbody>(true))
        {
            Object.DestroyImmediate(rb);
        }

        Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in renderers)
        {
            if (r is SkinnedMeshRenderer smr)
            {
                smr.updateWhenOffscreen = true;
            }

            r.sharedMaterials = materialResolver(r);
        }

        visualParent.localPosition = Vector3.zero;
        visualParent.localScale = Vector3.one;

        // Calcular Bounds sobre sharedMesh en pose base (no renderer.bounds animado) para escalar a 1.75 m
        // y alinear exactamente la planta de los pies a localPosition.y = 0f sobre MarcadorSuelo.
        if (TryComputeSharedMeshBounds(model.transform, renderers, out Bounds meshBounds) && meshBounds.size.y > 0.01f)
        {
            float scale = targetHeight / meshBounds.size.y;
            model.transform.localScale = Vector3.one * scale;
            model.transform.localPosition = new Vector3(0f, -meshBounds.min.y * scale, 0f);
        }
        else
        {
            model.transform.localPosition = Vector3.zero;
        }

        // Garantizar un único Animator válido Humanoid sin Root Motion en toda la jerarquía del jugador.
        Animator[] allAnimators = visualParent.root.GetComponentsInChildren<Animator>(true);
        Animator animator = model.GetComponent<Animator>();
        if (animator == null)
        {
            animator = model.GetComponentInChildren<Animator>(true);
        }
        if (animator == null)
        {
            animator = model.AddComponent<Animator>();
        }

        for (int i = 0; i < allAnimators.Length; i++)
        {
            if (allAnimators[i] != null && allAnimators[i] != animator)
            {
                Object.DestroyImmediate(allAnimators[i]);
            }
        }

        if (animator.avatar == null || !animator.avatar.isHuman)
        {
            Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
            for (int i = 0; i < subAssets.Length; i++)
            {
                if (subAssets[i] is Avatar av && av.isHuman)
                {
                    animator.avatar = av;
                    break;
                }
            }
        }

        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AdanControllerPath);
        if (animator.avatar == null || !animator.avatar.isHuman)
        {
            Debug.LogWarning("Fragmento: el Animator de " + instanceName + " no tiene un Avatar Humanoid válido.");
        }
        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogWarning("Fragmento: el Animator de " + instanceName + " no tiene RuntimeAnimatorController asignado.");
        }

        Debug.Log("Fragmento Visual " + instanceName
            + " | Scale=" + model.transform.localScale
            + " | LocalPos=" + model.transform.localPosition
            + " | Avatar=" + (animator.avatar != null ? animator.avatar.name + " (isHuman=" + animator.avatar.isHuman + ")" : "null"));

        // Verificar altura real de los pies con la animacion Idle evaluada (Based Upon: Feet).
        // Se mide con el propio Animator (arranca en Idle), igual que en el juego: SampleAnimation daba otra altura
        // en algunos modelos y los dejaba flotando o hundidos.
        if (animator.runtimeAnimatorController != null && animator.avatar != null)
        {
            GameObject probe = Object.Instantiate(model);
            probe.transform.localPosition = Vector3.zero;
            probe.transform.localRotation = Quaternion.identity;
            Animator probeAnimator = probe.GetComponentInChildren<Animator>(true);
            probeAnimator.Rebind();
            probeAnimator.Update(0.001f);
            probe.transform.localPosition = Vector3.zero;

            float probeMinY = float.MaxValue;
            Mesh tempBaked = new Mesh();
            foreach (SkinnedMeshRenderer smr in probe.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                smr.BakeMesh(tempBaked, true);
                Vector3[] verts = tempBaked.vertices;
                for (int v = 0; v < verts.Length; v++)
                {
                    float wy = smr.transform.TransformPoint(verts[v]).y;
                    if (wy < probeMinY)
                    {
                        probeMinY = wy;
                    }
                }
            }
            Object.DestroyImmediate(tempBaked);
            Object.DestroyImmediate(probe);

            if (probeMinY < float.MaxValue && Mathf.Abs(probeMinY) > 0.01f)
            {
                model.transform.localPosition = new Vector3(0f, -probeMinY, 0f);
                Debug.Log("Fragmento Visual " + instanceName + " ajuste Idle pies | ProbeMinY=" + probeMinY + " -> NewLocalPos=" + model.transform.localPosition);
            }
        }
        return animator;
    }

    private static bool TryComputeSharedMeshBounds(Transform modelRoot, Renderer[] renderers, out Bounds combined)
    {
        combined = default;
        bool initialized = false;
        if (renderers == null)
        {
            return false;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null)
            {
                continue;
            }

            Mesh mesh = null;
            if (renderers[i] is SkinnedMeshRenderer smr)
            {
                mesh = smr.sharedMesh;
            }
            else if (renderers[i].TryGetComponent<MeshFilter>(out MeshFilter mf))
            {
                mesh = mf.sharedMesh;
            }

            if (mesh == null)
            {
                continue;
            }

            Bounds localMeshBounds = mesh.bounds;
            Vector3 cMin = localMeshBounds.min;
            Vector3 cMax = localMeshBounds.max;
            Bounds b = default;
            for (int cx = 0; cx < 2; cx++)
            {
                for (int cy = 0; cy < 2; cy++)
                {
                    for (int cz = 0; cz < 2; cz++)
                    {
                        Vector3 corner = new Vector3(cx == 0 ? cMin.x : cMax.x, cy == 0 ? cMin.y : cMax.y, cz == 0 ? cMin.z : cMax.z);
                        Vector3 p = modelRoot.InverseTransformPoint(renderers[i].transform.TransformPoint(corner));
                        if (cx == 0 && cy == 0 && cz == 0)
                        {
                            b = new Bounds(p, Vector3.zero);
                        }
                        else
                        {
                            b.Encapsulate(p);
                        }
                    }
                }
            }

            if (!initialized)
            {
                combined = b;
                initialized = true;
            }
            else
            {
                combined.Encapsulate(b);
            }
        }

        return initialized;
    }

    /// <summary>Punto de entrada por consola para configurar Y Bot y regenerar únicamente Nivel 5 y Nivel 6 (Fase 5B).</summary>
    public static void BuildFase5BFromCommandLine()
    {
        adanAssetsPrepared = false;
        PrepareAdanManiquiAssets();
        BuildNivel5();
        BuildNivel6();
    }
}
