using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Follower : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _speed = 5f;
    [SerializeField, Min(0)] private float _minFollowDistance = 1f;

    private Rigidbody _rigidbody;

    private Vector3 _velocity;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Follow(Vector3 targetPosition)
    {
        float yVelocity = _rigidbody.velocity.y;

        if (IsMinFollowDistanceReached(transform.position, targetPosition) == false)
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

    public bool IsMinFollowDistanceReached(Vector3 current, Vector3 target)
    {
        return (target - current).sqrMagnitude < _minFollowDistance;
    }
}