using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    [SerializeField] public int Niv;
    public void MenuSelect()
    {
        SceneManager.LoadScene(Niv);
    }    
}