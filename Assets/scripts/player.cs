
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D _rigidBody;

    [Header("Movement")]
    [SerializeField] private float _Speed;
    [SerializeField] private float _Acceleration = 50f;
    [SerializeField] private float _Deceleration = 65f;

    [Header("Jump")]
    [SerializeField] private float _JumpForce;
    [SerializeField] private float _JumpCutMultiplier = 0.5f;
    [SerializeField] private float _FallMultiplier = 1.8f;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask _GroundLayer;

    [Header("Jump Assistance")]
    [SerializeField] private float _CoyoteTime = 0.12f;
    [SerializeField] private float _JumpBufferTime = 0.15f;

    private float _movement;
    private bool _jumpHeld;
    private bool _jumpInProgress;

    private float _lastGroundedTime = float.NegativeInfinity;
    private float _lastJumpPressedTime = float.NegativeInfinity;

    private float _defaultGravity;

    private ContactPoint2D[] _groundContacts =
        new ContactPoint2D[16];

    private void Awake()
    {
        if (_rigidBody == null)
        {
            _rigidBody = GetComponent<Rigidbody2D>();
        }

        _defaultGravity = _rigidBody.gravityScale;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            _movement = 0f;
            return;
        }

        // Deplacement horizontal
        bool left = keyboard.aKey.isPressed
                 || keyboard.qKey.isPressed
                 || keyboard.leftArrowKey.isPressed;

        bool right = keyboard.dKey.isPressed
                  || keyboard.rightArrowKey.isPressed;

        _movement = (right ? 1f : 0f) - (left ? 1f : 0f);

        // Memorisation de la demande de saut
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            _lastJumpPressedTime = Time.time;
        }

        _jumpHeld = keyboard.spaceKey.isPressed;
    }

    private void FixedUpdate()
    {
        Vector2 velocity = _rigidBody.linearVelocity;

        // 1. Acceleration et deceleration
        float targetSpeed = _movement * _Speed;

        float rate = _movement != 0
            ? _Acceleration
            : _Deceleration;

        velocity.x = Mathf.MoveTowards(
            velocity.x,
            targetSpeed,
            rate * Time.fixedDeltaTime
        );

        // 2. Nouvelle detection du sol
        bool grounded =
            velocity.y <= 0.1f && IsOnGround();

        if (grounded)
        {
            _lastGroundedTime = Time.time;
            _jumpInProgress = false;
        }

        // 3. Coyote Time
        bool canJump =
            Time.time - _lastGroundedTime <= _CoyoteTime;

        // 4. Jump Buffer
        bool jumpRequested =
            Time.time - _lastJumpPressedTime <= _JumpBufferTime;

        if (canJump && jumpRequested)
        {
            velocity.y = _JumpForce / _rigidBody.mass;

            _lastGroundedTime = float.NegativeInfinity;
            _lastJumpPressedTime = float.NegativeInfinity;

            _jumpInProgress = true;
        }

        // 5. Hauteur de saut variable
        if (_jumpInProgress && !_jumpHeld && velocity.y > 0f)
        {
            velocity.y *= _JumpCutMultiplier;
            _jumpInProgress = false;
        }

        // 6. Gravite amelioree
        if (velocity.y < 0f && !grounded)
        {
            _rigidBody.gravityScale =
                _defaultGravity * _FallMultiplier;
        }
        else
        {
            _rigidBody.gravityScale = _defaultGravity;
        }

        _rigidBody.linearVelocity = velocity;
    }

    // Detection des contacts physiques avec le sol
    private bool IsOnGround()
    {
        ContactFilter2D filter = new ContactFilter2D();

        filter.SetLayerMask(_GroundLayer);
        filter.useTriggers = false;

        int count = _rigidBody.GetContacts(
            filter, _groundContacts
        );

        for (int i = 0; i < count; i++)
        {
            if (_groundContacts[i].normal.y > 0.5f)
            {
                return true;
            }
        }

        return false;
    }

    private void OnDisable()
    {
        if (_rigidBody != null)
        {
            _rigidBody.gravityScale = _defaultGravity;
        }
    }
}