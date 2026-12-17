using UnityEngine;
using UnityEngine.InputSystem;

public class PitonCable : MonoBehaviour
{
    [SerializeField] private CableSpawn cable;
    [SerializeField] private float rayonCapture = 0.6f;     // le câble s'accroche en passant dans ce rayon
    [SerializeField] private float rayonToucher = 0.8f;     // zone de toucher pour décrocher (doigt = large)
    [SerializeField] private float distanceRupture = 1.5f;  // au-delà, l'accroche casse
    [SerializeField] private float forceMax = 20f;
    [SerializeField] private float frequence = 5f;
    [SerializeField] private float amortissement = 1f;
    [SerializeField] private float hysteresis = 0.1f;

    private bool accroche;
    private bool arme = true;   // autorisé à s'accrocher automatiquement
    private GameObject courant;
    private TargetJoint2D joint;
    private Camera cam;

    void Awake()
    {
        cam = Camera.main;
        if (cable == null) cable = FindFirstObjectByType<CableSpawn>();
        if (cable == null) Debug.LogError("PitonCable : aucun CableSpawn assigné ni trouvé dans la scène.", this);
    }

    void Update()
    {
        // Toucher (ou clic souris dans l'éditeur) sur le piton : décroche
        if (!accroche) return;

        Pointer p = Pointer.current;
        if (p == null || !p.press.wasPressedThisFrame) return;

        Vector2 monde = cam.ScreenToWorldPoint(p.position.ReadValue());
        if (Vector2.Distance(monde, transform.position) <= rayonToucher)
        {
            Liberer();
            arme = false; // ne se raccroche pas tant que le câble n'est pas sorti de la zone
        }
    }

    void FixedUpdate()
    {
        if (cable == null) return;

        GameObject proche = Plusproche(out float dProche);
        if (proche == null) return;

        if (!accroche)
        {
            // Réarmement : le câble est sorti de la zone de capture
            if (!arme && dProche > rayonCapture) arme = true;

            // Accroche automatique
            if (arme && dProche <= rayonCapture)
            {
                accroche = true;
                Attacher(proche);
            }
            return;
        }

        if (courant == null) { Liberer(); return; }

        // Trop loin : ça casse
        if (dProche > distanceRupture)
        {
            Liberer();
            arme = false;
            return;
        }

        // Le câble glisse : on change de segment
        float dCourant = Vector2.Distance(courant.transform.position, transform.position);
        if (proche != courant && dProche + hysteresis < dCourant)
            Attacher(proche);
    }

    private GameObject Plusproche(out float distance)
    {
        GameObject best = null;
        float bestSqr = float.MaxValue;
        foreach (GameObject seg in cable.Segments)
        {
            if (seg == null) continue;
            float d = ((Vector2)seg.transform.position - (Vector2)transform.position).sqrMagnitude;
            if (d < bestSqr) { bestSqr = d; best = seg; }
        }
        distance = best == null ? float.MaxValue : Mathf.Sqrt(bestSqr);
        return best;
    }

    private void Attacher(GameObject seg)
    {
        if (joint != null) Destroy(joint);

        courant = seg;
        joint = seg.AddComponent<TargetJoint2D>();
        joint.autoConfigureTarget = false;
        joint.anchor = Vector2.zero;
        joint.target = transform.position;
        joint.maxForce = forceMax;
        joint.frequency = frequence;
        joint.dampingRatio = amortissement;
    }

    private void Liberer()
    {
        if (joint != null) Destroy(joint);
        joint = null;
        courant = null;
        accroche = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green; Gizmos.DrawWireSphere(transform.position, rayonCapture);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, distanceRupture);
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, rayonToucher);
    }
}