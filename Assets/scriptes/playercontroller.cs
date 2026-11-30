using Unity.VisualScripting;
using UnityEngine;

public class playercontroller : MonoBehaviour
{
    [SerializeField] private float movespeed=5f;
    [SerializeField] private float jumforce = 15f;
    [SerializeField] private LayerMask groundlayer;
    [SerializeField] private Transform groundcheck;
    private bool isgrounded;
    private Animator animator;
     private gamemanager  gamemanager;
    private platform currentPlatform;
    private float moveinput;
    private Rigidbody2D rb;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb= GetComponent<Rigidbody2D>();
        gamemanager=FindAnyObjectByType<gamemanager>();
    }
    
    void Start()
    {
        
    }

    
    void Update()
    {
        if (gamemanager.Isgameover()|| gamemanager.Isgamewin()) return;

        handlemovement();
        handlejump();
        uppdateanimation();
    }
    private void handlemovement()
    {
        moveinput = Input.GetAxis("Horizontal");

        float platformSpeed = 0f;

        if (currentPlatform != null)
        {
            platformSpeed = currentPlatform.PlatformVelocity.x;
        }

        rb.linearVelocity = new Vector2(
            moveinput * movespeed + platformSpeed,
            rb.linearVelocity.y
        );

        if (moveinput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveinput < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }
    private void handlejump()
    {
       
        isgrounded = Physics2D.OverlapCircle(groundcheck.position,0.2f,groundlayer);
        if (Input.GetButtonDown("Jump")&& isgrounded)
        { 
         rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumforce) ; 
        }
        
    }

    private void uppdateanimation()
    {
        bool isrunning = Mathf.Abs(moveinput) > 0.1f;
        bool isjumping = !isgrounded;
        animator.SetBool("isrunning", isrunning);
        animator.SetBool("isjumping", isjumping);

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        platform p = collision.gameObject.GetComponent<platform>();

        if (p != null)
        {
            currentPlatform = p;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        platform p = collision.gameObject.GetComponent<platform>();

        if (p != null && currentPlatform == p)
        {
            currentPlatform = null;
        }
    }
}
