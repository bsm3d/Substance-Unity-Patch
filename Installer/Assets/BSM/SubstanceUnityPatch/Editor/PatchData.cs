// Substance Unity Patch
// © Benoit Saint-Moulin - 2026
// Version du fichier : 1.0.0
// Fonction du fichier : Text edits (old text, new text) that turn the Adobe Substance 3D for Unity plugin of September 2024 into the fixed version.

namespace BSM.SubstanceUnityPatch
{
    sealed class edit
    {
        public readonly string file;
        public readonly string old_text;
        public readonly string new_text;

        public edit(string file, string old_text, string new_text)
        {
            this.file = file;
            this.old_text = old_text;
            this.new_text = new_text;
        }
    }

    static class patch_data
    {
        public static readonly edit[] edits =
        {
            new edit("Connector/Unity/SubstanceLinkEditor.cs",
                @"            else 
                path = AssetDatabase.GetAssetPath(obj.GetInstanceID());",
                @"            else 
                path = AssetDatabase.GetAssetPath(obj);"),
            new edit("Editor/Scripts/Importer/SubstanceImporterEditor.cs",
                @"            _selectedInstance = _graphs.Count - 1;
            ResetTempName();",
                @"            _selectedInstance = _graphs.Count - 1;
            ResetTempName();

            ReimportWhenRendered(instanceAsset, _importer.assetPath);
        }

        /// <summary>
        /// A new copy is only fully set up after the sbsar goes through the importer, so the import is done
        /// automatically once the first render of the copy is finished.
        /// </summary>
        private static void ReimportWhenRendered(SubstanceGraphSO graph, string sbsarPath)
        {
            var timeout = EditorApplication.timeSinceStartup + 60;
            EditorApplication.CallbackFunction check = null;

            check = () =>
            {
                if (graph == null || EditorApplication.timeSinceStartup > timeout)
                {
                    EditorApplication.update -= check;
                    return;
                }

                if (!SubstanceEditorEngine.instance.TryGetHandlerFromInstance(graph, out SubstanceNativeGraph handler))
                    return;

                if (handler.InRenderWork || graph.OutputMaterial == null)
                    return;

                EditorApplication.update -= check;
                AssetDatabase.ImportAsset(sbsarPath, ImportAssetOptions.ForceUpdate);
            };

            EditorApplication.update += check;"),
            new edit("Editor/Scripts/SubstanceEditorEngine.cs",
                @"        {
            var runtimeGraphcsBehavior = FindObjectsByType<Substance.Runtime.SubstanceRuntimeGraph>(FindObjectsSortMode.None);",
                @"        {
            var runtimeGraphcsBehavior = FindObjectsByType<Substance.Runtime.SubstanceRuntimeGraph>();"),
            new edit("Editor/Scripts/Utilities/AssetCreationUtils.cs",
                @"using Adobe.Substance;
using System.IO;",
                @"using Adobe.Substance;
using System;
using System.IO;
using System.Reflection;"),
            new edit("Editor/Scripts/Utilities/AssetCreationUtils.cs",
                @"            MaterialUtils.AssignOutputTexturesToMaterial(graph);
",
                @"            MaterialUtils.AssignOutputTexturesToMaterial(graph);

            if (PluginPipelines.IsHDRP())
                ResetHDRPMaterial(graph.OutputMaterial);
"),
            new edit("Editor/Scripts/Utilities/AssetCreationUtils.cs",
                @"                EditorUtility.SetDirty(graph.OutputMaterial);

            graph.MaterialShader = graph.OutputMaterial.shader.name;",
                @"                EditorUtility.SetDirty(graph.OutputMaterial);

            graph.MaterialShader = graph.OutputMaterial.shader.name;
        }

        /// <summary>
        /// Lets HDRP finish a material created from script (keywords, stencil and render queue).
        /// Called through reflection because the plugin does not reference the HDRP assemblies.
        /// </summary>
        private static void ResetHDRPMaterial(Material material)
        {
            if (material == null)
                return;

            try
            {
                var utils = Type.GetType(""UnityEditor.Rendering.HighDefinition.HDShaderUtils, Unity.RenderPipelines.HighDefinition.Editor"");
                var reset = utils?.GetMethod(""ResetMaterialKeywords"", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Material) }, null);
                reset?.Invoke(null, new object[] { material });
            }
            catch (Exception e)
            {
                var inner = e.InnerException ?? e;
                Debug.LogWarning($""Substance: could not reset the HDRP material keywords. {inner.GetType().Name}: {inner.Message}\n{inner.StackTrace}"");
            }"),
            new edit("Editor/Scripts/Utilities/EditorTools.cs",
                @"        {
            for (int i = 0; i < ShaderUtil.GetPropertyCount(shader); i++)
            {
                if (ShaderUtil.GetPropertyType(shader, i) == ShaderUtil.ShaderPropertyType.TexEnv)
                {
                    result.Add(ShaderUtil.GetPropertyName(shader, i));",
                @"        {
            for (int i = 0; i < shader.GetPropertyCount(); i++)
            {
                if (shader.GetPropertyType(i) == UnityEngine.Rendering.ShaderPropertyType.Texture)
                {
                    result.Add(shader.GetPropertyName(i));"),
            new edit("Runtime/Runtime/Scripts/SubstanceRuntime.cs",
                @"
                _instance = FindFirstObjectByType<SubstanceRuntime>();",
                @"
                _instance = FindAnyObjectByType<SubstanceRuntime>();"),
            new edit("Runtime/Scripts/Render Pipelines/PluginPipelines.cs",
                @"        private static string currentText = ""UNKNOWN"";

        public static Pipeline GetCurrent()
        {",
                @"        private static string currentText = ""UNKNOWN"";
        private static RenderPipelineAsset lastAsset = null;
        private static bool detected = false;

        public static Pipeline GetCurrent()
        {
            Refresh();"),
            new edit("Runtime/Scripts/Render Pipelines/PluginPipelines.cs",
                @"        public static string GetCurrentText()
        {",
                @"        public static string GetCurrentText()
        {
            Refresh();"),
            new edit("Runtime/Scripts/Render Pipelines/PluginPipelines.cs",
                @"                    break;
            }",
                @"                    break;
            }

            // The override stays valid until the active pipeline asset changes.
            lastAsset = GetActiveAsset();
            detected = true;"),
            new edit("Runtime/Scripts/Render Pipelines/PluginPipelines.cs",
                @"        public static bool IsUNKNOWN()
        {",
                @"        public static bool IsUNKNOWN()
        {
            Refresh();"),
            new edit("Runtime/Scripts/Render Pipelines/PluginPipelines.cs",
                @"        public static bool IsDEFAULT()
        {",
                @"        public static bool IsDEFAULT()
        {
            Refresh();"),
            new edit("Runtime/Scripts/Render Pipelines/PluginPipelines.cs",
                @"        public static bool IsHDRP()
        {",
                @"        public static bool IsHDRP()
        {
            Refresh();"),
            new edit("Runtime/Scripts/Render Pipelines/PluginPipelines.cs",
                @"        public static bool IsURP()
        {",
                @"        public static bool IsURP()
        {
            Refresh();"),
            new edit("Runtime/Scripts/Render Pipelines/PluginPipelines.cs",
                @"        {
            if (IsUNKNOWN())
            {
                if (UnityPipeline.IsHDRP())
                    SetCurrent(Pipeline.HDRP);
                else if (UnityPipeline.IsURP())
                    SetCurrent(Pipeline.URP);
                else
                    SetCurrent(Pipeline.DEFAULT);
            }",
                @"        {
            Refresh();
        }

        // The pipeline is read lazily so it is also known in builds (the editor setup never runs there)
        // and it follows a pipeline asset or quality level change without a domain reload.
        private static void Refresh()
        {
            var asset = GetActiveAsset();

            if (detected && asset == lastAsset)
                return;

            lastAsset = asset;
            detected = true;

            if (UnityPipeline.IsHDRP(asset))
                SetDetected(Pipeline.HDRP, ""HDRP"");
            else if (UnityPipeline.IsURP(asset))
                SetDetected(Pipeline.URP, ""URP"");
            else
                SetDetected(Pipeline.DEFAULT, ""DEFAULT"");
        }

        private static void SetDetected(Pipeline pipeline, string text)
        {
            current = pipeline;
            currentText = text;
        }

        private static RenderPipelineAsset GetActiveAsset()
        {
            var asset = GraphicsSettings.currentRenderPipeline;

            if (asset == null)
                asset = GraphicsSettings.defaultRenderPipeline;

            return asset;"),
            new edit("Runtime/Scripts/Render Pipelines/PluginPipelines.cs",
                @"        {
            public static bool IsHDRP()
            {
#if UNITY_2019_3_OR_NEWER
                var asset = GraphicsSettings.renderPipelineAsset?.GetType()?.ToString();

                if ((asset != null) && (asset.Contains(""HDRenderPipelineAsset"")))
                {
                    return true;
                }

                return false;
#else
                return false;
#endif
            }

            public static bool IsURP()
            {
#if UNITY_2019_3_OR_NEWER
                var asset = GraphicsSettings.renderPipelineAsset?.GetType()?.ToString();

                if ((asset != null) && (asset.Contains(""UniversalRenderPipelineAsset"") || asset.Contains(""LightweightRenderPipelineAsset"")))
                {
                    return true;
                }

                return false;
#else
                return false;
#endif",
                @"        {
            public static bool IsHDRP(RenderPipelineAsset asset)
            {
                if (asset == null)
                    return false;

                return asset.GetType().ToString().Contains(""HDRenderPipelineAsset"");
            }

            public static bool IsURP(RenderPipelineAsset asset)
            {
                if (asset == null)
                    return false;

                var name = asset.GetType().ToString();
                return name.Contains(""UniversalRenderPipelineAsset"") || name.Contains(""LightweightRenderPipelineAsset"");"),
            new edit("Runtime/Scripts/Unity Objects/Inputs/ISubstanceInput.cs",
                @"    /// Interface for representing all the different types of substance graph inputs.
    /// </summary>",
                @"    /// Interface for representing all the different types of substance graph inputs.
    /// </summary>
    [System.Serializable]"),
            new edit("Runtime/Scripts/Utilities/MaterialUtils.cs",
                @"            graph.OutputMaterial.SetFloat(""_OcclusionStrength"", 1.0f);",
                @"            graph.OutputMaterial.SetFloat(""_OcclusionStrength"", 1.0f);

            if (PluginPipelines.IsHDRP())
                ApplyHDRPKeywords(graph.OutputMaterial);"),
            new edit("Runtime/Scripts/Utilities/MaterialUtils.cs",
                @"        {
            if (GraphicsSettings.renderPipelineAsset?.defaultMaterial != null)
                return GraphicsSettings.renderPipelineAsset.defaultMaterial.shader;

            if (PluginPipelines.IsHDRP())
                return Shader.Find(HDRPShaderName);
            else if (PluginPipelines.IsURP())
                return Shader.Find(URPShaderName);",
                @"        {
            // The pipeline decides first: the default material of a pipeline asset is not always its Lit shader.
            if (PluginPipelines.IsHDRP())
            {
                var hdrpShader = Shader.Find(HDRPShaderName);

                if (hdrpShader != null)
                    return hdrpShader;
            }
            else if (PluginPipelines.IsURP())
            {
                var urpShader = Shader.Find(URPShaderName);

                if (urpShader != null)
                    return urpShader;
            }

            if (GraphicsSettings.defaultRenderPipeline?.defaultMaterial != null)
                return GraphicsSettings.defaultRenderPipeline.defaultMaterial.shader;"),
            new edit("Runtime/Scripts/Utilities/MaterialUtils.cs",
                @"            }
        }
     ",
                @"            }
        }
     
        /// <summary>
        /// Sets the HDRP Lit keywords that match the textures assigned to the material.
        /// A material built from script does not get them, so the normal, mask, height and emissive maps would be ignored.
        /// </summary>
        public static void ApplyHDRPKeywords(Material material)
        {
            if (material == null)
                return;

            SetKeyword(material, ""_NORMALMAP"", HasTexture(material, ""_NormalMap""));
            SetKeyword(material, ""_NORMALMAP_TANGENT_SPACE"", true);
            SetKeyword(material, ""_MASKMAP"", HasTexture(material, ""_MaskMap""));
            SetKeyword(material, ""_HEIGHTMAP"", HasTexture(material, ""_HeightMap""));

            var hasEmissive = HasTexture(material, ""_EmissiveColorMap"");
            SetKeyword(material, ""_EMISSIVE_COLOR_MAP"", hasEmissive);

            if (hasEmissive)
            {
                material.SetColor(""_EmissiveColor"", Color.white);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
        }

        private static bool HasTexture(Material material, string property)
        {
            return material.HasProperty(property) && material.GetTexture(property) != null;
        }

        private static void SetKeyword(Material material, string keyword, bool enabled)
        {
            if (enabled)
                material.EnableKeyword(keyword);
            else
                material.DisableKeyword(keyword);
        }
"),
            new edit("Runtime/Scripts/Utilities/MaterialUtils.cs",
                @"                material.SetTexture(newString, texture);",
                @"                material.SetTexture(newString, texture);

            if (PluginPipelines.IsHDRP())
                ApplyHDRPKeywords(material);"),
            new edit("Runtime/Scripts/Utilities/MaterialUtils.cs",
                @"            var emissionTextureName = GetTextureMappingDictionary()[""emissive""];",
                @"            var emissionTextureName = GetTextureMappingDictionary()[""emissive""];

            if (PluginPipelines.IsHDRP())
            {
                ApplyHDRPKeywords(material);

                if (material.GetTexture(emissionTextureName) == null)
                {
                    material.SetColor(""_EmissiveColor"", Color.black);
                    material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
                }

                return;
            }"),
        };
    }
}
