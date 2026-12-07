using UnityEngine;
using UnityEngine.InputSystem;

public class PistolController : MonoBehaviour
{
    public int damage = 1;
    public float range = 300f;

    void Update()
    {
        // leftButton.wasPressedThisFrame -> true only on the first frame of the click, so one click = one shot.
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }

        void Shoot()
        {   
            /* Physics.Raycast shoots an invisible line (a "ray") and checks if it touches any collider.
            transform.position -> START of the ray: the position of the object this script is on (the pistol).
            out RaycastHit hit -> creates the variable "hit", which Unity fills with info about what was hit only valid if Raycast returns true. */
        
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit,range))
            {
                Enemy enemy = hit.collider.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }
    }
}
