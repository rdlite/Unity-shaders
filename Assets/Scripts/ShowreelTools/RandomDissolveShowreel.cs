using UnityEngine;
using UnityEngine.VFX;

namespace ShadersShowreel.Tools
{
    public class RandomDissolveShowreel : MonoBehaviour
    {
        [SerializeField] private float _timeSpeed = 1.0f;
        [SerializeField] private AnimationCurve _curve;
        [SerializeField] private VisualEffect _effect;

        private int DISSOLVE_KEYWORD = Shader.PropertyToID("_Dissolve");
        private Material[] mats = null;

        private void Awake()
        {
            mats = GetComponent<MeshRenderer>().materials;
        }

        private void Update()
        {
            float fracTime = Mathf.Repeat(Time.time * _timeSpeed, 1.0f);
            float dissolve = _curve.Evaluate(fracTime);
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i].SetFloat(DISSOLVE_KEYWORD, dissolve);
            }

            _effect.SetBool("IsEmit", fracTime <= 0.5f);
            _effect.SetFloat("Dissolve", dissolve * 2.0f);
        }
    }
}