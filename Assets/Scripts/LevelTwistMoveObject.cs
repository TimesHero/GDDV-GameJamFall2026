using UnityEngine;
using System.Collections;

public class LevelTwistMoveObject : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] GameObject movingObject;
    [SerializeField] GameObject moveToPoint;

    [Header("Timings")]
    [SerializeField] int moveAmount = 30; // how many times does it move to get to its goal
    [SerializeField] float breakBetweenMoving = 0.01f; // how long does it wait between movements


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collider) //when twist is triggered 
    {
        StartCoroutine(MoveObject()); // move the object
    }

    private IEnumerator MoveObject()
    {
        for (int i = 0; i <= moveAmount + 1; i++) // moves x times where x is the moveAmount
        {
            yield return new WaitForSeconds(breakBetweenMoving); // wait
            movingObject.transform.position = new Vector2(Mathf.Lerp(movingObject.transform.position.x, moveToPoint.transform.position.x, moveAmount / 100f), Mathf.Lerp(movingObject.transform.position.y, moveToPoint.transform.position.y, moveAmount / 100f));
            // time crunch workaround to loop lasting notably longer than the time it takes for the object to move, delaying the activation of the lights by 1-2 seconds
            if (movingObject.transform.position == moveToPoint.transform.position)
            {
                break;
            }
            // move the obstacle the proper amount 
        }
        movingObject.transform.position = moveToPoint.transform.position; // in case there was an
        DeathObstacles obstacle = movingObject.GetComponent<DeathObstacles>();
        if (obstacle != null)
        {
            Debug.Log("I ran");
            obstacle.ToggleGlow(true);
        }

    }

}
