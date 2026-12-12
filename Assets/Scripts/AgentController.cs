using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class AgentController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private NavMeshAgent agent;
    
    [SerializeField, Min(1f)] private float gravelCost = 1.5f;
    
    private bool destinationReached;

    public event Action<string> OnDestinationReached;
    
    private void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
        
        int areaIndex = NavMesh.GetAreaFromName("Gravel");
        agent.SetAreaCost(areaIndex, gravelCost);
    }
    
    private void Start()
    {
        if (target != null)
            MoveTo(target.position);
    }

    public void MoveTo(Vector3 destination)
    {
        destinationReached = false;
        agent.SetDestination(destination);
    }

    private void Update()
    {
        if (destinationReached || target == null)
            return;

        if (!agent.pathPending &&
            agent.hasPath &&
            agent.pathStatus == NavMeshPathStatus.PathComplete &&
            agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.5f) &&
            Vector3.Distance(transform.position, target.position) <= 1.5f)
        {
            destinationReached = true;
            OnDestinationReached?.Invoke(gameObject.name);
        }
    }
}
