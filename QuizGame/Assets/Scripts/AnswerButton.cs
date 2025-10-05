using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;


public class AnswerButton : MonoBehaviour
{
    
    public TMP_Text answerText;
    private GameController gameController;
    private AnswerData answerData;

    void Start ()
    {
        gameController = FindObjectOfType<GameController>();
    }

    public void Setup(AnswerData data)
    {
        answerData = data;
        answerText.text = answerData.answerText;
    }

    public void HandleClick()
    {
        gameController.AnswerButtonClicked (answerData.isCorrect);
    }
}
