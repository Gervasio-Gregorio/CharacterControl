using UnityEngine;

public class RumCollectible : MonoBehaviour
{
    public Transform player;
    [SerializeField] private float rumAmount = 50f;


    private void Start()
    {
        if (player == null)
        {
            CharacterMechanics mechanics = FindAnyObjectByType<CharacterMechanics>();
            if (mechanics != null)
            {
                player = mechanics.transform;
            }
            else if (Camera.main != null)
            {
                player = Camera.main.transform;
            }
        }
    }

    private void Update()
    {
        if (player != null)
        {
            FacePlayer();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        HealingMechanic healing = other.GetComponentInParent<HealingMechanic>();
        if (healing != null)
        {
            healing.AddRum(rumAmount);
            Destroy(gameObject);
        }
    }

    private void FacePlayer()
    {
        // will always look at the player in the y axis
        Vector3 lookTarget = new Vector3(player.position.x, transform.position.y, player.position.z);
        if ((lookTarget - transform.position).sqrMagnitude > 0.0001f)
        {
            transform.LookAt(lookTarget);
        }
    }
}