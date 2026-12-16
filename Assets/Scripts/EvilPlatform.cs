using UnityEngine;

public class EvilPlatform : MonoBehaviour
{
    public GameObject show;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            show.SetActive(false);
        }
    }
}