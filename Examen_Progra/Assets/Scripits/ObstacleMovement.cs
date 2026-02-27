using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    [Header("Ajustes")]
    public float speed = 5f;

    void Update()
    {
        
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

    
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}