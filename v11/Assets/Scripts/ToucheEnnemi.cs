using System.Collections;
using System.Collections.Generic;
using UnityEngine;





public class ToucheEnnemi : MonoBehaviour

{   

    public GameObject FrappeDeChine;
    public GameObject FrappeDeChine2;

    public void AdamYassin(Collider AYN) {

            GameObject xD =Instantiate(FrappeDeChine, AYN.transform.position , Quaternion.identity);
            Destroy(xD,.5f);
            print("frappeProvenantDuTieks me fait mal"); 
            //iTween.PunchPosition(gameObject,Vector3.back * 5, 2.5f);
            //iTween.PunchRotation(gameObject,Vector3.back * 15, .5f);
            iTween.PunchScale(gameObject,new Vector3(1.2f,1.2f,1.2f), .8f);

    }
        
    




    private void OnCollisionEnter(Collision collision) {

        if(collision.gameObject.tag == "degats") {

            GameObject xD =Instantiate(FrappeDeChine, collision.transform.position , Quaternion.identity);
            Destroy(xD,.5f);
            print("frappeProvenantDuTieks me fait mal"); 
            //iTween.PunchPosition(gameObject,Vector3.back * 5, 2.5f);
            //iTween.PunchRotation(gameObject,Vector3.back * 15, .5f);
            iTween.PunchScale(gameObject,new Vector3(1.2f,1.2f,1.2f), .8f);
        }
        



        if(collision.gameObject.tag == "monstre") {

             GameObject go  = Instantiate(FrappeDeChine2, collision.transform.position , Quaternion.identity);
             Destroy(go,.8f);
            
            Destroy(collision.gameObject,.1f);
        }
        
    }

    
}

//OnControllerColliderHit quand ça sera le personnage et non un cube