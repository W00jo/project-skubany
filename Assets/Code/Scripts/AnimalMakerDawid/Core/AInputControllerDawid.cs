using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class AInputControllerDawid : MonoBehaviour
{
    private struct InputActionActions
    {
        public Action<InputAction.CallbackContext> startedAction;
        public Action<InputAction.CallbackContext> cancelledAction;
    }

    [SerializeField] private InputActionAsset inputActionAsset;
    [SerializeField] private string mapName;

    private readonly Dictionary<string, InputActionActions> _inputActionsEvents = new();

    protected InputActionMap Map { get; private set; }

    private void Awake()
    {
        if (inputActionAsset != null)
            Map = inputActionAsset.FindActionMap(mapName);
    }

    private void OnEnable()
    {
        EnableInput();
    }

    private void OnDestroy()
    {
        DisableInput();
    }

    private void OnDisable()
    {
        DisableInput();
    }

    public void EnableInput()
    {
        if (Map == null && inputActionAsset != null)
            Map = inputActionAsset.FindActionMap(mapName);

        if (Map == null)
            return;

        Map.Enable();
        EnableInputActions();
    }

    public void DisableInput()
    {
        if (Map == null)
            return;

        Map.Disable();

        foreach (var (name, events) in _inputActionsEvents)
        {
            RemoveActionEvents(Map[name], events);
        }

        _inputActionsEvents.Clear();
    }

    protected void RegisterInputAction(
        string name,
        Action<InputAction.CallbackContext> startedAction = null,
        Action<InputAction.CallbackContext> cancelledAction = null)
    {
        if (Map == null)
            return;

        var inputAction = Map.FindAction(name);
        if (inputAction == null)
            return;

        var events = new InputActionActions
        {
            startedAction = startedAction,
            cancelledAction = cancelledAction
        };

        _inputActionsEvents.TryAdd(name, events);
        AddActionEvents(inputAction, events);
    }

    private void AddActionEvents(InputAction inputAction, InputActionActions events)
    {
        if (events.startedAction != null) inputAction.started += events.startedAction;
        if (events.cancelledAction != null) inputAction.canceled += events.cancelledAction;
    }

    private void RemoveActionEvents(InputAction inputAction, InputActionActions events)
    {
        if (inputAction == null) return;
        if (events.startedAction != null) inputAction.started -= events.startedAction;
        if (events.cancelledAction != null) inputAction.canceled -= events.cancelledAction;
    }

    protected abstract void EnableInputActions();
}
