
using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public Text interactionText;

    public GameObject dialoguePanel;
    public Text dialogueText;

    public float interactionDistance = 3f;

    public MemoryPuzzle memoryPuzzle;

    private GameObject currentObject;
    private bool dialogueOpen = false;

    private bool guideConversation = false;
    private bool guideLockedMessage = false;

    private int guideDialogueIndex = 0;

    private string[] guideDialogue =
    {
        "Mysterious Guide:\n\n" +
        "Ah... you've finally awakened. " +
        "Search the nearby house. You may " +
        "find something that belongs to your past.",

        "So... your memories have finally returned.",

        "You were once part of this village. " +
        "Long ago, you were entrusted with something very important.",

        "The pendant you found is not an ordinary object. " +
        "It holds the memories of this village and the people who once lived here.",

        "But there is something you must understand...",

        "The village did not disappear by accident. " +
        "Something happened here, and you are the only one who can uncover the truth.",

        "Take the pendant. Follow the path beyond the old house. " +
        "Your final answers await you there."
    };

    void Start()
    {
        interactionText.gameObject.SetActive(false);
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (memoryPuzzle != null &&
            memoryPuzzle.IsPuzzleActive)
        {
            return;
        }

        if (dialogueOpen)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (guideConversation)
                {
                    ContinueGuideDialogue();
                }
                else
                {
                    CloseDialogue();
                }
            }

            return;
        }

        CheckForObjects();

        if (currentObject != null &&
            Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    void CheckForObjects()
    {
        currentObject = null;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(
            ray,
            out hit,
            interactionDistance))
        {
            if (hit.collider.CompareTag("Interactable"))
            {
                currentObject = hit.collider.gameObject;

                interactionText.text =
                    "Press E to interact with " +
                    currentObject.name;

                interactionText.gameObject.SetActive(true);

                return;
            }
        }

        interactionText.gameObject.SetActive(false);
    }

    void Interact()
    {
        if (currentObject.name == "MemoryTable_Top")
        {
            if (memoryPuzzle != null)
            {
                memoryPuzzle.StartPuzzle();
            }

            interactionText.gameObject.SetActive(false);
            return;
        }

        string objectName = currentObject.name;

        if (objectName == "MysteriousGuide")
        {
            StartGuideDialogue();
            return;
        }

        guideConversation = false;
        guideLockedMessage = false;

        if (objectName == "OldPhotograph")
        {
            dialogueText.text =
                "OLD PHOTOGRAPH\n\n" +
                "This photograph shows three people " +
                "standing in front of an old village house. " +
                "One of them looks strangely familiar. " +
                "Could that person be you?";
        }

        else if (objectName == "HandwrittenLetter")
        {
            dialogueText.text =
                "HANDWRITTEN LETTER\n\n" +
                "My dearest friend, I hope you remember " +
                "the promise we made before leaving " +
                "this village. I will wait for the day " +
                "we meet again.";
        }

        else if (objectName == "MysteriousPendant")
        {
            dialogueText.text =
                "MYSTERIOUS PENDANT\n\n" +
                "This pendant feels strangely familiar. " +
                "You remember someone giving it to you, " +
                "but their face remains unclear.";
        }

        else
        {
            dialogueText.text =
                "You discovered something interesting.";
        }

        dialoguePanel.SetActive(true);
        interactionText.gameObject.SetActive(false);

        dialogueOpen = true;
    }

    void StartGuideDialogue()
    {
        guideConversation = true;
        guideLockedMessage = false;
        guideDialogueIndex = 0;

        dialoguePanel.SetActive(true);
        interactionText.gameObject.SetActive(false);

        dialogueText.text =
            guideDialogue[guideDialogueIndex];

        dialogueOpen = true;
    }

    void ContinueGuideDialogue()
    {
        // If the player has already received the locked message,
        // the next E press closes the conversation.
        if (guideLockedMessage)
        {
            CloseDialogue();
            return;
        }

        // Check whether the memory puzzle has been completed.
        if (guideDialogueIndex == 0)
        {
            if (memoryPuzzle == null ||
                !memoryPuzzle.IsCompleted)
            {
                dialogueText.text =
                    "Mysterious Guide:\n\n" +
                    "Your memories are still incomplete. " +
                    "Search the village and uncover what has been hidden.";

                guideLockedMessage = true;
                return;
            }
        }

        guideDialogueIndex++;

        if (guideDialogueIndex < guideDialogue.Length)
        {
            dialogueText.text =
                guideDialogue[guideDialogueIndex];
        }
        else
        {
            CloseDialogue();
        }
    }

    void CloseDialogue()
    {
        dialoguePanel.SetActive(false);

        dialogueOpen = false;
        guideConversation = false;
        guideLockedMessage = false;

        guideDialogueIndex = 0;
    }
}
