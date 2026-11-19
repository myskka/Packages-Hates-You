using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider))]
public class OneWayBoxCollider : MonoBehaviour
{
    [Tooltip("The direction that the other object should be coming from for entry.")]
    [SerializeField]
    private Vector3 entryDirection = Vector3.up;
    [Tooltip("Should the entry direction be used as a local direction?")]
    [SerializeField]
    private bool localDirection = false;
    [Tooltip("How large should the trigger be in comparison to the original collider?")]
    [SerializeField]
    private Vector3 triggerScale = Vector3.one * 1.25f;
    [Tooltip("The collision will activate only when the penetration depth of the intruder is smaller than this threshold.")]
    [SerializeField]
    private float penetrationDepthThreshold = 0.2f;

    private new BoxCollider collider = null;
    private BoxCollider collisionCheckTrigger = null;
    private Collider droppingCollider = null;
    private Coroutine dropRoutine = null;

    public Vector3 PassthroughDirection => localDirection ? transform.TransformDirection(entryDirection.normalized) : entryDirection.normalized;
    public Levels levels;

    private void Awake()
    {
        collider = GetComponent<BoxCollider>();

        collisionCheckTrigger = gameObject.AddComponent<BoxCollider>();
        collisionCheckTrigger.size = new Vector3(
            collider.size.x * triggerScale.x,
            collider.size.y * triggerScale.y,
            collider.size.z * triggerScale.z
        );
        collisionCheckTrigger.center = collider.center;
        collisionCheckTrigger.isTrigger = true;
    }

    private void OnValidate()
    {
        collider = GetComponent<BoxCollider>();
        collider.isTrigger = false;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other == droppingCollider)
            return;

        TryIgnoreCollision(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == droppingCollider)
        {
            StopDropThrough();
        }
    }

    public void AllowDropThrough(Collider intruder, float duration = 0.25f)
    {
        if (intruder == null || collider == null)
            return;

        if (dropRoutine != null)
        {
            StopCoroutine(dropRoutine);
        }

        droppingCollider = intruder;
        Physics.IgnoreCollision(collider, intruder, true);
        dropRoutine = StartCoroutine(ResetDropThroughAfterDelay(intruder, duration));
    }

    private IEnumerator ResetDropThroughAfterDelay(Collider intruder, float duration)
    {
        yield return new WaitForSeconds(duration);
        StopDropThrough(intruder);
    }

    private void StopDropThrough(Collider specificIntruder = null)
    {
        Collider target = specificIntruder != null ? specificIntruder : droppingCollider;
        if (target != null && collider != null)
        {
            Physics.IgnoreCollision(collider, target, false);
        }

        if (target == droppingCollider)
        {
            droppingCollider = null;
            dropRoutine = null;
        }
    }

    public void TryIgnoreCollision(Collider other)
    {
        if (other == droppingCollider)
            return;

        if (Physics.ComputePenetration(
            collisionCheckTrigger, collisionCheckTrigger.bounds.center, transform.rotation,
            other, other.bounds.center, other.transform.rotation,
            out Vector3 collisionDirection, out float penetrationDepth))
        {
            float dot = Vector3.Dot(PassthroughDirection, collisionDirection);

            if (dot < 0)
            {
                if (penetrationDepth < penetrationDepthThreshold)
                {
                    Physics.IgnoreCollision(collider, other, false);
                }
            }
            else
            {
                Physics.IgnoreCollision(collider, other, true);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (collider == null)
            collider = GetComponent<BoxCollider>();

        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.TransformPoint(collider.center), PassthroughDirection * 2);

        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.TransformPoint(collider.center), -PassthroughDirection * 2);
    }
}