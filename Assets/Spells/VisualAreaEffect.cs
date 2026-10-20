using UnityEngine;

public class VisualAreaEffect : MonoBehaviour
{
    public static void SpawnRing(Vector3 center, float innerR, float outerR, Color color, float duration = 0.4f)
    {
        GameObject go = new GameObject("VFX_ExpandingRing");
        go.transform.position = center + Vector3.up * 0.05f;

        var mf = go.AddComponent<MeshFilter>();
        var mr = go.AddComponent<MeshRenderer>();
        mr.material = GetVfxMaterial(color);

        // Cienki pasek pierœcienia (gruboœæ np. 0.4m)
        float ringThickness = Mathf.Max(0.3f, outerR - innerR);
        mf.mesh = BuildRingMesh(outerR - ringThickness, outerR, 48);

        // Skrypt animuj¹cy rozszerzanie fali
        var expander = go.AddComponent<RingExpander>();
        expander.Initialize(outerR, ringThickness, duration);
    }

    public static void SpawnCone(Vector3 origin, Vector3 direction, float range, float angle, Color color, float duration = 0.35f)
    {
        GameObject go = new GameObject("VFX_ExpandingCone");
        // Lekko nad pod³og¹, ¿eby nie zlewa³o siê z powierzchni¹
        go.transform.position = origin + Vector3.up * 0.05f;

        // Obracamy obiekt w stronê, w któr¹ rzuca mag
        Vector3 flatDir = new Vector3(direction.x, 0f, direction.z).normalized;
        go.transform.rotation = Quaternion.LookRotation(flatDir, Vector3.up);

        var mf = go.AddComponent<MeshFilter>();
        var mr = go.AddComponent<MeshRenderer>();
        mr.material = GetVfxMaterial(color);

        // Budujemy bazowy mesh sto¿ka skierowany domyœlnie wzd³u¿ lokalnej osi Z (Vector3.forward)
        mf.mesh = BuildConeMesh(Vector3.forward, range, angle, 30);

        // Dodajemy skrypt animuj¹cy rozszerzanie fali sto¿ka
        var expander = go.AddComponent<ConeExpander>();
        expander.Initialize(duration);
    }

    private static Material GetVfxMaterial(Color color)
    {
        // Tworzy prosty nieskomplikowany materia³ z kolorem
        Material mat = new Material(Shader.Find("Sprites/Default"));
        color.a = 0.6f; // lekka przezroczystoœæ
        mat.color = color;
        return mat;
    }

    private static Mesh BuildRingMesh(float innerRadius, float outerRadius, int segments)
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[(segments + 1) * 2];
        int[] triangles = new int[segments * 6];

        float step = 360f / segments;
        for (int i = 0; i <= segments; i++)
        {
            float rad = Mathf.Deg2Rad * (i * step);
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);

            vertices[i * 2] = new Vector3(cos * innerRadius, 0f, sin * innerRadius);
            vertices[i * 2 + 1] = new Vector3(cos * outerRadius, 0f, sin * outerRadius);

            if (i < segments)
            {
                int baseIdx = i * 2;
                triangles[i * 6] = baseIdx;
                triangles[i * 6 + 1] = baseIdx + 1;
                triangles[i * 6 + 2] = baseIdx + 2;

                triangles[i * 6 + 3] = baseIdx + 1;
                triangles[i * 6 + 4] = baseIdx + 3;
                triangles[i * 6 + 5] = baseIdx + 2;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    }

    private static Mesh BuildConeMesh(Vector3 forwardDirection, float range, float angle, int segments)
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero; // Wierzcho³ek u maga
        float startAngle = -angle / 2f;
        float step = angle / segments;

        for (int i = 0; i <= segments; i++)
        {
            float currentAngle = startAngle + (i * step);
            Vector3 dir = Quaternion.Euler(0, currentAngle, 0) * forwardDirection;
            vertices[i + 1] = dir * range;

            if (i < segments)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        return mesh;
    }
    public class RingExpander : MonoBehaviour
    {
        private float maxRadius;
        private float thickness;
        private float totalDuration;
        private float timer = 0f;

        public void Initialize(float targetRadius, float ringThickness, float duration)
        {
            maxRadius = targetRadius;
            thickness = ringThickness;
            totalDuration = duration;
            transform.localScale = Vector3.zero; // Startuje od maga
        }

        private void Update()
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / totalDuration);

            // Skaluje siê od 0 do 1 w czasie
            transform.localScale = new Vector3(progress, 1f, progress);

            if (progress >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }
    public class ConeExpander : MonoBehaviour
    {
        private float totalDuration;
        private float timer = 0f;

        public void Initialize(float duration)
        {
            totalDuration = duration;
            // Startujemy od zera (ze œrodka maga)
            transform.localScale = new Vector3(0f, 1f, 0f);
        }

        private void Update()
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / totalDuration);

            // Skalowanie w osi X i Z (szerokoœæ i d³ugoœæ fali)
            // Mo¿na u¿yæ wyg³adzania np. Mathf.SmoothStep dla ³adniejszego przyspieszenia
            float curvedProgress = Mathf.Sin(progress * Mathf.PI * 0.5f); // wyg³adzone wyjœcie
            transform.localScale = new Vector3(curvedProgress, 1f, curvedProgress);

            if (progress >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }
}