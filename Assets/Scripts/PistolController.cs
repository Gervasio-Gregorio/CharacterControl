using UnityEngine;
using UnityEngine.InputSystem;

public class PistolController : MonoBehaviour
{
    public Camera cam;
    public int damage = 1;
    public float range = 15f;
    public float fireRate = 0.5f;
    private float fireTimer;

    private CharacterMechanics playerMechanics;

    public LayerMask hitMask = -1;

    [Header("Gun Animation")]
    [SerializeField] private Animator gunAnimator;
    [SerializeField] private string shootStateName = "Shooting";


    void Start()
    {

        fireTimer = fireRate;

        // FOR ANIMATION DO NOT TOUCH!
        if (gunAnimator == null)
        {
            gunAnimator = GetComponentInChildren<Animator>();
        }

        if (gunAnimator == null)
        {
            GameObject gunObj = GameObject.Find("Gun");
            if (gunObj != null)
            {
                gunAnimator = gunObj.GetComponent<Animator>();
            }
        }

        // finds the CharacterMechanics Script parent
        playerMechanics = GetComponentInParent<CharacterMechanics>();

        if (playerMechanics == null)
        {
            playerMechanics = FindAnyObjectByType<CharacterMechanics>();
        }
    }

    void Update()
    {


        fireTimer += Time.deltaTime;

        // reloads weapon self explanatory
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame && playerMechanics != null)
        {
            playerMechanics.Reload();
        }

        if (Mouse.current == null) return;

        // shooting yay
        if (Mouse.current.leftButton.isPressed && fireTimer >= fireRate)
        {
            if (playerMechanics == null)
            {
                playerMechanics = FindAnyObjectByType<CharacterMechanics>();
            }

            // if player has ammo it allows it to shoot
            if (playerMechanics != null && !playerMechanics.UseAmmo(1))
            {
                fireTimer = 0f;
                return;
            }

            Shoot();
            fireTimer = 0f;
        }
    }

    void Shoot()
    {
        PlayShootAnimation();

        CharacterMechanics playerMechanics = GetComponentInParent<CharacterMechanics>();
        if (playerMechanics == null)
        {
            playerMechanics = FindAnyObjectByType<CharacterMechanics>();
        }
        if (playerMechanics != null)
        {
            playerMechanics.PlayShootAnimation();
        }

        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range, hitMask))
        {
            // checks if bullet hit an enemy and it does damage to the enemy
            StillEnemy stillEnemy = hit.collider.GetComponentInParent<StillEnemy>();
            if (stillEnemy != null)
            {
                stillEnemy.TakeDamage(damage);
                return;
            }

            TankEnemy tankEnemy = hit.collider.GetComponentInParent<TankEnemy>();
            if (tankEnemy != null)
            {
                tankEnemy.TakeDamage(damage);
                return;
            }

            FastEnemy fastEnemy = hit.collider.GetComponentInParent<FastEnemy>();
            if (fastEnemy != null)
            {
                fastEnemy.TakeDamage(damage);
                return;
            }
        }
    }

    private void PlayShootAnimation()
    {
        // ANIMATION DONT TOUCH!
        if (gunAnimator == null)
        {
            return;
        }

        if (!gunAnimator.isActiveAndEnabled || gunAnimator.runtimeAnimatorController == null)
        {
            return;
        }

        gunAnimator.Play(shootStateName, 0, 0f);
    }
}