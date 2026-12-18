using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CableSpawn : MonoBehaviour
{
    [SerializeField] private GameObject boutCable;
    [SerializeField] private GameObject baseCable; // point A, ne bouge jamais
    [SerializeField] private List<GameObject> listeCable = new List<GameObject>();
    [SerializeField] private float segmentLength = 0.25f;
    [SerializeField] private int maxSegments = 200; // sécurité
    [SerializeField] private int segmentsAuDepart = 10;

    [Header("Joueur")]
    [SerializeField] private Rigidbody2D joueurRb;
    [SerializeField] private Vector2 pointAttache = Vector2.zero;

    [Header("Rappel doux")]
    [SerializeField] private float raideur = 8f;
    [SerializeField] private float forceMaxRappel = 15f;

    public IReadOnlyList<GameObject> Segments => listeCable;

    [Header("Rupture")]
    [SerializeField] private PlayerCollisions joueurMort;  // le script de mort du joueur
    [SerializeField] private float excesMort = 0.5f;       // étirement (en unités) à partir duquel ça devient mortel
    [SerializeField] private float dureeTension = 0.3f;    // temps tendu avant de mourir (évite les morts injustes)
    private float tempsTendu;


    [Header("rallonger")]
    [SerializeField] private float delaiEntreSegments = 0.1f; // plus petit = se déroule plus vite
    private bool allonge;
    private float prochainSegment;

    public void SetAllonge(bool actif)
    {
        allonge = actif;
    }


    void Start()
    {
        for (int i = 0; i < segmentsAuDepart; i++)
            SpawnCable();
    }

    void Update()
    {
        // Touche E maintenue (clavier, pour tester dans l'éditeur)
        bool clavier = Keyboard.current != null && Keyboard.current.eKey.isPressed;

        if ((allonge || clavier) && Time.time >= prochainSegment)
        {
            SpawnCable();
            prochainSegment = Time.time + delaiEntreSegments;
        }
    }
    void FixedUpdate()
    {
        if (listeCable.Count == 0 || joueurRb == null) return;

        // Le segment 0 suit le joueur (le joueur tire le câble)
        Rigidbody2D tete = listeCable[0].GetComponent<Rigidbody2D>();
        tete.MovePosition(joueurRb.position + pointAttache);

        // Étirement du câble
        Vector2 versA = (Vector2)baseCable.transform.position - joueurRb.position;
        float exces = versA.magnitude - listeCable.Count * segmentLength;

        // Rappel doux si le câble est trop étiré
        if (exces > 0f)
            joueurRb.AddForce(versA.normalized * Mathf.Min(exces * raideur, forceMaxRappel));

        // Câble trop tendu trop longtemps : le joueur perd
        if (exces > excesMort)
        {
            tempsTendu += Time.fixedDeltaTime;
            if (tempsTendu >= dureeTension && joueurMort != null)
                joueurMort.TakeDamages(3);
        }
        else
        {
            tempsTendu = 0f;
        }
    }

    // Extrémité du dernier segment située du côté de A
    private Vector2 GetEndNearBase()
    {
        GameObject last = listeCable[listeCable.Count - 1];
        Vector2 basePos = baseCable.transform.position;

        Vector2 endA = last.transform.TransformPoint(new Vector3(segmentLength / 2f, 0, 0));
        Vector2 endB = last.transform.TransformPoint(new Vector3(-segmentLength / 2f, 0, 0));
        return (endA - basePos).sqrMagnitude < (endB - basePos).sqrMagnitude ? endA : endB;
    }

    [ContextMenu("SpawnCable")]
    private void SpawnCable()
    {
        if (listeCable.Count >= maxSegments) return;

        GameObject last = listeCable[listeCable.Count - 1];
        Vector2 basePos = baseCable.transform.position;
        Vector2 lastEnd = GetEndNearBase();

        Vector2 dir = (basePos - lastEnd).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Vector2 center = lastEnd + dir * (segmentLength / 2f);

        GameObject clone = Instantiate(boutCable, center, Quaternion.Euler(0, 0, angle), baseCable.transform.parent);
        clone.layer = LayerMask.NameToLayer("Cable");

        HingeJoint2D joint = clone.GetComponent<HingeJoint2D>();
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = new Vector2(-segmentLength / 2f, 0);
        joint.connectedAnchor = last.transform.InverseTransformPoint(lastEnd);
        joint.connectedBody = last.GetComponent<Rigidbody2D>();

        HingeJoint2D baseJoint = baseCable.GetComponent<HingeJoint2D>();
        baseJoint.autoConfigureConnectedAnchor = true;
        baseJoint.connectedBody = clone.GetComponent<Rigidbody2D>();

        listeCable.Add(clone);
    }
}