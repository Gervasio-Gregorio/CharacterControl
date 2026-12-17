using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelDoor : MonoBehaviour
{
    [Header("Closed Barrier (Sprite + SOLID BoxCollider)")]
    [SerializeField] private GameObject doorVisual;

    [Header("Door Behavior")]
    [SerializeField] private bool startsClosed = false;
    [SerializeField] private float closeDelay = 1.5f; // Closes 1.5s after entering
    [SerializeField] private EnemySpawner floorToStart;
    [SerializeField] private bool isWinDoor = false;
    [SerializeField] private string winSceneName = "WinScene";

    private bool triggered;
    private bool permanentlyLocked;

    private void Start()
    {
        if (doorVisual != null)
        {
            doorVisual.SetActive(startsClosed);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || permanentlyLocked || !IsPlayer(other)) return;

        triggered = true;

        if (isWinDoor)
        {
            permanentlyLocked = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(winSceneName);
            return;
        }

        StartCoroutine(CloseAfterDelayAndStart());
    }

    private bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<CharacterMechanics>() != null
            || other.CompareTag("Player")
            || (other.transform.root != null && other.transform.root.CompareTag("Player"));
    }

    private IEnumerator CloseAfterDelayAndStart()
    {
        if (closeDelay > 0f)
        {
            yield return new WaitForSeconds(closeDelay);
        }

        permanentlyLocked = true;

        if (doorVisual != null)
        {
            doorVisual.SetActive(true);
        }

        if (floorToStart != null)
        {
            floorToStart.StartFloor();
        }
    }

    public void OpenDoor()
    {
        if (!permanentlyLocked && doorVisual != null)
        {
            doorVisual.SetActive(false);
        }
    }
}