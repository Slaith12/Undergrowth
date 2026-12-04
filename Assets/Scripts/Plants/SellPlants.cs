using System;
using System.Collections.Generic;
using UnityEngine;

public class SellPlants : MonoBehaviour
{
    private HashSet<Collider> overlappingColliders;

    private void Awake()
    {
        overlappingColliders = new();
    }

    public bool IsOnMat(GameObject other)
    {
        Collider collider = other.GetComponent<Collider>();
        return collider != null && IsOnMat(collider);
    }

    public bool IsOnMat(Collider other)
    {
        return overlappingColliders.Contains(other);
    }

    private void OnTriggerEnter(Collider other)
    {
        overlappingColliders.Add(other);
    }

    private void OnTriggerExit(Collider other)
    {
        overlappingColliders.Remove(other);
    }
}
