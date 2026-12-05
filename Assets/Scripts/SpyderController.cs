using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class LegState
{
    public bool isStepping;
    public Vector3 stepStart;
    public Vector3 stepEnd;
    public float stepProgress;
}

public class SpyderController : MonoBehaviour
{
    public Transform[] ikTargets;
    public Transform[] homeTransforms;

    public LayerMask groundLayerMask;
    public float rayStartHeight = 1f;
    public float maxRayDistance = 3f;
    public float footOffset = 0.02f;

    public List<LegState> legStates;
    public float stepDuration = 0.2f;

    public float stepThreshold = 0.3f;
    public float breathingAmplitude = 0.5f;
    public float breathingFrequency = 1f;
    public float bodyHeightOffset = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i=0;i<ikTargets.Length;i++)
        {
            RaycastHit hit;
            if(Physics.Raycast(homeTransforms[i].position + new Vector3(0,rayStartHeight,0), Vector3.down, out hit, maxRayDistance, groundLayerMask))
            {
                Debug.Log("Did hit");
                
                ikTargets[i].position = hit.point + Vector3.up * footOffset;

            }
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        for(int i=0;i<ikTargets.Length;i++)
        {
            RaycastHit hit;
            if(Physics.Raycast(homeTransforms[i].position + new Vector3(0,rayStartHeight,0), Vector3.down, out hit, maxRayDistance, groundLayerMask))
            {            
                // move the ik target to the hit point if it's too far from the home position 
                if(Vector3.Distance(homeTransforms[i].position, ikTargets[i].position) > stepThreshold)
                {
                    ikTargets[i].position = hit.point + Vector3.up * footOffset;
                } 
            }
            Debug.DrawRay(homeTransforms[i].position + new Vector3(0,rayStartHeight,0), Vector3.down, Color.yellow);
        }

        float bodyPosition = BodyYPos() + bodyHeightOffset;
        transform.position = Vector3.Lerp(transform.position, new Vector3(transform.position.x, bodyPosition, transform.position.z), Time.fixedDeltaTime * 5f);
    }

    float BodyYPos()
    {
        
        Vector3 center = Vector3.zero;
        foreach(var leg in ikTargets)
        {
            center += leg.position;
        }
        float averageY = center.y / ikTargets.Length;
        averageY += Mathf.Sin(Time.time * breathingFrequency) * breathingAmplitude; // Add a sine wave for a subtle up and down motion
        return averageY;
    }
}
