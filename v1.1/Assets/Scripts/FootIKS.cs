using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootIKS : MonoBehaviour
{
    [Header("Foot Parameters")]
    public Transform target;
    public Transform targetPrediction;
    public Transform restPrediction;
    public Transform forwardPrediction;
    public Transform backwardPrediction;
    public Transform foot;
    public FootIKS otherFoot;
    float lerp;
    Quaternion currentRota;
    Vector3 targetPoint;
    Vector3 nextTargetPoint;
    Vector3 oldPosition;
    Quaternion footIKRotation;

    
    [Header("Step Parameters")]
    [SerializeField] float speed = 1;
    public AnimationCurve stepCurve;
    public float stepHeight = 0.5f;
    public float distanceBetweenSteps = 0.3f;
    float time;
    public bool gauche;
    public bool avance;
    public bool recule;
    private float lastActionTime = 0f;
    private float delayDuration = 2f;
    private bool reset;
    private int direction;


    [Header("References")]
    public Transform body;
    public LayerMask whatIsGround;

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
        

        currentRota = targetPrediction.rotation;

        footIKRotation = target.rotation;
        avance = recule = false;
        reset = false;
    }

    // Update is called once per frame
    void Update()
    {
        // on met à jour les positions des pieds
        target.transform.position = targetPoint;


        // on met à jours les rotation des pieds
        Quaternion newRotation = targetPrediction.rotation;

        // Prediction 
        RaycastHit hit;
        if(Physics.Raycast(targetPrediction.position + Vector3.up * 3, Vector3.down, out hit, 6, whatIsGround)){
            Debug.DrawRay(targetPrediction.position + Vector3.up * 3, Vector3.down, Color.green);
            targetPrediction.position = hit.point;
            footIKRotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * targetPrediction.rotation;
        }

        if(Physics.Raycast(forwardPrediction.position + Vector3.up * 3, Vector3.down, out hit, 6, whatIsGround)){
            Debug.DrawRay(forwardPrediction.position + Vector3.up * 3, Vector3.down * 6, Color.blue);
            forwardPrediction.position = hit.point;
            // footrota = Quaternion.LookRotation(forwardPrediction.forward, hit.normal);
        }

        if(Physics.Raycast(backwardPrediction.position + Vector3.up * 3, Vector3.down, out hit, 6, whatIsGround)){
            Debug.DrawRay(backwardPrediction.position + Vector3.up * 3, Vector3.down * 6, Color.red);
            backwardPrediction.position = hit.point;
            // footrota = Quaternion.LookRotation(forwardPrediction.forward, hit.normal);
        }

        if(Physics.Raycast(restPrediction.position + Vector3.up * 3, Vector3.down, out hit, 6, whatIsGround)){
            Debug.DrawRay(restPrediction.position + Vector3.up * 3, Vector3.down * 6, Color.green);
            restPrediction.position = hit.point;
            // footrota = Quaternion.LookRotation(forwardPrediction.forward, hit.normal);
        }


        if (Input.GetKey(KeyCode.W)){
            // Debug.Log("Avance");
            avance = true;
            recule = false;
            lastActionTime = Time.time;
        } 

        else if (Input.GetKey(KeyCode.S)) {
            // Debug.Log("Recule");
            avance = false;
            recule = true;
            lastActionTime = Time.time;
        }

        if (avance) {
            targetPrediction.position = forwardPrediction.position;
            footIKRotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * targetPrediction.rotation;
        }

        if (recule) {
            targetPrediction.position = backwardPrediction.position;
            footIKRotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * targetPrediction.rotation;
        }

        if (!avance && !recule && Time.time - lastActionTime >= delayDuration && targetPrediction.position != restPrediction.position) {
            // targetPrediction.position = restPrediction.position;
            targetPrediction.position = restPrediction.position;
            footIKRotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * targetPrediction.rotation;
            lastActionTime = Time.time;
            reset = true;
        }

        // On calcule pour chaque pied la distance entre sa position et sa target de prediction
        float distance = Vector3.Distance(target.transform.position, targetPrediction.position);

         // On fait bouger notre pied
        if ((distance > distanceBetweenSteps && !otherFoot.IsMoving() && lerp >= 1) || (newRotation != currentRota  && !otherFoot.IsMoving() && lerp >= 1)) //|| reset)
        {
            lerp = 0;
            nextTargetPoint = targetPrediction.position;
            currentRota = newRotation;
            reset = false;
            direction = body.InverseTransformPoint(hit.point).z > body.InverseTransformPoint(nextTargetPoint).z ? -1 : 1;
            // Debug.Log(direction);
        }

        Quaternion t = Quaternion.LookRotation(target.up, hit.normal);
        Debug.DrawRay(target.position, hit.normal * 10f, Color.blue);
        Debug.DrawRay(target.position, target.up * 10f, Color.red);

        if (lerp < 1){
            Vector3 tempPosition = Vector3.Lerp(oldPosition,nextTargetPoint, lerp);
            tempPosition.y += Mathf.Sin(lerp * Mathf.PI) * stepHeight;
            targetPoint = tempPosition;
            target.rotation = footIKRotation;
            lerp += Time.deltaTime * speed;
        }

        else oldPosition = nextTargetPoint;
        
        if (oldPosition == nextTargetPoint){ 
            // Debug.Log("Statique"); 
            avance = false;
            recule = false;
        }

        

        if (body.InverseTransformPoint(hit.point).z == body.InverseTransformPoint(nextTargetPoint).z && !gauche && (body.InverseTransformPoint(hit.point).x != body.InverseTransformPoint(nextTargetPoint).x)){
            Debug.Log("Ralentis ma vitesse wsh Old" + oldPosition);
            Debug.Log("Ralentis ma vitesse wsh next " + nextTargetPoint);
        }
    }

    public bool IsMoving()
    {
        return lerp < 1;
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
