using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
	
	[SerializeField] private float movementForce;
	[SerializeField] private float jumpForce;
	
	Rigidbody2D rb;
	
	PlayerInput playerInput;
	
	InputAction movement;
	
	SpriteRenderer sr;
	
	Animator ac;
	
	Vector2 move;
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		rb = GetComponent<Rigidbody2D>();
		playerInput = GetComponent<PlayerInput>();
        movement = playerInput.actions["Move"];
		ac = GetComponent<Animator>();
		sr = GetComponent<SpriteRenderer>();

	}

    // Update is called once per frame
    void Update()
    {
        move = movement.ReadValue<Vector2>();
		
		sr.flipX = move.x >= 0f? false: true;

		ac.SetBool("IsMoving", Mathf.Abs(move.x) > 0f);
		
    }
	
	void FixedUpdate(){
		
		//rb.AddForce(...);
		rb.linearVelocityX = move.x * movementForce;
	
	}
	
	public void OnJump(InputAction.CallbackContext callbackcontext){
		
		if(callbackcontext.performed){
			ac.SetBool("IsGrounded", false);
			rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
		}
		
	}
	
	private void OnCollisionEnter2D(Collision2D collision){
		
		
		ac.SetBool("IsGrounded", true);
		
		if(collision.gameObject.tag == "Platform"){
			// He colisionado con una platafoma
			transform.SetParent(collision.gameObject.transform);
			
		}
		
		
	}
	
	private void OnCollisionExit2D(Collision2D collision){
		
		if(collision.gameObject.tag == "Platform"){
			// He colisionado con una platafoma
			transform.SetParent(null);
			
		}
		
		
	}
}
