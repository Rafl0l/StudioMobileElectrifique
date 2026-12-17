using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LigneArrivee : MonoBehaviour
{
    [Header("Interface")]
    public GameObject panneauVictoire;
    public TMP_Text texteTemps;
    public TMP_Text meilleurScore;   // affiche le meilleur temps
    public TMP_Text record;          // affiche "Nouveau record !"
    public TMP_Text texteChrono;
    public TMP_Text NivSuivant;

    [Header("Réglage")]
    public float marge = 0.15f;

    private const string CLE_MEILLEUR = "MeilleurTemps";

    private float temps;
    private bool arrive = false;
    private PlayerMovement joueur;
    private Collider2D colliderJoueur;
    public string SceneToLoad;

    void Start()
    {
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

        // Le plus petit temps est le meilleur
        bool nouveauRecord = false;
        float meilleur = PlayerPrefs.GetFloat(CLE_MEILLEUR, float.MaxValue);

        if (temps < meilleur)
        {
            meilleur = temps;
            PlayerPrefs.SetFloat(CLE_MEILLEUR, meilleur);
            PlayerPrefs.Save();
            nouveauRecord = true;
        }

        if (panneauVictoire != null)
            panneauVictoire.SetActive(true);

        if (texteTemps != null)
            texteTemps.text = "Temps : " + temps.ToString("F2") + " s";

        if (meilleurScore != null)
            meilleurScore.text = "Meilleur temps : " + meilleur.ToString("F2") + " s";

        if (record != null)
            record.text = nouveauRecord ? "Nouveau record !" : "";
    }

    public void Rejouer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Optionnel : bouton pour remettre le record à zéro
    public void ResetRecord()
    {
        PlayerPrefs.DeleteKey(CLE_MEILLEUR);
        PlayerPrefs.Save();
        Debug.Log("Record effacé");
    }

    public void NiveauSuivant()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}