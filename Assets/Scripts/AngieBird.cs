using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AngieBird : MonoBehaviour
{
    [SerializeField] private AudioClip _hitClip;

    private Rigidbody2D _rb;
    private CircleCollider2D _circleCollider;
    private AudioSource _audioSource;

    private bool _hasBeenLaunched;
    private bool _shouldFaceVelDirection;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _circleCollider = GetComponent<CircleCollider2D>();
        _audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        _rb.isKinematic = true;
        _circleCollider.enabled = false;
    }

    private void FixedUpdate()
    {
        if (_hasBeenLaunched && _shouldFaceVelDirection)
        {
            if (_rb.velocity != Vector2.zero)
            {
                transform.right = _rb.velocity;
            }
        }
    }

    public void LaunchBird(Vector2 direction, float force)
    {
        _rb.isKinematic = false;
        _circleCollider.enabled = true;

        _rb.AddForce(direction * force, ForceMode2D.Impulse);
        _hasBeenLaunched = true;
        _shouldFaceVelDirection = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        _shouldFaceVelDirection = false;

        if (SoundManager.instance != null && _hitClip != null && _audioSource != null)
        {
            SoundManager.instance.PlayClip(_hitClip, _audioSource);
        }
        else
        {
            Debug.LogWarning("Audio playback failed: missing SoundManager, AudioClip, or AudioSource.");
        }

        Destroy(this);
    }
}
