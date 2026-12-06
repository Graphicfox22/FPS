using StarterAssets;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    private void Start()
    {
        victoryScreenUI.SetActive(false);

        GetComponent<FirstPersonController>().enabled = true;

        GetComponent<StarterAssetsInputs>().cursorLocked = true;
    }

    public int itemsNeeded = 4;
    public GameObject victoryScreenUI; // Optional: drag a UI panel here
    private int itemsCollected = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key"))
        {
            itemsCollected++;
            Destroy(other.gameObject); // Remove the collected item

            if (itemsCollected >= itemsNeeded)
            {
                TriggerWin();
            }
        }
    }

    private void TriggerWin()
    {
        Debug.Log("You Win!");

        // Option A: Show a UI Win Panel
        if (victoryScreenUI != null)
        {
            victoryScreenUI.SetActive(true);

            Time.timeScale = 1f;

            Cursor.lockState = CursorLockMode.None;

            Cursor.visible = true;

            GetComponent<FirstPersonController>().enabled = false;

            GetComponent<StarterAssetsInputs>().cursorLocked = false;
        }
    }
}