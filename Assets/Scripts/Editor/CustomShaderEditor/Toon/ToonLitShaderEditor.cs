using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShadersShowreel
{
    public class ToonLitShaderEditor : ShaderGUI
    {
        protected MaterialEditor MaterialEditor { get; set; }

        private MaterialProperty _baseMapProp;
        private MaterialProperty _tintColorProp;
        private MaterialProperty _shadowColorProp;
        private MaterialProperty _shadingTypeProp;
        private MaterialProperty _rampThreshold;
        private MaterialProperty _rampSmoothing;
        private MaterialProperty _specularColor;
        private MaterialProperty _specularSize;
        private MaterialProperty _specularSmoothing;
        private MaterialProperty _bumpMapProp;
        private MaterialProperty _bumpScaleProp;
        private MaterialProperty _emissionMapProp;
        private MaterialProperty _emissionColor;
        private MaterialProperty _rimColor;
        private MaterialProperty _rimMin;
        private MaterialProperty _rimMax;

        public bool SpecularEnabled = false;
        public bool NormalMappingEnabled = false;
        public bool EmissionEnabled = false;
        public bool RimEnabled = false;

        public bool IsFirstOpen = true;

        public override void OnGUI(MaterialEditor materialEditorIn, MaterialProperty[] properties)
        {
            if (materialEditorIn == null)
                throw new ArgumentNullException("materialEditorIn");

            MaterialEditor = materialEditorIn;
            Material material = MaterialEditor.target as Material;

            if (IsFirstOpen)
            {
                UpdateState(material);
                IsFirstOpen = false;
            }

            FindProperties(properties);
            DrawGUI(material, materialEditorIn);

            UpdateKeywords(material, materialEditorIn);
        }

        private void UpdateState(Material material)
        {
            SpecularEnabled = CheckKeyword(material, ShaderKeywordStrings._SPECULAR_ON);
            NormalMappingEnabled = CheckKeyword(material, ShaderKeywordStrings._NORMALMAP);
            EmissionEnabled = CheckKeyword(material, ShaderKeywordStrings._EMISSION);
            RimEnabled = CheckKeyword(material, ShaderKeywordStrings._RIM);
        }

        private void DrawGUI(Material material, MaterialEditor materialEditor)
        {
            DrawBaseOptions();
            DrawShadingOptions();
            DrawSpecularOptions();
            DrawNormalOptions();
            DrawEmissionOptions();
            DrawRimOptions();
            DrawOtherOptions();
        }

        private void UpdateKeywords(Material material, MaterialEditor materialEditor)
        {
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SHADING_RAMP, (ShadingType)_shadingTypeProp.floatValue == ShadingType.Ramp);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SHADING_CRISP, (ShadingType)_shadingTypeProp.floatValue == ShadingType.Crisp);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SHADING_BANDS, (ShadingType)_shadingTypeProp.floatValue == ShadingType.Bands);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SHADING_TEXTURE, (ShadingType)_shadingTypeProp.floatValue == ShadingType.Texture);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SPECULAR_ON, SpecularEnabled);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._EMISSION, EmissionEnabled);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._RIM, RimEnabled);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._NORMALMAP, NormalMappingEnabled);

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(material);
            }
        }

        private void FindProperties(MaterialProperty[] properties)
        {
            var material = MaterialEditor?.target as Material;
            if (material == null)
                return;

            _baseMapProp = FindProperty("_BaseMap", properties, false);
            _tintColorProp = FindProperty("_TintColor", properties, false);
            _shadowColorProp = FindProperty("_ShadowColor", properties, false);

            _shadingTypeProp = FindProperty("_ShadingType", properties, false);
            _rampThreshold = FindProperty("_RampThreshold", properties, false);
            _rampSmoothing = FindProperty("_RampSmoothing", properties, false);

            _specularColor = FindProperty("_SpecularColor", properties, false);
            _specularSize = FindProperty("_SpecSize", properties, false);
            _specularSmoothing = FindProperty("_SpecSmoothing", properties, false);

            _bumpMapProp = FindProperty("_BumpMap", properties, false);
            _bumpScaleProp = FindProperty("_BumpScale", properties, false);

            _emissionMapProp = FindProperty("_EmissionMap", properties, false);
            _emissionColor = FindProperty("_EmissionColor", properties, false);

            _rimColor = FindProperty("_RimColor", properties, false);
            _rimMin = FindProperty("_RimMin", properties, false);
            _rimMax = FindProperty("_RimMax", properties, false);
        }

        private void DrawBaseOptions()
        {
            DrawDefaultHeader("Base");

            MaterialEditor.TextureProperty(_baseMapProp, "Albedo map");
            MaterialEditor.ColorProperty(_tintColorProp, "Tint color");
            MaterialEditor.ColorProperty(_shadowColorProp, "Shadow color");

            DrawEditorLine();
        }
         
        private void DrawShadingOptions()
        {
            DrawDefaultHeader("Shading");

            EditorGUI.BeginChangeCheck();

            ShadingType currentMode = (ShadingType)_shadingTypeProp.floatValue;
            currentMode = (ShadingType)EditorGUILayout.EnumPopup("Type", currentMode);

            if (EditorGUI.EndChangeCheck())
            {
                _shadingTypeProp.floatValue = (float)currentMode;
            }

            switch (currentMode)
            {
                case ShadingType.Ramp:
                    MaterialEditor.RangeProperty(_rampThreshold, "Threshold");
                    MaterialEditor.RangeProperty(_rampSmoothing, "Smoothing");
                    break;
                case ShadingType.Crisp:
                    break;
                case ShadingType.Bands:
                    break;
                case ShadingType.Texture:
                    break;
            }

            DrawEditorLine();
        }

        private void DrawSpecularOptions()
        {
            DrawEnabableHeader("Specular", ref SpecularEnabled);

            if (SpecularEnabled)
            {
                MaterialEditor.ColorProperty(_specularColor, "Color");
                MaterialEditor.RangeProperty(_specularSize, "Size");
                MaterialEditor.RangeProperty(_specularSmoothing, "Smoothing");
            }

            DrawEditorLine();
        }
        
        private void DrawNormalOptions()
        {
            DrawEnabableHeader("Normal mapping", ref NormalMappingEnabled);

            if (NormalMappingEnabled)
            {
                MaterialEditor.TexturePropertySingleLine(new GUIContent("Normal map"), _bumpMapProp, _bumpScaleProp);
            }

            DrawEditorLine();
        }
        
        private void DrawEmissionOptions()
        {
            DrawEnabableHeader("Emission", ref EmissionEnabled);

            if (EmissionEnabled)
            {
                MaterialEditor.TexturePropertySingleLine(new GUIContent("Emission map"), _emissionMapProp);
                MaterialEditor.ColorProperty(_emissionColor, "Color");
            }

            DrawEditorLine();
        }
        
        private void DrawRimOptions()
        {
            DrawEnabableHeader("Rim", ref RimEnabled);

            if (RimEnabled)
            {
                MaterialEditor.ColorProperty(_rimColor, "Color");
                MaterialEditor.RangeProperty(_rimMin, "Min");
                MaterialEditor.RangeProperty(_rimMax, "Max");
            }

            DrawEditorLine();
        }
        
        private void DrawOtherOptions()
        {
            EditorGUILayout.LabelField("Other", EditorStyles.boldLabel);
            MaterialEditor.RenderQueueField();
        }

        private void DrawEditorLine()
        {
            float height = 2;
            EditorGUILayout.Space();
            Rect rect = EditorGUILayout.GetControlRect(false, height);
            rect.height = height;
            EditorGUI.DrawRect(rect, new Color(0.12f, 0.12f, 0.12f, 1f));
            rect.y += height;
            EditorGUI.DrawRect(rect, new Color(0.32f, 0.32f, 0.32f, 1f));
            EditorGUILayout.Space();
        }

        private void DrawDefaultHeader(string headerName)
        {
            var headerStyle = GetTextStyleByEnable(true, true);
            EditorGUILayout.LabelField(headerName, headerStyle);
        }

        private void DrawEnabableHeader(string headerName, ref bool toggle)
        {
            var headerStyle = GetTextStyleByEnable(toggle, true);
            bool enabled = toggle;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(headerName, headerStyle);
            toggle = EditorGUILayout.Toggle("", enabled, GUILayout.Width(16));
            GUILayout.Space(_rightAlignSpace);
            EditorGUILayout.EndHorizontal();
        }

        private bool CheckKeyword(Material mat, string keyword)
        {
            return mat.IsKeywordEnabled(keyword);
        }

        private GUIStyle GetTextStyleByEnable(bool enabled, bool bold)
        {
            GUIStyle headerStyle = new GUIStyle(bold ? EditorStyles.boldLabel : EditorStyles.label);
            if (enabled)
                headerStyle.normal.textColor = _enabledTextColor;
            else
                headerStyle.normal.textColor = _disabledTextColor;
            return headerStyle;
        }

        private enum ShadingType
        {
            Ramp = 0,
            Crisp = 1,
            Bands = 2,
            Texture = 3,
        }

        private float _rightAlignSpace = 145;

        private Color _enabledTextColor = new Color(0.75f, 0.75f, 0.75f);
        private Color _disabledTextColor = new Color(0.5f, 0.5f, 0.5f);
    }
}
