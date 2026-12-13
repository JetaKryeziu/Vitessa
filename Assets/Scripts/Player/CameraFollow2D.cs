using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f);
    [SerializeField] private float smoothSpeed = 10f;
    [SerializeField] private bool snapOnEnable = true;

    private void Awake()
    {
        offset.z = -10f;
        ResolveTarget();
    }

    private void OnEnable()
    {
        ResolveTarget();
        if (snapOnEnable && target != null)
        {
            transform.position = target.position + offset;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            ResolveTarget();
            if (target == null)
            {
                return;
            }
        }

        Vector3 desiredPosition = target.position + offset;
        desiredPosition.z = -10f;

        if (smoothSpeed <= 0f)
        {
            transform.position = desiredPosition;
        }
        else
        {
            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                1f - Mathf.Exp(-smoothSpeed * Time.deltaTime)
            );
        }
    }

    private void ResolveTarget()
    {
        if (target != null)
        {
            return;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            target = playerObj.transform;
        }
    }
}