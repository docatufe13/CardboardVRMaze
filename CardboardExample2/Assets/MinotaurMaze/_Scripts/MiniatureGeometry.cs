using UnityEngine;
using UnityEngine.Rendering;

namespace Ftn.MinotaurMaze
{
    public sealed class MiniatureGeometry : MonoBehaviour
    {
        [SerializeField] Transform labyrinth;
        [SerializeField] Transform[] exclude = System.Array.Empty<Transform>();

        void Start()
        {
            if (!labyrinth) return;

            var model = new GameObject(labyrinth.name).transform;
            model.SetParent(transform, false);
            model.localRotation = labyrinth.localRotation;
            model.localScale = labyrinth.localScale;
            CopyMeshes(labyrinth, model);

            var renderers = model.GetComponentsInChildren<MeshRenderer>();
            if (renderers.Length == 0) return;
            Bounds bounds = renderers[0].bounds;
            foreach (MeshRenderer renderer in renderers) bounds.Encapsulate(renderer.bounds);
            var baseCenter = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            model.position += transform.position - baseCenter;
        }

        void CopyMeshes(Transform source, Transform copy)
        {
            if (source.TryGetComponent(out MeshFilter mesh) &&
                source.TryGetComponent(out MeshRenderer renderer) && renderer.enabled && mesh.sharedMesh)
            {
                copy.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh.sharedMesh;
                var miniatureRenderer = copy.gameObject.AddComponent<MeshRenderer>();
                miniatureRenderer.sharedMaterials = renderer.sharedMaterials;
                miniatureRenderer.shadowCastingMode = ShadowCastingMode.Off;
                miniatureRenderer.receiveShadows = false;
            }

            foreach (Transform child in source)
            {
                if (!child.gameObject.activeSelf || System.Array.IndexOf(exclude, child) >= 0) continue;
                var offset = new GameObject(child.name).transform;
                offset.SetParent(copy, false);
                offset.localPosition = child.localPosition;
                offset.localRotation = child.localRotation;
                offset.localScale = child.localScale;
                CopyMeshes(child, offset);
            }
        }
    }
}
