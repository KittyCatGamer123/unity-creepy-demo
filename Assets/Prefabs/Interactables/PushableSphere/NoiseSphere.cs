using UnityEngine;

public class NoiseSphere : MonoBehaviour
{
    MeshFilter mf;
    public float scale = 1.0f;
    public float speed = 1.0f;
    private bool recalculateNormals = false;

    private Vector3[] baseVertices;
    private Vector3[] verticies;

    void Start() 
    {
        mf = GetComponent<MeshFilter>();
    }

    void Update()
    {
        CalcNoise();
    }

    void CalcNoise()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;

        if (baseVertices == null) baseVertices = mesh.vertices;

        verticies = new Vector3[baseVertices.Length];

        float timespeed = Time.time * speed;
        float timex = timespeed + 2.5564f;
        float timey = timespeed + 1.21688f;
        float timez = timespeed + 0.1365143f;

        for (int i = 0; i < verticies.Length; i++)
        {
            Vector3 vertex = baseVertices[i];
            vertex.x += Mathf.PerlinNoise(timex + vertex.x, timex + vertex.y) * scale;
            vertex.y += Mathf.PerlinNoise(timey + vertex.x, timex + vertex.y) * scale;
            vertex.z += Mathf.PerlinNoise(timez + vertex.x, timex + vertex.y) * scale;
            verticies[i] = vertex;
        }

        mesh.vertices = verticies;

        if (recalculateNormals)
        {
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }
    }
}
