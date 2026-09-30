namespace SlimeyGarden.Nature
{
    using SlimeyGarden.Utilities;
    using System.Globalization;
    using UnityEngine;
    using UnityEngine.Rendering.HighDefinition;

    public class AmbientFogDensityController : MonoBehaviour
    {
        private DayCycle.DayTime time;
        private LocalVolumetricFog fog;
        [Header("Daytime scatering colors")]
        [SerializeField] Color morningColor;
        [SerializeField] float morningDensity;
        [SerializeField] Color dayColor;
        [SerializeField] float dayDensity;
        [SerializeField] Color eveningColor;
        [SerializeField] float eveningDensity;
        [SerializeField] Color nightColor;
        [SerializeField] float nightDensity;
        public Color currentColor;
        public float currentDensity;
        private float smoothTime;
        [SerializeField] float interpolationSpeed;


        private void Awake()
        {
            fog = GetComponent<LocalVolumetricFog>();

        }

        private void Start()
        {
            time = VitalComponents.Get<DayCycle>().time;
        }
        private void Update()
        {
            try
            {
                smoothTime = time.hours + time.minutes / 60;
            }
            catch { smoothTime = 0; }

            if (smoothTime >= 6 && smoothTime < 8)
            {
                currentColor = Color.Lerp(currentColor, morningColor, interpolationSpeed * Time.deltaTime);
                currentDensity = Mathf.Lerp(currentDensity, morningDensity, interpolationSpeed * Time.deltaTime);
            }
            else if (smoothTime >= 8 && smoothTime < 18)
            {
                currentColor = Color.Lerp(currentColor, dayColor, interpolationSpeed * Time.deltaTime);
                currentDensity = Mathf.Lerp(currentDensity, dayDensity, interpolationSpeed * Time.deltaTime);
            }
            else if (smoothTime >= 18 && smoothTime < 20)
            {
                currentColor = Color.Lerp(currentColor, eveningColor, interpolationSpeed * Time.deltaTime);
                currentDensity = Mathf.Lerp(currentDensity, eveningDensity, interpolationSpeed * Time.deltaTime);
            }
            else if (smoothTime >= 20 || smoothTime < 6)
            {
                currentColor = Color.Lerp(currentColor, nightColor, interpolationSpeed * Time.deltaTime);
                currentDensity = Mathf.Lerp(currentDensity, nightDensity, interpolationSpeed * Time.deltaTime);
            }

            LocalVolumetricFogArtistParameters _params = fog.parameters;
            _params.meanFreePath = currentDensity;
            _params.albedo = currentColor;
            fog.parameters = _params;
        }
    }

}