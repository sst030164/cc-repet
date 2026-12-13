using UnityEngine;

namespace Repet.P0
{
    /// <summary>
    /// 当たり判定なしの基本図形を作る。GameObject.CreatePrimitive は Sphere/Capsule などの Collider を付けるが、
    /// WebGL のコード除去で Collider クラスが削除されてエラーになるため使わない。
    /// </summary>
    public static class PrimitiveMesh
    {
        public static GameObject Create(PrimitiveType type, string name, Transform parent, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = BuiltinMesh(type);
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        private static Mesh BuiltinMesh(PrimitiveType type)
        {
            string file = type switch
            {
                PrimitiveType.Sphere => "Sphere.fbx",
                PrimitiveType.Capsule => "Capsule.fbx",
                PrimitiveType.Cylinder => "Cylinder.fbx",
                PrimitiveType.Quad => "Quad.fbx",
                PrimitiveType.Plane => "Plane.fbx",
                _ => "Cube.fbx",
            };
            return Resources.GetBuiltinResource<Mesh>(file);
        }
    }
}
