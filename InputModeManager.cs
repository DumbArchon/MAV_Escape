using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Management;

public class InputModeManager : MonoBehaviour
{
    [Header("Player Objects")]
    [Tooltip("VR 모드에서 활성화할 오브젝트")]
    public GameObject VRPlayerObject;

    [Tooltip("PC 모드에서 활성화할 오브젝트")]
    public GameObject PCPlayerObject;

    [Tooltip("Camera root")]
    public Camera camera_root;

    private PlayerInput playerInput;
    private bool PC;
    private bool VR;
    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    void Start()
    {
        // XR 장비 연결 상태에 따라 시작 모드 결정
        if (XRGeneralSettings.Instance != null && XRGeneralSettings.Instance.Manager != null && XRGeneralSettings.Instance.Manager.isInitializationComplete)
        {
            EnableVRMode();
        }
        else
        {
            EnablePCMode();
        }
    }

    void EnableVRMode()
    {
        Debug.Log("Switching to VR Mode");
        VRPlayerObject.SetActive(true);
        camera_root.GetComponent<TrackedPoseDriver>().enabled = true;
        PCPlayerObject.SetActive(false);
        playerInput.SwitchCurrentControlScheme("VR");
        VR = true;
        PC = false;
    }

    void EnablePCMode()
    {
        Debug.Log("Switching to PC Mode");
        VRPlayerObject.SetActive(false);
        camera_root.GetComponent<TrackedPoseDriver>().enabled = false;
        PCPlayerObject.SetActive(true);
        playerInput.SwitchCurrentControlScheme("Keyboard&Mouse", Keyboard.current, Mouse.current);
        PC = true;
        VR = false;
    }
    public bool IsPCMode()
    {
        return PC;
    }
    public bool IsVRMode()
    {
        return VR;
    }
}