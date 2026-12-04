using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class CharacterMechanics : MonoBehaviour
{
    [Header("References")]
    [Tooltip("CharView")]
    public Transform playerCamera;

    [Header("Movement")]

    private float moveSpeed = 2f;
    
    // for when stopping it will slow down the player and not instantly stop
    private float movementDelay = 0f;

    private float fireRate = 2f;

    private float ammo = 10f;


    private void Awake()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    private void Movement()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            transform.position = new Vector3(0, 0, moveSpeed * Time.deltaTime);
            Debug.Log(transform.position);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            transform.position = new Vector3(0, 0, -moveSpeed * Time.deltaTime);
            Debug.Log(transform.position);
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            transform.position = new Vector3(-moveSpeed * Time.deltaTime, 0, 0);
            Debug.Log(transform.position);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            transform.position = new Vector3(moveSpeed * Time.deltaTime, 0, 0);
            Debug.Log(transform.position);
        }
    }   
}
