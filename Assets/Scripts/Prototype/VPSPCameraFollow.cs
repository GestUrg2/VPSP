using UnityEngine;

namespace VPSP.Prototype
{
    public class VPSPCameraFollow : MonoBehaviour
    {
        [Header("Caméra extérieure")]
        [SerializeField]
        private Vector3 chaseOffset =
            new Vector3(0, 5.2f, -9.5f);

        [SerializeField] private float smooth = 5f;

        private Transform target;
        private bool cockpit;

        public void SetTarget(Transform value)
        {
            target = value;
        }

        private void Start()
        {
            if (target != null)
            {
                transform.position =
                    target.TransformPoint(chaseOffset);

                transform.LookAt(
                    target.position + Vector3.up * 1.5f
                );
            }
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            if (Input.GetKeyDown(KeyCode.C))
                cockpit = !cockpit;

            Vector3 desiredPosition;

            Quaternion desiredRotation;

            if (cockpit)
            {
                desiredPosition = target.TransformPoint(
                    new Vector3(0, 2.05f, .65f)
                );

                desiredRotation = target.rotation;
            }
            else
            {
                desiredPosition =
                    target.TransformPoint(chaseOffset);

                desiredRotation = Quaternion.LookRotation(
                    target.position +
                    Vector3.up * 1.5f -
                    transform.position
                );
            }

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                Time.deltaTime * smooth
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                Time.deltaTime * smooth
            );
        }
    }
}