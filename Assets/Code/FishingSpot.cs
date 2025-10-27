using UnityEngine;
using TMPro;

public class FishingSpot : MonoBehaviour
{
    public FishingMinigame fishingGame;
    public TextMeshProUGUI fishPromptText;

    private bool playerInRange = false;

    private void Start()
    {
        if (fishPromptText != null)
        {
            fishPromptText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (fishPromptText != null)
            {
                fishPromptText.gameObject.SetActive(false);
            }
            
            fishingGame.gameObject.SetActive(true);
            fishingGame.StartMinigame();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (fishPromptText != null)
            {
                fishPromptText.gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (fishPromptText != null)
            {
                fishPromptText.gameObject.SetActive(false);
            }

            if (fishingGame != null)
            {
                fishingGame.ForcefullyEndMinigame();
            }
        }
    }
}
