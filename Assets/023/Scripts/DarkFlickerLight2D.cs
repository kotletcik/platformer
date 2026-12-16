using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game023
{
    /// <summary>
    /// Smoothly flickers a 2D Light's intensity and outer radius using Perlin noise
    /// for an eerie torch, lantern, or wisp atmosphere.
    /// </summary>
    [RequireComponent(typeof(Light2D))]
    public class DarkFlickerLight2D : MonoBehaviour
    {
        [SerializeField] private float baseIntensity = 1.2f;
        [SerializeField] private float intensityAmplitude = 0.25f;
        [SerializeField] private float baseOuterRadius = 5f;
        [SerializeField] private float radiusAmplitude = 0.35f;
        [SerializeField] private float flickerSpeed = 2.4f;

        private Light2D _light;
        private float _seed;

        private void Awake()
        {
            _light = GetComponent<Light2D>();
            _seed = Random.Range(0f, 1000f);
        }

        public void Configure(float intensity, float intensityAmp, float outerRadius, float radiusAmp, float speed)
        {
            baseIntensity = intensity;
            intensityAmplitude = intensityAmp;
            baseOuterRadius = outerRadius;
            radiusAmplitude = radiusAmp;
            flickerSpeed = speed;
        }

        private void Update()
        {
            if (_light == null) return;

            float t = Time.time * flickerSpeed + _seed;
            float noise = Mathf.PerlinNoise(t, _seed * 0.37f) * 2f - 1f;
            float secondary = Mathf.Sin(t * 2.7f) * 0.25f;
            float combined = Mathf.Clamp(noise + secondary, -1f, 1f);

            _light.intensity = Mathf.Max(0.05f, baseIntensity + combined * intensityAmplitude);
            if (_light.lightType == Light2D.LightType.Point)
            {
                _light.pointLightOuterRadius = Mathf.Max(0.2f, baseOuterRadius + combined * radiusAmplitude);
            }
        }
    }
}
