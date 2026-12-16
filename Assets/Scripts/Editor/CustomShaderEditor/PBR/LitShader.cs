using UnityEditor;
using UnityEngine;

namespace ShadersShowreel
{
    internal class LitShader : BaseShaderEditor
    {
        private LitGUI.LitProperties _litProperties;

        public override void FindProperties(MaterialProperty[] properties)
        {
            base.FindProperties(properties);
            _litProperties = new LitGUI.LitProperties(properties);
        }

        public override void DrawSurfaceOptions(Material material)
        {
            base.DrawSurfaceOptions(material);
        }

        public override void DrawSurfaceInputs(Material material)
        {
            base.DrawSurfaceInputs(material);
            LitGUI.Inputs(_litProperties, MaterialEditor, material);
            DrawEmissionProperties(material, true);
            DrawTileOffset(MaterialEditor, BaseMapProp);
        }

        public override void DrawAdvancedOptions(Material material)
        {
            if (_litProperties.reflections != null && _litProperties.highlights != null)
            {
                MaterialEditor.ShaderProperty(_litProperties.highlights, LitGUI.Styles.highlightsText);
                MaterialEditor.ShaderProperty(_litProperties.reflections, LitGUI.Styles.reflectionsText);
            }

            base.DrawAdvancedOptions(material);
        }

        public override void ValidateMaterial(Material material)
        {
            SetMaterialKeywords(material, LitGUI.SetMaterialKeywords);
        }
    }
}