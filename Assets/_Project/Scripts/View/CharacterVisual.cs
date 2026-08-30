using UnityEngine;

public class CharacterVisual : MonoBehaviour
{
    private readonly int IsRunningKey = Animator.StringToHash("isRunning");

    [SerializeField] private Animator _animator;
    [SerializeField] private Character _character;
    private void Update()
    {
        if (_character.CurrentVeloctity.magnitude > 0.05f)
            StartRunning();
        else
            StopRunning();
    }

    private void StopRunning()
    {
        _animator.SetBool(IsRunningKey, false);
    }

    private void StartRunning()
    {
        _animator.SetBool(IsRunningKey, true);
    }
}
