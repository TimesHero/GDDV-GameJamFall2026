using UnityEngine;

public class QuestionGate : MonoBehaviour
{
    [SerializeField] QuestionPanel questionPanel;
    [SerializeField] QuestionData questionData;
    Collider2D myCollider;
    [SerializeField] Rigidbody2D segmentRb;
    Vector3 segmentStartingPos;

    private void OnEnable()
    {
        Events.OnPlayerRespawn += ResetSegment;
    }

    private void OnDisable()
    {
        Events.OnPlayerRespawn -= ResetSegment;
    }

    private void Start()
    {
        myCollider = gameObject.GetComponent<Collider2D>();
        segmentStartingPos = segmentRb.transform.position;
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

    void ResetSegment()
    {
        Debug.Log("Reset Ran");
        segmentRb.transform.position = segmentStartingPos;
        segmentRb.transform.rotation = Quaternion.identity;
        segmentRb.bodyType = RigidbodyType2D.Static;
    }
}
