using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [Header("Configuración")]
    public float scrollSpeed = 0.5f;

    private Renderer meshRenderer;
    private Vector2 savedOffset;

    void Start()
    {
        meshRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        float xOffset = Time.time * scrollSpeed;

        Vector2 offset = new Vector2(xOffset, 0);

        meshRenderer.material.mainTextureOffset = offset;
    }
}