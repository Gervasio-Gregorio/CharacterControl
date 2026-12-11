using UnityEngine;
using UnityEngine.InputSystem;

public class PistolController : MonoBehaviour
{
    public Camera cam;
    public int damage = 1;
    public float range = 300f;
    public float fireRate = 0.7f;
    private float fireTimer;

    void Start()
    {
        if (cam == null) cam = Camera.main;
        fireTimer = fireRate;
    }

    void Update()
    {
        fireTimer += Time.deltaTime;

        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.isPressed && fireTimer >= fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }
    }

    void Shoot()
    {
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        
        RaycastHit[] hits = Physics.RaycastAll(ray, range, ~0, QueryTriggerInteraction.Collide);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit h in hits)
        {
            if (h.collider.GetComponentInParent<EnemyBullet>() != null) continue;
            if (h.collider.GetComponentInParent<PistolController>() != null) continue;
            if (h.collider.GetComponentInParent<CharacterMechanics>() != null) continue;

            h.collider.SendMessageUpwards("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            break;
        }
    }
}
    /*public int damage = 1;
    public float range = 300f;

    void Update()
    {
        Shoot();
    }

    private void Shoot()
    {

        if (Mouse.current == null) return;

        /* Physics.Raycast shoots an invisible line (a "ray") and checks if it touches any collider.
        transform.position -> START of the ray: the position of the object this script is on (the pistol).
        out RaycastHit hit -> creates the variable "hit", which Unity fills with info about what was hit only valid if Raycast returns true. */

        /*if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, range))
            {
                Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage();
                }
            }
        }
    }
}
*/
