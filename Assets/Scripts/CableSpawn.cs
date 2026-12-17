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

    public IReadOnlyList<GameObject> Segments => listeCable;

    void Start() 
    {
        for (int i = 0; i < segmentsAuDepart; i++)
            SpawnCable();
    }


    private void Update() // input pour faire apparaitre un bout de cable (pour l'instant "E")
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
            SpawnCable();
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
        GameObject last = listeCable[listeCable.Count - 1];
        Vector2 basePos = baseCable.transform.position;
        Vector2 lastEnd = GetEndNearBase();

        Vector2 dir = (basePos - lastEnd).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Vector2 center = lastEnd + dir * (segmentLength / 2f);

        GameObject clone = Instantiate(boutCable, center, Quaternion.Euler(0, 0, angle),baseCable.transform.parent);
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