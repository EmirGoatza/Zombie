using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{   
    public string sceneToLoad = "SampleScene";

    public void Start ()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    public void Play(){
        Debug.Log("Play selected");
        SceneManager.LoadScene(sceneToLoad);
        
    }

    public void Quit(){
        Debug.Log("Fermeture du jeu");
        Application.Quit();
    }
}
