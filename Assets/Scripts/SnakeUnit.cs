using UnityEngine;

public class SnakeUnit : MonoBehaviour
{
    public SnakeManager manager;

    public Vector3 baseScale;
    public Vector3 prevPosition;

    private void Awake()
    {
        baseScale = transform.localScale;
        prevPosition = transform.position;
        if(!manager)
        manager = FindObjectOfType<SnakeManager>();

    }
}
