using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject ui;
    public WeaponControl weapon_controller;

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
            weapon_controller.weapon.reloading=true;
        }

        else{
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;
            weapon_controller.weapon.reloading=false;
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
