using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour/*, IMovable*/
{
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private float _rotationSpeed = 1000f;
    private Mover _mover;
    private Rotator _rotator;
    public Vector3 CurrentVeloctity => _mover.CurrentVelocity;
    public Quaternion CurrentRotation => _rotator.CurrentRotation;
    private void Awake()
    {
        _mover = new Mover(GetComponent<CharacterController>(), _moveSpeed);
        _rotator = new Rotator(transform, _rotationSpeed);
    }

    private void Update()
    {
        Vector3 inputDirection = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        _mover.SetInputDirection(inputDirection);
        _rotator.SetInputDirection(inputDirection);

        _mover.Update(Time.deltaTime);
        _rotator.Update(Time.deltaTime);
    }
}
