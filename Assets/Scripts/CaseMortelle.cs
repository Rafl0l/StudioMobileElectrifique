using UnityEngine;

public class CaseMortelle : MonoBehaviour
{
    private Vector3 positionDepart;

    void Start()
    {
        positionDepart = GameObject.FindGameObjectWithTag("Player").transform.position;
    }

    void OnTriggerEnter2D(Collider2D autre)
    {
        if (!autre.CompareTag("Player")) return;

        autre.transform.position = positionDepart;
        autre.attachedRigidbody.linearVelocity = Vector2.zero; // "velocity" avant Unity 6
    }
}