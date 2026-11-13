using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Countings
    private int bluePaddleScore;
    private int redPaddleScore;
    private int touchTimes;

    // Objects
    private BallLogic ballLogic;
    private PaddleLogic bluePaddle;
    private PaddleLogic redPaddle;

    private TextMeshProUGUI bluePaddleTextScore;
    private TextMeshProUGUI redPaddleTextScore;
    private TextMeshProUGUI touchTextTimes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bluePaddleTextScore = GameObject.Find("BluePaddlePoints").GetComponent<TextMeshProUGUI>();
        redPaddleTextScore = GameObject.Find("RedPaddlePoints").GetComponent<TextMeshProUGUI>();

        touchTextTimes = GameObject.Find("TouchTimes").GetComponent<TextMeshProUGUI>();

        // Objetos
        ballLogic = GameObject.FindWithTag("Ball").GetComponent<BallLogic>();
        bluePaddle = GameObject.FindWithTag("BluePaddle").GetComponent<PaddleLogic>();
        redPaddle = GameObject.FindWithTag("RedPaddle").GetComponent<PaddleLogic>();
        //print(redPaddle);
    }

    public void AddPoint(bool isRedPaddle)
    {
        if (isRedPaddle)
        {
            redPaddleScore++;
            redPaddleTextScore.text = redPaddleScore.ToString();
        }
        else
        {
            bluePaddleScore++;
            bluePaddleTextScore.text = bluePaddleScore.ToString();
        }

        ResetTouch();
    }

    private void TouchNumberAnimation()
    {
        
    }

    public void AddTouch()
    {
        touchTimes++;
        touchTextTimes.text = touchTimes.ToString();
    }

    public void ResetTouch()
    {
        touchTimes = 0;
        touchTextTimes.text = touchTimes.ToString();
    }

    public void ResetGameObjects()
    {
        ballLogic.Reset();
        bluePaddle.Reset();
        redPaddle.Reset();
    }

    /*public void ResetSpeed()
    {
        redPaddle.speed -= maxAccelerationApplied;
        bluePaddle.speed -= maxAccelerationApplied;
        ballLogic.speed -= maxAccelerationApplied;

        maxAccelerationApplied = 0;
    }

    void Update()
    {
        float newAcceleration = acceleration * Time.deltaTime;

        maxAccelerationApplied += newAcceleration;

        //redPaddle.speed += newAcceleration;
        //bluePaddle.speed += newAcceleration;
        ballLogic.speed += newAcceleration;

        print(newAcceleration);
    }*/
}
