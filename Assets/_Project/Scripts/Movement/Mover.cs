using UnityEngine;

public class Mover
{
    private const float _gravityForce = -9.81f;
    private CharacterController _charachterController;
    private float _movementSpeed;
    private Vector3 _currentDirection;
    public Vector3 CurrentVelocity { get; private set; }

    public Mover(CharacterController charachterController, float movementSpeed)
    {
        _charachterController = charachterController;
        _movementSpeed = movementSpeed;
    }

    public void SetInputDirection(Vector3 direction) => _currentDirection = direction;

    public void Update(float deltaTime)
    {
        Vector3 horizontalVelocity = _currentDirection.normalized * _movementSpeed;
        Vector3 fullVelocity = horizontalVelocity;
        fullVelocity.y = _gravityForce;

        _charachterController.Move(fullVelocity * deltaTime);

        CurrentVelocity = horizontalVelocity;
    }
}
