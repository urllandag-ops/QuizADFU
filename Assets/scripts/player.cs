using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D _rigidBody;

    [SerializeField]
    private float _Speed;

    private float _movement;

    
    private bool _wantsToJump;

    [SerializeField]
    private float _JumpForce;

    [SerializeField]
    private float _GroundDistance;

    [SerializeField]
    private LayerMask _GroundLayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    private void FixedUpdate()
    {
        _rigidBody.linearVelocity = new Vector3(_movement * _Speed, _rigidBody.linearVelocityY, 0);

        if (_wantsToJump)
        {
            _wantsToJump = false;

            if (Physics2D.Raycast(transform.position, Vector2.down, _GroundDistance, _GroundLayer))
            {
                _rigidBody.AddForceY(_JumpForce, ForceMode2D.Impulse);
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        _movement = 0;
        if (Keyboard.current.aKey.isPressed)
        {
            _movement = -1;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            _movement = 1;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _wantsToJump = true;
        }
    }
}