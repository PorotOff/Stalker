using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Follower : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _speed = 5f;
    [SerializeField, Min(0)] private float _minFollowDistance = 1f;

    private Rigidbody _rigidbody;

    private FollowLimiter _followLimiter;

    private Vector3 _velocity;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();

        _followLimiter = new FollowLimiter(_minFollowDistance);
    }

    public void Follow(Vector3 targetPosition)
    {
        float yVelocity = _rigidbody.velocity.y;

        if (_followLimiter.IsReached(transform.position, targetPosition) == false)
        {
            _velocity = transform.forward * _speed;
        }
        else
        {
            _velocity = Vector3.zero;
        }

        _velocity.y = yVelocity;
        _rigidbody.velocity = _velocity;
    }
}