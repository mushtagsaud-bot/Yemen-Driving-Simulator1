using UnityEngine;

namespace YemenDrivingSimulator.Presentation
{
    public sealed class VehicleChaseCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Rigidbody targetBody;
        [SerializeField, Min(0f)] private float distance = 7f;
        [SerializeField, Min(0f)] private float height = 3.2f;
        [SerializeField, Min(0f)] private float lookAhead = 2f;
        [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.18f;
        [SerializeField, Min(0f)] private float rotationSharpness = 8f;
        [SerializeField, Min(0.01f)] private float collisionRadius = 0.25f;

        private Vector3 positionVelocity;

        public void SetTarget(Transform vehicle, Rigidbody body)
        {
            target = vehicle;
            targetBody = body;
        }

        private void LateUpdate()
        {
            if (target == null && targetBody != null)
            {
                target = targetBody.transform;
            }

            if (target == null)
            {
                return;
            }

            Vector3 focusPoint = target.position + Vector3.up * 1.05f
                                 + target.forward * lookAhead;
            Vector3 desiredPosition = target.position - target.forward * distance
                                      + Vector3.up * height;

            if (Physics.SphereCast(
                    focusPoint,
                    collisionRadius,
                    (desiredPosition - focusPoint).normalized,
                    out RaycastHit hit,
                    Vector3.Distance(focusPoint, desiredPosition),
                    Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(target))
            {
                desiredPosition = focusPoint
                                  + (desiredPosition - focusPoint).normalized
                                  * Mathf.Max(0.5f, hit.distance - collisionRadius);
            }

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref positionVelocity,
                positionSmoothTime);

            Quaternion desiredRotation = Quaternion.LookRotation(focusPoint - transform.position);
            float blend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, blend);
        }

        private void OnValidate()
        {
            distance = Mathf.Max(0f, distance);
            height = Mathf.Max(0f, height);
            positionSmoothTime = Mathf.Max(0.01f, positionSmoothTime);
            collisionRadius = Mathf.Max(0.01f, collisionRadius);
        }
    }
}
