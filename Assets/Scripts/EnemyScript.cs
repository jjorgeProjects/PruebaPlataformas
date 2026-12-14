using UnityEngine;

public class EnemyScript : MonoBehaviour
{
	
	[SerializeField] private float speed;
	
	[SerializeField] private Transform detector;
	
	[SerializeField] private float detectionDistance;	
	
	[SerializeField] private int direction;	
	
	[SerializeField] private LayerMask groundLayer;
	
	SpriteRenderer sr;

	
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		sr = GetComponent<SpriteRenderer>();
		sr.flipX = true;
        direction = 1;
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit2D ground = Physics2D.Raycast(
			detector.position,
			Vector2.down,
			detectionDistance,
			groundLayer);
		
		if(ground.collider == null){
			//Ya no detecta el suelo, gira
			
			direction *= -1;
			transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
		}
		
		transform.position += Vector3.right * direction * speed * Time.deltaTime;
    }
	
	public void OnDrawGizmosSelected(){
		
		Gizmos.color = Color.red;
		
		Gizmos.DrawLine(
			detector.position,
			detector.position + Vector3.down * detectionDistance);
	}
		
}

