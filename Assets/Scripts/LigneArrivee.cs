using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LigneArrivee : MonoBehaviour
{
    [Header("Interface")]
    public GameObject panneauVictoire;
    public TMP_Text texteTemps;
    public TMP_Text texteChrono;

    [Header("Réglage")]
    public float marge = 0.15f;

    private float temps;
    private bool arrive = false;
    private PlayerMovement joueur;
    private Collider2D colliderJoueur;

    void Start()
    {
        Debug.Log("LigneArrivee : script démarré");

        if (panneauVictoire != null)
            panneauVictoire.SetActive(false);

        joueur = FindAnyObjectByType<PlayerMovement>();
        if (joueur == null)
        {
            Debug.LogError("LigneArrivee : aucun objet avec PlayerMovement dans la scène !");
            return;
        }

        colliderJoueur = joueur.GetComponent<Collider2D>();
        if (colliderJoueur == null)
            Debug.LogError("LigneArrivee : le joueur n'a pas de collider 2D !");
    }

    void Update()
    {
        if (arrive) return;

        temps += Time.deltaTime;
        if (texteChrono != null)
            texteChrono.text = temps.ToString("F2") + " s";

        if (joueur == null || colliderJoueur == null) return;

        Bounds zone;
        Collider2D c = GetComponent<Collider2D>();
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (c != null) zone = c.bounds;
        else if (sr != null) zone = sr.bounds;
        else return;

        Bounds j = colliderJoueur.bounds;

        bool toucheX = zone.min.x - marge <= j.max.x && zone.max.x + marge >= j.min.x;
        bool toucheY = zone.min.y - marge <= j.max.y && zone.max.y + marge >= j.min.y;

        if (toucheX && toucheY)
            Gagner();
    }

    void Gagner()
    {
        arrive = true;
        Debug.Log("Arrivée touchée !");

        joueur.enabled = false;
        Rigidbody2D rb = joueur.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (panneauVictoire != null)
            panneauVictoire.SetActive(true);

        if (texteTemps != null)
            texteTemps.text = "Temps : " + temps.ToString("F2") + " s";
    }

    public void Rejouer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}