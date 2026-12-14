using UnityEngine;

public class EnemyScriptImproved : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private bool toTheRight;
    [SerializeField] private float distanciaDeteccion;
    [SerializeField] private LayerMask capaSuelo;
    private SpriteRenderer sr;

    [SerializeField] private Transform turnZone;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        toTheRight = false;
        sr = GetComponent<SpriteRenderer>();
        sr.flipX = false;
    }

    // Update is called once per frame
    void Update()
    {

        // Comprobar si existe suelo delante
        RaycastHit2D suelo = Physics2D.Raycast(
            turnZone.position,
            Vector2.down,
            distanciaDeteccion,
            capaSuelo
        );


        // Si no hay suelo, cambiamos de dirección
        if (suelo.collider == null)
        {
            toTheRight = !toTheRight;
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
            
        }
        
        
        if (toTheRight)
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
        }
        



        
    }

     private void OnDrawGizmosSelected()
    {
        if (turnZone == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            turnZone.position,
            turnZone.position + Vector3.down * distanciaDeteccion
        );
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Turn")
        {
            toTheRight = !toTheRight;
        }
    }
}
