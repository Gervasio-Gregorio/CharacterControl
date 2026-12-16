using UnityEngine;

public class RumCollectible : MonoBehaviour
{
    [SerializeField] private float rumAmount = 50f;

    private void OnTriggerEnter(Collider other)
    {
        HealingMechanic healing = other.GetComponentInParent<HealingMechanic>();
        if (healing != null)
        {
            healing.AddRum(rumAmount);
            Destroy(gameObject);
        }
    }
}