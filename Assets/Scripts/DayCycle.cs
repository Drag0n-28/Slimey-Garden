namespace SlimeyGarden.Nature
{
    using SlimeyGarden.Utilities;
    using System;
    using UnityEngine;
    using UnityEngine.Rendering;
    using UnityEngine.Rendering.HighDefinition;

    public class DayCycle : MonoBehaviour
    {
        [Serializable]
        public class DayTime
        {
            public int days;
            public int hours;
            public float minutes;

            public float totalMinutes;
            public DayTime(int hours, int minutes, int seconds)
            {
                this.hours = hours;
                try
                {
                    this.minutes = minutes + seconds / 60;
                }
                catch
                {
                    this.minutes = minutes;
                }
            }
        }

        public DayTime time = new(6, 0, 0);
        private Light sun;
        private Light moon;
        public float timeSpeed;
        private HDRenderPipeline hdrp;
        [SerializeField, Tooltip("Определяет интервал между обновлениями неба в игровых минутах")] int skyUpdateDelay = 3;
        public static event Action SkipDayEvent;
        public static event Action ReflectionProbesUpdate;
        void Awake()
        {
            VitalComponents.Register(this);
            sun = GetComponent<Light>();
            moon = GetComponentInChildren<Light>();
        }

        void Update()
        {
            float currentShift = 0;
            if (time.totalMinutes % skyUpdateDelay == 0)
            {
                hdrp = RenderPipelineManager.currentPipeline as HDRenderPipeline;
                hdrp?.RequestSkyEnvironmentUpdate();
                ReflectionProbesUpdate.Invoke();
            }
            try
            {
                currentShift = Mathf.Abs(transform.eulerAngles.y / 360);
            }
            catch (DivideByZeroException) { }
            time.totalMinutes = time.hours * 60 + time.minutes;

            time.minutes += timeSpeed * Time.deltaTime;
            if (time.minutes >= 60)
            {
                time.hours++;
                time.minutes = 0;
            }

            if (time.hours > 24)
            {
                time.days++;
                time.hours = 0;
            }

            if (time.hours < 6 && time.hours > 18)
            {
                try
                {
                    Quaternion targetSunRotation = Quaternion.Euler(time.totalMinutes / 60 / 12 * 180, 0, 0) * Quaternion.Euler(-90, 0, 0);
                    transform.localRotation = targetSunRotation;
                }
                catch (DivideByZeroException)
                {
                    Quaternion targetSunRotation = Quaternion.Euler(0, 0, 0) * Quaternion.Euler(-90, 0, 0);
                    transform.localRotation = targetSunRotation;
                }
                sun.shadows = LightShadows.Soft;
                moon.shadows = LightShadows.None;
            }
            else
            {
                try
                {
                    Quaternion targetSunRotation = Quaternion.Euler(time.totalMinutes / 60 / 12 * -180, 0, 0) * Quaternion.Euler(-90, 0, 0);
                    transform.localRotation = targetSunRotation;
                }
                catch (DivideByZeroException)
                {
                    Quaternion targetSunRotation = Quaternion.Euler(0, 0, 0) * Quaternion.Euler(-90, 0, 0);
                    transform.localRotation = targetSunRotation;
                }
                sun.shadows = LightShadows.None;
                moon.shadows = LightShadows.Soft;
            }

        }

        public void SkipDay()
        {
            SkipDayEvent.Invoke();
            time.hours = 6;
            time.days++;
            time.minutes = 0;
        }
    }

}