using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ArgentATH : MonoBehaviour
{
    public RessourcePlayer player;
    public TextMeshProUGUI argentText;

    void Update(){
        argentText.text = player.argent + "$";
    }
}
