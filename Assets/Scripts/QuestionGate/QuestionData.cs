using UnityEngine;

[CreateAssetMenu(fileName = "QuestionData", menuName = "Scriptable Objects/QuestionData")]
public class QuestionData : ScriptableObject
{
    [SerializeField] private string question;
    [SerializeField] private string option1;
    [SerializeField] private string option2;
    [SerializeField] private string option3;
    [SerializeField] private string option4;
    [SerializeField] private int correctAnswer;

    public string Question => question;
    public string Option1 => option1;
    public string Option2 => option2;
    public string Option3 => option3;
    public string Option4 => option4;
    public int CorrectAnswer => correctAnswer;
}
