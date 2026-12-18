using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jumpPad : MonoBehaviour
{
    [SerializeField] public float jump_speed = 20f;

    [Header("JumpPad Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private bool IsJumpPad = true;

    private bool isAnimating = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.AddForce(Vector2.up * jump_speed, ForceMode2D.Impulse);
            }

            if (IsJumpPad && !isAnimating)
            {
                StartCoroutine(PlayJumpPadAnimation());
            }
        }
    }

    private IEnumerator PlayJumpPadAnimation()
    {
        isAnimating = true;

        animator.Play("JumpPadAnimation");

        yield return new WaitForSeconds(
            animator.GetCurrentAnimatorStateInfo(0).length
        );

        animator.Play("JumpPadIdle");

        isAnimating = false;
    }
}