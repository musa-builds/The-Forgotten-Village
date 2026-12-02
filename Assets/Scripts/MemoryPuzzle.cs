
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MemoryPuzzle : MonoBehaviour
{
    
    public GameObject puzzlePanel;
    public Text feedbackText;
    public GameObject flashbackPanel;

    [Header("Memory Glow")]
    public Light memoryGlow;

    public float glowIntensity = 1.5f;
    public float pulseSpeed = 2f;

    [Header("Screen Flash")]
    public PuzzleFlashEffect flashEffect;

    [Header("Flashback Fade Settings")]
    public CanvasGroup flashbackCanvasGroup;
    public float fadeDuration = 2f;
    
    [Header("Typewriter Effect")]
    public Text flashbackText;
    public float typingSpeed = 0.04f;

    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private string fullFlashbackText;

    [Header("Timer Settings")]
    public Text timerText;
    public float timeLimit = 60f;

    private bool puzzleSolved = false;
    private bool flashbackOpen = false;

    private int currentStep = 0;

    private float timeRemaining;

    // Correct order: 2, 3, 1
    private int[] correctOrder = { 2, 3, 1 };

    public bool IsPuzzleActive { get; private set; }

    void PlayGameSound(string soundName)
    {
        if (GameAudioManager.Instance != null)
        {
            AudioClip clip = GameAudioManager.Instance.GetSound(soundName);
            GameAudioManager.Instance.PlaySound(clip);
        }
    }

    void UpdateMemoryGlow()
    {
        if (memoryGlow != null && puzzleSolved)
        {
            float pulse = Mathf.Sin(Time.time * pulseSpeed);

            memoryGlow.intensity =
                glowIntensity + pulse * 0.2f;
        }
    }

    // Other scripts can check whether the puzzle is completed.
    public bool IsCompleted
    {
        get { return puzzleSolved; }
    }

    public void StartPuzzle()
    {

        // Do not restart an already completed puzzle.
        if (puzzleSolved)
        {
            Debug.Log("This memory has already been recovered.");
            return;
        }

        PlayGameSound("PuzzleOpen");

        if (memoryGlow != null)
        {
            memoryGlow.enabled = false;
        }

        flashbackOpen = false;
        puzzlePanel.SetActive(true);

        currentStep = 0;
        timeRemaining = timeLimit;

        IsPuzzleActive = true;

        feedbackText.text =
            "Select the first event using 1, 2 or 3.";
        
        feedbackText.color = Color.yellow;

        UpdateTimerDisplay();
    }

    void Update()
    {

        UpdateMemoryGlow();
        
        if (flashbackOpen)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (isTyping)
                {
                    // Display the entire story immediately
                    if (typingCoroutine != null)
                    {
                        StopCoroutine(typingCoroutine);
                        typingCoroutine = null;
                    }

                    flashbackText.text = fullFlashbackText;
                    isTyping = false;
                }
                else
                {
                    // Close flashback after reading
                    CloseFlashback();
                }
            }

            return;
        }

        if (!IsPuzzleActive)
            return;

        // Countdown timer
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = timeLimit;
            currentStep = 0;

            feedbackText.text =
                "TIME'S UP! Try again from the beginning.";

            feedbackText.color = new Color(1f, 0.65f, 0f);

            Debug.Log("Time expired! Memory sequence reset.");

            UpdateTimerDisplay();
            return;
        }

        UpdateTimerDisplay();

        // Player answers
        if (Input.GetKeyDown(KeyCode.Alpha1))
            CheckAnswer(1);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            CheckAnswer(2);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            CheckAnswer(3);

        if (Input.GetKeyDown(KeyCode.Escape))
            ClosePuzzle();
    }

    
    void CheckAnswer(int selectedNumber)
    {
        if (puzzleSolved)
            return;

        if (selectedNumber == correctOrder[currentStep])
        {
            currentStep++;

            if (currentStep < correctOrder.Length)
            {
                PlayGameSound("Correct");
            }

            if (currentStep == correctOrder.Length)
            {
                PlayGameSound("Complete");

                puzzleSolved = true;
                IsPuzzleActive = false;

                feedbackText.text =
                    "CORRECT! MEMORY RECOVERED!\n\n" +
                    "You have remembered your past.";

                feedbackText.color = Color.green;

                Debug.Log("Memory puzzle completed!");

                // Gold flash when the memory is recovered
                if (flashEffect != null)
                {
                    flashEffect.Flash(new Color(1f, 0.75f, 0.1f));
                }

                if (memoryGlow != null)
                {
                    memoryGlow.enabled = true;
                    memoryGlow.intensity = glowIntensity;
                }

                puzzlePanel.SetActive(false);

                flashbackPanel.SetActive(true);
                flashbackOpen = true;

                PlayGameSound("Flashback");

                StartCoroutine(FadeInFlashback());
            }
            else
            {

                feedbackText.text =
                    "CORRECT! Keep going.\n\n" +
                    "You are remembering something...";

                feedbackText.color = Color.green;

                // Green flash for a correct answer
                if (flashEffect != null)
                {
                    flashEffect.Flash(Color.green);
                }
            }
        }
        else
        {

            PlayGameSound("Incorrect");

            if (flashEffect != null)
            {
                flashEffect.Flash(Color.red);
            }

            currentStep = 0;

            feedbackText.text =
                "INCORRECT! Try again.\n\n" +
                "That is not the correct order. " +
                "Start from the beginning.";

            feedbackText.color = Color.red;

            Debug.Log("Incorrect sequence!");
        }
    }


    void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(timeRemaining);

            timerText.text =
                "Time: " + seconds;
        }
    }

    IEnumerator FadeInFlashback()
    {
        flashbackCanvasGroup.alpha = 0f;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            flashbackCanvasGroup.alpha =
                Mathf.Lerp(0f, 1f, elapsed / fadeDuration);

            yield return null;
        }

        flashbackCanvasGroup.alpha = 1f;

        // Start the typewriter effect after fading in
        typingCoroutine = StartCoroutine(TypeFlashbackText());
    }

    IEnumerator TypeFlashbackText()
    {
        if (flashbackText == null)
        {
            Debug.LogError("Flashback Text is not assigned!");
            yield break;
        }

        // Remember the original story
        fullFlashbackText = flashbackText.text;

        // Clear the text before displaying it
        flashbackText.text = "";

        isTyping = true;

        // Display one character at a time
        foreach (char letter in fullFlashbackText)
        {
            flashbackText.text += letter;

            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;

        Debug.Log("Flashback story finished displaying.");
    }

    void CloseFlashback()
    {
        flashbackPanel.SetActive(false);
        flashbackOpen = false;
    }

    void ClosePuzzle()
    {
        puzzlePanel.SetActive(false);
        IsPuzzleActive = false;
    }
}
