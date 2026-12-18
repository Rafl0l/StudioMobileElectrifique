using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    [SerializeField] public int Niv;
    public void MenuSelect()
    {
        SceneManager.LoadScene(Niv);
    }
    
    public void NivSelect()
    {
        SceneManager.LoadScene(7);
    }
    public void MenuSelect1()
    {
        SceneManager.LoadScene(1);
    }
    public void MenuSelect2()
    {
        SceneManager.LoadScene(2);
    }
    public void MenuSelect3()
    {
        SceneManager.LoadScene(3);
    }
    public void MenuSelect4()
    {
        SceneManager.LoadScene(4);
    }
    public void MenuSelect5()
    {
        SceneManager.LoadScene(5);
    }
    public void MenuSelect6()
    {
        SceneManager.LoadScene(6);
    }
}