namespace SlimeyGarden.Nature
{
    using UnityEngine;
    using UnityEngine.Rendering.HighDefinition;

    public class RiverUnderwater : MonoBehaviour
    {
        [Header("Ссылки")]
        public WaterSurface waterSurface;
        public Transform target; // Камера или игрок. Если null — Camera.main
        public float densitymultiplier = 1;
        public float height;
        [Header("Настройки поиска")]
        [Tooltip("Проверять каждый N-ный кадр")]
        public int checkInterval = 2;
        public bool canSetFog;

        [Header("Отладка")]
        public bool showGizmos = true;

        public BoxCollider zoneCollider;
        private Vector3[] worldVertices;
        private int nearestVertexIndex = -1;
        private int frameCounter;
        public bool isUnderwater;
        public float surfaceHeight;
        public float bottomHeight;

        void Start()
        {
            zoneCollider.isTrigger = true;

            if (target == null)
                target = Camera.main.transform;

            if (waterSurface == null)
            {
                Debug.LogError("UnderwaterZoneController: Не назначен WaterSurface!");
                enabled = false;
                return;
            }

            CacheVertices();
        }

        void CacheVertices()
        {
            // Получаем меш из WaterSurface (ищем MeshFilter в дочерних или на том же объекте)
            MeshFilter mf = waterSurface.GetComponentInChildren<MeshFilter>();
            if (mf == null) mf = waterSurface.GetComponent<MeshFilter>();

            if (mf == null || mf.sharedMesh == null)
            {
                Debug.LogError("UnderwaterZoneController: Не найден меш воды!");
                enabled = false;
                return;
            }

            Vector3[] verts = mf.sharedMesh.vertices;
            worldVertices = new Vector3[verts.Length];

            // Кэшируем мировые позиции
            Transform meshTransform = mf.transform;
            for (int i = 0; i < verts.Length; i++)
                worldVertices[i] = meshTransform.TransformPoint(verts[i]);
        }

        void Update()
        {
            frameCounter++;
            if (frameCounter % checkInterval != 0 || !canSetFog) return;

            if (target == null || worldVertices == null) return;

            Vector3 targetPos = target.position;

            // Находим ближайшую вершину
            nearestVertexIndex = FindNearestVertex(targetPos);

            // Проверяем: цель ниже поверхности воды?
            bool shouldBeUnderwater = targetPos.y < worldVertices[nearestVertexIndex].y;

            if (shouldBeUnderwater != isUnderwater)
            {
                isUnderwater = shouldBeUnderwater;
                SetZoneActive(isUnderwater);
            }

            if (waterSurface.volumeBounds != null)
            {
                waterSurface.absorptionDistance = 1f - Mathf.InverseLerp(bottomHeight, surfaceHeight, Camera.main.transform.position.y);
            }
        }

        int FindNearestVertex(Vector3 worldPosition)
        {
            int nearest = 0;
            float minSqrDist = float.MaxValue;

            for (int i = 0; i < worldVertices.Length; i++)
            {
                float sqrDist = (worldPosition - worldVertices[i]).sqrMagnitude;
                if (sqrDist < minSqrDist)
                {
                    minSqrDist = sqrDist;
                    nearest = i;
                }
            }

            return nearest;
        }

        /// <summary>
        /// Включает/выключает зону подводной среды
        /// </summary>
        void SetZoneActive(bool active)
        {
            if (active)
            {
                waterSurface.volumeBounds = zoneCollider;
                zoneCollider.gameObject.SetActive(true);
            }
            else
            {
                zoneCollider.gameObject.SetActive(false);
                waterSurface.volumeBounds = null;
            }

            // Здесь можно добавить дополнительную логику:
            // - Включение пост-процессинга
            // - Изменение тумана
            // - Звуковые эффекты
            // - и т.д.
        }

        // ─── ВИЗУАЛИЗАЦИЯ ───

        void OnDrawGizmosSelected()
        {
            if (!showGizmos || worldVertices == null || nearestVertexIndex < 0) return;

            // Ближайшая вершина
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(worldVertices[nearestVertexIndex], 0.3f);

            // Линия к цели
            if (target != null)
            {
                Gizmos.color = isUnderwater ? Color.blue : Color.yellow;
                Gizmos.DrawLine(worldVertices[nearestVertexIndex], target.position);
            }

            // Все вершины (меньшими точками)
            Gizmos.color = new Color(0, 0.5f, 1f, 0.3f);
            foreach (var v in worldVertices)
                Gizmos.DrawWireSphere(v, 0.1f);
        }
    }

}