using UnityEngine;
using UnityEngine.InputSystem;

public class SpiderMovement : MonoBehaviour
{

    public InputAction clickAction;
    public float moveSpeed = 5f;
    private bool isMoving = false;

    LayerMask layerMask;

    void Awake()
    {
        layerMask = LayerMask.GetMask("Ground");
    }


    private void OnEnable()
    {
        clickAction.Enable();
    }

    private void OnDisable()
    {
        clickAction.Disable();
    }

    void Update()
    {
        if (clickAction.triggered && !isMoving)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {
                Vector3 targetPosition = hit.point;
                StartCoroutine(MoveToTarget(targetPosition));
            }
        }
    }  

    private System.Collections.IEnumerator MoveToTarget(Vector3 targetPosition)
    {
        isMoving = true;
        Vector3 actualTargetPosition = new Vector3(targetPosition.x, transform.position.y, targetPosition.z); // Keep the spider upright
        while (Vector3.Distance(transform.position, actualTargetPosition) > 0.1f)
        {
            actualTargetPosition = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
            transform.position = Vector3.MoveTowards(transform.position, actualTargetPosition, moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(Vector3.ProjectOnPlane(actualTargetPosition - transform.position,transform.up) , transform.up), moveSpeed * Time.deltaTime); // Rotate to face the target
            yield return null;
        }
        isMoving = false;
    }

}
