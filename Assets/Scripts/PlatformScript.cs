using UnityEngine;

public class PlatformScript : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private bool toTheRight;

    [SerializeField] private float seconds;

    private float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        toTheRight = true;
        timer = 0;

    }

    // Update is called once per frame
    void Update()
    {

        timer += Time.deltaTime;

        if(timer > seconds)
        {
            timer = 0;
            toTheRight = !toTheRight;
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

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Turn")
        {
          
        }
    }
}
