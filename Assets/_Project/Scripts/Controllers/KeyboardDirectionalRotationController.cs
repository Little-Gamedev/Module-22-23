using UnityEngine;

public class KeyboardDirectionalRotationController : Controller
{
    private readonly IDirectionalRotatable _rotatable;

    public KeyboardDirectionalRotationController(
        IDirectionalRotatable rotatable)
    {
        _rotatable = rotatable;
    }

    protected override void UpdateLogic(float deltaTime)
    {
        Vector3 inputDirection = new Vector3(
            Input.GetAxisRaw("Horizontal"),
            0,
            Input.GetAxisRaw("Vertical"));

        _rotatable.SetRotationDirection(inputDirection);
    }

    public override void Disable()
    {
        base.Disable();

        _rotatable.SetRotationDirection(Vector3.zero);
    }
}