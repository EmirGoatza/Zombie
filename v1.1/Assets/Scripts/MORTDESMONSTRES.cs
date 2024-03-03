using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MORTDESMONSTRES : MonoBehaviour
{
    // Start is called before the first frame update
    
    public GameObject FrappeDeChine2;

    public void Mourir(){  
        GameObject go  = Instantiate(FrappeDeChine2, gameObject.transform.position , Quaternion.identity);
        Destroy(go,.8f);
        Destroy(gameObject);

    }
    // Update is called once per frame
    
}
