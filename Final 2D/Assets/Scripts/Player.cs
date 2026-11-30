using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.

    private Rigidbody2D _rigidbody;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;

    private HashSet<Collider2D> _groundContacts = new HashSet<Collider2D>();

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 
        private void Update()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");

            _isGrounded = _groundContacts.Count > 0 && _rigidbody.linearVelocity.y <= 0.01f;

            _rigidbody.linearVelocity = new Vector2(horizontal * _speed, _rigidbody.linearVelocity.y);

            if (horizontal < 0)
            {
                _facingLeft = true;
            }
            else if (horizontal > 0)
            {
                _facingLeft = false;
            }

            _spriteRenderer.flipX = _facingLeft;

            if (Input.GetKeyDown(KeyCode.W))
            {
                if (_isGrounded)
                {
                    _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jump);
                    _isGrounded = false;
                    _groundContacts.Clear();
                }
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                Kick();
            }

            _animator.SetBool("IsWalking", horizontal != 0);

            _animator.SetBool("IsGrounded", _isGrounded);
        }
    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.
        _animator.SetTrigger("Kick");

        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }
        
        // Either activate left or right kick based on character facing
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        _groundContacts.Remove(collision.collider);
    }

    private void CheckGround(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            bool standingOnGround = false;

            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y > 0.5f)
                {
                    standingOnGround = true;
                    break;
                }
            }

            if (standingOnGround)
            {
                _groundContacts.Add(collision.collider);
            }
            else
            {
                _groundContacts.Remove(collision.collider);
            }
        }
    }
}
