using UnityEngine;

public class CameraViewToggle : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public GameObject characterModel;

    [Header("Toggle Key")]
    public KeyCode toggleKey = KeyCode.V;

    [Header("Camera Offsets")]
    public Vector3 firstPersonOffset = new Vector3(0f, 1.6f, 0f);
    public Vector3 thirdPersonOffset = new Vector3(0.5f, 1.8f, -3.5f);
    public float thirdPersonPitch = 12f;
    public float switchSpeed = 10f;

    private bool isThirdPerson = false;

    void Start()
    {
        if (playerCamera != null)
            firstPersonOffset = playerCamera.localPosition;

        UpdateCharacterVisibility();
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            isThirdPerson = !isThirdPerson;
            UpdateCharacterVisibility();
        }

        if (playerCamera != null)
        {
            Vector3 targetPos = isThirdPerson ? thirdPersonOffset : firstPersonOffset;
            playerCamera.localPosition = Vector3.Lerp(playerCamera.localPosition, targetPos, Time.deltaTime * switchSpeed);

            if (isThirdPerson)
            {
                Quaternion targetRot = Quaternion.Euler(thirdPersonPitch, 0f, 0f);
                playerCamera.localRotation = Quaternion.Slerp(playerCamera.localRotation, targetRot, Time.deltaTime * switchSpeed);
            }
        }
    }

    private void UpdateCharacterVisibility()
    {
        if (characterModel != null)
            characterModel.SetActive(isThirdPerson);
    }
}