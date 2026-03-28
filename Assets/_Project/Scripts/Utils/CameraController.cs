using Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Cinemachine Virtual Cameras")]
    [SerializeField] private GameObject _thirdPersonCam;
    [SerializeField] private GameObject _firstPersonCam;

    [Header("Zoom Settings")]
    [SerializeField] private float _zoomSensitivity = 30f;
    [SerializeField] private float _minFOV = 30f;
    [SerializeField] private float _maxFOV = 90f;

    private bool _isFirstPerson = false;
    private float _targetFOV = 60f;

    private CinemachineFreeLook _tpCam;
    private CinemachineVirtualCamera _fpCam;

    private void Awake()
    {
        if (_thirdPersonCam != null) _tpCam = _thirdPersonCam.GetComponent<CinemachineFreeLook>();
        if (_firstPersonCam != null) _fpCam = _firstPersonCam.GetComponent<CinemachineVirtualCamera>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (_tpCam != null) _targetFOV = _tpCam.m_Lens.FieldOfView;

        UpdateCameraState();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse2))
        {
            _isFirstPerson = !_isFirstPerson;
            UpdateCameraState();
        }

        HandleZoom();
    }

    private void HandleZoom()
    {
        if (_isFirstPerson) return;

        float scrollInput = Input.GetAxis("Mouse ScrollWheel");

        if (scrollInput != 0f)
        {
            _targetFOV -= scrollInput * _zoomSensitivity;
            _targetFOV = Mathf.Clamp(_targetFOV, _minFOV, _maxFOV);

            if (_tpCam != null)
            {
                _tpCam.m_Lens.FieldOfView = _targetFOV;
            }
        }
    }

    private void UpdateCameraState()
    {
        if (_firstPersonCam != null) _firstPersonCam.SetActive(_isFirstPerson);
        if (_thirdPersonCam != null) _thirdPersonCam.SetActive(!_isFirstPerson);

        if (!_isFirstPerson && _tpCam != null) _tpCam.m_Lens.FieldOfView = _targetFOV;
    }
}
