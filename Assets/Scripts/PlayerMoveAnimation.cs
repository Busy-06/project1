using UnityEngine;

public class PlayerMoveAnimation : MonoBehaviour
{
    public Animator characterAnimator;
    public float walkAnimSpeed = 1.0f;
    public float runAnimSpeed = 1.6f;

    void Start()
    {
        if (characterAnimator == null)
        {
            characterAnimator = GetComponentInChildren<Animator>(true);
        }
    }

    void Update()
    {
        if (characterAnimator == null) return;

        bool isMoving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f ||
                        Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
        bool isSprinting = Input.GetKey(KeyCode.LeftShift);

        float speedValue = !isMoving ? 0f : (isSprinting ? 9f : 5f);
        characterAnimator.SetFloat("Speed", speedValue);
        characterAnimator.speed = !isMoving ? 1f : (isSprinting ? runAnimSpeed : walkAnimSpeed);
    }
}