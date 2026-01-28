using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Mover : MonoBehaviour
{
    [SerializeField, Min(0)] private float _speed = 2f;

    private CharacterController _characterController;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void Move(Vector2 input)
    {
        _characterController.Move(GetMotion(input, _speed));
    }

    private Vector3 GetMotion(Vector2 input, float speed)
    {
        Vector3 GroundProjectedForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Vector3 GroundProjectedRight = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
        
        Vector3 motion = (GroundProjectedForward * input.y + GroundProjectedRight * input.x) * speed * Time.deltaTime;

        if (_characterController.isGrounded)
        {
            motion.y = 0f;
        }
        else
        {
            motion.y += Physics.gravity.y * Time.deltaTime;
        }

        return motion;
    }
}