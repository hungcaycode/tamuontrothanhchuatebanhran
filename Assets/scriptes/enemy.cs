    using UnityEngine;

public class enemy : MonoBehaviour
{
    [SerializeField] private float Speed=2f;
    [SerializeField] private float distance = 5f;
    private Vector3 starpos;
    private bool moveright = true;
    
    void Start()
    {
        starpos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float leftbound = starpos.x - distance;
        float rightbound = starpos.x + distance;
        if (moveright)
        {
            transform.Translate(Vector2.right * Speed * Time.deltaTime);
            if (transform.position.x >= rightbound)
            {
                moveright = false;
                flip();
            }
            
        }
        else
        {
            transform.Translate(Vector2.left * Speed * Time.deltaTime);
            if (transform.position.x <= leftbound)
            {
                moveright = true;
                flip();
            }
        }
    }
    void flip()
    {
        Vector3 scaler=transform.localScale;
        scaler.x *= -1;
        transform.localScale= scaler;
    }
}
