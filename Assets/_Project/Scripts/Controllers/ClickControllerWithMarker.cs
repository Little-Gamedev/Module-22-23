using UnityEngine;
using UnityEngine.AI;

public class ClickControllerWithMarker : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private Character _character;
    [SerializeField] private TargetMarker _targetMarker;
    [SerializeField] private LayerMask _clickableLayers;

    [SerializeField] private float _navMeshSearchDistance = 1f;

    private CameraRaycaster _cameraRaycaster;

    private void Awake()
    {
        _cameraRaycaster = new CameraRaycaster(_camera, _clickableLayers);
    }

    private void Update()
    {
        if (_character.HasTarget == false)
            _targetMarker.Hide();

        if (Input.GetMouseButtonDown(0) == false)
            return;

        if (_cameraRaycaster.TryGetHitPoint(Input.mousePosition, out Vector3 hitPoint) == false)
            return;

        if (NavMesh.SamplePosition(hitPoint, out NavMeshHit navMeshHit, _navMeshSearchDistance, NavMesh.AllAreas) == false)
            return;

        Vector3 targetPoint = navMeshHit.position;

        _character.MoveTo(targetPoint);
        _targetMarker.Show(targetPoint);
    }
}