using UnityEngine;

public class FollowLimiter : MonoBehaviour
{
    private float _distance;

    public FollowLimiter(float distance)
    {
        _distance = distance;
    }

    public bool IsReached(Vector3 current, Vector3 target)
    {
        return (target - current).sqrMagnitude < _distance;
    }
}