using DG.Tweening;
using System.Collections;
using System.Net.Mail;
using UnityEngine;

public class PreviewController : MonoBehaviour
{
    [System.Serializable]
    private struct PreviewColors
    {
        public Color normal;
        public Color wrongPlacement;
    }

    public enum Ping
    {
        WrongPlacement = 0
    }
    
    [SerializeField] private AnimalPart partPreview;
    [SerializeField] private Material previewMaterial;
    [SerializeField] private PreviewColors colors;
    [SerializeField] private float refreshRate;

    private FreeformAttachment _attachment;
    private PartPlacementValidator _validator;
    private LayerMask _partLayer;
    private WaitForSeconds _wait;

    public void Initialize(FreeformAttachment attachment, PartPlacementValidator validator, LayerMask partLayer)
    {
        _attachment = attachment;
        _validator = validator;
        _partLayer = partLayer;

        _wait = new WaitForSeconds(refreshRate);
        StartCoroutine(HandleUpdate());
    }

    public void ChangePreviewMesh(AnimalPartData data)
    {
        partPreview.MeshFilter.mesh = data.Part.MeshFilter.sharedMesh;

        partPreview.MeshFilter.transform.localScale = data.Part.MeshFilter.transform.localScale;
        partPreview.MeshFilter.transform.localPosition = data.Part.MeshFilter.transform.localPosition;
    }

    private IEnumerator HandleUpdate()
    {
        while(true)
        {
            if (_attachment.CheckPlacement(_partLayer, out var position, out var rotation))
            {
                partPreview.gameObject.SetActive(true);
                UpdatePreview(position, rotation);
            }
            else
            {
                partPreview.gameObject.SetActive(false);
            }

            yield return _wait;
        }
    }

    public void DoPing(Ping ping)
    {
        switch(ping)
        {
            case Ping.WrongPlacement:
                PingWrongPlacement();
                break;
        }    
    }

    private void PingWrongPlacement()
    {
        previewMaterial.DOKill();

        previewMaterial.color = colors.wrongPlacement;
        previewMaterial
            .DOColor(colors.normal, 0.5f)
            .SetEase(Ease.OutCubic)
            .SetDelay(0.2f);
    }

    private void UpdatePreview(Vector3 position, Quaternion rotation)
    {
        partPreview.transform.SetPositionAndRotation(position, rotation);
    }

    public void ToggleVisibility(bool visible) => partPreview.MeshRenderer.enabled = visible;
}
