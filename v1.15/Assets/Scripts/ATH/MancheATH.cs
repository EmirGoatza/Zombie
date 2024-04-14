using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MancheATH : MonoBehaviour
{
    public WaveZombieSpawner waveManager;
    public TextMeshProUGUI mancheText;

    int mancheActu;
    int mancheMax;

    void Update()
    {
        mancheActu = waveManager.wave + 1;
        mancheMax = waveManager.waveZombieNumber.Count;
        if(mancheActu > mancheMax)
            mancheActu = mancheMax;
        mancheText.text = "MANCHE " + mancheActu + " / " + mancheMax;
    }
}
