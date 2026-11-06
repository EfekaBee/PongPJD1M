using UnityEngine;

public class BallLogic : MonoBehaviour
{
    public float speed = 1;

    private Rigidbody2D rigid;

    private Vector2 direction = Vector2.zero;

    private GameManager gameManager;
    
    private void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        gameManager = GameObject.FindWithTag("GameController").GetComponent<GameManager>();

        Launch();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("BluePaddleWall") && !collision.gameObject.CompareTag("RedPaddleWall"))
        {
            gameManager.AddTouch();   
        }
    }

    private void Update()
    {
        transform.Rotate(0, 0, speed / 10);       
    }

    public void Reset()
    {
        transform.Rotate(Vector3.zero);
        transform.position = new Vector3(0, 0, -1);
        //gameManager.ResetSpeed();
    }

    private void Launch()
    {
        direction = Vector2.zero;

        if (Random.value > 0.5f)
        {
            direction += Vector2.up;
        }
        else
        {
            direction += Vector2.down;
        }

        if (Random.value > 0.5f)
        {
            direction += Vector2.left;
        }
        else
        {
            direction += Vector2.right;
        }

        rigid.linearVelocity = direction * speed;
    }
}