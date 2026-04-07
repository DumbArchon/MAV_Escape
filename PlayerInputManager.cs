using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    public static PlayerInputManager instance { get; private set; }

    [Header("Input Action Asset")]
    public InputActionAsset playerControls;

    public Vector2 LookInput { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public float RunningValue  { get; private set; }
    public float AimingValue   { get; private set; }
    public float CombatValue   { get; private set; }
    public bool InteractionTriggered { get; private set; }
    public bool BackMenuTriggered    { get; private set; }
    public bool InventoryTriggered   { get; private set; }
    public bool PauseTriggered       { get; private set; }
    public bool FlashlightTriggered  { get; private set; }
    public bool Weapon1Triggered     { get; private set; }
    public bool Weapon2Triggered     { get; private set; }
    public bool ReloadTriggered      { get; private set; }

    private void Awake()
    {
        if (instance == null) instance = this;
        else { Destroy(gameObject); return; }
    }


    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        LookInput = context.ReadValue<Vector2>();
    }

    public void OnRunning(InputAction.CallbackContext context)
    {
        RunningValue = context.ReadValue<float>();
    }

    public void OnAiming(InputAction.CallbackContext context)
    {
        AimingValue = context.ReadValue<float>();
    }

    public void OnCombat(InputAction.CallbackContext context)
    {
        CombatValue = context.ReadValue<float>();
    }

    public void OnInteraction(InputAction.CallbackContext context)
    {
        if (context.performed) InteractionTriggered = true;
    }

    public void OnInventory(InputAction.CallbackContext context)
    {
        if (context.performed) InventoryTriggered = true;
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed) PauseTriggered = true;
    }

    public void OnBackmenu(InputAction.CallbackContext context)
    {
        if (context.performed) BackMenuTriggered = true;
    }

    public void OnFlashlight(InputAction.CallbackContext context)
    {
        if (context.performed) FlashlightTriggered = true;
    }

    public void OnWeapon1(InputAction.CallbackContext context)
    {
        if (context.performed) Weapon1Triggered = true;
    }

    public void OnWeapon2(InputAction.CallbackContext context)
    {
        if (context.performed) Weapon2Triggered = true;
    }

    public void OnReload(InputAction.CallbackContext context)
    {
        if (context.performed) ReloadTriggered = true;
    }


    public void SetInteractionTriggered(bool value) => InteractionTriggered = value;
    public void SetBackMenuTriggered(bool value)    => BackMenuTriggered   = value;
    public void SetInventoryTriggered(bool value)   => InventoryTriggered  = value;
    public void SetPauseTriggered(bool value)       => PauseTriggered      = value;
    public void SetFlashlightTriggered(bool value)  => FlashlightTriggered = value;
    public void SetWeapon1Triggered(bool value)     => Weapon1Triggered    = value;
    public void SetWeapon2Triggered(bool value)     => Weapon2Triggered    = value;
    public void SetReloadTriggered(bool value)      => ReloadTriggered     = value;

    public void ResetCombatValue() => CombatValue = 0f;
}
