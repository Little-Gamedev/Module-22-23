using UnityEngine;
using UnityEngine.AI;

public class Character : MonoBehaviour, IDamageable
{
    [SerializeField] private MovementType _movementType;
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private float _rotationSpeed = 1000f;
    [SerializeField] private float _stopDistance = 0.2f;
    [SerializeField] private NavMeshAgent _agent;

    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private float _woundedPercent = 0.3f;

    private ITargetMovement _movement;
    private Health _health;
    private bool _isDamage = false;

    public Vector3 CurrentVelocity => _movement.CurrentVelocity;
    public bool HasTarget => _movement.HasTarget;

    public bool IsDead => _health.IsDead;
    public bool IsWounded => _health.IsWounded;
    public bool IsDamage => _isDamage;
    public int CurrentHealth => _health.CurrentHealth;

    private void Awake()
    {
        Initialize();
    }

    private void Update()
    {
        if (_health.IsDead)
            return;

        _movement.Update(Time.deltaTime);
    }

    private void Initialize()
    {
        _health = new Health(_maxHealth, _woundedPercent);

        switch (_movementType)
        {
            case MovementType.Straight:
                {
                    CharacterController characterController = GetComponent<CharacterController>();

                    Mover mover = new Mover(characterController, _moveSpeed);
                    Rotator rotator = new Rotator(transform, _rotationSpeed);

                    _movement = new StraightTargetMovement(transform, mover, rotator, _stopDistance);
                    break;
                }

            case MovementType.NavMesh:
                {
                    Rotator rotator = new Rotator(transform, _rotationSpeed);

                    _movement = new NavMeshTargetMovement(_agent, rotator);
                    break;
                }
        }
    }

    public void MoveTo(Vector3 targetPoint)
    {
        if (_health.IsDead)
            return;

        _movement.MoveTo(targetPoint);
    }

    public void TakeDamage(int damage)
    {
        _isDamage = true;
        _health.TakeDamage(damage);
        Debug.Log("Здоровье: " + _health.CurrentHealth);
    }

    public void ResetDamageFlag()
    {
        _isDamage = false;
    }
}