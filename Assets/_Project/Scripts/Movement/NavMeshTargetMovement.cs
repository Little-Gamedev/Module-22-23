using UnityEngine;
using UnityEngine.AI;

public class NavMeshTargetMovement : ITargetMovement
{
    private readonly NavMeshAgent _agent;
    private readonly Rotator _rotator;

    public Vector3 CurrentVelocity => _agent.velocity;

    public bool HasTarget
    {
        get
        {
            if (_agent.pathPending)
                return true;

            if (_agent.hasPath == false)
                return false;

            return _agent.remainingDistance > _agent.stoppingDistance;
        }
    }

    public NavMeshTargetMovement(NavMeshAgent agent, Rotator rotator)
    {
        _agent = agent;
        _rotator = rotator;

        _agent.updateRotation = false;
    }

    public void MoveTo(Vector3 targetPoint)
    {
        _agent.SetDestination(targetPoint);
    }

    public void Update(float deltaTime)
    {
        Vector3 direction = _agent.desiredVelocity;
        direction.y = 0;

        if (direction.magnitude < 0.05f && _agent.hasPath)
        {
            direction = _agent.steeringTarget - _agent.transform.position;
            direction.y = 0;
        }

        _rotator.SetInputDirection(direction);
        _rotator.Update(deltaTime);
    }
}