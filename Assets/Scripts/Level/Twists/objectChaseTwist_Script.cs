using UnityEngine;
using System.Collections;

public class objectChaseTwist_Script : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] GameObject movingObject;
    [SerializeField] GameObject objectImChasing;

    [Header("Numbers")]
    [SerializeField] int moveAmount = 30; // how many times does it move to get to its goal
    [SerializeField] float breakBetweenStep = 0.01f; // how long does it wait between movements
    [SerializeField] float breakBetweenMajorMoving = 0.7f; // how long does it wait between movements
    [SerializeField] float rotationOffset = 0f; // some objects are rotated put there z rotation here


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
            StartCoroutine(Chase());
        }
        
    }

    private IEnumerator Chase()
    {
        Vector2 targetPosistion = objectImChasing.transform.position; // get targets posistion
        for (int i = moveAmount * 2; i >= 0; i--) //chase to the target posistion
        {
            yield return new WaitForSeconds(breakBetweenStep);
            movingObject.transform.position = new Vector2(Mathf.Lerp(movingObject.transform.position.x, targetPosistion.x, 0.1f + (-i / 1000f)), Mathf.Lerp(movingObject.transform.position.y, targetPosistion.y, 0.1f + (-i / 1000f)));
        }
        movingObject.transform.position = targetPosistion;

        for (int a = 0; a < 40; a++) // rotates towards target
        {
            yield return new WaitForSeconds(breakBetweenMajorMoving/39f); // wait
            movingObject.transform.LookAt(objectImChasing.transform.position); // turn
            Vector3 myEulerAngleRotation = new Vector3(0f, 0f, (movingObject.transform.rotation.z * 100f) + rotationOffset);//  make sure only z is being turned
            movingObject.transform.rotation = Quaternion.Euler(myEulerAngleRotation); // above ditto
        }
        StartCoroutine(Chase()); // restart
    }

}