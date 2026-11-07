namespace SlimeyGarden.Nature
{
    using SlimeyGarden.Utilities;
    using System;
    using UnityEditor;
    using UnityEngine;
    using UnityEngine.Experimental.GlobalIllumination;
    using UnityEngine.Rendering;
    using UnityEngine.Rendering.HighDefinition;
    using UnityEngine.VFX;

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
        public Light sun;
        public Light moon;
        private HDAdditionalLightData sunData;
        private HDAdditionalLightData moonData;
        public float timeSpeed;
        public bool canUpdateSky;
        public float minExposureDay;
        public float minExposurNight;
        public float cycleShift;
        [SerializeField] VisualEffect fireflies;
        [SerializeField, Tooltip("Определяет интервал между обновлениями неба в игровых минутах")] int skyUpdateDelay = 3;
        public static event Action SkipDayEvent = new(() => { });
        public static event Action ReflectionProbesUpdate = new(() =>{});
        void Awake()
        {
            VitalComponents.Register(this);
            sunData = sun.GetComponent<HDAdditionalLightData>();
            moonData = moon.GetComponent<HDAdditionalLightData>();
        }

        void Update()
        {

            if(time.totalMinutes % skyUpdateDelay == 0 && RenderPipelineManager.currentPipeline is HDRenderPipeline rp)
            {
                rp.RequestSkyEnvironmentUpdate();
            }
            if (time.totalMinutes % skyUpdateDelay == 0 && canUpdateSky)
            {
                ReflectionProbesUpdate.Invoke();
            }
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
            int timeCycle = (int)time.totalMinutes % 1440;
            if (timeCycle > 380 && timeCycle < 1132)
            {
                sunData.EnableShadows(true);
                moonData.EnableShadows(false);
                fireflies.SetBool("Allow Spawn", false);
            }
            else
            {
                sunData.EnableShadows(false);
                moonData.EnableShadows(true);
                fireflies.SetBool("Allow Spawn", true);
            }

            ApplySunRotation();

        }

        void ApplySunRotation()
        {
            if (time.hours < 6 && time.hours > 18)
            {
                try
                {
                    Quaternion targetSunRotation = Quaternion.Euler(time.totalMinutes / 60 / 12 * 180, 0, 0) * Quaternion.Euler(cycleShift, 0, 0);
                    transform.localRotation = targetSunRotation;
                }
                catch (DivideByZeroException)
                {
                    Quaternion targetSunRotation = Quaternion.Euler(0, 0, 0) * Quaternion.Euler(cycleShift, 0, 0);
                    transform.localRotation = targetSunRotation;
                }
            }
            else
            {
                try
                {
                    Quaternion targetSunRotation = Quaternion.Euler(time.totalMinutes / 60 / 12 * -180, 0, 0) * Quaternion.Euler(cycleShift, 0, 0);
                    transform.localRotation = targetSunRotation;
                }
                catch (DivideByZeroException)
                {
                    Quaternion targetSunRotation = Quaternion.Euler(0, 0, 0) * Quaternion.Euler(cycleShift, 0, 0);
                    transform.localRotation = targetSunRotation;
                }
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