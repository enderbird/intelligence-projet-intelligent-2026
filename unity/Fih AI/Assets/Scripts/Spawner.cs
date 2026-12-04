
using UnityEngine;

public abstract class Spawner : MonoBehaviour
{
    [Header("Spawner")]
    [SerializeField] protected GameObject m_prefabObject;

    [SerializeField] private Vector3 m_spawnArea = new Vector3(5f, 2f, 5f);
    private Vector3 m_initialPosition;

    protected float m_timer = 0f;

    protected virtual void Awake() {
        if (m_prefabObject == null)
        {
            Debug.LogError($"{name}: No prefab assigned to Spawner!", this);
            enabled = false;
            return;
        }

        m_initialPosition = transform.position;
    }

    protected virtual void Update() {
        m_timer += Time.deltaTime;
    }

    public virtual void ResetSpawner(){
        // Choose a random position around the initial position
        Vector3 randomOffset = new Vector3(
            Random.Range(-m_spawnArea.x / 2f, m_spawnArea.x / 2f),
            Random.Range(-m_spawnArea.y / 2f, m_spawnArea.y / 2f),
            Random.Range(-m_spawnArea.z / 2f, m_spawnArea.z / 2f)
        );

        transform.position = m_initialPosition + randomOffset;

        m_timer = 0f; 
    }

    protected abstract void Spawn();
}

