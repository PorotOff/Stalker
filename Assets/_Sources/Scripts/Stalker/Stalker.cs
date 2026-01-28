using UnityEngine;

[RequireComponent(typeof(Follower))]
public class Stalker : MonoBehaviour
{
    [SerializeField] private Transform _target;

    private Follower _follower;

    private void Awake()
    {
        _follower = GetComponent<Follower>();
    }

    private void Update()
    {
        _follower.Follow(_target.position);
        
        Vector3 lookDirection = _target.position - transform.position;
        lookDirection.y = 0f;

        transform.rotation = Quaternion.LookRotation(lookDirection);
    }
}