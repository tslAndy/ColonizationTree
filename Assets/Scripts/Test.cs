using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    public Generator gen;
    public Material material;
    public int points;

    // private Vector3[] circle_rast;
    private Mesh mesh;

    private List<Vector3> verts;
    private List<int> trigs;

    void Start()
    {
        // circle_rast = new Vector3[points];
        float step = 2.0f * Mathf.PI / points;
        // for (int i = 0; i < points; i++)
        //     circle_rast[i] = new Vector3(Mathf.Sin(i * step), 0f, Mathf.Cos(i * step));

        verts = new List<Vector3>(points * gen.branches.Count);

        for (int i = 0; i < gen.branches.Count; i++)
        {
            Branch branch = gen.branches[i];

            Vector3 delta = default;
            if (branch.parent_id >= 0)
            {
                delta = (branch.dir + gen.branches[branch.parent_id].dir).normalized;
            }
            else
            {
                delta = branch.dir;
            }

            Vector3 a = Vector3.Cross(delta, Vector3.one).normalized;
            Vector3 b = Vector3.Cross(a, delta).normalized;

            for (int j = 0; j < points; j++)
            {
                float alpha = j * step;
                Vector3 point = a * Mathf.Cos(alpha) + b * Mathf.Sin(alpha);
                verts.Add(branch.pos + point * branch.rad);
            }
        }

        trigs = new List<int>(points * 6 * gen.branches.Count);
        for (int i = 0; i < gen.branches.Count; i++)
        {
            Branch branch = gen.branches[i];

            if (branch.parent_id < 0)
                continue;

            int own_offset = i * points;
            int other_offset = branch.parent_id * points;
            for (int j = 0; j < points; j++)
            {
                int a = own_offset + j;
                int b = other_offset + j;
                int c = other_offset + ((j + 1) % points);
                int d = own_offset + ((j + 1) % points);

                trigs.Add(a);
                trigs.Add(b);
                trigs.Add(c);
                trigs.Add(a);
                trigs.Add(c);
                trigs.Add(d);
            }
        }

        mesh = new();
        mesh.SetVertices(verts);
        mesh.SetTriangles(trigs, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
    }

    void Update()
    {
        Graphics.DrawMesh(mesh, transform.position, Quaternion.identity, material, 0);
    }
}
