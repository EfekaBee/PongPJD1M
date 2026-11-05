using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int bluePaddleScore;
    [SerializeField] private int redPaddleScore;
    [SerializeField] private int touchTimes;

    [SerializeField] private TextMeshProUGUI bluePaddleTextScore;
    [SerializeField] private TextMeshProUGUI redPaddleTextScore;
    [SerializeField] private TextMeshProUGUI touchTextTimes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bluePaddleTextScore = GameObject.Find("bluePaddlePoints").GetComponent<TextMeshProUGUI>();
        redPaddleTextScore = GameObject.Find("redPaddleTextScore").GetComponent<TextMeshProUGUI>();

        touchTextTimes = GameObject.Find("TouchTimes").GetComponent<TextMeshProUGUI>();
    }

    public void AddPoint(bool isRedPaddle)
    {
        if (isRedPaddle)
        {
            redPaddleScore++;
        }
        else
        {
            bluePaddleScore++;
        }
    }

    public void AddTouch()
    {
        touchTimes++;
    }

    // Update is called once per frame
    void Update()
    { 
    }
}
