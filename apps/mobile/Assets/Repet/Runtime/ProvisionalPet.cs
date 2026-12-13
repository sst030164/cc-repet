using Repet.Core;
using UnityEngine;

namespace Repet.P0
{
    /// <summary>
    /// 技術検証用の仮モデル（基本図形で作った小型犬）。商品モデルではない（マスター設計書 19.2）。
    /// 親（PetAnchor）のローカル空間で待機・歩行・おすわり・反応を行う。
    /// </summary>
    public sealed class ProvisionalPet : MonoBehaviour
    {
        private const float WanderRadius = 0.4f;
        private const float WalkSpeed = 0.25f;

        private PetBrain brain;
        private Transform body;
        private Vector3 target;
        private float baseYaw;

        /// <summary>追跡喪失中などに行動を止める。</summary>
        public bool Paused { get; set; }

        public PetState State => brain.State;

        public static ProvisionalPet Create(Transform anchor, Material bodyMaterial, Material accentMaterial)
        {
            var root = new GameObject("ProvisionalPet");
            root.transform.SetParent(anchor, false);
            var pet = root.AddComponent<ProvisionalPet>();
            pet.brain = new PetBrain(System.Environment.TickCount);
            pet.body = BuildBody(root.transform, bodyMaterial, accentMaterial);

            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.2f, 0.05f);
            collider.size = new Vector3(0.3f, 0.45f, 0.6f);
            return pet;
        }

        public void Poke()
        {
            brain.Poke();
            baseYaw = transform.localEulerAngles.y;
        }

        private void Update()
        {
            if (Paused)
            {
                brain.CanWalk = false;
                return;
            }

            brain.CanWalk = true;
            if (brain.Tick(Time.deltaTime))
            {
                if (brain.State == PetState.Walk)
                {
                    Vector2 p = Random.insideUnitCircle * WanderRadius;
                    target = new Vector3(p.x, 0f, p.y);
                }

                baseYaw = transform.localEulerAngles.y;
            }

            Animate(Time.deltaTime);
        }

        private void Animate(float dt)
        {
            float t = Time.time;
            float bodyY = 0f;
            float pitch = 0f;
            float breath = 1f + 0.02f * Mathf.Sin(t * Mathf.PI);

            switch (brain.State)
            {
                case PetState.Walk:
                    Vector3 to = target - transform.localPosition;
                    to.y = 0f;
                    if (to.magnitude > 0.02f)
                    {
                        Quaternion look = Quaternion.LookRotation(to.normalized, Vector3.up);
                        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, look, 240f * dt);
                        transform.localPosition += transform.localRotation * Vector3.forward * (WalkSpeed * dt);
                    }

                    bodyY = 0.012f * Mathf.Abs(Mathf.Sin(t * 12f));
                    break;
                case PetState.Sit:
                    float k = Mathf.Clamp01(brain.Elapsed / 0.4f);
                    pitch = -18f * k;
                    bodyY = -0.03f * k;
                    break;
                case PetState.React:
                    float e = Mathf.Clamp01(brain.Elapsed / PetBrain.ReactDuration);
                    bodyY = 0.12f * Mathf.Sin(Mathf.PI * e);
                    transform.localRotation = Quaternion.Euler(0f, baseYaw + 360f * e, 0f);
                    break;
            }

            body.localPosition = new Vector3(0f, bodyY, 0f);
            body.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            body.localScale = new Vector3(1f, breath, 1f);
        }

        private static Transform BuildBody(Transform parent, Material bodyMat, Material accentMat)
        {
            var body = new GameObject("Body").transform;
            body.SetParent(parent, false);

            Part(PrimitiveType.Capsule, body, bodyMat, new Vector3(0f, 0.2f, 0f), new Vector3(90f, 0f, 0f), new Vector3(0.18f, 0.2f, 0.18f));
            Part(PrimitiveType.Sphere, body, bodyMat, new Vector3(0f, 0.33f, 0.2f), Vector3.zero, new Vector3(0.16f, 0.15f, 0.16f));
            Part(PrimitiveType.Sphere, body, accentMat, new Vector3(0f, 0.31f, 0.29f), Vector3.zero, new Vector3(0.08f, 0.07f, 0.09f));
            Part(PrimitiveType.Sphere, body, accentMat, new Vector3(0f, 0.325f, 0.335f), Vector3.zero, new Vector3(0.03f, 0.025f, 0.02f));
            Part(PrimitiveType.Cube, body, accentMat, new Vector3(-0.06f, 0.4f, 0.18f), new Vector3(0f, 0f, 20f), new Vector3(0.035f, 0.08f, 0.05f));
            Part(PrimitiveType.Cube, body, accentMat, new Vector3(0.06f, 0.4f, 0.18f), new Vector3(0f, 0f, -20f), new Vector3(0.035f, 0.08f, 0.05f));
            foreach (float x in new[] { -0.055f, 0.055f })
            {
                foreach (float z in new[] { -0.11f, 0.11f })
                {
                    Part(PrimitiveType.Cylinder, body, bodyMat, new Vector3(x, 0.06f, z), Vector3.zero, new Vector3(0.05f, 0.06f, 0.05f));
                }
            }

            Part(PrimitiveType.Cylinder, body, bodyMat, new Vector3(0f, 0.27f, -0.2f), new Vector3(-40f, 0f, 0f), new Vector3(0.025f, 0.06f, 0.025f));
            return body;
        }

        private static void Part(PrimitiveType type, Transform parent, Material material, Vector3 position, Vector3 euler, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(type);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localEulerAngles = euler;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
        }
    }
}
