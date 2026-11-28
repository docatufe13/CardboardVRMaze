using UnityEngine;

namespace Ftn.MinotaurMaze
{
    // Keeps the stock reticle's collider-based callbacks on the selectable object.
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PrefabHitbox : MonoBehaviour
    {
        public Transform model;

        void Awake()
        {
            FitBounds();
        }

        [ContextMenu("Fit Bounds Now")]
        public void FitBounds()
        {
            if (!model) return;

            var box = GetComponent<BoxCollider>();
            Bounds bounds = new Bounds();
            bool hasBounds = false;

            // Use MeshFilter local bounds so rotation, batching, or prefab-asset references don't skew world bounds
            foreach (MeshFilter mf in model.GetComponentsInChildren<MeshFilter>(true))
            {
                if (!mf.sharedMesh) continue;

                Bounds local = mf.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = local.center + Vector3.Scale(local.extents,
                        new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));

                    // Convert from mesh's local space -> world -> this collider's local space
                    // (If model is a prefab asset, treat its root as aligned with this transform)
                    Vector3 worldPoint = model.gameObject.scene.IsValid()
                        ? mf.transform.TransformPoint(corner)
                        : transform.TransformPoint(model.InverseTransformPoint(mf.transform.TransformPoint(corner)));

                    Vector3 point = transform.InverseTransformPoint(worldPoint);

                    if (!hasBounds)
                    {
                        bounds = new Bounds(point, Vector3.zero);
                        hasBounds = true;
                    }
                    else
                    {
                        bounds.Encapsulate(point);
                    }
                }
            }

            if (!hasBounds) return;

            box.center = bounds.center;
            box.size = bounds.size + Vector3.one * 0.14f;

            // Ensure the collider object is on the Interactive layer (Layer 6) for CardboardReticlePointer
            int interactiveLayer = LayerMask.NameToLayer("Interactive");
            if (interactiveLayer != -1 && gameObject.layer != interactiveLayer)
            {
                gameObject.layer = interactiveLayer;
            }
        }
    }
}