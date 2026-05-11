using UnityEngine;
using TMPro;

public class ChildHit : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float stopX = 2f;
    public float fallY = -3f;

    public TextMeshProUGUI wrongText;
    public TextMeshProUGUI correctText;

    public GameObject resetButton;
    public GameObject btnLook;
    public GameObject btnRun;
    public GameObject instructionText;

    public AudioSource audioSource;
    public AudioClip successSound;
    public AudioClip crashSound;

    // CAR ENGINE AUDIO
    public AudioSource carLeftEngine;
    public AudioSource carRightEngine;

    bool moveX = false;
    bool fall = false;

    void Start()
    {
        if (wrongText != null)
            wrongText.gameObject.SetActive(false);

        if (correctText != null)
            correctText.gameObject.SetActive(false);

        if (resetButton != null)
            resetButton.SetActive(false);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // WRONG CHOICE → child runs
        if (moveX)
        {
            transform.position += Vector3.right * moveSpeed * Time.deltaTime;

            if (transform.position.x >= stopX)
            {
                moveX = false;
                fall = true;
            }
        }

        // child falls after crash
        if (fall)
        {
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;

            if (transform.position.y <= fallY)
            {
                fall = false;

                if (wrongText != null)
                    wrongText.gameObject.SetActive(true);

                if (resetButton != null)
                    resetButton.SetActive(true);

                // PLAY CRASH SOUND
                PlayCrashSound();
            }
        }
    }

    // CORRECT BUTTON
    public void ShowCorrect()
    {
        StopCarEngine();

        if (correctText != null)
            correctText.gameObject.SetActive(true);

        if (resetButton != null)
            resetButton.SetActive(true);

        if (btnLook != null) btnLook.SetActive(false);
        if (btnRun != null) btnRun.SetActive(false);
        if (instructionText != null) instructionText.SetActive(false);

        if (audioSource != null && successSound != null)
        {
            audioSource.clip = successSound;
            audioSource.Play();
        }
    }

    // WRONG BUTTON
    public void StartWrongCross()
    {
        StopCarEngine();

        moveX = true;

        if (btnLook != null) btnLook.SetActive(false);
        if (btnRun != null) btnRun.SetActive(false);
        if (instructionText != null) instructionText.SetActive(false);
    }

    void PlayCrashSound()
    {
        if (audioSource != null && crashSound != null)
        {
            audioSource.clip = crashSound;
            audioSource.Play();
        }
    }

    void StopCarEngine()
    {
        if (carLeftEngine != null)
            carLeftEngine.Stop();

        if (carRightEngine != null)
            carRightEngine.Stop();
    }
}