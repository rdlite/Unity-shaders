using UnityEngine;

namespace ShadersShowreel.Tools
{
    public class RandomDissolveShowreel : MonoBehaviour
    {
        [SerializeField] private float _timeSpeed = 1.0f;
        [SerializeField] private AnimationCurve _curve;

        private int DISSOLVE_KEYWORD = Shader.PropertyToID("_Dissolve");
        private Material mat = null;

        private void Awake()
        {
            mat = GetComponent<MeshRenderer>().materials[0];
        }

        private void Update()
        {
            float dissolve = _curve.Evaluate(Mathf.Repeat(Time.time * _timeSpeed, 1.0f));
            mat.SetFloat(DISSOLVE_KEYWORD, dissolve);
        }
    }
}