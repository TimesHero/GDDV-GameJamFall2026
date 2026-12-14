using UnityEngine;

public class Critter : MonoBehaviour
{
    [SerializeField] float growthValue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position -= GameManager.ScrollSpeed * Time.deltaTime * new Vector3(1, 0, 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerController>().Eat(growthValue);
            Die();
        }
    }

    private void Die()
    {
        gameObject.SetActive(false);
    }
}
