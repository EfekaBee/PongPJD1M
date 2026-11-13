using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleLogic : MonoBehaviour
{
    // Variáveis públicas com um range dentro da Unity
    [Header("Propriedades gerais")]
    public bool canDash = true;
    public bool canMove = true;
    public bool useCPU = false;
    public float speed = 5;

    [Header("Propriedades do dash")]
    [Range(1, 500)] public float dashForce = 1;

    [Range(0.1f, 5)] public float dashMaxCooldown = 0.5f;

    private float axisLimit = 3.5f;

    // Valores para o Update()
    private float axisDirection = 0;
    private float dashMaxTime = 0.1f;
    private float dashCooldown = 0;
    private float dashTime = 0;

    // Estados
    private bool isMoving = false;
    private bool isDashing = false;

    // Objetos
    private GameObject ball;

    void Start()
    {
        ball = GameObject.FindWithTag("Ball");
    }

    public void Reset()
    {
        transform.localPosition = new Vector3(transform.localPosition.x, 0, -1);
    }

    private void OnMove(InputValue value)
    {
        axisDirection = -value.Get<float>();
    }


    private void OnDash(InputValue value)
    {
        if (dashCooldown <= 0 && !isDashing && canDash && isMoving)
        {
            isDashing = true;
            dashTime = dashMaxTime;
        }
    }

    void Update()
    {
        if (useCPU)
        {
            float xDistance = MathF.Abs(transform.position.x - ball.transform.position.x);
            if (xDistance < 5)
            {
                if (transform.position.y > ball.transform.position.y)
                {
                    axisDirection = -1;
                } 
                else
                {
                    axisDirection = 1;
                }

                if (xDistance < 2)
                {
                    if (dashCooldown <= 0 && !isDashing && canDash && isMoving)
                    {
                        isDashing = true;
                        dashTime = dashMaxTime;
                    }
                }
            }
            else
            {
                axisDirection = 0;
            }
        }

        // Movement System
        if (axisDirection > 0 && canMove)
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
            isMoving = true;
        }
        else if (axisDirection < 0 && canMove)
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }

        // Dash feature
        if (isDashing && canDash)
        {
            if (dashTime > 0 && canDash)
            {
                dashTime -= Time.deltaTime;
                if (axisDirection > 0)
                {
                    transform.Translate(Vector3.up * dashForce * dashTime * Time.deltaTime);
                }
                else if (axisDirection < 0)
                {
                    transform.Translate(Vector3.down * dashForce * dashTime * Time.deltaTime);
                }
            }
            else
            {
                isDashing = false;
                dashTime = 0;
                dashCooldown = dashMaxCooldown;    
            }
        }
        else if (dashCooldown > 0)
        {
            dashCooldown -= Time.deltaTime;
        }

        // Limits
        if (transform.position.y > axisLimit)
        {
            transform.position = new Vector3(transform.position.x, axisLimit, transform.position.z);
        }
        else if (transform.position.y < -axisLimit)
        {
            transform.position = new Vector3(transform.position.x, -axisLimit, transform.position.z);
        }
    }
}
