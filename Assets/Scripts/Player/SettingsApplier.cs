using System.Linq;
using Unity.Loading;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class SettingsApplier : MonoBehaviour
{
    public Material grassMat;
    [SerializeField] float cloudShadowOpacity;
    [SerializeField] VolumeProfile profile;
 
    private void Start()
    {
        //grassMat.SetFloat("_DistanceMultipilier", 0.092222f + QualitySettings.terrainDetailDistance * 0.00077778f);
        VolumetricClouds clouds;
        if(profile.TryGet(out clouds))
        {
            clouds.shadowOpacity.SetValue(new VolumeParameter<float>() {value = cloudShadowOpacity});
        }
    }
}
