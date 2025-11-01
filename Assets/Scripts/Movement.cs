using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Movement : MonoBehaviour
{
    #region Editor Variables
    [SerializeField]
    [Tooltip("Animator Editor Varialbe")]
    public Animator animator;

    [SerializeField]
    [Tooltip("Rigid Body for the Character")]
    public Rigidbody2D rb;

    [SerializeField]
    [Tooltip("Renderer for the sprite (character) making sure that it is animated with the movements")]
    public SpriteRenderer sr;

    #endregion
    #region Private Variables
    public bool isGrounded;
    #endregion

    // Update is called once per frame
    void Update()
    {
        
        float move = Input.GetAxis("Horizontal");
        if (Input.GetButtonDown("Jump") & isGrounded)
        {
            animator.SetTrigger("Jump");
            rb.AddForce(new Vector2(0, 5), ForceMode2D.Impulse);
        }
        if (move != 0)
        {
            animator.SetFloat("Speed", 1);
            if (move > 0)
            {
                transform.position = new Vector2(transform.position.x + 5 * Time.deltaTime, transform.position.y);
                sr.flipX = false;
            } else
            {
                transform.position = new Vector2(transform.position.x - 5 * Time.deltaTime, transform.position.y);
                sr.flipX = true;
            }
        } else
        {
            animator.SetFloat("Speed", 0);
        }

        
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) { isGrounded = false; }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) { isGrounded = true; }
    }
}
