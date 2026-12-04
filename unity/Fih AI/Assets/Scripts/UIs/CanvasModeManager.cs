using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

using Unity.MLAgents.Policies;


public class CanvasModeManager : MonoBehaviour
{
    /* - - - - - - - - - - - - - - - - - - - - */
    private Button m_buttonChangeModeAgent;
    private Button m_buttonChangeModePlayer;

    /* - - - - - - - - - - - - - - - - - - - - */

    public bool m_playerFirst = false;
    public float m_defaultSpeed = 1f;

    [Header("Fih peut être nul si environnement existe")]
    [SerializeField] private Fih fih;
    private FihAgentController m_fihAgentController;
    private FihPlayerController m_fihPlayerController;

    /* - - - - - - - - - - - - - - - - - - - - */

    private BehaviorParameters m_behaviorParameters;


    private void Awake() {
        m_buttonChangeModeAgent = transform.Find("ButtonChangeModeAgent").GetComponent<Button>();
        m_buttonChangeModePlayer = transform.Find("ButtonChangeModePlayer").GetComponent<Button>();

        m_buttonChangeModeAgent.onClick.AddListener(OnButtonClickedChangeModeAgent);
        m_buttonChangeModePlayer.onClick.AddListener(OnButtonClickedChangeModePlayer);

        if (fih == null) fih = GameObject.Find("Environment").transform.Find("Fih").GetComponent<Fih>();

        m_fihAgentController = fih.GetComponent<FihAgentController>();
        m_fihPlayerController = fih.GetComponent<FihPlayerController>();

        m_behaviorParameters = fih.GetComponent<BehaviorParameters>();
    }

    private void Start() {

        if (m_playerFirst) SetPlayerMode();
        else SetAgentMode();

        Time.timeScale = m_defaultSpeed;
    }

    private void OnButtonClickedChangeModeAgent() {
        SetAgentMode();
    }

    private void OnButtonClickedChangeModePlayer() {
        SetPlayerMode();
    }

    private void SetAgentMode()
    {
        // Simulation accélérée pour l'entraînement
        Time.timeScale = 20f;

        m_behaviorParameters.BehaviorType = BehaviorType.Default;

        m_fihAgentController.enabled = true;
        m_fihAgentController.EnableDemonstrationRecording(false);

        m_fihPlayerController.enabled = false;
    }

    private void SetPlayerMode()
    {
        // Simulation normale pour le joueur
        Time.timeScale = 1f;

        m_behaviorParameters.BehaviorType = BehaviorType.HeuristicOnly;

        m_fihAgentController.enabled = true;
        m_fihAgentController.EnableDemonstrationRecording(true);

        m_fihPlayerController.enabled = true;
    }
}
