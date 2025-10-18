using UnityEngine;
using UnityEngine.UI;
using TMPro; // Add this line to use TextMeshPro

public class FishingMinigame : MonoBehaviour
{
    [Header("Game Objects")]
    public GameObject mainGameUI; // Parent of the fishing bars
    public GameObject resultPopup; // The popup panel
    public TextMeshProUGUI resultText; // The text on the popup

    [Header("Game Elements")]
    public Slider progressBar;
    public RectTransform fishIcon;
    public RectTransform catchZone;
    public RectTransform barBackground;

    [Header("Game Settings")]
    public float playerBarSpeed = 300f;
    public float fishSpeed = 150f;
    [Range(0, 1)] public float progressRate = 0.1f;
    [Range(0, 1)] public float progressDecayRate = 0.05f;
    public float closeDelay = 2f; // How long the popup stays on screen

    // --- Private variables ---
    private float fishDestination;
    private float fishTimer;
    public float fishMoveInterval = 1.0f;
    private float barPosition;
    private float fishPosition;

// In FishingMinigame.cs

    public void StartMinigame()
    {
    // --- THIS IS THE CRUCIAL PART ---
    // 1. Explicitly show the main fishing bar.
        mainGameUI.SetActive(true);
    
    // 2. Explicitly hide the result popup, just in case.
        resultPopup.SetActive(false);
    
    // 3. Reset all the game variables.
        progressBar.value = 0.2f;
        barPosition = 0;
        fishPosition = barBackground.rect.width / 2;
        SetNewFishDestination();
    }

    void Update()
    {
        // Don't run game logic if the popup is showing
        if (resultPopup.activeInHierarchy) return;

        MoveFish();
        MovePlayerBar();
        CheckCatch();
    }

    private void WinGame()
    {
        mainGameUI.SetActive(false); // Hide the fishing bar
        resultPopup.SetActive(true); // Show the popup
        resultText.text = "You caught a fish!"; // Set win message
        
        // Close the entire minigame after a delay
        Invoke("CloseMinigame", closeDelay);
    }

    private void LoseGame()
    {
        mainGameUI.SetActive(false); // Hide the fishing bar
        resultPopup.SetActive(true); // Show the popup
        resultText.text = "The fish got away..."; // Set lose message

        // Close the entire minigame after a delay
        Invoke("CloseMinigame", closeDelay);
    }

    // This function fully closes the minigame window
    private void CloseMinigame()
    {
        gameObject.SetActive(false);
    }
    
    public void ForcefullyEndMinigame()
    {
        // Cancel any pending Invoke calls to prevent errors
        CancelInvoke(); 
        gameObject.SetActive(false);
    }

    // --- The rest of the functions stay the same ---

    private void MovePlayerBar()
    {
        if (Input.GetKey(KeyCode.Space)) barPosition += playerBarSpeed * Time.deltaTime;
        else barPosition -= playerBarSpeed * Time.deltaTime;

        float barWidth = barBackground.rect.width;
        barPosition = Mathf.Clamp(barPosition, 0, barWidth);
        float catchZoneWidth = catchZone.rect.width;
        catchZone.anchoredPosition = new Vector2(barPosition - (barWidth / 2) + (catchZoneWidth / 2), 0);
    }

    private void CheckCatch()
    {
        float catchZoneLeft = barPosition;
        float catchZoneRight = barPosition + catchZone.rect.width;
        if (fishPosition >= catchZoneLeft && fishPosition <= catchZoneRight)
        {
            progressBar.value += progressRate * Time.deltaTime;
            if (progressBar.value >= 1) WinGame();
        }
        else
        {
            progressBar.value -= progressDecayRate * Time.deltaTime;
            if (progressBar.value <= 0) LoseGame();
        }
    }

    private void MoveFish()
    {
        fishTimer -= Time.deltaTime;
        if (fishTimer < 0)
        {
            fishTimer = Random.Range(0.5f, fishMoveInterval);
            SetNewFishDestination();
        }
        fishPosition = Mathf.MoveTowards(fishPosition, fishDestination, fishSpeed * Time.deltaTime);
        fishIcon.anchoredPosition = new Vector2(fishPosition - (barBackground.rect.width / 2), 0);
    }

    private void SetNewFishDestination()
    {
        fishDestination = Random.Range(0, barBackground.rect.width);
    }
}