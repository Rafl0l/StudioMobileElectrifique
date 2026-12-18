using UnityEngine;

public class EvilPressurePlate : MonoBehaviour
{
    public GameObject objectToActivate;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            objectToActivate.GetComponent<IActivable>().Activate();
        }
    }
}