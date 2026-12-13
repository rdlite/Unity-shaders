using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShadersShowreel
{
    // copypasted from UnityEditor.Rendering.Universal.ShaderGUI.LitShader

    public class LitGUI
    {
        public static class Styles
        {
            public static GUIContent metallicMapText = EditorGUIUtility.TrTextContent("Metallic Map", "Sets and configures the map for the Metallic workflow.");

            public static GUIContent smoothnessText = EditorGUIUtility.TrTextContent("Smoothness", "Controls the spread of highlights and reflections on the surface.");

            public static GUIContent highlightsText = EditorGUIUtility.TrTextContent("Specular Highlights", "When enabled, the Material reflects the shine from direct lighting.");

            public static GUIContent reflectionsText = EditorGUIUtility.TrTextContent("Environment Reflections", "When enabled, the Material samples reflections from the nearest Reflection Probes or Lighting Probe.");

            public static GUIContent occlusionText = EditorGUIUtility.TrTextContent("Occlusion Map", "Sets an occlusion map to simulate shadowing from ambient lighting.");
        }

        public struct LitProperties
        {
            public MaterialProperty metallicMap;

            public MaterialProperty smoothness;

            public MaterialProperty bumpMapProp;

            public MaterialProperty bumpScaleProp;

            public MaterialProperty occlusionStrength;

            public MaterialProperty occlusionMap;

            public MaterialProperty highlights;

            public MaterialProperty reflections;

            public LitProperties(MaterialProperty[] properties)
            {
                metallicMap = BaseShaderEditor.FindProperty("_MetallicMap", properties);
                smoothness = BaseShaderEditor.FindProperty("_Smoothness", properties, propertyIsMandatory: false);
                bumpMapProp = BaseShaderEditor.FindProperty("_BumpMap", properties, propertyIsMandatory: false);
                bumpScaleProp = BaseShaderEditor.FindProperty("_BumpScale", properties, propertyIsMandatory: false);
                occlusionStrength = BaseShaderEditor.FindProperty("_OcclusionStrength", properties, propertyIsMandatory: false);
                occlusionMap = BaseShaderEditor.FindProperty("_OcclusionMap", properties, propertyIsMandatory: false);
                highlights = BaseShaderEditor.FindProperty("_SpecularHighlights", properties, propertyIsMandatory: false);
                reflections = BaseShaderEditor.FindProperty("_EnvironmentReflections", properties, propertyIsMandatory: false);
            }
        }

        public static void Inputs(LitProperties properties, MaterialEditor materialEditor, Material material)
        {
            DoMetallicArea(properties, materialEditor, material);
            BaseShaderEditor.DrawNormalArea(materialEditor, properties.bumpMapProp, properties.bumpScaleProp);

            if (properties.occlusionMap != null)
            {
                materialEditor.TexturePropertySingleLine(Styles.occlusionText, properties.occlusionMap, (properties.occlusionMap.textureValue != null) ? properties.occlusionStrength : null);
            }
        }

        public static void DoMetallicArea(LitProperties properties, MaterialEditor materialEditor, Material material)
        {
            materialEditor.TexturePropertySingleLine(Styles.metallicMapText, properties.metallicMap, null);

            if (properties.metallicMap.textureValue != null)
            {
                DoSmoothness(materialEditor, material, properties.smoothness);
            }
        }

        public static void DoSmoothness(MaterialEditor materialEditor, Material material, MaterialProperty smoothness)
        {
            EditorGUI.indentLevel += 2;
            materialEditor.ShaderProperty(smoothness, Styles.smoothnessText);
            EditorGUI.indentLevel -= 2;
        }

        public static void SetMaterialKeywords(Material material)
        {
            if (material.HasProperty("_OcclusionMap"))
                CoreUtils.SetKeyword(material, "_OCCLUSIONMAP", 
                    material.GetTexture("_OcclusionMap"));

            if (material.HasProperty("_SpecularHighlights"))
                CoreUtils.SetKeyword(material, "_SPECULARHIGHLIGHTS_OFF",
                    material.GetFloat("_SpecularHighlights") == 0.0f);

            if (material.HasProperty("_EnvironmentReflections"))
                CoreUtils.SetKeyword(material, "_ENVIRONMENTREFLECTIONS_OFF",
                    material.GetFloat("_EnvironmentReflections") == 0.0f);
        }
    }
}