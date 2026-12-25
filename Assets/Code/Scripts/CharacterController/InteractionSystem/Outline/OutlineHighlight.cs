using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class OutlineHighlight : MonoBehaviour
{
    private const string OverlayPrefix = "__OutlineOverlay_";
    private static readonly Dictionary<Mesh, Mesh> SmoothedMeshCache = new();

    private readonly List<OverlayEntry> _overlayObjects = new();
    private bool _built;
    private bool _isHighlighted;

    private struct OverlayEntry
    {
        public Transform sourceTransform;
        public GameObject overlayRoot;
        public Transform maskTransform;
        public Transform shellTransform;
    }

    public bool IsHighlighted => _isHighlighted;

    public void SetHighlighted(bool highlighted, Material maskMaterial, Material shellMaterial)
    {
        if (highlighted)
        {
            if (maskMaterial == null || shellMaterial == null)
                return;

            if (!_built)
            {
                BuildOverlays(maskMaterial, shellMaterial);
            }

            SyncOverlayLayers();
        }

        if (_isHighlighted == highlighted && _built)
            return;

        _isHighlighted = highlighted;
        for (int i = 0; i < _overlayObjects.Count; i++)
        {
            var entry = _overlayObjects[i];
            if (entry.overlayRoot != null)
            {
                entry.overlayRoot.SetActive(highlighted);
            }
        }
    }

    private void SyncOverlayLayers()
    {
        for (int i = 0; i < _overlayObjects.Count; i++)
        {
            var entry = _overlayObjects[i];
            if (entry.sourceTransform == null || entry.overlayRoot == null)
                continue;

            int layer = entry.sourceTransform.gameObject.layer;
            entry.overlayRoot.layer = layer;
            if (entry.maskTransform != null) entry.maskTransform.gameObject.layer = layer;
            if (entry.shellTransform != null) entry.shellTransform.gameObject.layer = layer;
        }
    }

    private void OnDisable()
    {
        if (_isHighlighted)
        {
            _isHighlighted = false;
            for (int i = 0; i < _overlayObjects.Count; i++)
            {
                if (_overlayObjects[i].overlayRoot != null)
                {
                    _overlayObjects[i].overlayRoot.SetActive(false);
                }
            }
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < _overlayObjects.Count; i++)
        {
            if (_overlayObjects[i].overlayRoot != null)
            {
                Destroy(_overlayObjects[i].overlayRoot);
            }
        }

        _overlayObjects.Clear();
    }

    private void BuildOverlays(Material maskMaterial, Material shellMaterial)
    {
        _built = true;

        var meshFilters = GetComponentsInChildren<MeshFilter>(true);
        for (int i = 0; i < meshFilters.Length; i++)
        {
            var mf = meshFilters[i];
            if (mf == null || mf.sharedMesh == null)
                continue;

            if (mf.gameObject.name.StartsWith(OverlayPrefix))
                continue;

            if (mf.GetComponent<TMP_Text>() != null)
                continue;

            var mr = mf.GetComponent<MeshRenderer>();
            if (mr == null || !mr.enabled)
                continue;

            Mesh sourceMesh = mf.sharedMesh;
            Mesh smoothedMesh = GetOrCreateSmoothedMesh(sourceMesh);

            var overlayRoot = new GameObject(OverlayPrefix + mf.gameObject.name);
            overlayRoot.transform.SetParent(mf.transform, false);
            overlayRoot.transform.localPosition = Vector3.zero;
            overlayRoot.transform.localRotation = Quaternion.identity;
            overlayRoot.transform.localScale = Vector3.one;
            overlayRoot.layer = mf.gameObject.layer;

            var maskGo = CreatePassChild(overlayRoot.transform, "Mask", sourceMesh, maskMaterial, mf.gameObject.layer);
            var shellGo = CreatePassChild(overlayRoot.transform, "Shell", smoothedMesh, shellMaterial, mf.gameObject.layer);

            overlayRoot.SetActive(false);
            _overlayObjects.Add(new OverlayEntry
            {
                sourceTransform = mf.transform,
                overlayRoot = overlayRoot,
                maskTransform = maskGo.transform,
                shellTransform = shellGo.transform
            });
        }
    }

    private static GameObject CreatePassChild(Transform parent, string name, Mesh mesh, Material mat, int layer)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        go.layer = layer;

        var mf = go.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;

        var mr = go.AddComponent<MeshRenderer>();
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
        mr.lightProbeUsage = LightProbeUsage.Off;
        mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
        mr.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;

        int subMeshCount = Mathf.Max(1, mesh.subMeshCount);
        if (subMeshCount == 1)
        {
            mr.sharedMaterial = mat;
        }
        else
        {
            var mats = new Material[subMeshCount];
            for (int i = 0; i < subMeshCount; i++)
                mats[i] = mat;
            mr.sharedMaterials = mats;
        }

        return go;
    }

    private static Mesh GetOrCreateSmoothedMesh(Mesh source)
    {
        if (source == null)
            return null;

        if (SmoothedMeshCache.TryGetValue(source, out var cached) && cached != null)
            return cached;

        if (!source.isReadable)
            return source;

        var copy = Instantiate(source);
        copy.name = source.name + "_SmoothOutline";

        Vector3[] vertices = copy.vertices;
        Vector3[] normals = copy.normals;

        if (vertices != null && normals != null && vertices.Length == normals.Length)
        {
            var accumulatedNormals = new Dictionary<Vector3Int, Vector3>(vertices.Length);
            var keys = new Vector3Int[vertices.Length];

            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 v = vertices[i];
                var key = new Vector3Int(
                    Mathf.RoundToInt(v.x * 10000f),
                    Mathf.RoundToInt(v.y * 10000f),
                    Mathf.RoundToInt(v.z * 10000f));
                keys[i] = key;

                if (accumulatedNormals.TryGetValue(key, out var sum))
                    accumulatedNormals[key] = sum + normals[i];
                else
                    accumulatedNormals[key] = normals[i];
            }

            var smoothNormals = new List<Vector3>(vertices.Length);
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 avg = accumulatedNormals[keys[i]];
                smoothNormals.Add(avg.sqrMagnitude > 0.000001f ? avg.normalized : normals[i]);
            }

            copy.SetUVs(3, smoothNormals);
        }

        SmoothedMeshCache[source] = copy;
        return copy;
    }
}
