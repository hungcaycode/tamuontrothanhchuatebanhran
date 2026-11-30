using UnityEngine;

public class platform : MonoBehaviour
{
    [SerializeField] private float Speed = 2f;
    [SerializeField] private Transform posta;
    [SerializeField] private Transform postb;
    public Vector2 PlatformVelocity { get; private set; }
    private Vector2 previousPosition;
    private Transform target;
    private Rigidbody2D rb;
   

    private void Awake()
    {
        rb= GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        previousPosition = rb.position;
        target = postb;
    }

   
    private void FixedUpdate()
    {
        PlatformVelocity = (rb.position - previousPosition) / Time.fixedDeltaTime;
        previousPosition = rb.position;
        rb.MovePosition(Vector2.MoveTowards(rb.position,target.position, Speed * Time.fixedDeltaTime));

        if (Vector2.Distance(rb.position, target.position) < 0.05f)
        {
            target = target == posta ? postb : posta;
            flip();
        }
        
    }
    private void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
    private void flip()
    {
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

}
