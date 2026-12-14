using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float decayRate;
    [SerializeField] float deathThreshold;
    [SerializeField] float deathDelay;
    [SerializeField] float minimumSize;
    Coroutine deathCountdown;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.localScale.x > minimumSize)
        {
            gameObject.transform.localScale -= decayRate * Time.deltaTime * Vector3.one;
        }
        if (gameObject.transform.localScale.x <= deathThreshold && deathCountdown == null)
        {
            deathCountdown = StartCoroutine(DeathTimer());
        }
        else if (gameObject.transform.localScale.x > deathThreshold && deathCountdown != null)
        {
            StopCoroutine(deathCountdown);
            deathCountdown = null;
        }
    }

    IEnumerator DeathTimer()
    {
        float deathClock = deathDelay;
        while (deathClock > 0)
        {
            deathClock -= Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        Die();
    }

    void Die()
    {
        Debug.Log("The Player has died");
    }
}
