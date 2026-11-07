
    using Unity.Mathematics;
    using UnityEngine;
    using UnityEngine.Splines;
namespace SlimeyGarden.Tools
{
    [RequireComponent(typeof(SplineContainer))]
    public class RiverColliderGenerator : MonoBehaviour
    {
        [Header("Настройки реки")]
        [Tooltip("Ширина реки (можно менять вдоль сплайна через AnimationCurve)")]
        public AnimationCurve widthCurve = AnimationCurve.Constant(0f, 1f, 5f);

        [Tooltip("Глубина триггера (по вертикали)")]
        public float depth = 10f;
        public Vector3 shift;

        [Tooltip("Количество сегментов. Больше = плавнее, но больше коллайдеров")]
        [Range(10, 500)]
        public int segmentCount = 100;

        [Header("Опционально: привязать к слою")]
        public LayerMask triggerLayer;

        [ContextMenu("Generate River Trigger")]
        public void Generate()
        {
            // Чистим старые триггеры
            foreach (Transform child in transform)
                DestroyImmediate(child.gameObject);

            Spline spline = GetComponent<SplineContainer>().Spline;
            float splineLength = spline.GetLength();

            for (int i = 0; i < segmentCount; i++)
            {
                float t0 = (float)i / segmentCount;
                float t1 = (float)(i + 1) / segmentCount;

                // Точки на сплайне
                spline.Evaluate(t0, out float3 pos0, out float3 tangent0, out float3 up0);
                spline.Evaluate(t1, out float3 pos1, out float3 tangent1, out float3 up1);

                Vector3 worldPos0 = transform.TransformPoint((Vector3)pos0);
                Vector3 worldPos1 = transform.TransformPoint((Vector3)pos1);

                // Центр сегмента
                Vector3 center = ((worldPos0 + worldPos1) * 0.5f) + shift;
                Vector3 direction = worldPos1 - worldPos0;
                float length = direction.magnitude;

                if (length < 0.001f) continue;

                // Средняя ширина на этом участке
                float width = Mathf.Lerp(
                    widthCurve.Evaluate(t0),
                    widthCurve.Evaluate(t1),
                    0.5f
                );

                // Создаём сегмент
                GameObject seg = new GameObject($"RiverSeg_{i:000}");
                seg.transform.SetParent(transform, false);
                seg.transform.position = center;
                seg.transform.rotation = Quaternion.LookRotation(direction, (Vector3)up0);

                BoxCollider box = seg.AddComponent<BoxCollider>();
                box.size = new Vector3(width, depth, length);
                box.isTrigger = true;

                if (triggerLayer != 0)
                    seg.layer = Mathf.RoundToInt(Mathf.Log(triggerLayer.value, 2));
            }
        }
    }

}