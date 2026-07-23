
using System;
using System.IO;
using System.Linq;
using Unity.Mathematics;
using Unity.Splines;
using UnityEditor; // Нужен только для метода с ContextMenu, но скрипт работает и в рантайме (пусто)
using UnityEngine;
using UnityEngine.Splines;

public class RiverFlowGenerator : MonoBehaviour
{
    [Header("Настройки")]
    [Tooltip("Материал реки, куда запишется текстура")]
    public Material riverMaterial;
    [SerializeField] SplineContainer container;

    [Tooltip("Размер текстуры (чем длиннее река, тем больше нужно, чтобы на поворотах не было 'лесенки')")]
    public int textureSize = 4096;

    // Шаг дискретизации сплайна (в метрах). Чем меньше, тем точнее, но дольше генерация.
    // 0.1 - отличный баланс для рек.
    public float splineStep = 0.1f;

    public void GenerateFlowMap()
    {
        Texture2D flowTex = new(textureSize, textureSize);
        Color[] pixels = new Color[textureSize * textureSize];
        Color neutral = new(0.5f, 0.5f, 0.5f, 1f);
        System.Array.Fill(pixels, neutral);
        Color[] colors = new Color[10000];
        foreach (BezierKnot knot in container.Splines[1].Knots)
        {
            float3 position = knot.Position;
            Color color = new((knot.TangentIn.x+1)/2, (knot.TangentIn.y+1)/2 , (knot.TangentIn.z +1)/2);
            Array.Fill(colors, color);
            flowTex.SetPixels((int)knot.Position.x+500, (int)knot.Position.z+10, 100, 100, colors);
            
        }
        flowTex.Apply();
        ApplyBlur(flowTex, 400);
        
        string folder = "Assets/GeneratedRiverTextures";
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "FlowMap_" + gameObject.name + ".png");

        File.WriteAllBytes(path, flowTex.EncodeToPNG());
        AssetDatabase.Refresh();
        Debug.Log($"Текстура сохранена: {path}");
    }

    void ApplyBlur(Texture2D tex, int iterations)
    {
        int width = tex.width;
        int height = tex.height;

        // Получаем все пиксели сразу (быстрее, чем по одному)
        Color32[] pixels = tex.GetPixels32();
        Color32[] newPixels = new Color32[pixels.Length];

        for (int iter = 0; iter < iterations; iter++)
        {
            // Проходим по каждому пикселю
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;

                    // Берем текущий цвет как базу
                    Color32 center = pixels[index];
                    float r = center.r;
                    float g = center.g;
                    float b = center.b;
                    float a = center.a;
                    int count = 1; // Считаем сам пиксель

                    // Проверяем соседей (верх, низ, лево, право)
                    // Важно проверять границы, чтобы не выйти за пределы массива
                    if (x > 0)
                    {
                        Color32 left = pixels[y * width + (x - 1)];
                        r += left.r; g += left.g; b += left.b; a += left.a; count++;
                    }
                    if (x < width - 1)
                    {
                        Color32 right = pixels[y * width + (x + 1)];
                        r += right.r; g += right.g; b += right.b; a += right.a; count++;
                    }
                    if (y > 0)
                    {
                        Color32 top = pixels[(y - 1) * width + x];
                        r += top.r; g += top.g; b += top.b; a += top.a; count++;
                    }
                    if (y < height - 1)
                    {
                        Color32 bottom = pixels[(y + 1) * width + x];
                        r += bottom.r; g += bottom.g; b += bottom.b; a += bottom.a; count++;
                    }

                    // Вычисляем среднее арифметическое
                    newPixels[index] = new Color32(
                        (byte)(r / count),
                        (byte)(g / count),
                        (byte)(b / count),
                        (byte)(a / count)
                    );
                }
            }

            // После прохода по всем пикселям заменяем старый массив на новый для следующей итерации
            System.Array.Copy(newPixels, pixels, pixels.Length);
        }

        // Записываем результат обратно в текстуру
        tex.SetPixels32(pixels);
    }
}

/*        Texture2D flowTex = new(textureSize, textureSize);
        Color[] pixels = new Color[textureSize * textureSize];
        Color neutral = new(0.5f, 0.5f, 0.5f, 1f);
        System.Array.Fill(pixels, neutral);

        foreach(BezierKnot knot in container.Spline.Knots)
        {
            float3 position = knot.Position;
            Color[] colors = new Color[20];
            Array.Fill(colors, new(knot.TangentIn.x - 1 / 2, knot.TangentIn.y - 1 / 2, knot.TangentIn.z - 1 / 2));
            flowTex.SetPixels((int)position.x, (int)position.z, 10, 10, colors);
        }

        string folder = "Assets/GeneratedRiverTextures";
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "FlowMap_" + gameObject.name + ".png");

        File.WriteAllBytes(path, flowTex.EncodeToPNG());
        AssetDatabase.Refresh();
        Debug.Log($"Текстура сохранена: {path}");
        */
