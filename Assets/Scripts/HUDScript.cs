using TMPro;
using UnityEngine;

public class HUDScript : MonoBehaviour
{
    [Header("HUD Text")]
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI ammoText;

    public void UpdateHP(int currentHp)
    {
        if (hpText != null)
        {
            hpText.text = currentHp.ToString();
        }
    }

    public void UpdateAmmo(int currentAmmo)
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmo.ToString();
        }
    }
}
