
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using System;
using Unity.MLAgents.Demonstrations;

using UnityEngine.InputSystem;

[RequireComponent(typeof(Fih), typeof(DemonstrationRecorder))]
public class FihAgentController : Agent
{
    /* - - - - - - - - - - - - - - - - - - - - */
    private Fih fih;
    private DemonstrationRecorder m_demonstrationRecorder;

    /* - - - - - - - - - - - - - - - - - - - - */
    public event EventHandler OnAteFood;
    public event EventHandler OnEpisodeBeginEvent;

    [SerializeField] private FoodSpawner foodSpawner;
    [SerializeField] private FoodButton foodButton;

    [Header("Movement")]

    [Header("Rewards")]
    [SerializeField] private float m_buttonReward = 0.2f;
    [SerializeField] private float m_foodReward = 1f;
    [SerializeField] private float m_stepPenalty = -0.001f;

    /* - - - - - - - - - - - - - - - - - - - - */
    private InputAction m_moveAction;
    private InputAction m_elevationAction;


    // Devrait être dans Awake mais fuckery
    protected override void Awake() {
        base.Awake();
        fih = GetComponent<Fih>();
        m_demonstrationRecorder = GetComponent<DemonstrationRecorder>();

        Transform environment = transform.parent;

        foodButton = environment.GetComponentInChildren<FoodButton>(true);
        foodSpawner = environment.GetComponentInChildren<FoodSpawner>(true);

        // Subscribe to button event
        foodButton.OnUsed += HandleFoodButtonUsed;

        m_moveAction = InputSystem.actions.FindAction("Move");
        m_elevationAction = InputSystem.actions.FindAction("Elevation");

        m_moveAction?.Enable();
        m_elevationAction?.Enable();
    }

    // Called when FoodButton is activated
    private void HandleFoodButtonUsed(object sender, EventArgs e) {
        Debug.Log("Fih activated FoodButton!");
        AddReward(m_buttonReward);
        foodSpawner.SpawnFood();
    }


    public override void OnEpisodeBegin() {
        // Reset movement
        fih.Rigidbody.linearVelocity = Vector3.zero;
        fih.Rigidbody.angularVelocity = Vector3.zero;

        // Reset position
        transform.localPosition = new Vector3(
            UnityEngine.Random.Range(-2.5f, 2.5f),
            0f,
            UnityEngine.Random.Range(-2f, 2f)
        );

        // Reset environment
        foodSpawner.ResetSpawner();
        foodButton.ResetButton();

        OnEpisodeBeginEvent?.Invoke(this, EventArgs.Empty);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Button availability
        sensor.AddObservation(foodButton.CanUseButton() ? 1f : 0f);

        // Direction toward button
        Vector3 dirToButton = (foodButton.transform.position - transform.position).normalized;
        sensor.AddObservation(dirToButton);

        // Food availability
        bool hasFood = foodSpawner.HasFoodSpawned();
        sensor.AddObservation(hasFood ? 1f : 0f);

        // Direction toward food
        if (hasFood) {
            Vector3 dirToFood = (foodSpawner.GetLastFoodTransform().position - transform.position).normalized;
            sensor.AddObservation(dirToFood);
        }
        else {
            sensor.AddObservation(Vector3.zero);
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float x = actions.ContinuousActions[0];
        float y = actions.ContinuousActions[1];
        float z = actions.ContinuousActions[2];
        Debug.Log($"Agent movement: {x}, {y}, {z}");

        Vector3 movement = new Vector3(x, y, z);

        fih.Bouger(movement);

        AddReward(-0.001f);
    }

    public override void Heuristic(in ActionBuffers actionsOut) {
        ActionSegment<float> actions = actionsOut.ContinuousActions;

        Vector2 move = m_moveAction.ReadValue<Vector2>();
        float elevation = m_elevationAction.ReadValue<float>();

        actions[0] = move.x;
        actions[1] = elevation;
        actions[2] = move.y;
    }

    // Detect food consumption
    private void OnTriggerEnter(Collider other) {
        if (!other.TryGetComponent<Food>(out Food food)) return;

        Debug.Log("Fih ate Food!");
        AddReward(m_foodReward);
        OnAteFood?.Invoke(this, EventArgs.Empty);
        Destroy(food.gameObject);

        EndEpisode();
    }

    public void EnableDemonstrationRecording(bool activated) {
        m_demonstrationRecorder.Record = activated;
        Debug.Log("Demonstration recording enabled ? [" + activated + "]");
    }
}
