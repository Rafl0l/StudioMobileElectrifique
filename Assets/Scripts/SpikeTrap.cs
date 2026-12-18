using UnityEngine;
using System.Collections;

public class SpikeTrap : MonoBehaviour
{
    public Transform spike;
    public float hauteur = 2f;
    public float vitesse = 3f;

    private Vector3 positionDepart;
    private Vector3 positionHaut;
    private bool active = false;

    void Start()
    {
        positionDepart = spike.position;
        positionHaut = positionDepart + Vector3.up * hauteur;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !active)
        {
            StartCoroutine(MonterSpike());
        }
    }

    IEnumerator MonterSpike()
    {
        active = true;

        while (Vector3.Distance(spike.position, positionHaut) > 0.01f)
        {
            spike.position = Vector3.MoveTowards(
                spike.position,
                positionHaut,
                vitesse * Time.deltaTime
            );

            yield return null;
        }

        spike.position = positionHaut;
    }
}