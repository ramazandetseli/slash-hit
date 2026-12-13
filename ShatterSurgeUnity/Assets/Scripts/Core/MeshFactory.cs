using System.Collections.Generic;
using UnityEngine;

namespace ShatterSurge
{
    public static class MeshFactory
    {
        private static Mesh _cubeMesh;
        private static Mesh _octahedronMesh;
        private static Mesh _diamondMesh;
        private static Mesh _shardMesh;
        private static Mesh _sphereMesh;
        private static Mesh _ringMesh;
        private static Mesh _tunnelRingMesh;

        public static Mesh GetCubeMesh()
        {
            if (_cubeMesh != null) return _cubeMesh;
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _cubeMesh = temp.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(temp);
            return _cubeMesh;
        }

        public static Mesh GetSphereMesh()
        {
            if (_sphereMesh != null) return _sphereMesh;

            Mesh mesh = new Mesh();
            mesh.name = "LowPolySphere";

            const int latSegments = 8;
            const int lonSegments = 12;
            List<Vector3> verts = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<int> tris = new List<int>();

            for (int y = 0; y <= latSegments; y++)
            {
                float v = (float)y / latSegments;
                float phi = v * Mathf.PI;
                for (int x = 0; x <= lonSegments; x++)
                {
                    float u = (float)x / lonSegments;
                    float theta = u * Mathf.PI * 2f;
                    Vector3 n = new Vector3(
                        Mathf.Sin(phi) * Mathf.Cos(theta),
                        Mathf.Cos(phi),
                        Mathf.Sin(phi) * Mathf.Sin(theta)
                    );
                    verts.Add(n * 0.5f);
                    normals.Add(n);
                }
            }

            int stride = lonSegments + 1;
            for (int y = 0; y < latSegments; y++)
            {
                for (int x = 0; x < lonSegments; x++)
                {
                    int a = y * stride + x;
                    int b = a + stride;
                    int c = a + 1;
                    int d = b + 1;

                    tris.Add(a); tris.Add(c); tris.Add(b);
                    tris.Add(c); tris.Add(d); tris.Add(b);
                }
            }

            mesh.SetVertices(verts);
            mesh.SetNormals(normals);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            _sphereMesh = mesh;
            return _sphereMesh;
        }

        public static Mesh GetOctahedronMesh()
        {
            if (_octahedronMesh != null) return _octahedronMesh;

            Vector3 top = new Vector3(0f, 0.9f, 0f);
            Vector3 bottom = new Vector3(0f, -0.9f, 0f);
            Vector3 right = new Vector3(0.55f, 0f, 0f);
            Vector3 left = new Vector3(-0.55f, 0f, 0f);
            Vector3 front = new Vector3(0f, 0f, 0.55f);
            Vector3 back = new Vector3(0f, 0f, -0.55f);

            Vector3[] rawTris = new Vector3[]
            {
                top, front, right,
                top, right, back,
                top, back, left,
                top, left, front,
                bottom, right, front,
                bottom, back, right,
                bottom, left, back,
                bottom, front, left
            };

            Mesh mesh = new Mesh();
            mesh.name = "CrystalOctahedron";
            int[] indices = new int[rawTris.Length];
            for (int i = 0; i < indices.Length; i++) indices[i] = i;

            mesh.vertices = rawTris;
            mesh.triangles = indices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            _octahedronMesh = mesh;
            return _octahedronMesh;
        }

        public static Mesh GetDiamondMesh()
        {
            if (_diamondMesh != null) return _diamondMesh;

            // 6-sided double pyramid gem (12 crisp facets)
            Vector3 top = new Vector3(0f, 0.95f, 0f);
            Vector3 bottom = new Vector3(0f, -0.95f, 0f);
            Vector3[] ring = new Vector3[6];
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI * 2f / 6f;
                ring[i] = new Vector3(Mathf.Cos(a) * 0.65f, 0f, Mathf.Sin(a) * 0.65f);
            }

            List<Vector3> verts = new List<Vector3>();
            for (int i = 0; i < 6; i++)
            {
                int next = (i + 1) % 6;
                verts.Add(top); verts.Add(ring[next]); verts.Add(ring[i]);
                verts.Add(bottom); verts.Add(ring[i]); verts.Add(ring[next]);
            }

            Mesh mesh = new Mesh();
            mesh.name = "DiamondGem";
            int[] indices = new int[verts.Count];
            for (int i = 0; i < indices.Length; i++) indices[i] = i;
            mesh.vertices = verts.ToArray();
            mesh.triangles = indices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            _diamondMesh = mesh;
            return _diamondMesh;
        }

        public static Mesh GetRingMesh()
        {
            if (_ringMesh != null) return _ringMesh;

            const int segments = 24;
            const float innerR = 0.78f;
            const float outerR = 1.0f;

            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();

            for (int i = 0; i < segments; i++)
            {
                float a0 = (float)i / segments * Mathf.PI * 2f;
                float a1 = (float)(i + 1) / segments * Mathf.PI * 2f;

                Vector3 i0 = new Vector3(Mathf.Cos(a0) * innerR, Mathf.Sin(a0) * innerR, 0f);
                Vector3 o0 = new Vector3(Mathf.Cos(a0) * outerR, Mathf.Sin(a0) * outerR, 0f);
                Vector3 o1 = new Vector3(Mathf.Cos(a1) * outerR, Mathf.Sin(a1) * outerR, 0f);
                Vector3 i1 = new Vector3(Mathf.Cos(a1) * innerR, Mathf.Sin(a1) * innerR, 0f);

                AddQuad(verts, tris, i0, o0, o1, i1);
                AddQuad(verts, tris, i1, o1, o0, i0);
            }

            Mesh mesh = new Mesh();
            mesh.name = "ShockwaveRing";
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            _ringMesh = mesh;
            return _ringMesh;
        }

        public static Mesh GetShardMesh()
        {
            if (_shardMesh != null) return _shardMesh;

            Vector3 p0 = new Vector3(0f, 0.55f, 0f);
            Vector3 p1 = new Vector3(-0.35f, -0.35f, 0.25f);
            Vector3 p2 = new Vector3(0.4f, -0.25f, 0.15f);
            Vector3 p3 = new Vector3(0f, -0.3f, -0.4f);

            Vector3[] raw = new Vector3[]
            {
                p0, p1, p2,
                p0, p2, p3,
                p0, p3, p1,
                p1, p3, p2
            };

            Mesh mesh = new Mesh();
            mesh.name = "CrystalShard";
            int[] tris = new int[raw.Length];
            for (int i = 0; i < tris.Length; i++) tris[i] = i;

            mesh.vertices = raw;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            _shardMesh = mesh;
            return _shardMesh;
        }

        public static Mesh GetTunnelRingMesh(float halfWidth = 4.2f, float halfHeight = 3.2f, float depth = 0.22f, float thickness = 0.18f)
        {
            if (_tunnelRingMesh != null) return _tunnelRingMesh;

            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();

            float outerW = halfWidth;
            float outerH = halfHeight;
            float innerW = halfWidth - thickness;
            float innerH = halfHeight - thickness;
            float z0 = -depth * 0.5f;
            float z1 = depth * 0.5f;

            Vector2[] outer = new Vector2[]
            {
                new Vector2(-outerW * 0.55f, outerH),
                new Vector2(outerW * 0.55f, outerH),
                new Vector2(outerW, outerH * 0.55f),
                new Vector2(outerW, -outerH * 0.55f),
                new Vector2(outerW * 0.55f, -outerH),
                new Vector2(-outerW * 0.55f, -outerH),
                new Vector2(-outerW, -outerH * 0.55f),
                new Vector2(-outerW, outerH * 0.55f)
            };

            Vector2[] inner = new Vector2[]
            {
                new Vector2(-innerW * 0.55f, innerH),
                new Vector2(innerW * 0.55f, innerH),
                new Vector2(innerW, innerH * 0.55f),
                new Vector2(innerW, -innerH * 0.55f),
                new Vector2(innerW * 0.55f, -innerH),
                new Vector2(-innerW * 0.55f, -innerH),
                new Vector2(-innerW, -innerH * 0.55f),
                new Vector2(-innerW, innerH * 0.55f)
            };

            for (int i = 0; i < 8; i++)
            {
                int next = (i + 1) % 8;
                AddQuad(verts, tris,
                    new Vector3(inner[i].x, inner[i].y, z0),
                    new Vector3(outer[i].x, outer[i].y, z0),
                    new Vector3(outer[next].x, outer[next].y, z0),
                    new Vector3(inner[next].x, inner[next].y, z0));

                AddQuad(verts, tris,
                    new Vector3(inner[i].x, inner[i].y, z1),
                    new Vector3(inner[i].x, inner[i].y, z0),
                    new Vector3(inner[next].x, inner[next].y, z0),
                    new Vector3(inner[next].x, inner[next].y, z1));

                AddQuad(verts, tris,
                    new Vector3(outer[i].x, outer[i].y, z0),
                    new Vector3(outer[i].x, outer[i].y, z1),
                    new Vector3(outer[next].x, outer[next].y, z1),
                    new Vector3(outer[next].x, outer[next].y, z0));
            }

            Mesh mesh = new Mesh();
            mesh.name = "TunnelRing";
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            _tunnelRingMesh = mesh;
            return _tunnelRingMesh;
        }

        private static void AddQuad(List<Vector3> verts, List<int> tris, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int idx = verts.Count;
            verts.Add(a);
            verts.Add(b);
            verts.Add(c);
            verts.Add(d);

            tris.Add(idx);
            tris.Add(idx + 1);
            tris.Add(idx + 2);
            tris.Add(idx);
            tris.Add(idx + 2);
            tris.Add(idx + 3);
        }
    }
}
