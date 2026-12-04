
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

    public event EventHandler OnAteFood;
    public event EventHandler OnEpisodeBeginEvent;

    [SerializeField] private FoodSpawner foodSpawner;
    [SerializeField] private FoodButton foodButton;

    [Header("Rewards")]
    [SerializeField] private float m_buttonReward = 0.2f;
    [SerializeField] private float m_foodReward = 1f;
    [SerializeField] private float m_stepPenalty = -0.001f;

    [SerializeField] private float m_distanceReward = 0.05f;

    private float m_previousTargetDistance;

    private bool m_isDead;

    private InputAction m_moveAction;
    private InputAction m_elevationAction;


    private FihPlayerController m_playerController;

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

        m_playerController = GetComponent<FihPlayerController>();
    }

    // Called when FoodButton is activated
    private void HandleFoodButtonUsed(object sender, EventArgs e)
    {
        AddReward(m_buttonReward);

        foodSpawner.SpawnFood();

        Transform target = GetCurrentTarget();
        m_previousTargetDistance = target != null ? Vector3.Distance(transform.position, target.position) : 0f;
    }

    private Transform GetCurrentTarget() {
        if (foodSpawner.HasFoodSpawned())
            return foodSpawner.GetLastFoodTransform();

        if (foodButton.CanUseButton())
            return foodButton.transform;

        return null;
    }


    public override void OnEpisodeBegin() {
        m_isDead = false;

        fih.Arreter(true);

        transform.localPosition = new Vector3(
            UnityEngine.Random.Range(-2.5f, 2.5f),
            0f,
            UnityEngine.Random.Range(-2f, 2f)
        );

        foodSpawner.ResetSpawner();
        foodButton.ResetButton();

        Transform target = GetCurrentTarget();

        m_previousTargetDistance = target != null ? Vector3.Distance(transform.position, target.position) : 0f;

        OnEpisodeBeginEvent?.Invoke(this, EventArgs.Empty);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // Button availability
        sensor.AddObservation(foodButton.CanUseButton() ? 1f : 0f);

        // Direction toward button (local coordinates)
        Vector3 dirToButton = (foodButton.transform.position - transform.position).normalized;
        sensor.AddObservation(transform.InverseTransformDirection(dirToButton));

        // Food availability
        bool hasFood = foodSpawner.HasFoodSpawned();
        sensor.AddObservation(hasFood ? 1f : 0f);

        // Direction toward food (local coordinates)
        Vector3 dirToFood = hasFood ? (foodSpawner.GetLastFoodTransform().position - transform.position).normalized : Vector3.zero;
        sensor.AddObservation(transform.InverseTransformDirection(dirToFood));

        // Body orientation relative to the world
        sensor.AddObservation(transform.up);
        sensor.AddObservation(transform.forward);

        // Velocity
        Vector3 localVelocity = transform.InverseTransformDirection(fih.Rigidbody.linearVelocity);
        sensor.AddObservation(localVelocity / 5f);

        // Angular velocity relative to the body
        Vector3 localAngularVelocity = transform.InverseTransformDirection(fih.Rigidbody.angularVelocity);
        sensor.AddObservation(localAngularVelocity);
    }

    // Both human input and PPO use this exact movement mapping.
    private void ApplyMovement(Vector3 localDirection)
    {
        localDirection = Vector3.ClampMagnitude(localDirection, 1f);

        Vector3 worldDirection = transform.TransformDirection(localDirection);

        fih.Bouger(worldDirection);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        var a = actions.ContinuousActions;

        // Translation
        Vector3 movement = new Vector3(
            a[0],
            a[1],
            a[2]
        );

        ApplyMovement(movement);

        // Rotation
        Vector3 rotation = new Vector3(
            a[3],
            a[4],
            a[5]
        );

        fih.Tourner(rotation);

        // Reward progress toward current objective.
        Transform target = GetCurrentTarget();

        if (target != null)
        {
            float currentDistance = Vector3.Distance(transform.position, target.position);

            float distanceDelta = m_previousTargetDistance - currentDistance;

            float reward = Mathf.Clamp(
                distanceDelta * m_distanceReward,
                -0.02f,
                0.02f
            );

            AddReward(reward);

            m_previousTargetDistance = currentDistance;
        }

        AddReward(m_stepPenalty);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<float> actions = actionsOut.ContinuousActions;

        Vector2 move = m_moveAction.ReadValue<Vector2>();
        float elevation = m_elevationAction.ReadValue<float>();

        // Movement
        actions[0] = move.x;
        actions[1] = elevation;
        actions[2] = move.y;

        // Camera-controlled rotation
        Vector3 rotation = m_playerController.GetRotationInput();

        actions[3] = rotation.x; // Pitch
        actions[4] = rotation.y; // Yaw
        actions[5] = rotation.z; // Roll (0 in player mode)
    }

    // Detect food consumption
    private void OnTriggerEnter(Collider other) {
        if (m_isDead) return;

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

    public void Die(float penalty) {
        if (m_isDead) return;

        m_isDead = true;

        AddReward(penalty);
        EndEpisode();
    }

    private void OnDestroy() {
        if (foodButton != null) foodButton.OnUsed -= HandleFoodButtonUsed;
    }
}
