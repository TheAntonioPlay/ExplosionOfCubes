using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private ExplodableObject _cubePrefab;

    [SerializeField] private int _minCount = 2;
    [SerializeField] private int _maxCount = 6;

    public List<Rigidbody> Spawn(ExplodableObject originalCube)
    {
        int count = Random.Range(_minCount, _maxCount + 1);

        List<Rigidbody> createdObjects = new List<Rigidbody>();

        for (int i = 0; i < count; i++)
        {
            Vector3 offset = Random.insideUnitSphere * 0.5f;

            ExplodableObject newCube = Instantiate(
                _cubePrefab,
                originalCube.transform.position + offset,
                Random.rotation
            );

            newCube.transform.localScale =
                originalCube.transform.localScale / 2f;

            float newChance = originalCube.SplitChance / 2f;

            newCube.Initialize(newChance);

            SetRandomColor(newCube);

            Rigidbody rigidbody = newCube.GetComponent<Rigidbody>();

            createdObjects.Add(rigidbody);
        }

        return createdObjects;
    }

    public void DestroyObject(ExplodableObject @object)
    {
        Destroy(@object.gameObject);
    }

    private void SetRandomColor(ExplodableObject cube)
    {
        Renderer renderer = cube.GetComponent<Renderer>();

        renderer.material.color = new Color(
            Random.value,
            Random.value,
            Random.value
        );
    }
}