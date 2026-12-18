using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class MovPlatform : MonoBehaviour, IActivable
{
    public Transform pointA, pointB;
    public float speed = 2f;
    private Rigidbody2D rb;
    private Vector2 target;
    private bool PlatformActive;
    public void Activate()
    {  
        PlatformActive = true;
    }
    public void Deactivate()
    {
        PlatformActive = false;
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        target = pointB.position;
    }

    private void FixedUpdate()
    {
        if(PlatformActive)
        {
            Vector2 next = Vector2.MoveTowards(rb.position, target, speed * Time.deltaTime);
            rb.MovePosition(next);

            if (Vector2.Distance(rb.position, target) < 0.05f)
                target = (target == (Vector2)pointA.position) ? pointB.position : pointA.position;
        }
        
    }
}