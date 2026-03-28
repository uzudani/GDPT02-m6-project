using UnityEngine;
using Cinemachine;

public class PlayerController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _speed = 7f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private float _mass = 1.1f;
    [SerializeField] private float _sprintSpeed = 1.5f;
    [SerializeField] private float _extraAirGravity = 4f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip _audioJump;

    private Rigidbody _rb;
    private GroundCheck _gc;
    private Camera _cam;
    private Vector3 _inputDirection;
    private bool _shift;
    private float _maxJumps = 2f;
    private float _currentJumps = 0f;

    private Animator _anim;

    private MovingPlatform _currentPlatform;

    private bool _dialogueWasInPlay;
    public void SetPlatform(MovingPlatform platform)
    {
        _currentPlatform = platform;
    }

    private void Awake()
    {
        ComponetsCheck();
        CinemachineCore.GetInputAxis = CustomCinemachineInput;
    }

    private void Update()
    {
        bool isDialoguePlaying = DialogueManager.Instance != null && DialogueManager.Instance.IsDialoguePlaying;

        if (isDialoguePlaying)
        {
            _inputDirection = Vector3.zero;

            _rb.velocity = new Vector3(0, _rb.velocity.y, 0);

            if (_anim != null) _anim.SetFloat("Speed", 0f);

            _dialogueWasInPlay = true;
            return;
        }

        if (_dialogueWasInPlay)
        {
            _dialogueWasInPlay = false;
            return;
        }

        AxisInput();
        JumpingLogic();
        RotatePlayer();

        if (_anim != null) _anim.SetFloat("Speed", _inputDirection.magnitude, 0.1f, Time.deltaTime);
    }

    private void FixedUpdate()
    {
        MovePlayer();
        GravityInAir();
    }

    private void JumpingLogic()
    {
        if (!Input.GetButtonDown("Jump")) return;

        if (_gc._groundCheck) _currentJumps = 0;

        if (_currentJumps < _maxJumps)
        {
            if (AudioManager.Instance != null && _audioJump != null)
            {
                AudioManager.Instance.PlaySFX(_audioJump);
            }
            _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);

            if (_anim != null) _anim.SetTrigger("Jump");

            _currentJumps++;
        }
    }


    private void RotatePlayer()
    {
        if (_inputDirection == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(_inputDirection, Vector3.up);

        float _rotationAngle = 360f;

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationAngle * Time.deltaTime);
    }

    private void MovePlayer()
    {
        float fixSpeed = (_gc._groundCheck && _shift) ? _speed * _sprintSpeed : _speed;
        Vector3 velocity = _inputDirection * fixSpeed;

        if (_gc._groundCheck && !Input.GetButton("Jump") && Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit hit, 1.5f))
        {
            _rb.velocity = Vector3.ProjectOnPlane(_inputDirection, hit.normal).normalized * fixSpeed;
        }
        else
        {
            velocity.y = _rb.velocity.y;
            _rb.velocity = velocity;
        }
    }

    private void ComponetsCheck()
    {
        _rb = GetComponent<Rigidbody>();

        if (_rb == null)
        {
            _rb = gameObject.AddComponent<Rigidbody>();
        }

        _rb.mass = _mass;

        _gc = GetComponentInChildren<GroundCheck>();

        _cam = Camera.main;

        _anim = GetComponentInChildren<Animator>();
    }

    private void AxisInput()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        _shift = Input.GetKey(KeyCode.LeftShift);

        Vector3 forward = _cam.transform.forward;
        Vector3 right = _cam.transform.right;

        forward.y = right.y = 0;

        _inputDirection = (forward.normalized * v + right.normalized * h).normalized;
    }
    private void GravityInAir()
    {
        if (!_gc._groundCheck)
        {
            _rb.velocity += Vector3.down * _extraAirGravity * Time.fixedDeltaTime;
        }
    }

    private float CustomCinemachineInput(string axisName)
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialoguePlaying)
        {
            if (axisName == "Mouse X" || axisName == "Mouse Y")
            {
                return 0f;
            }
        }

        return Input.GetAxis(axisName);
    }
}
