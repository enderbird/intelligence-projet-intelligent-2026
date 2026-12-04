
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Fih : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private float m_angularAcceleration = 5f;
    [SerializeField] private float m_maxAngularSpeed = 3f;

    private Vector3 m_rotationDirection;

    /* - - - - - - - - - - - - - - - - - - - - */
    private Rigidbody m_rigidbody;
    private Vector3 m_movementDirection;

    public Rigidbody Rigidbody => m_rigidbody;

    /* - - - - - - - - - - - - - - - - - - - - */
    [Header("Movement")]
    [SerializeField] private float m_moveAcceleration = 8f;
    [SerializeField] private float m_maxSpeed = 5f;

    [Header("Water Physics")]
    [Range(0f, 1f)]
    [SerializeField] private float m_buoyancy = 0.95f;

    [SerializeField] private float m_waterDrag = 1.2f;
    [SerializeField] private float m_waterQuadraticDrag = 0.08f;

    [Header("Rotation")]
    [SerializeField] private float m_angularDrag = 2.5f;

    /* - - - - - - - - - - - - - - - - - - - - */
    private void Awake()
    {
        m_rigidbody = GetComponent<Rigidbody>();

        // Physics will be calculated manually.
        m_rigidbody.useGravity = false;
        m_rigidbody.linearDamping = 0f;
        m_rigidbody.angularDamping = 0f;
    }

    private void FixedUpdate()
    {
        float deltaTime = Time.fixedDeltaTime;

        // 1. Swimming force
        Vector3 movementForce = m_movementDirection * m_moveAcceleration;

        m_rigidbody.AddForce(movementForce, ForceMode.Acceleration);

        // 2. Gravity and buoyancy
        Vector3 effectiveGravity = Physics.gravity * (1f - m_buoyancy);

        m_rigidbody.AddForce(effectiveGravity, ForceMode.Acceleration);

        // 3. Water resistance (linear + quadratic)
        Vector3 velocity = m_rigidbody.linearVelocity;

        Vector3 waterResistance =
            -velocity * m_waterDrag
            - velocity * velocity.magnitude * m_waterQuadraticDrag;

        m_rigidbody.AddForce(waterResistance, ForceMode.Acceleration);

        // 4. Maximum swimming speed
        if (m_rigidbody.linearVelocity.sqrMagnitude > m_maxSpeed * m_maxSpeed)
        {
            m_rigidbody.linearVelocity =
                m_rigidbody.linearVelocity.normalized * m_maxSpeed;
        }

        // 5. Angular resistance
        float rotationDamping = Mathf.Exp(-m_angularDrag * deltaTime);

        m_rigidbody.angularVelocity *= rotationDamping;


        // 6. Rotational control
        m_rigidbody.AddRelativeTorque(
            m_rotationDirection * m_angularAcceleration,
            ForceMode.Acceleration
        );

        // Limit angular velocity
        if (m_rigidbody.angularVelocity.sqrMagnitude >
            m_maxAngularSpeed * m_maxAngularSpeed)
        {
            m_rigidbody.angularVelocity =
                m_rigidbody.angularVelocity.normalized * m_maxAngularSpeed;
        }
    }

    public void Bouger(Vector3 direction)
    {
        m_movementDirection = Vector3.ClampMagnitude(direction, 1f);
    }

    public void Tourner(Vector3 direction)
    {
        m_rotationDirection = Vector3.ClampMagnitude(direction, 1f);
    }

    public void Arreter(bool reinitialiserRotation = false)
    {
        m_movementDirection = Vector3.zero;
        m_rotationDirection = Vector3.zero;

        m_rigidbody.linearVelocity = Vector3.zero;
        m_rigidbody.angularVelocity = Vector3.zero;

        if (reinitialiserRotation)
        {
            m_rigidbody.rotation = Quaternion.identity;
        }
    }
}
