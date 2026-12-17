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

    private Vector2 startingPoint;
    private bool canPlayerTrigger;



    void Start()
    {
        canPlayerTrigger = true;
        startingPoint = movingObject.transform.position; // set the return point for the obstacle
        PlayerMovement.event_playerDies.AddListener(playerDies);
        PlayerMovement.event_playerResets.AddListener(resetObstacle); // waits for this event to play and calls reset obstacle when the event plays
    }


    void playerDies() //stop object from moving and from being trigged on players death
    {
        canPlayerTrigger = false;
        StopAllCoroutines();
    }
    void resetObstacle() // reset the objects posistion and allow it to be triggered on players respawn
    {
        canPlayerTrigger = true;
        movingObject.transform.position = startingPoint; // set it back
    }



    void OnTriggerEnter2D(Collider2D collider) //when twist is triggered 
    {
        if (collider.tag == "Player" && canPlayerTrigger == true) // make sure it is player
        {
            canPlayerTrigger = false; // make sure play can't collide multiple times
            startingPoint = movingObject.transform.position;
            StartCoroutine(MoveObject());
        }
        
    }

    private IEnumerator MoveObject()
    {
        for (int i = moveAmount + 1; i >= 0; i--)
        {
            yield return new WaitForSeconds(breakBetweenMoving);
            movingObject.transform.position = new Vector2(Mathf.Lerp(movingObject.transform.position.x, moveToPoint.transform.position.x, 0.1f + (-i / 1000f)), Mathf.Lerp(movingObject.transform.position.y, moveToPoint.transform.position.y, 0.1f + (-i / 1000f)));
        }
        movingObject.transform.position = moveToPoint.transform.position;
    }

}