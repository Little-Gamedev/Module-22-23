using UnityEngine;

public class Mine : MonoBehaviour
{
    [SerializeField] private float _activationRadius = 2f;
    [SerializeField] private float _explosionRadius = 3f;
    [SerializeField] private float _explosionDelay = 1f;
    [SerializeField] private int _damage = 40;

    [SerializeField] private GameObject _explosionParticlePrefab;
    [SerializeField] private float _particleDestroyDelay = 3f;

    private bool _isActivated;
    private float _explosionTimer;

    private void Update()
    {
        if (_isActivated)
        {
            UpdateExplosionTimer();
            return;
        }

        TryActivate();
    }

    private void TryActivate()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, _activationRadius);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable damageable))
            {
                Activate();
                return;
            }
        }
    }

    private void Activate()
    {
        _isActivated = true;
        _explosionTimer = _explosionDelay;
    }

    private void UpdateExplosionTimer()
    {
        _explosionTimer -= Time.deltaTime;

        if (_explosionTimer <= 0)
            Explode();
    }

    private void Explode()
    {
        SpawnExplosionParticle();

        Collider[] hits = Physics.OverlapSphere(transform.position, _explosionRadius);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable damageable))
                damageable.TakeDamage(_damage);
        }

        Destroy(gameObject);
    }

    private void SpawnExplosionParticle()
    {
        if (_explosionParticlePrefab == null)
            return;

        GameObject explosionParticle = Instantiate(_explosionParticlePrefab, transform.position, Quaternion.identity);

        Destroy(explosionParticle, _particleDestroyDelay);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _activationRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _explosionRadius);
    }
}