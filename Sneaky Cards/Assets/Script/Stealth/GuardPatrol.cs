
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class GuardPatrol : MonoBehaviour
{
    public enum GuardState
    {
        Patrol,
        Investigate,
        Search,
        Chase
    }

    public Transform[] patrolPoints;
    public GuardVision guardVision;
    public Transform player;
    public WallDetection wallDetection;
    public CharacterController characterController;
    public Animator animator;

    public float patrolSpeed = 2f;
    public float investigateSpeed = 2.5f;
    public float chaseSpeed = 4f;
    public float rotationSpeed = 5f;
    public float arrivalDistance = 0.2f;
    public float patrolWaitTime = 2f;
    public float gravity = -20f;

    public float animationSpeedMultiplier = 1f;

    // Map 1 patrol route
    // Automatically loops back to the beginning.
    public int[] patrolRoute = { 0, 1, 2, 3, 4, 3, 2, 5, 2, 1 };

    [Range(0f, 1f)]
    public float investigateThreshold = 0.5f;

    public float searchDuration = 4f;

    public GuardState currentState = GuardState.Patrol;

    private int routeIndex = 0;
    private float waitTimer = 0f;
    private float searchTimer = 0f;
    private float verticalVelocity = 0f;

    private Vector3 lastKnownPosition;
    private bool hasLastKnownPosition = false;

    private void Awake()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (guardVision == null || player == null ||
            characterController == null)
            return;

        bool canSeePlayer = guardVision.CanSeePlayer();

        if (canSeePlayer)
        {
            lastKnownPosition = player.position;
            hasLastKnownPosition = true;
        }

        if (guardVision.detection >= guardVision.detectionThreshold)
        {
            if (canSeePlayer)
                currentState = GuardState.Chase;
            else if (currentState == GuardState.Chase)
                currentState = GuardState.Investigate;
        }
        else if (!canSeePlayer &&
                 guardVision.detection >=
                 guardVision.detectionThreshold * investigateThreshold &&
                 hasLastKnownPosition &&
                 (currentState == GuardState.Patrol ||
                  currentState == GuardState.Chase))
        {
            currentState = GuardState.Investigate;
        }

        switch (currentState)
        {
            case GuardState.Patrol:
                Patrol();
                break;

            case GuardState.Investigate:
                Investigate();
                break;

            case GuardState.Search:
                Search();
                break;

            case GuardState.Chase:
                Chase();
                break;
        }

        UpdateAnimation();
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0 ||
            patrolRoute == null || patrolRoute.Length == 0)
            return;

        int pointIndex = patrolRoute[routeIndex];

        if (pointIndex < 0 || pointIndex >= patrolPoints.Length)
            return;

        Transform target = patrolPoints[pointIndex];

        if (target == null)
            return;

        if (MoveTowards(target.position, patrolSpeed))
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= patrolWaitTime)
            {
                routeIndex = (routeIndex + 1) % patrolRoute.Length;
                waitTimer = 0f;
            }
        }
        else
        {
            waitTimer = 0f;
        }
    }

    private void Investigate()
    {
        if (!hasLastKnownPosition)
        {
            currentState = GuardState.Patrol;
            return;
        }

        if (MoveTowards(lastKnownPosition, investigateSpeed))
        {
            currentState = GuardState.Search;
            searchTimer = 0f;
        }
    }

    private void Search()
    {
        searchTimer += Time.deltaTime;

        if (searchTimer >= searchDuration)
        {
            currentState = GuardState.Patrol;
            hasLastKnownPosition = false;
            waitTimer = 0f;
        }
    }

    private void Chase()
    {
        MoveTowards(player.position, chaseSpeed);
    }

    private bool MoveTowards(Vector3 destination, float speed)
    {
        Vector3 direction = destination - transform.position;
        direction.y = 0f;

        bool hasDirection = direction.sqrMagnitude > 0.01f;

        if (hasDirection)
        {
            direction.Normalize();

            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        Vector3 horizontalMovement = hasDirection
            ? direction * speed
            : Vector3.zero;

        Vector3 movement =
            horizontalMovement + Vector3.up * verticalVelocity;

        characterController.Move(movement * Time.deltaTime);

        Vector3 flatDestination = new Vector3(
            destination.x,
            transform.position.y,
            destination.z
        );

        return Vector3.Distance(
            transform.position,
            flatDestination
        ) <= arrivalDistance;
    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        Vector3 velocity = characterController.velocity;
        velocity.y = 0f;

        float actualSpeed = velocity.magnitude;

        animator.SetFloat(
            "Speed",
            actualSpeed * animationSpeedMultiplier
        );
    }
}
