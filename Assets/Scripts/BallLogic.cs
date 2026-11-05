using UnityEngine;

public class BallLogic : MonoBehaviour
{
    [Range(0.1f, 20)] public float speed = 1;
    private Rigidbody2D rigid;

    private Vector2 direction = Vector2.zero;
    
    private void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        Launch();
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