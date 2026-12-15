using TMPro;
using UnityEngine;

public class QuestionPanel : MonoBehaviour
{
    [SerializeField] PlayerMovement playerMovement;
    [Header("Text References")]
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI option1Text;
    [SerializeField] TextMeshProUGUI option2Text;
    [SerializeField] TextMeshProUGUI option3Text;
    [SerializeField] TextMeshProUGUI option4Text;
    int correctAnswer;
    Collider2D triggeredCollider;
    public void SetupPanel(QuestionData data, Collider2D gateCollider)
    {
        titleText.text = data.Question;
        option1Text.text = data.Option1;
        option2Text.text = data.Option2;
        option3Text.text = data.Option3;
        option4Text.text = data.Option4;
        correctAnswer = data.CorrectAnswer;
        Debug.Log($"The correct answer is {correctAnswer}");
        triggeredCollider = gateCollider;
    }

    public void ProcessAnswer(int answer)
    {
        if (correctAnswer == answer)
        {
            triggeredCollider.enabled = false;
            playerMovement.enabled = true;
            gameObject.SetActive(false);
        }
        else
        {
            // die
        }
    }
}
