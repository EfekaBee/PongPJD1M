using Unity.Mathematics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BallLogic : MonoBehaviour
{
    [Range(0.1f, 5)] public float speed = 1;
    private Rigidbody2D rigid;

    private Vector2 direction;
    
    private void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        Launch();
    }

    private void Launch()
    {
        direction = Vector2.zero;
    }
}
