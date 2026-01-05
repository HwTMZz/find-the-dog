using UnityEngine;
using Unity.Cinemachine;

public class CameraSystem : MonoBehaviour
{

    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private float FOVmin = 30f;
    [SerializeField] private float FOVmax = 70f;
    private Camera currentCamera;
    private float targetFOV = 60f;

    // Awake is called when the script instance is being loaded
    void Awake()
    {
        currentCamera = Camera.main;
        if (virtualCamera == null)
        {
            virtualCamera = Object.FindAnyObjectByType<CinemachineCamera>();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        HandleCameraZoom();
    }

    void HandleCameraZoom()
    {
        float fovIncreaseAmout = 5f;

        if (Input.mouseScrollDelta.y > 0)
        {
            targetFOV -= fovIncreaseAmout;
        }
        else if (Input.mouseScrollDelta.y < 0)
        {
            targetFOV += fovIncreaseAmout;
        }

        targetFOV = Mathf.Clamp(targetFOV, FOVmin, FOVmax);
        virtualCamera.Lens.FieldOfView = Mathf.Lerp(virtualCamera.Lens.FieldOfView, targetFOV, Time.deltaTime * 5f);
    }
}
