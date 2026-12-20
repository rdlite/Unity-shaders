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
        private MaterialProperty _specularTypeProp;
        private MaterialProperty _rampThresholdProp;
        private MaterialProperty _rampSmoothingProp;
        private MaterialProperty _bandsCountProp;
        private MaterialProperty _shadingMapProp;
        private MaterialProperty _shadingTilingProp;
        private MaterialProperty _shadingCutoffProp;
        private MaterialProperty _specularColorProp;
        private MaterialProperty _specularSizeProp;
        private MaterialProperty _specularSmoothingProp;
        private MaterialProperty _bumpMapProp;
        private MaterialProperty _bumpScaleProp;
        private MaterialProperty _emissionMapProp;
        private MaterialProperty _emissionColorProp;
        private MaterialProperty _rimColorProp;
        private MaterialProperty _rimMinProp;
        private MaterialProperty _rimMaxProp;
        private MaterialProperty _hairShiftStrengthProp;
        private MaterialProperty _hairHighlihtSpecExponentProp;
        private MaterialProperty _hairSpecExponentProp;
        private MaterialProperty _hairHighlightStrengthProp;
        private MaterialProperty _outlineEnabledProp;
        private MaterialProperty _outlineWidthProp;
        private MaterialProperty _outlineColorProp;

        private readonly float _rightAlignSpace = 145f;
        private readonly float _toggleAlignSpace = 16f;
        private readonly Color _enabledTextColor = new Color(0.75f, 0.75f, 0.75f);
        private readonly Color _disabledTextColor = new Color(0.5f, 0.5f, 0.5f);

        private enum ShadingType
        {
            Ramp = 0,
            Crisp = 1,
            Bands = 2,
            Texture = 3,
        }

        private enum SpecularType
        {
            BlinnPhong = 0,
            KajiyaKay = 1,
        }

        public override void OnGUI(MaterialEditor materialEditorIn, MaterialProperty[] properties)
        {
            if (materialEditorIn == null)
                throw new ArgumentNullException(nameof(materialEditorIn));

            MaterialEditor = materialEditorIn;

            FindProperties(properties);
            DrawGUI();
        }

        public override void AssignNewShaderToMaterial(Material material, Shader oldShader, Shader newShader)
        {
            base.AssignNewShaderToMaterial(material, oldShader, newShader);
            bool isOutlineEnabled = material.IsKeywordEnabled(ShaderKeywordStrings._OUTLINE_ON);
            material.SetShaderPassEnabled("Outline", isOutlineEnabled);
        }
        
        private void FindProperties(MaterialProperty[] properties)
        {
            _baseMapProp = FindProperty("_BaseMap", properties, false);
            _tintColorProp = FindProperty("_TintColor", properties, false);
            _shadowColorProp = FindProperty("_ShadowColor", properties, false);

            _shadingTypeProp = FindProperty("_ShadingType", properties, false);
            _rampThresholdProp = FindProperty("_RampThreshold", properties, false);
            _rampSmoothingProp = FindProperty("_RampSmoothing", properties, false);
            _bandsCountProp = FindProperty("_BandsCount", properties, false);
            _shadingMapProp = FindProperty("_ShadingMap", properties, false);
            _shadingTilingProp = FindProperty("_ShadingTiling", properties, false);
            _shadingCutoffProp = FindProperty("_ShadowCutoff", properties, false);

            _specularTypeProp = FindProperty("_SpecularType", properties, false);
            _specularColorProp = FindProperty("_SpecularColor", properties, false);
            _specularSizeProp = FindProperty("_SpecSize", properties, false);
            _specularSmoothingProp = FindProperty("_SpecSmoothing", properties, false);
            _hairShiftStrengthProp = FindProperty("_HairShiftStrength", properties, false);
            _hairSpecExponentProp = FindProperty("_HairSpecExponent", properties, false);
            _hairHighlihtSpecExponentProp = FindProperty("_HairHighlihtSpecExponent", properties, false);
            _hairHighlightStrengthProp = FindProperty("_HairHighlightStrength", properties, false);

            _bumpMapProp = FindProperty("_BumpMap", properties, false);
            _bumpScaleProp = FindProperty("_BumpScale", properties, false);

            _emissionMapProp = FindProperty("_EmissionMap", properties, false);
            _emissionColorProp = FindProperty("_EmissionColor", properties, false);

            _rimColorProp = FindProperty("_RimColor", properties, false);
            _rimMinProp = FindProperty("_RimMin", properties, false);
            _rimMaxProp = FindProperty("_RimMax", properties, false);

            _outlineEnabledProp = FindProperty("_EnableOutline", properties, false);
            _outlineWidthProp = FindProperty("_OutlineWidth", properties, false);
            _outlineColorProp = FindProperty("_OutlineColor", properties, false);
        }

        private void DrawGUI()
        {
            DrawBaseOptions();
            DrawShadingOptions();
            DrawSpecularOptions();
            DrawNormalOptions();
            DrawEmissionOptions();
            DrawRimOptions();
            DrawOutlineOptions();
            DrawOtherOptions();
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

            EditorGUI.showMixedValue = _shadingTypeProp.hasMixedValue;
            EditorGUI.BeginChangeCheck();

            ShadingType currentMode = (ShadingType)_shadingTypeProp.floatValue;
            currentMode = (ShadingType)EditorGUILayout.EnumPopup("Type", currentMode);

            if (EditorGUI.EndChangeCheck())
            {
                MaterialEditor.RegisterPropertyChangeUndo("Change Shading Type");
                _shadingTypeProp.floatValue = (float)currentMode;

                foreach (UnityEngine.Object obj in MaterialEditor.targets)
                {
                    if (obj is Material mat)
                    {
                        UpdateShadingKeywords(mat, currentMode);
                        EditorUtility.SetDirty(mat);
                    }
                }
            }
            EditorGUI.showMixedValue = false;

            if (!_shadingTypeProp.hasMixedValue)
            {
                switch (currentMode)
                {
                    case ShadingType.Bands:
                        MaterialEditor.RangeProperty(_rampThresholdProp, "Threshold");
                        MaterialEditor.RangeProperty(_rampSmoothingProp, "Smoothing");
                        _bandsCountProp.floatValue = EditorGUILayout.IntSlider("Bands Count", Mathf.RoundToInt(_bandsCountProp.floatValue), 2, 10);
                        break;
                    case ShadingType.Ramp:
                        MaterialEditor.RangeProperty(_rampThresholdProp, "Threshold");
                        MaterialEditor.RangeProperty(_rampSmoothingProp, "Smoothing");
                        break;
                    case ShadingType.Crisp:
                        MaterialEditor.RangeProperty(_rampThresholdProp, "Threshold");
                        break;
                    case ShadingType.Texture:
                        MaterialEditor.TexturePropertySingleLine(new GUIContent("Shading map"), _shadingMapProp);
                        MaterialEditor.FloatProperty(_shadingTilingProp, "Tiling");
                        MaterialEditor.RangeProperty(_shadingCutoffProp, "Cutoff");
                        break;
                }
            }

            DrawEditorLine();
        }

        private void UpdateShadingKeywords(Material material, ShadingType mode)
        {
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SHADING_RAMP, mode == ShadingType.Ramp);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SHADING_CRISP, mode == ShadingType.Crisp);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SHADING_BANDS, mode == ShadingType.Bands);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SHADING_TEXTURE, mode == ShadingType.Texture);
        }

        private void UpdateSpecularKeywords(Material material, SpecularType mode)
        {
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SPECULAR_BP, mode == SpecularType.BlinnPhong);
            CoreUtils.SetKeyword(material, ShaderKeywordStrings._SPECULAR_KK, mode == SpecularType.KajiyaKay);
        }

        private void DrawSpecularOptions()
        {
            if (DrawKeywordHeader("Specular", ShaderKeywordStrings._SPECULAR_ON))
            {
                EditorGUI.showMixedValue = _specularTypeProp.hasMixedValue;
                EditorGUI.BeginChangeCheck();

                SpecularType currentMode = (SpecularType)_specularTypeProp.floatValue;
                currentMode = (SpecularType)EditorGUILayout.EnumPopup("Type", currentMode);

                if (EditorGUI.EndChangeCheck())
                {
                    MaterialEditor.RegisterPropertyChangeUndo("Change Specular Type");
                    _specularTypeProp.floatValue = (float)currentMode;

                    foreach (UnityEngine.Object obj in MaterialEditor.targets)
                    {
                        if (obj is Material mat)
                        {
                            UpdateSpecularKeywords(mat, currentMode);
                            EditorUtility.SetDirty(mat);
                        }
                    }
                }

                EditorGUI.showMixedValue = false;

                MaterialEditor.ColorProperty(_specularColorProp, "Color");
                MaterialEditor.RangeProperty(_specularSizeProp, "Size");
                MaterialEditor.RangeProperty(_specularSmoothingProp, "Smoothing");

                if (currentMode == SpecularType.KajiyaKay)
                {
                    MaterialEditor.RangeProperty(_hairHighlightStrengthProp, "Hair Highlight Strength");
                    MaterialEditor.FloatProperty(_hairShiftStrengthProp, "Hair Shift Strength");
                    MaterialEditor.FloatProperty(_hairSpecExponentProp, "Hair Specular Exp");
                    MaterialEditor.FloatProperty(_hairHighlihtSpecExponentProp, "Hair Highlight Specular");
                }
            }

            DrawEditorLine();
        }

        private void DrawNormalOptions()
        {
            if (DrawKeywordHeader("Normal mapping", ShaderKeywordStrings._NORMALMAP))
            {
                MaterialEditor.TexturePropertySingleLine(new GUIContent("Normal map"), _bumpMapProp, _bumpScaleProp);
            }

            DrawEditorLine();
        }

        private void DrawEmissionOptions()
        {
            if (DrawKeywordHeader("Emission", ShaderKeywordStrings._EMISSION))
            {
                MaterialEditor.TexturePropertySingleLine(new GUIContent("Emission map"), _emissionMapProp);
                MaterialEditor.ColorProperty(_emissionColorProp, "Color");
            }

            DrawEditorLine();
        }

        private void DrawRimOptions()
        {
            if (DrawKeywordHeader("Rim", ShaderKeywordStrings._RIM))
            {
                MaterialEditor.ColorProperty(_rimColorProp, "Color");
                MaterialEditor.RangeProperty(_rimMinProp, "Min");
                MaterialEditor.RangeProperty(_rimMaxProp, "Max");
            }

            DrawEditorLine();
        }

        private void DrawOutlineOptions()
        {
            if (DrawKeywordHeader("Outline", ShaderKeywordStrings._OUTLINE_ON))
            {
                MaterialEditor.ColorProperty(_outlineColorProp, "Color");
                MaterialEditor.RangeProperty(_outlineWidthProp, "Width");
            }

            DrawEditorLine();
        }

        private void DrawOtherOptions()
        {
            GetShaderFieldState("_ReceiveShadows", out bool isEnabled, out bool hasMixedValues);

            EditorGUILayout.LabelField("Other", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Receive Shadows");

            EditorGUI.showMixedValue = hasMixedValues;
            EditorGUI.BeginChangeCheck();

            bool newState = EditorGUILayout.Toggle("", isEnabled, GUILayout.Width(_toggleAlignSpace));

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObjects(MaterialEditor.targets, $"Toggle receive shadows");
                foreach (UnityEngine.Object obj in MaterialEditor.targets)
                {
                    if (obj is Material mat)
                    {
                        mat.SetFloat("_ReceiveShadows", newState ? 1.0f : 0.0f);
                        EditorUtility.SetDirty(mat);
                    }
                }
                isEnabled = newState;
                hasMixedValues = false;
            }

            EditorGUI.showMixedValue = false;

            GUILayout.Space(_rightAlignSpace);
            EditorGUILayout.EndHorizontal();

            MaterialEditor.RenderQueueField();
        }

        private bool DrawKeywordHeader(string headerName, string keyword)
        {
            GetKeywordState(keyword, out bool isEnabled, out bool hasMixedValues);

            var headerStyle = GetTextStyleByEnable(isEnabled || hasMixedValues, true);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(headerName, headerStyle);

            EditorGUI.showMixedValue = hasMixedValues;
            EditorGUI.BeginChangeCheck();

            bool newState = EditorGUILayout.Toggle(GUIContent.none, isEnabled, GUILayout.Width(_toggleAlignSpace));

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObjects(MaterialEditor.targets, $"Toggle {headerName}");
                foreach (UnityEngine.Object obj in MaterialEditor.targets)
                {
                    if (obj is Material mat)
                    {
                        CoreUtils.SetKeyword(mat, keyword, newState);

                        if (keyword == ShaderKeywordStrings._OUTLINE_ON)
                        {
                            mat.SetShaderPassEnabled("Outline", mat.IsKeywordEnabled(ShaderKeywordStrings._OUTLINE_ON));
                        }

                        EditorUtility.SetDirty(mat);
                    }
                }
                isEnabled = newState;
                hasMixedValues = false;
            }

            EditorGUI.showMixedValue = false;

            GUILayout.Space(_rightAlignSpace);
            EditorGUILayout.EndHorizontal();

            return isEnabled && !hasMixedValues;
        }

        private void GetKeywordState(string keyword, out bool isEnabled, out bool hasMixedValues)
        {
            isEnabled = false;
            hasMixedValues = false;

            UnityEngine.Object[] targets = MaterialEditor.targets;
            if (targets == null || targets.Length == 0)
                return;

            if (targets[0] is Material firstMat)
                isEnabled = firstMat.IsKeywordEnabled(keyword);

            for (int i = 1; i < targets.Length; i++)
            {
                if (targets[i] is Material mat && mat.IsKeywordEnabled(keyword) != isEnabled)
                {
                    hasMixedValues = true;
                    break;
                }
            }
        }

        private void GetShaderFieldState(string fieldName, out bool isEnabled, out bool hasMixedValues)
        {
            isEnabled = false;
            hasMixedValues = false;
            UnityEngine.Object[] targets = MaterialEditor.targets;
            if (targets == null || targets.Length == 0)
                return;
            if (targets[0] is Material firstMat)
                isEnabled = firstMat.GetFloat(fieldName) > 0.5f;
            for (int i = 1; i < targets.Length; i++)
            {
                if (targets[i] is Material mat && (mat.GetFloat(fieldName) > 0.5f) != isEnabled)
                {
                    hasMixedValues = true;
                    break;
                }
            }
        }

        private void DrawEditorLine()
        {
            EditorGUILayout.Space();
            Rect rect = EditorGUILayout.GetControlRect(false, 2f);
            rect.height = 1f;
            EditorGUI.DrawRect(rect, new Color(0.12f, 0.12f, 0.12f, 1f));
            rect.y += 1f;
            EditorGUI.DrawRect(rect, new Color(0.32f, 0.32f, 0.32f, 1f));
            EditorGUILayout.Space();
        }

        private void DrawDefaultHeader(string headerName)
        {
            var headerStyle = GetTextStyleByEnable(true, true);
            EditorGUILayout.LabelField(headerName, headerStyle);
        }

        private GUIStyle GetTextStyleByEnable(bool enabled, bool bold)
        {
            GUIStyle headerStyle = new GUIStyle(bold ? EditorStyles.boldLabel : EditorStyles.label);
            headerStyle.normal.textColor = enabled ? _enabledTextColor : _disabledTextColor;
            return headerStyle;
        }
    }
}