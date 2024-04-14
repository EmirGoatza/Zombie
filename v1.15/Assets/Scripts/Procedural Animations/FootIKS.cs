using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootIKS : MonoBehaviour
{
    [Header("Foot Parameters")]
    public Transform target;
    public Transform targetPrediction;
    public Transform restPrediction;
    public Transform foot;
    public FootIKS[] otherFoot;
    float lerp;
    Quaternion currentRota;
    Vector3 targetPoint;
    Vector3 nextTargetPoint;
    Vector3 oldPosition;
    Quaternion footIKRotation;

    
    [Header("Step Parameters")]
    [SerializeField] float speed = 1;
    public float stepHeight = 0.5f;
    public float distanceBetweenSteps = 0.3f;
    public float stepLength = 0.2f;
    float time;
    private bool avance;
    private bool recule;
    private bool gauche;
    private bool droit;
    private bool moved;
    private float lastActionTime = 0f;
    private float delayDuration = 0.8f;
    private bool reset;
    private int direction;
    private float distanceSteps;


    [Header("References")]
    public Transform body;
    public PlayerMovement PlayerMovement;
    public LayerMask whatIsGround;
    private float characterSpeed;

    // Start is called before the first frame update
    void Start()
    {
        lerp = 1;

        RaycastHit hit;

        if(Physics.Raycast(foot.position + Vector3.up * 3, Vector3.down, out hit, 6, whatIsGround))
            target.transform.position = hit.point;
        
        targetPoint = target.transform.position;
        nextTargetPoint = oldPosition = target.transform.position;
        targetPrediction.position = targetPoint;
        restPrediction.position = targetPoint;
        

        currentRota = targetPrediction.rotation;

        footIKRotation = target.rotation;
        avance = recule = droit = gauche = moved = false;
        reset = false;

        distanceSteps = distanceBetweenSteps;
        characterSpeed = PlayerMovement.moveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        // on met à jour les positions des pieds
        target.position = targetPoint;

        // on met à jours les rotation des pieds
        Quaternion newRotation = targetPrediction.rotation;

        if (PlayerMovement.isSprinting()){
            characterSpeed = 80.0f;
            this.speed = 4.2f;
            distanceSteps = 0.65f;
            this.stepLength = 0.98f;
            this.stepHeight = 0.68f;
        }

        else {
            characterSpeed = 35.0f;
            this.speed = 2.5f;
            distanceSteps = 0.3f;
            this.stepLength = 0.65f;
            this.stepHeight = 0.5f;
        }

        // Prediction 
        RaycastHit hit;
        if(Physics.Raycast(targetPrediction.position + Vector3.up * 3, Vector3.down, out hit, 6, whatIsGround)){
            Debug.DrawRay(targetPrediction.position + Vector3.up * 3, Vector3.down, Color.green);
            targetPrediction.position = hit.point;
            footIKRotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * targetPrediction.rotation;
        }

        if(Physics.Raycast(restPrediction.position + Vector3.up * 3, Vector3.down, out hit, 6, whatIsGround)){
            Debug.DrawRay(restPrediction.position + Vector3.up * 3, Vector3.down * 6, Color.green);
            restPrediction.position = hit.point;
        }

        if (Input.GetKey(KeyCode.W)){
            avance = true;
            recule = false;
            moved = true;
            lastActionTime = Time.time;
        } 

        else if (Input.GetKey(KeyCode.S)) {
            avance = false;
            recule = true;
            moved = true;
            lastActionTime = Time.time;
        }

        else { 
            avance = recule = false;
        }

        if (Input.GetKey(KeyCode.D)){
            if (PlayerMovement.isSprinting() && !(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))){
                Debug.Log("Ta gueule stp");
                distanceBetweenSteps = 0.2f;
                PlayerMovement.moveSpeed = characterSpeed / 2;
            }
            else {
                distanceBetweenSteps = distanceSteps;
                PlayerMovement.moveSpeed = characterSpeed;
            }
            droit = true;
            gauche = false;
            moved = true;
            lastActionTime = Time.time;
        }
        
        else if (Input.GetKey(KeyCode.A)){
            if (PlayerMovement.isSprinting() && !(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))){
                distanceBetweenSteps = 0.2f;
                PlayerMovement.moveSpeed = characterSpeed / 2;
            }
            else {
                distanceBetweenSteps = distanceSteps;
                PlayerMovement.moveSpeed = characterSpeed;
            }
            gauche = true;
            droit = false;
            moved = true;
            lastActionTime = Time.time;
        }

        else {
            distanceBetweenSteps = distanceSteps;
            PlayerMovement.moveSpeed = characterSpeed;
            droit = false;
            gauche = false;
        }

        if (avance || recule || gauche || droit) {
           // targetPrediction.position = forwardPrediction.position;
            footIKRotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * targetPrediction.rotation;
            moved = true;
        }
        
        if (moved && Time.time - lastActionTime >= delayDuration && target.position != restPrediction.position) {
            targetPrediction.position = restPrediction.position;
            footIKRotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * targetPrediction.rotation;
            lastActionTime = Time.time;
            reset = true;
            moved = false;
        }


        // On calcule pour chaque pied la distance entre sa position et sa target de prediction
        float distance = Vector3.Distance(target.transform.position, targetPrediction.position);
        float angleDifference = Quaternion.Angle(currentRota, newRotation);

         // On fait bouger notre pied
        if ((distance > distanceBetweenSteps && !IsOtherFootMoving() && lerp >= 1) || 
            (Mathf.Abs(angleDifference) > 30 /*newRotation != currentRota*/  && !IsOtherFootMoving() && lerp >= 1) || 
            (reset && !IsOtherFootMoving() && lerp >= 1))
        {
            lerp = 0;
            float decalage,dec = stepLength;
            decalage = stepLength/1.2f;

            if (PlayerMovement.isSprinting())
                dec = stepLength/2;

            if (avance && droit) nextTargetPoint = targetPrediction.position + ((body.forward * decalage) + (body.right * decalage));
            else if (avance && gauche) nextTargetPoint = targetPrediction.position + ((body.forward * decalage) + (body.right * decalage * -1));
            else if (recule && droit) nextTargetPoint = targetPrediction.position + ((body.forward * decalage * -1) + (body.right * decalage));
            else if (recule && gauche) nextTargetPoint = targetPrediction.position + ((body.forward * decalage * -1) + (body.right * decalage * -1));
            else if (avance) nextTargetPoint = targetPrediction.position + (body.forward * stepLength);
            else if (recule) nextTargetPoint = targetPrediction.position + (body.forward * stepLength * -1);
            else if (droit) nextTargetPoint = targetPrediction.position + (body.right * dec);
            else if (gauche) nextTargetPoint = targetPrediction.position + (body.right * dec * -1);
            else nextTargetPoint = targetPrediction.position;
            currentRota = newRotation;
            reset = false;
        }


        if (lerp < 1){
            Vector3 tempPosition = Vector3.Lerp(oldPosition,nextTargetPoint, lerp);
            tempPosition.y += Mathf.Sin(lerp * Mathf.PI) * stepHeight;
            targetPoint = tempPosition;
            target.rotation = footIKRotation;
            lerp += Time.deltaTime * speed;
        }

        else oldPosition = nextTargetPoint;
    }

    public bool IsMoving()
    {
        return lerp < 1;
    }

    private bool IsOtherFootMoving()
    {
        foreach (FootIKS foot in otherFoot)
        {
            if (foot.IsMoving())
            {
                return true;
            }
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        // Gizmos.color = Color.red;
        // Gizmos.DrawSphere(newPosition, 0.05f);
        // Gizmos.color= Color.blue;
        // Gizmos.DrawSphere(Vector3.Lerp(transform.position, otherFoot.transform.position, 0.5f), 0.09f);
        // Gizmos.color = Color.green;
        // Gizmos.DrawSphere(transform.position, 0.09f);
        // Gizmos.color = Color.yellow;
        // Gizmos.DrawSphere(otherFoot.transform.position, 0.09f);
    }

}