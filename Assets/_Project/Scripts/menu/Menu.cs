using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject Volumemenu;
    public void Gamestart() {
        SceneManager.LoadScene("Game");

    }
    public void Volume()
    {
        Volumemenu.SetActive(true);
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
