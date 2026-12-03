using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{
    /* - - - - - - - - - - - - - - - - - - - - */
    [SerializeField] private Canvas m_canvasMode;

    /* - - - - - - - - - - - - - - - - - - - - */
    private void Awake()
    {
        if (m_canvasMode == null) m_canvasMode = transform.Find("CanvasMode").GetComponent<Canvas>();
    }

}
