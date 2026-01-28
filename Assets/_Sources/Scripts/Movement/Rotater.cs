using UnityEngine;

public class Rotater : MonoBehaviour
{
    public void Rotate(Vector3 targetPosition)
    {
        transform.LookAt(targetPosition, Vector3.up);
    }
}