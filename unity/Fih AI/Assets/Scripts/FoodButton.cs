
using System;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer), typeof(SphereCollider))]
public class FoodButton : MonoBehaviour
{
    public event EventHandler OnUsed;

    [SerializeField] private Material m_material;
    [SerializeField] private Material m_materialPushed;

    private MeshRenderer m_buttonMeshRenderer;
    private bool m_canUseButton;

    private void Awake() {
        m_buttonMeshRenderer = GetComponent<MeshRenderer>();

        GetComponent<SphereCollider>().isTrigger = true;

        ResetButton();
    }

    public bool CanUseButton() {
        return m_canUseButton;
    }

    public void UseButton() {
        if (!m_canUseButton) return;

        m_buttonMeshRenderer.material = m_materialPushed;
        transform.localScale = new Vector3(.5f, .2f, .5f);

        m_canUseButton = false;

        Debug.Log("FoodButton activated!");

        OnUsed?.Invoke(this, EventArgs.Empty);
    }

    private void OnTriggerEnter(Collider other) {
        // Only Fih can activate the button
        if (!other.TryGetComponent<Fih>(out _)) return;

        UseButton();
    }

    public void ResetButton()
    {
        m_buttonMeshRenderer.material = m_material;
        transform.localScale = new Vector3(.5f, .5f, .5f);

        transform.localPosition = new Vector3(
            transform.localPosition.x,
            transform.localPosition.y,
            UnityEngine.Random.Range(-2f, 2f)
        );

        m_canUseButton = true;
    }
}
