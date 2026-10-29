using UnityEngine;

public class PaddleLogic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Range(1, 5)] public float speed = 1;
    [Range(1, 5)] public float dashForce = 1;

    public bool useCPU = false;


    private int axisDirection = 0;
    private float dashCooldown = 0;

    private bool isMoving = false;
    private bool isDashing = false;
    private bool canDash = false;

    void Start()
    {
        
    }

    private void Launch()
    {
        
    }

    private void OnMove()
    {

    }


    private void OnDash()
    {

    }

    void Update()
    {
        
    }
}
