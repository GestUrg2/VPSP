using UnityEngine;

namespace VPSP.Prototype
{
    [RequireComponent(typeof(Rigidbody))]
    public class VPSPVehicleController : MonoBehaviour
    {
        [Header("Motorisation")]
        [SerializeField] private float acceleration = 10500f;
        [SerializeField] private float braking = 17000f;
        [SerializeField] private float maxSpeedKmh = 115f;

        [Header("Direction")]
        [SerializeField] private float steeringLowSpeed = 68f;
        [SerializeField] private float steeringHighSpeed = 22f;
        [SerializeField] private float lateralGrip = 5.5f;

        private Rigidbody body;

        private float throttle;
        private float steering;

        public float SpeedKmh =>
            body != null ? body.velocity.magnitude * 3.6f : 0;

        public bool BeaconsOn { get; private set; }
        public bool TwoToneOn { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();

            body.interpolation = RigidbodyInterpolation.Interpolate;

            body.collisionDetectionMode =
                CollisionDetectionMode.ContinuousDynamic;
        }

        private void Update()
        {
            throttle =
                (Input.GetKey(KeyCode.Z) ||
                 Input.GetKey(KeyCode.UpArrow) ? 1f : 0f)
                -
                (Input.GetKey(KeyCode.S) ||
                 Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);

            steering =
                (Input.GetKey(KeyCode.D) ||
                 Input.GetKey(KeyCode.RightArrow) ? 1f : 0f)
                -
                (Input.GetKey(KeyCode.Q) ||
                 Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);

            if (Input.GetKeyDown(KeyCode.G))
                BeaconsOn = !BeaconsOn;

            if (Input.GetKeyDown(KeyCode.T))
                TwoToneOn = !TwoToneOn;

            if (Input.GetKeyDown(KeyCode.R))
                ResetVehicle();
        }

        private void FixedUpdate()
        {
            Vector3 localVelocity =
                transform.InverseTransformDirection(body.velocity);

            float speed = body.velocity.magnitude;

            float steerAngle = Mathf.Lerp(
                steeringLowSpeed,
                steeringHighSpeed,
                Mathf.Clamp01(speed / 28f)
            );

            float forwardSpeed =
                Vector3.Dot(body.velocity, transform.forward);

            if (throttle > 0 && forwardSpeed * 3.6f < maxSpeedKmh)
            {
                body.AddForce(
                    transform.forward * acceleration,
                    ForceMode.Force
                );
            }
            else if (throttle < 0)
            {
                body.AddForce(
                    -transform.forward * braking,
                    ForceMode.Force
                );
            }

            if (Input.GetKey(KeyCode.Space))
            {
                body.AddForce(
                    -body.velocity.normalized * braking * .7f,
                    ForceMode.Force
                );
            }

            if (Mathf.Abs(forwardSpeed) > .7f)
            {
                Quaternion rotation = Quaternion.Euler(
                    0,
                    steering * steerAngle *
                    Time.fixedDeltaTime *
                    Mathf.Sign(forwardSpeed),
                    0
                );

                body.MoveRotation(body.rotation * rotation);
            }

            Vector3 lateralVelocity =
                transform.right * localVelocity.x;

            body.AddForce(
                -lateralVelocity * lateralGrip,
                ForceMode.Acceleration
            );

            body.AddForce(
                Vector3.down * speed * speed * .025f,
                ForceMode.Force
            );
        }

        public void ResetVehicle()
        {
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;

            transform.SetPositionAndRotation(
                new Vector3(0, .8f, -70),
                Quaternion.identity
            );
        }
    }
}