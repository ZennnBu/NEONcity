using UnityEngine;

namespace NeonCity
{
    public class CityWorldBuilder : MonoBehaviour
    {
        [SerializeField] bool buildOnStart = true;
        [SerializeField] int buildingRows = 5;
        [SerializeField] float blockSpacing = 26f;
        void Start() { if (buildOnStart && transform.childCount == 0) Build(); }

        [ContextMenu("Build Neon City")]
        public void Build()
        {
            CreateBox("Ocean-side Ground", new Vector3(0, -0.6f, 0), new Vector3(260, 1, 260), new Color(0.22f, 0.34f, 0.31f));
            CreateBox("Main Boulevard", new Vector3(0, -0.04f, 0), new Vector3(18, 0.12f, 230), new Color(0.12f, 0.12f, 0.14f));
            CreateBox("Cross Avenue", new Vector3(0, 0.02f, 0), new Vector3(230, 0.12f, 16), new Color(0.12f, 0.12f, 0.14f));
            for (int i = -5; i <= 5; i++)
            {
                CreateBox("Lane Marking", new Vector3(0, 0.04f, i * 19f), new Vector3(0.22f, 0.025f, 7f), new Color(0.92f, 0.83f, 0.56f));
                CreateBox("Lane Marking", new Vector3(i * 19f, 0.04f, 0), new Vector3(7f, 0.025f, 0.22f), new Color(0.92f, 0.83f, 0.56f));
            }
            for (int z = 0; z < buildingRows; z++)
            for (int x = -3; x <= 3; x++)
            {
                if (Mathf.Abs(x) < 2 && z == 0) continue;
                float h = 7f + Mathf.Abs((x * 13 + z * 7) % 17);
                Vector3 p = new Vector3(x * blockSpacing, h * 0.5f, 34f + z * 30f);
                Color c = Color.Lerp(new Color(0.24f, 0.28f, 0.34f), new Color(0.62f, 0.43f, 0.31f), Mathf.Abs((x + z) % 4) / 4f);
                CreateBox("City Building", p, new Vector3(13f, h, 14f), c);
                for (int floor = 1; floor < h / 3f; floor++)
                    CreateBox("Window Strip", p + new Vector3(0, -h * 0.5f + floor * 3f, -7.08f), new Vector3(8f, 0.85f, 0.08f), new Color(0.95f, 0.67f, 0.28f));
            }
            for (int z = -4; z <= 4; z++)
            {
                CreatePalm(new Vector3(-14f, 0, z * 23f));
                CreatePalm(new Vector3(14f, 0, z * 23f));
            }
            CreateBox("Ocean", new Vector3(0, -0.35f, -112f), new Vector3(260, 0.2f, 32f), new Color(0.05f, 0.35f, 0.48f));
            RenderSettings.ambientLight = new Color(0.48f, 0.48f, 0.55f);
        }

        void CreateBox(string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.SetParent(transform); go.transform.position = position; go.transform.localScale = scale;
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = color; go.GetComponent<Renderer>().material = mat;
        }

        void CreatePalm(Vector3 position)
        {
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Palm Trunk"; trunk.transform.SetParent(transform); trunk.transform.position = position + Vector3.up * 3f;
            trunk.transform.localScale = new Vector3(0.38f, 3f, 0.38f);
            trunk.GetComponent<Renderer>().material.color = new Color(0.35f, 0.2f, 0.11f);
            for (int i = 0; i < 5; i++)
            {
                GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                leaf.name = "Palm Leaf"; leaf.transform.SetParent(transform);
                leaf.transform.position = position + Vector3.up * 6f + Quaternion.Euler(0, i * 72, 0) * new Vector3(0, 0, 2.2f);
                leaf.transform.rotation = Quaternion.Euler(0, i * 72, 35);
                leaf.transform.localScale = new Vector3(0.18f, 1.5f, 0.45f);
                leaf.GetComponent<Renderer>().material.color = new Color(0.12f, 0.34f, 0.18f);
            }
        }
    }
}