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
        Damage,
        Revolver,
        M1,
        PM
    }

    public void heal_player(){
        player.gagner_vie(buff_vie);
    }

    public void damage_player(){
        Debug.Log("chacou chacou " + duree_buff);
        player.gagner_damage(duree_buff);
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
        player.set_prix(prix);
        if(player.argent >= prix){
            if(buff == BuffType.Heal){
                heal_player();
            }
            if(buff == BuffType.Damage){
                damage_player();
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
