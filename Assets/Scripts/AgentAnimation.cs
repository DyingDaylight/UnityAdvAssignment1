using UnityEngine;
using UnityEngine.AI;

public class AgentAnimation : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;

    private static readonly int SpeedId = Animator.StringToHash("Speed");

    private void Update()
    {
        animator.SetFloat(SpeedId, agent.velocity.magnitude, 0.1f, Time.deltaTime);
    }
}
