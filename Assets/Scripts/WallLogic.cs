using UnityEngine;

public class WallLogic : MonoBehaviour
{
    private GameManager gameManager;
    private BallLogic ballLogic;

    private void Start()
    {
        gameManager = GameObject.FindWithTag("GameController").GetComponent<GameManager>();
        ballLogic = GameObject.FindWithTag("Ball").GetComponent<BallLogic>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            gameManager.ResetGameObjects();
            gameManager.AddPoint(CompareTag("BluePaddleWall"));
        }
    }
}
