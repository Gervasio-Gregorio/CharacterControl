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

    [Header("Movement")]

    private float moveSpeed = 5f;

    // for when stopping it will slow down the player and not instantly stop
    //private float movementDelay = 0f;

    private float currentVelocity;

    [SerializeField] float stopSpeed = 5f;

    private Vector3 currentSpeed;

    [SerializeField] float mouseSensitivity = 0.05f;

    private float camPos = 0f;

    [SerializeField] float playerDmg = 1f;
    [SerializeField] int health = 100;
    [SerializeField] int maxHealt = 100;
    [SerializeField] int ammo = 30;


    [Header("UI")]

    public Slider slider;

    public TextMeshProUGUI hpText;

    public int CurrentHealth => health;
    public int MaxHealth => maxHealt;
    public bool IsFullHealth => health >= maxHealt;

    private void Awake()
    {
        if (hud == null)
        {
            hud = FindAnyObjectByType<HUDScript>();
        }
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //SetMaxHP();
        health = maxHealt;
        if (hud != null)
        {
            hud.UpdateHP(health);
            hud.UpdateAmmo(ammo);
        }

    }


    void Update()
    {
        Movement();
        CameraMovement();
    }

    private void Movement()
    {

        // sets position of player immediately
        Vector3 moveDirection = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            moveDirection.z += 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            moveDirection.z -= 1f;
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            moveDirection.x -= 1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            moveDirection.x += 1f;
        }

        Vector3 targetSpeed = moveDirection.normalized * moveSpeed;

        currentSpeed = Vector3.Lerp(currentSpeed, targetSpeed, stopSpeed * Time.deltaTime);

        transform.position += transform.TransformDirection(currentSpeed) * Time.deltaTime;
    }

    private void CameraMovement()
    {
        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            // doesnt look up in the Y axis
            float mouseX = mouseDelta.x * mouseSensitivity;
            transform.Rotate(Vector3.up * mouseX);

            float mouseY = mouseDelta.y * mouseSensitivity;
            camPos -= mouseY;

            camPos = Mathf.Clamp(camPos, -90f, 90f);

        }
    }

    public void TakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        if (hud != null)
        {
            hud.UpdateHP(health);
        }
        if (health <= 0)
        {
            Debug.Log("Player has died! ");
        }
    }

    public void Heal(int amount)
    {
        health = Mathf.Min(maxHealt, health + amount);
        if (hud != null)
        {
            hud.UpdateHP(health);
        }
    }

    public void UseAmmo(int amount = 1)
    {
        ammo = Mathf.Max(0, ammo - amount);
        if (hud != null)
        {
            hud.UpdateAmmo(ammo);
        }
    }
    /*public void SetMaxHP()
    {
        slider.maxValue = playerHp;
        slider.value = playerHp;
        hpText.text = playerHp.ToString();
    }
    public void TakePlrDamage(float dmg)
    {
        playerHp -= dmg;
        playerHp = Mathf.Clamp(playerHp, 0f, slider.maxValue);

        slider.value = playerHp;
        hpText.text = playerHp.ToString();

        if (playerHp <= 0)
        {
            Debug.Log("PLAYER HAS DIED!");
        }
    }*/
}