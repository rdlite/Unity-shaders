using UnityEngine;

namespace ShadersShowreel.Tools
{
    public class RandomDissolveShowreel : MonoBehaviour
    {
        [SerializeField] private float _timeSpeed = 1.0f;
        [SerializeField] private AnimationCurve _curve;

        private int DISSOLVE_KEYWORD = Shader.PropertyToID("_Dissolve");
        private Material[] mats = null;

        private void Awake()
        {
            mats = GetComponent<MeshRenderer>().materials;
        }

        private void Update()
        {
            float dissolve = _curve.Evaluate(Mathf.Repeat(Time.time * _timeSpeed, 1.0f));
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i].SetFloat(DISSOLVE_KEYWORD, dissolve);
            }
        }
    }
}