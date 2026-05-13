using UnityEngine;

public class CubeClickHandler : MonoBehaviour
{
    [SerializeField] private Raycaster _raycaster;
    [SerializeField] private Spawner _spawner;
    [SerializeField] private Exploder _exploder;

    private void OnEnable()
    {
        _raycaster.HitDetected += ProcessHit;
    }

    private void OnDisable()
    {
        _raycaster.HitDetected -= ProcessHit;
    }

    private void ProcessHit(RaycastHit hit)
    {
        if (hit.collider.TryGetComponent(out ExplodableObject cube))
        {
            if (Random.value <= cube.SplitChance)
            {
                var spawnedCubes = _spawner.Spawn(cube);

                _exploder.Explode(cube, spawnedCubes);
            }

            _spawner.DestroyObject(cube);
        }
    }
}
