
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator _animator;
    private Rigidbody2D _rigidBody;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rigidBody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        float speed = _rigidBody.linearVelocity.x;

        // Gestion des animations Idle et Run
        _animator.SetFloat("MoveSpeed", Mathf.Abs(speed));

        // Orientation du personnage
        if (speed > 0.1f)
        {
            _spriteRenderer.flipX = false;
        }
        else if (speed < -0.1f)
        {
            _spriteRenderer.flipX = true;
        }
    }
}
