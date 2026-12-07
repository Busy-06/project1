
using UnityEngine;
using TMPro;

public class RangerStationInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private UpgradeMenuUI upgradeMenu;
    [SerializeField] private TMP_Text interactionText;

    [Header("Interaction Settings")]
    [SerializeField] private float interactionRadius = 5f;
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    private void Update()
    {
        if (upgradeMenu.IsOpen)
        {
            SetPrompt(false);

            if (Input.GetKeyDown(interactionKey))
                upgradeMenu.CloseMenu();

            return;
        }

        bool isNearby = Vector3.Distance(
            player.position,
            transform.position
        ) <= interactionRadius;

        bool canInteract = gameManager.IsPlaying && isNearby;

        SetPrompt(canInteract);

        if (canInteract && Input.GetKeyDown(interactionKey))
        {
            upgradeMenu.OpenMenu();
            SetPrompt(false);
        }
    }

    private void SetPrompt(bool visible)
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(visible);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            interactionRadius
        );
    }
}
