using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _explosionForce = 300f;
    [SerializeField] private float _explosionRadius = 5f;
    [SerializeField] private float _upwardModifier = 1f;

    public void Explode(
        ExplodableObject originalCube,
        List<Rigidbody> spawnedObjects)
    {
        foreach (Rigidbody rb in spawnedObjects)
        {
            rb.AddExplosionForce(
                _explosionForce,
                originalCube.transform.position,
                _explosionRadius,
                _upwardModifier
            );
        }
    }
}
