using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    // where it walks when it is not chasing
    [SerializeField] private Transform[] patrolPoints;

    // two distances: at sightRange it sees you, past loseRange it gives up
    [SerializeField] private float sightRange = 8f;
    [SerializeField] private float loseRange = 12f;
    [SerializeField] private float eyeHeight = 0.5f;

    private NavMeshAgent agent;      // its legs
    private Transform player;        // the one it chases
    private ThiefController thief;   // the thief's hands: carrying or not
    private bool chasing;            // false = patrol, true = chase

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();   // before Setup
    }

    void Start()
    {
        // the rest of the world: find the player
        GameObject found = GameObject.FindWithTag("Player");
        if (found != null)
        {
            player = found.transform;
            thief = found.GetComponent<ThiefController>();
        }
        GoToRandomPoint();
    }

    // the wave spawner calls this right after making a copy
    public void Setup(Transform[] points, float speed)
    {
        patrolPoints = points;
        agent.speed = speed;
    }

    void Update()
    {
        if (player == null || patrolPoints == null || patrolPoints.Length == 0) return;

        // the thief got out: the enemy stops
        if (thief != null && thief.hasEscaped)
        {
            agent.ResetPath();
            return;
        }

        // how far away are you, and does it want you?
        float distance = Vector3.Distance(transform.position, player.position);
        bool wants = thief == null || thief.IsCarrying();

        // Patrol -> Chase: it wants you, you are close, and no wall blocks line of sight
        if (!chasing && wants && distance < sightRange && CanSeePlayer()) chasing = true;

        // Chase -> Patrol: it does not want you, or you got away
        if (chasing && (!wants || distance > loseRange))
        {
            chasing = false;
            GoToRandomPoint();
        }

        // chase: follow you. patrol: on to the next point
        if (chasing) agent.SetDestination(player.position);
        else if (Arrived()) GoToRandomPoint();
    }

    // walk to one of the patrol points, picked at random
    void GoToRandomPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        int i = Random.Range(0, patrolPoints.Length);
        agent.SetDestination(patrolPoints[i].position);
    }

    // has it reached the point it was walking to?
    bool Arrived()
    {
        return !agent.pathPending && agent.remainingDistance < 0.5f;
    }

    // checks if there is an unobstructed line of sight between the enemy and the player
    bool CanSeePlayer()
    {
        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up * eyeHeight;

        if (Physics.Linecast(origin, target, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
        {
            // Ignore the player's own collider and the enemy's own collider
            if (hit.transform == player || hit.transform.IsChildOf(player) ||
                hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                return true;
            }
            return false;
        }

        return true;
    }
}
