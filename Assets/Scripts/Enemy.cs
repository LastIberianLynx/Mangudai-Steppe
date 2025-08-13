using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;        // Movement speed
    public bool moveVertically;         // Move up/down if true, else left/right

    private Vector2 direction;

    // Breathing effect parameters
    public float breathAmplitude = 0.1f; // How much it scales up/down
    public float breathFrequency = 2f;   // How fast it breathes

    private Vector3 baseScale;

    private SnakeManager snakeManager;

    public void Init(SnakeManager manager)
    {
        snakeManager = manager;
    }

    void Start()
    {
        baseScale = transform.localScale;

        // Randomize vertical or horizontal movement
        moveVertically = Random.value > 0.5f;

        if (moveVertically)
            direction = Vector2.up;
        else
            direction = Vector2.right;
    }

    void Update()
    {
        // Move
        transform.Translate(direction * moveSpeed * Time.deltaTime);

        // Bounce at screen edges (optional)
        Vector3 pos = Camera.main.WorldToViewportPoint(transform.position);
        if (pos.x < 0f || pos.x > 1f)
            direction.x *= -1;
        if (pos.y < 0f || pos.y > 1f)
            direction.y *= -1;

        // Breathing effect - scale oscillates on y-axis smoothly
        float scaleOffset = Mathf.Sin(Time.time * breathFrequency) * breathAmplitude;
        Vector3 newScale = baseScale;
        newScale.y = baseScale.y + scaleOffset;
        transform.localScale = newScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        SnakeUnit snakeUnit = other.GetComponent<SnakeUnit>();
        if (snakeUnit != null)
        {
            var manager = snakeUnit.manager;
            int totalUnits = manager.snakeBody.Count;
            int unitsToRemove = totalUnits / 2;
            manager.LoseLife();

            for (int i = 0; i < unitsToRemove; i++)
            {
                // Remove from the tail (end of the list)
                GameObject tailUnit = manager.snakeBody[manager.snakeBody.Count - 1];
                manager.snakeBody.RemoveAt(manager.snakeBody.Count - 1);
                Destroy(tailUnit);
            }

            // Destroy this enemy after collision
            Destroy(gameObject);
        }
    }

    public void TakeDamage()
    {
        // Logic for damage, HP checks, etc.
        snakeManager.GainScore();
        Destroy(gameObject);
    }

}
