using System;
using UnityEngine;

public class Raycaster : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private InputReader _inputReader;

    public event Action<RaycastHit> HitDetected;

    private void OnEnable()
    {
        _inputReader.OnMouseClicked += CastRay;
    }

    private void OnDisable()
    {
        _inputReader.OnMouseClicked -= CastRay;
    }

    private void CastRay()
    {
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            HitDetected?.Invoke(hit);
        }
    }
}
