using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    // How much damage the player can take before it dies.
    [SerializeField] float hitPoints = 100f;
    [SerializeField] TextMeshProUGUI healthText;

    public void TakeDamage(float damage)
    {
        hitPoints -= damage;

       if(hitPoints <= 0)
    {
      GetComponent<DeathHandler>().ProcessDeath();
    }

    }
    private void Update()
    {
        DisplayHealth();
    }

    private void DisplayHealth()
    {
        int currentHealth = (int)hitPoints;

        healthText.text = hitPoints. ToString();
    }
}
