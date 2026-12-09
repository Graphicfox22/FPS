using StarterAssets;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    private void Start()
    {

        Time.timeScale = 1f;

        victoryScreenUI.SetActive(false);

        GetComponent<FirstPersonController>().enabled = true;

        GetComponent<StarterAssetsInputs>().cursorLocked = true;
    }

    public int itemsNeeded = 4;
    public GameObject victoryScreenUI; 
    private int itemsCollected = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key"))
        {
            itemsCollected++;
            Destroy(other.gameObject); 

            if (itemsCollected >= itemsNeeded)
            {
                TriggerWin();
            }
        }
    }

    private void TriggerWin()
    {
        Debug.Log("You Win!");

        if (victoryScreenUI != null)
        {
            victoryScreenUI.SetActive(true);

            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;

            Cursor.visible = true;

            GetComponent<FirstPersonController>().enabled = false;

            GetComponent<StarterAssetsInputs>().cursorLocked = false;

            GetComponent<Ammo>().enabled = false;
        }
    }
}