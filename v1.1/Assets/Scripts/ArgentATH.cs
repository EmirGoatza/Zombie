using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ArgentATH : MonoBehaviour
{
    public GameObject Player;
    private int argent;
    public TextMeshProUGUI argentText;

    void Update()
    {   
        argent = Player.GetComponent<ArgentGestion>().argent;
        argentText.text = argent + " $ ";
    }
}
