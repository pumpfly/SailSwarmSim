using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public InputActionMap cameraControls;

    public Vector3 offset;

    [SerializeField] private bool isFreeMode;
    [SerializeField] private bool cursorLock;

    public Boat focusedBoat;
    private Camera cam;

    [Header("Free Mode Configuration")]
    [SerializeField] private float mouseSensitivity = 100.0f;
    [SerializeField] private float clampAngle = 80.0f;
    [SerializeField] private float movemenSpeed = 5.0f;


    private float rotY = 0.0f; // rotation around the up/y axis
    private float rotX = 0.0f; // rotation around the right/x axis


    private void Start()
    {
        // Initialize free cam
        Vector3 rot = transform.localRotation.eulerAngles;
        rotY = rot.y;
        rotX = rot.x;
        BoatController.Instance.newBoatCallback = newBoat => {
            focusedBoat = newBoat;
        };

        cam = Camera.main;
        cameraControls["FocusNextBoat"].performed += ctx =>
        {
            try
            {
                focusedBoat = BoatController.Instance.FocusNextBoat();
            }
            catch(System.Exception e)
            {
                Debug.LogWarning(e);
            }
        };
        cameraControls["FocusPrevBoat"].performed += ctx =>
        {
            try
            {
                focusedBoat = BoatController.Instance.FocusPreviousBoat();
            }
            catch (System.Exception e)
            {
                Debug.LogWarning(e);
            }
        };
        cameraControls["ToggleFreeMode"].performed += ctx =>
        {
            isFreeMode = !isFreeMode;
            if(!isFreeMode)
            {
                cursorLock = false;
            }
        };
        cameraControls["ToggleCursorLock"].performed += ctx =>
        {
            if(isFreeMode) cursorLock = !cursorLock;
        };
    }

    private void OnEnable()
    {
        cameraControls.Enable();
    }

    private void OnDisable()
    {
        cameraControls.Disable();
    }

    void Update()
    {
        Cursor.visible = cursorLock || !isFreeMode; 

        if (cursorLock) // If the cursor is visible and the camera is not in free mode, the camera shouldn't move at all
        {
            return;
        }
        if (isFreeMode)
        {
            Vector2 moveDirection = cameraControls["FreeModeMove"].ReadValue<Vector2>();
            Vector2 lookDirection = cameraControls["FreeModeLook"].ReadValue<Vector2>();


            transform.position += transform.forward * moveDirection.y * Time.deltaTime * movemenSpeed;
            transform.position += transform.right * moveDirection.x * Time.deltaTime * movemenSpeed;

            rotY += lookDirection.x * mouseSensitivity * Time.deltaTime;
            rotX += -lookDirection.y * mouseSensitivity * Time.deltaTime;

            rotX = Mathf.Clamp(rotX, -clampAngle, clampAngle);

            Quaternion localRotation = Quaternion.Euler(rotX, rotY, 0.0f);
            transform.rotation = localRotation;

        }
        else if (focusedBoat != null)
        {
            cam.transform.position = focusedBoat.transform.position + offset;
            Quaternion rotation = Quaternion.identity;
            rotation.eulerAngles = new Vector3(20, 0, 0);
            cam.transform.rotation = rotation;
        }
    }
}
