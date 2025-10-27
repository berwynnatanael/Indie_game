using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class FishingMinigame : MonoBehaviour
{
    [Header("Game Objects")]
    public GameObject mainGameUI;
    public GameObject resultPopup; 
    public TextMeshProUGUI resultText; 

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
    public float closeDelay = 2f; 

    private float fishDestination;
    private float fishTimer;
    public float fishMoveInterval = 1.0f;
    private float barPosition;
    private float fishPosition;


    public void StartMinigame()
    {
    //show the main fishing bar.
        mainGameUI.SetActive(true);
    
    //hide pop up
        resultPopup.SetActive(false);
    
    //reset
        progressBar.value = 0.2f;
        barPosition = 0;
        fishPosition = barBackground.rect.width / 2;
        SetNewFishDestination();
    }

    void Update()
    {
        //no game logic if popup is showing
        if (resultPopup.activeInHierarchy) return;

        MoveFish();
        MovePlayerBar();
        CheckCatch();
    }

    private void WinGame()
    {
        mainGameUI.SetActive(false); 
        resultPopup.SetActive(true);
        resultText.text = "You caught a fish!"; 
        
        Invoke("CloseMinigame", closeDelay);
    }

    private void LoseGame()
    {
        mainGameUI.SetActive(false);
        resultPopup.SetActive(true);
        resultText.text = "The fish got away...";

        Invoke("CloseMinigame", closeDelay);
    }

    private void CloseMinigame()
    {
        gameObject.SetActive(false);
    }
    
    public void ForcefullyEndMinigame()
    {
        CancelInvoke(); 
        gameObject.SetActive(false);
    }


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
