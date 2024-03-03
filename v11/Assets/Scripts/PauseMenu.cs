using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject ui;
    public GameObject uiAth;
    public GameObject a_desac;

    void Start()
    {
        ui.SetActive(false);
        uiAth.SetActive(true);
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
        uiAth.SetActive(!uiAth.activeSelf);

        if(ui.activeSelf){
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
            a_desac.GetComponent<BRAAA>().enabled=false;
        }

        else{
            Cursor.lockState = CursorLockMode.Locked;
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
        Debug.Log("quitter");
        SceneManager.LoadScene("MainMenu");
    }
}
