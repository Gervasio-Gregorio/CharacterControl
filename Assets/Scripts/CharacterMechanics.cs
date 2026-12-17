using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterMechanics : MonoBehaviour
{
    [SerializeField] private HUDScript hud;

    [Header("References")]
    [Tooltip("CharView")]
    public Transform playerCamera;
    public Camera mainCam;

    [Header("Pirate Animation")]
    [SerializeField] private Animator pirateAnimator;

    [Header("Shooting")]
    [SerializeField] private float shootRange = 15f;
    [SerializeField] private PistolController pistol;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float accelSpeed = 12f;
    [SerializeField] float stopSpeed = 8f;

    private Vector3 currentSpeed;

    [SerializeField] float mouseSensitivity = 0.05f;

    private float camPos = 0f;

    [SerializeField] float playerDmg = 1f;
    [SerializeField] int health = 100;
    [SerializeField] int maxHealth = 100;
    [SerializeField] int maxAmmo = 20;
    [SerializeField] int ammo = 20;

    [Header("Game Over")]
    [SerializeField] private int gameOverSceneIndex = 2;
    public int CurrentAmmo => ammo;
    

    [Header("UI")]
    public Slider slider;
    public TextMeshProUGUI hpText;

    public int CurrentHealth => health;
    public int MaxHealth => maxHealth;
    public bool IsFullHealth => health >= maxHealth;

    private void Awake()
    {
        if (hud == null) hud = FindAnyObjectByType<HUDScript>();
        if (pistol == null) pistol = GetComponentInChildren<PistolController>();
        if (pistol == null) pistol = FindAnyObjectByType<PistolController>();
    }

    void Start()
    {

        // the mouse wont wander off the screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        ammo = Mathf.Clamp(ammo, 0, maxAmmo);
        health = maxHealth;

        if (hud != null)
        {
            hud.UpdateHP(health);
            hud.UpdateAmmo(ammo);
        }

        ApplyShootRange();
    }

    void Update()
    {
        Movement();
        CameraMovement();


        // function for reloading
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Reload();
        }
    }

    public void ApplyShootRange()
    {
        // finds PistolController script and applies the shootRange value to it
        if (pistol == null) pistol = GetComponentInChildren<PistolController>();
        if (pistol == null) pistol = FindAnyObjectByType<PistolController>();
        if (pistol != null) pistol.range = shootRange;
    }

    private void Movement()
    {
        if (Keyboard.current == null) return;

        // self explanatory
        Vector3 moveDirection = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) moveDirection.z += 1f;
        if (Keyboard.current.sKey.isPressed) moveDirection.z -= 1f;
        if (Keyboard.current.aKey.isPressed) moveDirection.x -= 1f;
        if (Keyboard.current.dKey.isPressed) moveDirection.x += 1f;

        Vector3 targetSpeed = moveDirection.normalized * moveSpeed;
        float rate = moveDirection.sqrMagnitude > 0.01f ? accelSpeed : stopSpeed;
        currentSpeed = Vector3.Lerp(currentSpeed, targetSpeed, rate * Time.deltaTime);

        transform.position += transform.TransformDirection(currentSpeed) * Time.deltaTime;
    }

    private void CameraMovement()
    {
        // so the camera moves with the player
        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            float mouseX = mouseDelta.x * mouseSensitivity;
            transform.Rotate(Vector3.up * mouseX);

            float mouseY = mouseDelta.y * mouseSensitivity;
            camPos -= mouseY;
            camPos = Mathf.Clamp(camPos, -90f, 90f);
        }
    }

    public void PlayShootAnimation()
    {
        // ANIMATION DONT TOUCH!
        if (health <= 0 || pirateAnimator == null) return;
        pirateAnimator.SetTrigger("Initiate");
    }

    public void TakeDamage(int amount)
    {

        // for the hud and health bar, it makes sure health doesnt go below 0
        health = Mathf.Max(0, health - amount);
        if (hud != null) hud.UpdateHP(health);

        if (health <= 0)
        {
            if (pirateAnimator != null) pirateAnimator.SetBool("IsDead", true);
            Debug.Log("Player has died!");

            // Unlock cursor so the player can click buttons on the Game Over screen
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene(gameOverSceneIndex);
        }
        else
        {
            if (pirateAnimator != null) pirateAnimator.SetTrigger("Damage");
        }
    }

    public void Heal(int amount)
    {
        health = Mathf.Min(maxHealth, health + amount);
        if (hud != null) hud.UpdateHP(health);
    }

    public bool UseAmmo(int amount = 1)
    {
        // makes sure ammo doesnt go below 0 and the player doesnt shoot if its 0
        if (ammo < amount) return false;

        ammo = Mathf.Max(0, ammo - amount);
        if (hud != null) hud.UpdateAmmo(ammo);

        return true;
    }

    public void Reload()
    {
        if (health <= 0 || ammo >= maxAmmo) return;

        ammo = maxAmmo;
        if (hud != null)
        {
            hud.UpdateAmmo(ammo);
        }
    }
}