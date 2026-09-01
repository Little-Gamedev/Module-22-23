using UnityEngine;

public class StraightTargetMovement : ITargetMovement
{
    private readonly Transform _transform;
    private readonly Mover _mover;
    private readonly Rotator _rotator;
    private readonly float _stopDistance;

    private Vector3 _targetPoint;
    private bool _hasTarget;

    public Vector3 CurrentVelocity => _mover.CurrentVelocity;
    public bool HasTarget => _hasTarget;

    public StraightTargetMovement(Transform transform, Mover mover, Rotator rotator, float stopDistance)
    {
        _transform = transform;
        _mover = mover;
        _rotator = rotator;
        _stopDistance = stopDistance;
    }

    public void MoveTo(Vector3 targetPoint)
    {
        _targetPoint = targetPoint;
        _hasTarget = true;
    }

    public void Update(float deltaTime)
    {
        Vector3 direction = GetDirectionToTarget();

        _mover.SetInputDirection(direction);
        _rotator.SetInputDirection(direction);

        _mover.Update(deltaTime);
        _rotator.Update(deltaTime);
    }

    private Vector3 GetDirectionToTarget()
    {
        if (_hasTarget == false)
            return Vector3.zero;

        Vector3 direction = _targetPoint - _transform.position;
        direction.y = 0;

        if (direction.magnitude <= _stopDistance)
        {
            _hasTarget = false;
            return Vector3.zero;
        }

        return direction;
    }
}