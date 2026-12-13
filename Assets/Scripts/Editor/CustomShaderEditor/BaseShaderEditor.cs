using System;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShadersShowreel
{
    public class BaseShaderEditor : ShaderGUI
    {
        // Surface Input props

        protected MaterialEditor MaterialEditor { get; set; }

        protected MaterialProperty BaseMapProp { get; set; }
        protected MaterialProperty BaseColorProp { get; set; }
        protected MaterialProperty EmissionMapProp { get; set; }
        protected MaterialProperty EmissionColorProp { get; set; }
        protected MaterialProperty ReceiveShadowsProp { get; set; }

        // Other props

        private readonly MaterialHeaderScopeList _materialScopeList = new MaterialHeaderScopeList(uint.MaxValue);
        protected virtual uint MaterialFilter => uint.MaxValue;
        public bool FirstTimeApply = true;

        // Draw GUI

        public virtual void OnOpenGUI(Material material, MaterialEditor materialEditor)
        {
            var filter = (Expandable)MaterialFilter;

            if (filter.HasFlag(Expandable.SurfaceOptions))
                _materialScopeList.RegisterHeaderScope(Styles.SurfaceOptions, (uint)Expandable.SurfaceOptions, DrawSurfaceOptions);

            if (filter.HasFlag(Expandable.SurfaceInputs))
                _materialScopeList.RegisterHeaderScope(Styles.SurfaceInputs, (uint)Expandable.SurfaceInputs, DrawSurfaceInputs);

            if (filter.HasFlag(Expandable.Advanced))
                _materialScopeList.RegisterHeaderScope(Styles.AdvancedLabel, (uint)Expandable.Advanced, DrawAdvancedOptions);
        }

        public override void OnGUI(MaterialEditor materialEditorIn, MaterialProperty[] properties)
        {
            if (materialEditorIn == null)
                throw new ArgumentNullException("materialEditorIn");

            MaterialEditor = materialEditorIn;
            Material material = MaterialEditor.target as Material;

            FindProperties(properties);

            if (FirstTimeApply)
            {
                OnOpenGUI(material, materialEditorIn);
                FirstTimeApply = false;
            }

            ShaderPropertiesGUI(material);
        }

        public virtual void FindProperties(MaterialProperty[] properties)
        {
            var material = MaterialEditor?.target as Material;
            if (material == null)
                return;

            BaseMapProp = FindProperty("_BaseMap", properties, false);
            BaseColorProp = FindProperty("_BaseColor", properties, false);
            EmissionMapProp = FindProperty("_EmissionMap", properties, false);
            EmissionColorProp = FindProperty("_EmissionColor", properties, false);
            ReceiveShadowsProp = FindProperty("_ReceiveShadows", properties, false);
        }

        public new static MaterialProperty FindProperty(string propertyName, MaterialProperty[] properties)
        {
            return FindProperty(propertyName, properties, true);
        }

        public new static MaterialProperty FindProperty(string propertyName, MaterialProperty[] properties, bool propertyIsMandatory)
        {
            for (int index = 0; index < properties.Length; ++index)
            {
                if (properties[index] != null && properties[index].name == propertyName)
                    return properties[index];
            }
            if (propertyIsMandatory)
                throw new ArgumentException("Could not find MaterialProperty: '" + propertyName + "', Num properties: " + (object)properties.Length);
            return null;
        }

        public void ShaderPropertiesGUI(Material material)
        {
            _materialScopeList.DrawHeaders(MaterialEditor, material);
        }

        public virtual void DrawSurfaceOptions(Material material)
        {
            DrawFloatToggleProperty(Styles.receiveShadowText, ReceiveShadowsProp);
        }

        public virtual void DrawSurfaceInputs(Material material)
        {
            MaterialEditor.TexturePropertySingleLine(Styles.baseMap, BaseMapProp, BaseColorProp);
        }

        public virtual void DrawAdvancedOptions(Material material)
        {
            //bool autoQueueControl = GetAutomaticQueueControlSetting(material);
            //if (autoQueueControl)
            //    DrawQueueOffsetField();
            //materialEditor.EnableInstancingField();
            //DrawMotionVectorOptions(material);

            //DrawXRMotionVectorsPassOption(material);
        }

        private void DrawEmissionTextureProperty()
        {
            if ((EmissionMapProp == null) || (EmissionColorProp == null))
                return;

            using (new EditorGUI.IndentLevelScope(2))
            {
                MaterialEditor.TexturePropertyWithHDRColor(Styles.emissionMap, EmissionMapProp, EmissionColorProp, false);
            }
        }

        protected virtual void DrawEmissionProperties(Material material, bool keyword)
        {
            var emissive = true;

            if (!keyword)
            {
                DrawEmissionTextureProperty();
            }
            else
            {
                emissive = MaterialEditor.EmissionEnabledProperty();
                using (new EditorGUI.DisabledScope(!emissive))
                {
                    DrawEmissionTextureProperty();
                }
            }

            if ((EmissionMapProp != null) && (EmissionColorProp != null))
            {
                var hadEmissionTexture = EmissionMapProp?.textureValue != null;
                var brightness = EmissionColorProp.colorValue.maxColorComponent;
                if (EmissionMapProp.textureValue != null && !hadEmissionTexture && brightness <= 0f)
                    EmissionColorProp.colorValue = Color.white;
            }
        }

        internal static void DrawFloatToggleProperty(GUIContent styles, MaterialProperty prop, int indentLevel = 0, bool isDisabled = false)
        {
            if (prop == null)
                return;

            EditorGUI.BeginDisabledGroup(isDisabled);
            EditorGUI.indentLevel += indentLevel;
            EditorGUI.BeginChangeCheck();
            MaterialEditor.BeginProperty(prop);
            bool newValue = EditorGUILayout.Toggle(styles, prop.floatValue == 1);
            if (EditorGUI.EndChangeCheck())
                prop.floatValue = newValue ? 1.0f : 0.0f;
            MaterialEditor.EndProperty();
            EditorGUI.indentLevel -= indentLevel;
            EditorGUI.EndDisabledGroup();
        }

        protected static void DrawTileOffset(MaterialEditor materialEditor, MaterialProperty textureProp)
        {
            if (textureProp != null)
                materialEditor.TextureScaleOffsetProperty(textureProp);
        }

        public static void DrawNormalArea(MaterialEditor materialEditor, MaterialProperty bumpMap, MaterialProperty bumpMapScale = null)
        {
            if (bumpMapScale != null)
            {
                materialEditor.TexturePropertySingleLine(Styles.normalMapText, bumpMap, (bumpMap.textureValue != null) ? bumpMapScale : null);
            }
            else
            {
                materialEditor.TexturePropertySingleLine(Styles.normalMapText, bumpMap);
            }
        }

        public static void SetMaterialKeywords(Material material, Action<Material> shadingModelFunc = null)
        {
            UpdateMaterialSurfaceOptions(material);

            if (material.HasProperty("_EmissionColor"))
                MaterialEditor.FixupEmissiveFlag(material);

            bool shouldEmissionBeEnabled = (material.globalIlluminationFlags & MaterialGlobalIlluminationFlags.AnyEmissive) != 0;

            CoreUtils.SetKeyword(material, ShaderKeywordStrings._EMISSION, shouldEmissionBeEnabled);

            if (material.HasProperty("_BumpMap"))
                CoreUtils.SetKeyword(material, ShaderKeywordStrings._NORMALMAP, material.GetTexture("_BumpMap"));

            shadingModelFunc?.Invoke(material);
        }

        internal static void UpdateMaterialSurfaceOptions(Material material)
        {
            if (material.HasProperty("_ReceiveShadows"))
                CoreUtils.SetKeyword(material, ShaderKeywordStrings._RECEIVE_SHADOWS_OFF, material.GetFloat("_ReceiveShadows") == 0.0f);
        }

        // Datas

        private class Styles
        {
            public static readonly GUIContent SurfaceOptions = EditorGUIUtility.TrTextContent("Surface Options");
            public static readonly GUIContent SurfaceInputs = EditorGUIUtility.TrTextContent("Surface Inputs");
            public static readonly GUIContent AdvancedLabel = EditorGUIUtility.TrTextContent("Advanced Options");

            public static readonly GUIContent baseMap = EditorGUIUtility.TrTextContent("Base Map");
            public static readonly GUIContent emissionMap = EditorGUIUtility.TrTextContent("Emission Map");
            public static readonly GUIContent normalMapText = EditorGUIUtility.TrTextContent("Normal Map");
            public static readonly GUIContent receiveShadowText = EditorGUIUtility.TrTextContent("Receive Shadows");
        }

        protected enum Expandable
        {
            SurfaceOptions = 1 << 0,
            SurfaceInputs = 1 << 1,
            Advanced = 1 << 2,
        }
    }
}