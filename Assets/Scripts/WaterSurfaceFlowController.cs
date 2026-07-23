using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;

public class WaterSurfaceFlowController : MonoBehaviour
{
    public SplineContainer spline;
    [SerializeField] int TextureWidth;
    [SerializeField] int TextureHeight;
    [SerializeField] Material waterMaterial;
    void Start()
    {
        spline = GetComponent<SplineContainer>();
        Texture2D texture = new(TextureWidth, TextureHeight, TextureFormat.ARGB32, false, true);
        Color[] pixels = new Color[TextureWidth * TextureHeight];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(0.5f, 0.5f, 0.5f, 1);
        }

        for(int i = 0; i< spline.Spline.Count; i++)
        {
           float3 tangent = spline.EvaluateTangent(i);
            texture.SetPixel((int)spline[0][i].Position.x, (int)spline[0][i].Position.y, new Color((tangent.x - 1) / 2, (tangent.y - 1) / 2, (tangent.z - 1) / 2), 1);
        }
        waterMaterial.SetTexture("FlowTexture", texture);
    }
}
