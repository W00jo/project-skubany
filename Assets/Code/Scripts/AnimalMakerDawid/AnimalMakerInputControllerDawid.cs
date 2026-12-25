using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class AnimalMakerInputControllerDawid : AInputControllerDawid
{
    [SerializeField] private string placeObject;
    [SerializeField] private string rotateTrigger;
    [SerializeField] private string rotateDelta;
    [SerializeField] private string scroll;
    [SerializeField] private string modifyRotation;

    private bool _rotating;
    private bool _modyfingRotation;

    public UnityEvent OnStartAction = new();
    public UnityEvent OnEndAction = new();
    public UnityEvent<Vector2> OnRotate = new();
    public UnityEvent<float> OnScroll = new();
    public UnityEvent<float> OnRotationModified = new();

    protected override void EnableInputActions()
    {
        RegisterInputAction(placeObject, _ => OnStartAction.Invoke(), _ => OnEndAction.Invoke());
        RegisterInputAction(rotateTrigger, _ =>
        {
            if (!BestiaryUI.IsAnyOpen && !WorkshopStationController.IsBaseSelectionOpen &&
                (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
                _rotating = true;
        }, _ => _rotating = false);
        RegisterInputAction(modifyRotation, _ => _modyfingRotation = true, _ => _modyfingRotation = false);
    }

    private void Update()
    {
        if (BestiaryUI.IsAnyOpen || WorkshopStationController.IsBaseSelectionOpen || Map == null)
        {
            _rotating = false;
            _modyfingRotation = false;
            return;
        }

        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        if (_rotating)
        {
            var value = Map[rotateDelta].ReadValue<Vector2>();
            OnRotate.Invoke(value);
        }

        if (!pointerOverUI)
        {
            OnScroll.Invoke(Map[scroll].ReadValue<Vector2>().y);
        }

        if (_modyfingRotation)
        {
            var value = Map[modifyRotation].ReadValue<float>();
            OnRotationModified.Invoke(value);
        }
    }
}
