using System;
using UnityEngine;

namespace EgyptBetweenWorlds.CameraSystem
{
    /// <summary>LateUpdate follow camera with sphere-cast obstruction handling.</summary>
    public sealed class ThirdPersonCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.55f, 0f);
        [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 0.6f, -4.2f);
        [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.08f;
        [SerializeField, Min(0.01f)] private float rotationSharpness = 12f;
        [SerializeField, Min(0.05f)] private float collisionRadius = 0.22f;
        [SerializeField, Min(0.1f)] private float collisionPadding = 0.15f;
        [SerializeField] private LayerMask obstructionLayers = ~0;

        private Vector3 positionVelocity;
        private RaycastHit[] hitBuffer = new RaycastHit[16];

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 focusPoint = target.position + target.TransformDirection(targetOffset);
            Vector3 desiredPosition = target.TransformPoint(cameraOffset);
            Vector3 fromFocus = desiredPosition - focusPoint;
            float desiredDistance = fromFocus.magnitude;

            if (desiredDistance > 0.001f)
            {
                int hitCount = Physics.SphereCastNonAlloc(focusPoint, collisionRadius,
                    fromFocus.normalized, hitBuffer, desiredDistance, obstructionLayers,
                    QueryTriggerInteraction.Ignore);

                Array.Sort(hitBuffer, 0, hitCount, RaycastHitDistanceComparer.Instance);
                for (int i = 0; i < hitCount; i++)
                {
                    Collider hitCollider = hitBuffer[i].collider;
                    if (hitCollider == null || hitCollider.transform.IsChildOf(target) ||
                        target.IsChildOf(hitCollider.transform))
                        continue;

                    desiredPosition = focusPoint + fromFocus.normalized *
                        Mathf.Max(0.1f, hitBuffer[i].distance - collisionPadding);
                    break;
                }
            }

            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition,
                ref positionVelocity, positionSmoothTime);

            Quaternion desiredRotation = Quaternion.LookRotation(focusPoint - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
                1f - Mathf.Exp(-rotationSharpness * Time.deltaTime));
        }

        public void SetTarget(Transform newTarget) { target = newTarget; }

        private sealed class RaycastHitDistanceComparer : System.Collections.Generic.IComparer<RaycastHit>
        {
            public static readonly RaycastHitDistanceComparer Instance = new RaycastHitDistanceComparer();
            public int Compare(RaycastHit a, RaycastHit b) { return a.distance.CompareTo(b.distance); }
        }
    }
}
