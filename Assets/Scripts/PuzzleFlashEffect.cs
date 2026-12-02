
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PuzzleFlashEffect : MonoBehaviour
{
    public Image flashImage;

    public float flashDuration = 0.5f;
    public float flashAlpha = 0.5f;

    private Coroutine currentFlash;

    void Start()
    {
        if (flashImage != null)
        {
            Color color = flashImage.color;
            color.a = 0f;
            flashImage.color = color;
        }
    }

    public void Flash(Color flashColor)
    {
        Debug.Log("FLASH EFFECT CALLED!");

        if (flashImage == null)
        {
            Debug.LogError("Flash Image is NOT assigned!");
            return;
        }

        if (currentFlash != null)
        {
            StopCoroutine(currentFlash);
        }

        currentFlash = StartCoroutine(
            FlashRoutine(flashColor)
        );
    }

    IEnumerator FlashRoutine(Color flashColor)
    {
        // Show the flash
        flashColor.a = flashAlpha;
        flashImage.color = flashColor;

        float elapsed = 0f;

        // Gradually fade out
        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float alpha = Mathf.Lerp(
                flashAlpha,
                0f,
                elapsed / flashDuration
            );

            Color color = flashColor;
            color.a = alpha;

            flashImage.color = color;

            yield return null;
        }

        flashColor.a = 0f;
        flashImage.color = flashColor;

        currentFlash = null;
    }
}
