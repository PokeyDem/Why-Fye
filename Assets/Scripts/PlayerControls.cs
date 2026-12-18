using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "Player Control", menuName = "Player Control/Player Control")]
public class PlayerControls : ScriptableObject, PlayerInputActions.IPlayerControlActions
{
    [SerializeField] private float doubleTapTimeWindow = 0.5f;
    [SerializeField] private float doubleTapDistanceTolerance = 0.05f;
    [SerializeField] private float placementTapIndicationDelay = 0.2f;
    [SerializeField] private float cancelPlacementOnMovementThreshold = 0.2f;
    
    [NonSerialized] public Vector2 LookDelta;
    [NonSerialized] public Vector2 PreviousDelta;
    [NonSerialized] public bool IsOrbiting;
    [NonSerialized] public bool IsCameraLocked;
    [NonSerialized] public Vector2 OnScreenPosition;
    
    [NonSerialized] private float _lastTapTime;
    [NonSerialized] private Vector2 _lastTapPosition;
    [NonSerialized] private bool _isHolding;

    private bool _isZooming;
    
    private PlayerInputActions _playerInput;
    
    public event Action<int> OnSlotSelected; 
    
    public event Action OnStartPlacement;
    public event Action OnStopPlacement;

    public event Action OnCameraPivotChanged;

    public static event Action OnScreenClickDetected;

    private int _currentSlot = 0;
    
    private void OnEnable()
    {
        PrepareInputSystem();
    }
    
    private void OnDisable()
    {
        IsOrbiting = false;
        IsCameraLocked = false;
        _isHolding = false;
        _playerInput.PlayerControl.Disable();
    }
    
    private void OnDestroy()
    {
        _playerInput.Dispose();
    }

    private void PrepareInputSystem()
    {
        _playerInput = new PlayerInputActions();
        _playerInput.PlayerControl.SetCallbacks(this);
        _playerInput.PlayerControl.Enable();
    }

    public void OnPlaceObject(InputAction.CallbackContext context)
    {
        if (context.started)
            OnScreenClickDetected?.Invoke();
            
        if (context.performed)
        {
            _isHolding = true;
            OnStartPlacement?.Invoke();
        }

        if (context.canceled)
        {
            _isHolding = false;
            OnStopPlacement?.Invoke();
        }
    }

    public void SelectSlot(int slot)
    {
        OnSlotSelected?.Invoke(slot);
        _currentSlot = slot;
    }

    public void OnSelectFirstSlot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnSlotSelected?.Invoke(0);
            _currentSlot = 0;
        }
    }

    public void OnSelectSecondSlot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnSlotSelected?.Invoke(1);
            _currentSlot = 1;
        }
    }

    public void OnSelectThirdSlot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnSlotSelected?.Invoke(2);
            _currentSlot = 2;
        }
    }

    public void OnIncreaseSlotIndex(InputAction.CallbackContext context)
    {
        if (context.performed && _currentSlot < 2)
        {
            _currentSlot++;
            OnSlotSelected?.Invoke(_currentSlot);
        }
    }

    public void OnDecreseSlotIndex(InputAction.CallbackContext context)
    {
        if (context.performed && _currentSlot > 0)
        {
            _currentSlot--;
            OnSlotSelected?.Invoke(_currentSlot);
        }
    }

    public void OnRotation(InputAction.CallbackContext context)
    {
        if (_isZooming)
        {
            LookDelta = Vector2.zero;
            return;
        }
        
        PreviousDelta = LookDelta;
        LookDelta = context.ReadValue<Vector2>();
        
        // Once the placement indicator has started filling, movement no longer cancels it
        if (IsCameraLocked)
            return;

        if (context.started && Vector2.SqrMagnitude(LookDelta - PreviousDelta) > cancelPlacementOnMovementThreshold)
            OnStopPlacement?.Invoke();
    }

    public void OnCameraOrbitContact(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsOrbiting = true;
        }
        
        if (context.canceled)
            IsOrbiting = false;
    }
    
    public void OnPointerPosition(InputAction.CallbackContext context)
    {
        OnScreenPosition = context.ReadValue<Vector2>();
    }

    public void OnDoubleTap(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            float maxDistancePixels = Screen.width * doubleTapDistanceTolerance;
            
            float timeSinceLastTap = Time.time - _lastTapTime;
            float distance = Vector2.Distance(OnScreenPosition, _lastTapPosition);

            if (timeSinceLastTap <= doubleTapTimeWindow && distance <= maxDistancePixels)
            {
                OnCameraPivotChanged?.Invoke();
                _lastTapTime = 0f;
            }
            else
            {
                _lastTapTime =  Time.time;
                _lastTapPosition = OnScreenPosition;
            }
        }
    }

    public void SetIsZooming(bool isZooming)
    {
        _isZooming = isZooming;
    }
}
