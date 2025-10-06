using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculateEnergy : MonoBehaviour
{
    public static CalculateEnergy Instance;
    [SerializeField]
    float energy = 0;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void IncreaseEnergy(float e)
    {
        if(energy < 1)
        {
            energy = energy + e;
        }
    }
    public float GetEnergy()
    {
        return energy;
    }
    public void ResetEnergy()
    {
        energy = 0;
    }
    public void DecreaseEnergy(float e)
    {
        energy -= e;
        if (e < 0)
        {
            energy = 0;
        }
    }
}
