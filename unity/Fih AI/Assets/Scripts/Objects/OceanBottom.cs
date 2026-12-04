
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class OceanBottom : MonoBehaviour
{
    [SerializeField] private float m_deathPenalty = -1f;

    private void Awake() {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other) {
        Fih fih = other.GetComponentInParent<Fih>();
        if (fih == null) return;

        FihAgentController agent = fih.GetComponent<FihAgentController>();

        if (agent == null || !agent.enabled) return;

        agent.Die(m_deathPenalty);
    }
}
