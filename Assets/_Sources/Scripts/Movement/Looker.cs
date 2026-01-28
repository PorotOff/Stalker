using UnityEngine;

public class Looker : MonoBehaviour
{
    [SerializeField] private Transform _cameraRoot;
    [SerializeField, Min(0f)] private float _horizontalSencetivity = 5f;
    [SerializeField, Min(0f)] private float _verticalSencetivity = 5f;
    [SerializeField, Range(-89f, 89f)] private float _minVerticalLookAngle = -89f;
    [SerializeField, Range(-89f, 89f)] private float _maxVerticalLookAngle = 89f;

    private float _verticalLook;

    public void Look(Vector2 delta)
    {
        float horizontalInput = delta.x * _horizontalSencetivity;
        float verticalInput = delta.y * _verticalSencetivity;

        RotateCurrentTransform(horizontalInput);
        RotateCamera(verticalInput);     
    }

    private void RotateCurrentTransform(float horizontalInput)
    {
        transform.Rotate(transform.up * horizontalInput * Time.deltaTime);
    }

    private void RotateCamera(float verticalInput)
    {
        _verticalLook += verticalInput * Time.deltaTime;
        _verticalLook = Mathf.Clamp(_verticalLook, _minVerticalLookAngle, _maxVerticalLookAngle);

        _cameraRoot.localEulerAngles = new Vector3(_verticalLook, 0f, 0f);
    }
}