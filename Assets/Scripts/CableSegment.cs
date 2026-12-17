using UnityEngine;
using System;

public class CableSegment : MonoBehaviour
{
    public static event Action OnSpikeTouched;

    [SerializeField] private string spikeTag = "Spike";

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag(spikeTag))
            OnSpikeTouched?.Invoke();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(spikeTag))
            OnSpikeTouched?.Invoke();
    }
}