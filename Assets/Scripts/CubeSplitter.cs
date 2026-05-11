using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeSplitter : MonoBehaviour
{
    [Header("Split Settings")]
    [SerializeField] private int minCubes = 2;
    [SerializeField] private int maxCubes = 6;

    [Header("Explosion Settings")]
    [SerializeField] private float explosionForce = 300f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float upwardsModifier = 1f;

    [Header("Split Chance")]
    [SerializeField] private float splitChance = 1f;

    private void OnMouseDown()
    {
        TrySplit();
    }

    private void TrySplit()
    {
        float randomValue = Random.value;

        if (randomValue <= splitChance)
        {
            Split();
        }

        Destroy(gameObject);
    }

    private void Split()
    {
        int cubesCount = Random.Range(minCubes, maxCubes + 1);

        for (int i = 0; i < cubesCount; i++)
        {
            GameObject newCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            newCube.transform.position =
                transform.position + Random.insideUnitSphere * 0.5f;
            newCube.transform.localScale = transform.localScale / 2f;
            Renderer renderer = newCube.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Standard"));
            renderer.material.color = Random.ColorHSV();
            Rigidbody rigidbody = newCube.AddComponent<Rigidbody>();
            rigidbody.useGravity = true;
            CubeSplitter splitter = newCube.AddComponent<CubeSplitter>();
            splitter.minCubes = minCubes;
            splitter.maxCubes = maxCubes;
            splitter.explosionForce = explosionForce;
            splitter.explosionRadius = explosionRadius;
            splitter.upwardsModifier = upwardsModifier;
            splitter.splitChance = splitChance / 2f;
            rigidbody.AddExplosionForce(
                explosionForce,
                transform.position,
                explosionRadius,
                upwardsModifier
            );
        }
    }
}
