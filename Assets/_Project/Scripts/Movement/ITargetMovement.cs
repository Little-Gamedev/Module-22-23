using UnityEngine;

public interface ITargetMovement
{
    Vector3 CurrentVelocity { get; }
    bool HasTarget { get; }

    void MoveTo(Vector3 targetPoint);
    void Update(float deltaTime);
}