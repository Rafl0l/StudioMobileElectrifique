using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollisions : MonoBehaviour
{
    public int life = 1;
    private bool mort;

    [SerializeField] private float delaiRedemarrage = 1f;

    

    void OnEnable() { CableSegment.OnSpikeTouched += OnCableSpike; }
    void OnDisable() { CableSegment.OnSpikeTouched -= OnCableSpike; }

    private void OnCableSpike()
    {
        TakeDamages(3);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Spike"))
        {
            TakeDamages(3);
        }
    }

    public void TakeDamages(int damage)
    {
        if (mort) return; // plusieurs segments peuvent toucher le pic en même temps

        life -= damage;
        if (life <= 0)
            Die();
    }

    public void Die()
    {
        mort = true;

        // Le joueur disparaît
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>())
            sr.enabled = false;

        // Il ne bouge plus et ne touche plus rien
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;   // "velocity" dans les anciennes versions d'Unity
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Collider2D>().enabled = false;

        // Le câble disparaît aussi
        foreach (var seg in FindObjectsByType<CableSegment>(FindObjectsSortMode.None))
            foreach (var sr in seg.GetComponentsInChildren<SpriteRenderer>())
                sr.enabled = false;

        GetComponent<PlayerMovement>().enabled = false;
        Invoke(nameof(RestartLevel), delaiRedemarrage);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}