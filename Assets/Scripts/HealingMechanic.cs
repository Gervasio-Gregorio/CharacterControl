using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HealingMechanic : MonoBehaviour
{
    [Header("Tunable Values")]
    [SerializeField] private float healSpeed = 15f;         
    [SerializeField] private float rumDrainSpeed = 15f;     
    [SerializeField] private float maxRum = 50f;
    [SerializeField] private float currentRum = 0f;

    [Header("UI References")]
    [SerializeField] private CharacterMechanics player;
    [SerializeField] private Image rumImage;                
    [SerializeField] private TextMeshProUGUI rumAmountText; 
    [SerializeField] private TextMeshProUGUI popupText;     
    [SerializeField] private float popupDuration = 1.5f;

    private float healBuffer;
    private float popupTimer;
    private bool blockedPopupShown;

    private void Awake()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<CharacterMechanics>();
        }
    }

    private void Start()
    {
        currentRum = 0f;

        if (popupText != null)
        {
            popupText.gameObject.SetActive(false);
        }

        RefreshRumUI();
    }

    private void Update()
    {
        HandlePopupTimer();

        if (Mouse.current == null || player == null) return;

        bool holdingRMB = Mouse.current.rightButton.isPressed;
        bool pressedRMB = Mouse.current.rightButton.wasPressedThisFrame;

        if (pressedRMB)
        {
            blockedPopupShown = false;
        }

        if (holdingRMB)
        {
            TryHeal(pressedRMB);
        }
    }

    private void TryHeal(bool firstFrame)
    {
        if (currentRum <= 0f)
        {
            currentRum = 0f;
            RefreshRumUI();
            if (firstFrame || !blockedPopupShown)
            {
                ShowPopup("out of rum!");
                blockedPopupShown = true;
            }
            return;
        }

        if (player.IsFullHealth)
        {
            if (firstFrame || !blockedPopupShown)
            {
                ShowPopup("health is already full!");
                blockedPopupShown = true;
            }
            return;
        }

        currentRum = Mathf.Max(0f, currentRum - rumDrainSpeed * Time.deltaTime);
        RefreshRumUI();

        if (currentRum <= 0f)
        {
            ShowPopup("out of rum!");
            blockedPopupShown = true;
            return;
        }

        healBuffer += healSpeed * Time.deltaTime;
        int wholeHeal = Mathf.FloorToInt(healBuffer);
        if (wholeHeal > 0)
        {
            healBuffer -= wholeHeal;
            player.Heal(wholeHeal);
        }
    }

    public void AddRum(float amount)
    {
        currentRum = Mathf.Clamp(currentRum + amount, 0f, maxRum);
        RefreshRumUI();
    }

    private void RefreshRumUI()
    {
        int roundedRum = Mathf.RoundToInt(currentRum);

        if (rumAmountText != null)
        {
            rumAmountText.text = roundedRum.ToString();
        }

        if (rumImage != null)
        {
            Color c = rumImage.color;
            c.a = roundedRum > 0 ? 1f : 0.5f;
            rumImage.color = c;
        }
    }

    private void ShowPopup(string message)
    {
        Debug.Log(message);
        if (popupText != null)
        {
            popupText.text = message;
            popupText.gameObject.SetActive(true);
            popupTimer = popupDuration;
        }
    }

    private void HandlePopupTimer()
    {
        if (popupText != null && popupText.gameObject.activeSelf)
        {
            popupTimer -= Time.deltaTime;
            if (popupTimer <= 0f)
            {
                popupText.gameObject.SetActive(false);
            }
        }
    }
}