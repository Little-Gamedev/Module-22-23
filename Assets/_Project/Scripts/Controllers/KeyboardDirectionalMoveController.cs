using UnityEngine;

public class KeyboardDirectionalMoveController : Controller
{
    private readonly IDirectionalMovable _movable;

    public KeyboardDirectionalMoveController(
        IDirectionalMovable movable)
    {
        _movable = movable;
    }

    protected override void UpdateLogic(float deltaTime)
    {
        Vector3 inputDirection = new Vector3(
            Input.GetAxisRaw("Horizontal"),
            0,
            Input.GetAxisRaw("Vertical"));

        _movable.SetMoveDirection(inputDirection);
    }

    public override void Disable()
    {
        base.Disable();

        _movable.SetMoveDirection(Vector3.zero);
    }
}