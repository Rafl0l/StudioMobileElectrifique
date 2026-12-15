using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PressurePlate : MonoBehaviour
{
    public GameObject objectToActivate;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            objectToActivate.GetComponent<IActivable>().Activate();
            
        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            objectToActivate.GetComponent<IActivable>().Activate();
        }
    }
}