using UnityEngine;

public class QuestionGate : MonoBehaviour
{
    [SerializeField] QuestionPanel questionPanel;
    [SerializeField] QuestionData questionData;
    Collider2D myCollider;
    [SerializeField] Rigidbody2D segmentRb;

    private void Start()
    {
        myCollider = gameObject.GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerMovement>().FreezeMovement();
            questionPanel.gameObject.SetActive(true);
            questionPanel.SetupPanel(questionData, myCollider, segmentRb);
        }
    }
}
