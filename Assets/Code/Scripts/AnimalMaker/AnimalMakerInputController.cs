using System;
using UnityEngine;
using UnityEngine.Events;

public class AnimalMakerInputController : AInputController
{
    [SerializeField] private string placeObject;
    [SerializeField] private string rotateTrigger;
    [SerializeField] private string rotateDelta;
    [SerializeField] private string scroll;

    private bool _rotating;

    public UnityEvent OnStartAction;
    public UnityEvent OnEndAction;
    public UnityEvent<Vector2> OnRotate;
    public UnityEvent<float> OnScroll;
    
    protected override void EnableInputActions()
    {
        RegisterInputAction(placeObject, _ => OnStartAction.Invoke(), _ => OnEndAction.Invoke());
        RegisterInputAction(rotateTrigger, _ => _rotating = true, _ => _rotating = false);
    }

    private void Update()
    {
        if(_rotating)
        {
            var value = Map[rotateDelta].ReadValue<Vector2>();

            OnRotate.Invoke(value);
        }

        OnScroll.Invoke(Map[scroll].ReadValue<Vector2>().y);
    }
}
