using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class FilterButton : TextButton
{
    [SerializeField] private Color offColor;
    [SerializeField] private Color onColor;

    private bool _selected = false;

    public Action<bool> OnSelectedSwitched;

    protected override void Awake()
    {
        base.Awake();

        targetGraphic.color = offColor;
    }
    
    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);

        SetSelected(!_selected);
    }

    private void SetSelected(bool selected)
    {
        _selected = selected;

        targetGraphic.color = _selected ? onColor : offColor;

        OnSelectedSwitched?.Invoke(_selected);
    }
}
