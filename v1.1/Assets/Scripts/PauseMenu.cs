using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject ui;
    public GameObject a_desac;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)){
            Toggle();
        }
    }

    public void Toggle ()
    {   
        ui.SetActive(!ui.activeSelf);

        if(ui.activeSelf){
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
            a_desac.GetComponent<BRAAA>().enabled=false;
        }

        else{
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;
            a_desac.GetComponent<BRAAA>().enabled=true;
        }
    }

    public void Recommencer ()
    {
        Toggle();
        Debug.Log("recommencer");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quitter ()
    {
        Toggle();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Debug.Log("quitter");
        SceneManager.LoadScene("MainMenu");
    }
}
