using UnityEngine;

public class CharacterVisual : MonoBehaviour
{
    private readonly int IsRunningKey = Animator.StringToHash("isRunning");
    private readonly int IsDeadTriggerKey = Animator.StringToHash("isDeadTrigger");
    private readonly int IsDamageTriggerKey = Animator.StringToHash("isDamageTrigger");

    [SerializeField] private Animator _animator;
    [SerializeField] private Character _character;

    private bool _isDeadAnimationActive = false;

    private void Update()
    {
        if (_character.IsDead)
        {
            if (_isDeadAnimationActive == false)
            {
                StartDead();
            }
            return;
        }

        if (_character.IsWounded)
            _animator.SetLayerWeight(1, 1.0f);
        else
            _animator.SetLayerWeight(1, 0f);

        if (_character.CurrentVelocity.magnitude > 0.05f)
            StartRunning();
        else
            StopRunning();

        if (_character.IsDamage)
            StartDamage();
    }

    private void StopRunning()
    {
        _animator.SetBool(IsRunningKey, false);
    }

    private void StartRunning()
    {
        _animator.SetBool(IsRunningKey, true);
    }

    private void StartDead()
    {
        _isDeadAnimationActive = true;
        _animator.SetTrigger(IsDeadTriggerKey);
    }

    private void StartDamage()
    {
        _animator.SetTrigger(IsDamageTriggerKey);
        _character.ResetDamageFlag();
    }
}