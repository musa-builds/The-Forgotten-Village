
using UnityEngine;
using TMPro;

public class DoorInteraction : MonoBehaviour
{
    public Animator doorAnimator;
    public TextMeshProUGUI promptText;

    private bool isOpen = false;
    private bool playerNearby = false;

    private GameObject promptBackground;

    private void Start()
    {
        // Get the background panel containing the text
        promptBackground = promptText.transform.parent.gameObject;

        // Hide the entire prompt
        promptBackground.SetActive(false);

        // Make sure the door starts closed
        isOpen = false;

        doorAnimator.transform.localRotation =
            Quaternion.Euler(0f, 0f, 0f);

        doorAnimator.Play("DoorIdle", 0, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            UpdatePrompt();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            // Hide background and text together
            promptBackground.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (!isOpen)
            {
                doorAnimator.Play("DoorOpen", 0, 0f);

                // Play door opening sound
                if (GameAudioManager.Instance != null)
                {
                    GameAudioManager.Instance.PlaySound(
                        GameAudioManager.Instance.doorOpenSound
                    );
                }

                isOpen = true;
            }
            else
            {
                doorAnimator.Play("DoorClose", 0, 0f);

                // Play door closing sound
                if (GameAudioManager.Instance != null)
                {
                    GameAudioManager.Instance.PlaySound(
                        GameAudioManager.Instance.doorCloseSound
                    );
                }

                isOpen = false;
            }

            UpdatePrompt();
        }
    }

    private void UpdatePrompt()
    {
        if (isOpen)
        {
            promptText.text = "Press E to Close Door";
        }
        else
        {
            promptText.text = "Press E to Open Door";
        }

        // Show background and text together
        promptBackground.SetActive(true);
    }
}
