using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{

    [SerializeField] private Transform SpawnPoint;

    [SerializeField] private float moveForce;
    [SerializeField] private float jumpForce;

    [SerializeField] private bool isGrounded;

    [SerializeField] private float distanciaDeteccion;
    [SerializeField] private LayerMask capaSuelo;
    
    Rigidbody2D rb;
    PlayerInput playerInput;



    Vector2 movementInput;

    InputAction move;
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        move = playerInput.actions["Move"];
        Physics2D.queriesStartInColliders = false;
    }

    // Update is called once per frame
    void Update()
    {
        movementInput = move.ReadValue<Vector2>();

        // Comprobar si existe suelo delante
        RaycastHit2D suelo = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            distanciaDeteccion,
            capaSuelo
        );

        if(suelo.collider == null)
        {
            isGrounded = false;
        }
        else
        {
            isGrounded = true;
        }
    }

    void FixedUpdate()
    {
        rb.AddForce(Vector3.right * movementInput.x * moveForce);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;

        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
         if(collision.gameObject.tag == "Platform")
        {
            gameObject.transform.SetParent(collision.gameObject.transform);
        }
    }

     void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Platform")
        {
            gameObject.transform.SetParent(null);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Key")
        {
            collision.gameObject.transform.SetParent(gameObject.transform);

        }

         if(collision.gameObject.tag == "Reset" || collision.gameObject.tag == "Enemy")
        {
            transform.position = SpawnPoint.position;
            rb.linearVelocity = Vector3.zero;
        }

         if(collision.gameObject.tag == "Door")
        {
            if(gameObject.transform.childCount > 0)
            {
                Destroy(gameObject);
            }
        }

       

    }
         private void OnDrawGizmosSelected()
    {
        
        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            transform.position,
            transform.position + Vector3.down * distanciaDeteccion
        );
    }

}
