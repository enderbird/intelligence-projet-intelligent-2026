using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Fih : MonoBehaviour
{
    /* - - - - - - - - - - - - - - - - - - - - */
    private Rigidbody m_rigidbody;

    [SerializeField] private float m_moveSpeed = 5f;

    public Rigidbody Rigidbody => m_rigidbody;

    private void Awake() {
        m_rigidbody = GetComponent<Rigidbody>();
        m_rigidbody.useGravity = true;
    }

    public void Bouger(Vector3 direction) {
        direction = Vector3.ClampMagnitude(direction, 1f);

        m_rigidbody.linearVelocity = direction * m_moveSpeed;
    }

    public void Arreter() {
        m_rigidbody.linearVelocity = Vector3.zero;
        m_rigidbody.angularVelocity = Vector3.zero;
    }
}
