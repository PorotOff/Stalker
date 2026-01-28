using UnityEngine;

[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(Looker))]
public class Player : MonoBehaviour
{
    [SerializeField] private InputService _inputService;

    private Mover _mover;
    private Looker _looker;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
        _looker = GetComponent<Looker>();
    }

    private void Update()
    {
        _mover.Move(_inputService.MovementInput);
    }

    private void LateUpdate()
    {
        _looker.Look(_inputService.LookDelta);
    }
}