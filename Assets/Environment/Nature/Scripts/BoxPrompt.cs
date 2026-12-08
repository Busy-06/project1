using UnityEngine;

public class BoxPrompt : MonoBehaviour
{
    [Tooltip("Drag BoxPromptCanvas here")]
    public GameObject promptCanvas;

    private Transform playerCamera;

    void Start()
    {
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        if (Camera.main != null)
            playerCamera = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (promptCanvas != null && promptCanvas.activeSelf && playerCamera != null)
        {
            promptCanvas.transform.LookAt(
                promptCanvas.transform.position + playerCamera.rotation * Vector3.forward,
                playerCamera.rotation * Vector3.up
            );
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && promptCanvas != null)
        {
            promptCanvas.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && promptCanvas != null)
        {
            promptCanvas.SetActive(false);
        }
    }
}