using UnityEngine;
using TMPro; // Add this to use TextMeshPro

public class FishingSpot : MonoBehaviour
{
    public FishingMinigame fishingGame;
    public TextMeshProUGUI fishPromptText; // Reference to the text prompt

    private bool playerInRange = false;

    private void Start()
    {
        // Ensure the prompt is hidden when the game starts
        if (fishPromptText != null)
        {
            fishPromptText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        // When the player is in range and presses 'E'
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // Hide the prompt before starting the game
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
            // Show the prompt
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
            // Hide the prompt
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