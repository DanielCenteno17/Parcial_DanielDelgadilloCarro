using UnityEngine;

using UnityEngine;

public class PointDetector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            ScoreManager.instance.AddPoint();
            
            Debug.Log("¡Obstáculo detectado! Punto sumado.");
        }
    }
    }