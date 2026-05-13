using UnityEngine;

public class ExplodableObject : MonoBehaviour
{
    [SerializeField] private float _splitChance = 1f;

    public float SplitChance => _splitChance;

    public void Initialize(float chance)
    {
        _splitChance = chance;
    }
}
