using UnityEngine;

public class FishingSpot : MonoBehaviour
{
    // Assign your Fishing_Manager GameObject to this in the Inspector
    public FishingMinigame fishingGame;
    private bool playerInRange = false;

    // This is in your FishingSpot.cs script

    private void Update()
    {
    // Check if the player is in range and presses the 'E' key
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
        Debug.Log("Starting fishing minigame!");
        
        // --- ADD THIS LINE ---
        // First, wake up the Fishing_Manager GameObject
        fishingGame.gameObject.SetActive(true);
        
        // Now, call the function to set up the game's state
        fishingGame.StartMinigame();
        }
    }

    // This function is called by Unity when another collider enters this trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object that entered is the Player
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered fishing range.");
            playerInRange = true;
            // Optionally, show a UI prompt like a floating "E" key here
        }
    }

    // This function is called when the other collider leaves this trigger
    // This is in your FishingSpot.cs script

    private void OnTriggerExit2D(Collider2D other)
    {
        // Check if the object that left is the Player
        if (other.CompareTag("Player"))
        {
        Debug.Log("Player left fishing range.");
        playerInRange = false;

        // --- ADD THIS LINE ---
        // Force the minigame to close if it's open
        fishingGame.ForcefullyEndMinigame();

        // Optionally, hide any UI prompt here
        }   
    }
}