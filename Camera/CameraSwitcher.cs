/* Toggles the camera between first-person and third-person positions 
    when the SwitchCamera input action is pressed. */


using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private InputActionAsset playerControls;
    [SerializeField] private Vector3 thirdPersonOffset = new Vector3(0, 2, -4);
    [SerializeField] private Vector3 firstPersonOffset = new Vector3(0, 0.7f, 0);

    private bool isFirstPerson = true;
    private InputAction switchCameraAction;

    private void Awake()
    {
        switchCameraAction = playerControls.FindActionMap("Player").FindAction("SwitchCamera");
        switchCameraAction.Enable();
    }

    private void Update()
    {
        if (switchCameraAction.WasPressedThisFrame())
            ToggleCamera();
    }

    private void ToggleCamera()
    {
        isFirstPerson = !isFirstPerson;
        cameraTransform.localPosition = isFirstPerson ? firstPersonOffset : thirdPersonOffset;
    }

    private void OnDestroy()
    {
        switchCameraAction.Disable();
    }
}