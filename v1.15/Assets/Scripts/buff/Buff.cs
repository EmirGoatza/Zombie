using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Buff : MonoBehaviour
{

    public int prix;
    public int buff_vie;
    public float duree_buff;
    public RessourcePlayer player;

    public BuffType buff;
    
    public enum BuffType{
        Heal,
        Speed,
        Revolver,
        M1,
        PM
    }

    public void heal_player(){
        player.gagner_vie(buff_vie);
    }

    public void speed_player(){
        Debug.Log("speed player");
        player.gagner_vitesse(duree_buff);
    }

    public void revolver_player(){
        player.gagner_revolver();
    }

    public void M1_player(){
        player.gagner_M1();
    }

    public void PM_player(){
        player.gagner_PM();
    }

    public void Interact(){
        Debug.Log("interact");
        if(player.argent >= prix){
            player.perdre_argent(prix);
            if(buff == BuffType.Heal){
                heal_player();
            }
            if(buff == BuffType.Speed){
                speed_player();
            }
            if(buff == BuffType.Revolver){
                revolver_player();
            }
            if(buff == BuffType.M1){
                M1_player();
            }
            if(buff == BuffType.PM){
                PM_player();
            }
        }
    }
}
