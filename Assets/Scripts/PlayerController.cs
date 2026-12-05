using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerController : MonoBehaviour
{
    public float runSpeed = 7f;
    public float gravity = 4f;
    public float jumpForce = 10f; 
    public Transform groundCheck;
    public LayerMask groundLayer; 
    public GameManager gameManager;

    Rigidbody2D rb;
    bool isDead = false;
    bool upsideDown = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravity;
    }

    void Update()
    {
        if (isDead == true)
            return;

        Collider2D hit = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        bool grounded = false;
        if (hit != null)
        {
            grounded = true;
        }
        
        bool pressed = false;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) pressed = true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            pressed = true;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) {
            pressed = true; 
        }

        if (pressed == true && grounded == true)
        {
            // flip gravity
            rb.gravityScale = rb.gravityScale * -1;
            transform.localScale = new Vector3(1, transform.localScale.y * -1, 1); // flip the sprite
            upsideDown = !upsideDown;
            gameManager.PlayFlipSound();
        }

        
        if (transform.position.y < -7) {
            Die();
        }
        if (transform.position.y > 7) {
            Die();
        }
    }

    void FixedUpdate()
    {
        if (isDead == false)
        {
            rb.linearVelocity = new Vector2(runSpeed, rb.linearVelocity.y);
            
        }
    }

    void Die()
    {
        isDead = true;
        rb.linearVelocity = new Vector2(0, 0);
        Debug.Log("player died");
        gameManager.GameOver();
    }

   
    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead == false)
        {
            if (other.gameObject.tag == "Spike")
            {
                Die();
            }
            if (other.gameObject.tag == "Chaser")
            {
                Die();
            }

            if (other.gameObject.tag == "Coin") {
                gameManager.AddCoin();
                Destroy(other.gameObject);
            }

            if (other.gameObject.tag == "Gem")
            {
                gameManager.AddGem();
                Destroy(other.gameObject);
            }
        }

        
    }
}
