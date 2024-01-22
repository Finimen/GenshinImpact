using System;
using UnityEngine;

namespace Assets.Scripts.WeatherSystem
{
    [ExecuteInEditMode]
    public class ChangerDayAndNight : MonoBehaviour
    {
        [SerializeField] private Gradient _directionalLight;
        [SerializeField] private Gradient _ambientLight;
        [SerializeField] private Gradient _fog;

        [SerializeField, Range(0.0f, 3600)] private float _timeDay = 60;
        [SerializeField, Range(0.0f, 1.0f)] private float _timeProgress;

        [SerializeField] private Light _directional;

        [SerializeField] private Cubemap _cubemap;

        [SerializeField] private float rotationSpeed = 1.0f;

        private Vector3 _defaultAngels;

        public float TimeSpeed { get; private set; } = 1;

        public float CurrentTime
        {
            get
            {
                return _timeProgress;
            }
        }

        public void SetGradients(Gradient lights, Gradient fog)
        {
            _directionalLight = lights;
            _fog = fog;
        }

        public void SetTime(float time)
        {
            if (_timeProgress < 0)
            {
                throw new InvalidOperationException();
            }

            _timeProgress = time;
        }

        public void SetTimeSpeed(float multiplier)
        {
            if(TimeSpeed <= 0)
            {
                throw new InvalidOperationException();
            }

            TimeSpeed = multiplier;
        }

        private void Awake()
        {
            _defaultAngels = _directional.transform.localEulerAngles;
        }

        private void Update()
        {
            if (Application.isPlaying)
            {
                _timeProgress += Time.deltaTime / _timeDay * TimeSpeed;
            }

            if (_timeProgress > 1) 
            {
                _timeProgress = 0;
            }

            _directional.color = Color.Lerp(_directional.color, _directionalLight.Evaluate(_timeProgress), .01f);

            RenderSettings.ambientLight = _ambientLight.Evaluate(_timeProgress);
            RenderSettings.skybox.color = _ambientLight.Evaluate(_timeProgress);
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, _fog.Evaluate(_timeProgress), .01f);

            _directional.transform.localEulerAngles = new Vector3(Mathf.Clamp(360f * _timeProgress - 90, 0, 180), _defaultAngels.x, _defaultAngels.y);

            RenderSettings.skybox.SetFloat("_Rotation", Time.time * rotationSpeed);
        }
    }
}