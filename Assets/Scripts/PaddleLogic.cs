using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleLogic : MonoBehaviour
{
    // Variáveis públicas com um range dentro da Unity
    [Header("Propriedades gerais")]
    public bool canDash = true;
    public bool canMove = true;
    public bool useCPU = false;
    [Range(1, 20)] public float speed = 5;

    [Header("Propriedades do dash")]
    [Range(1, 100)] public float dashForce = 1;
    [Range(0.1f, 5)] public float dashMaxTime = 0.5f;
    [Range(0.1f, 5)] public float dashMaxCooldown = 0.5f;

    // Valores para o Update()
    private float axisDirection = 0;
    private float dashCooldown = 0;
    private float dashTime = 0;

    // Estados
    private bool isMoving = false;
    private bool isDashing = false;

    // Objetos
    private HudLogic hud;
    private GameObject ball;

    void Start()
    {
        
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
    }
}
