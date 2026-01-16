using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class AiLocomotion : MonoBehaviour
{

    NavMeshAgent agent;
    public Transform PlayerTransform;
    Animator ZombieAnimator;


    public bool ChaseMode = false;

    public bool WanderMode = false;
    public float WanderRadius = 5f;
    float timer = 0.0f;
    float attackCooldown = 1.5f;

    float walkSpeed = 1f;
    float chaseSpeed = 2.5f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        ZombieAnimator = GetComponent<Animator>();
        WanderMode = true;
    }

   
    void Chase(Vector3 destination, float speed ) {
        float distanceToPlayer = Vector3.Distance(transform.position, destination);
        if (distanceToPlayer < 1f)
        {
            agent.speed = 0;
            ZombieAnimator.SetFloat("Speed", 0);
            Vector3 direction = (destination - transform.position).normalized;
            direction.y = 0;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5f);


            if (attackCooldown <= 0)
            {
                int random = Random.Range(0, 2);
                if (random == 0) ZombieAnimator.SetTrigger("Attack1");
                else ZombieAnimator.SetTrigger("Attack2");

                attackCooldown = 1.5f;
            }
        }
        else {
            agent.speed = chaseSpeed;
            ZombieAnimator.SetFloat("Speed", chaseSpeed);
            timer -= Time.deltaTime;
            if (timer <= 0.0f)
            {

                timer = 0.5f;

                agent.SetDestination(destination);
            }
            ZombieAnimator.SetFloat("Speed", speed);
        }
        if (attackCooldown > 0) attackCooldown -= Time.deltaTime;


  

    }
    void InCombatRange(GameObject player)
    {
      
       

       
    }


    void Wander(float speed )
    {
        
          
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                agent.speed = walkSpeed;

               
                Vector3 potentialDestination;

                if (GetRandomPoint(transform.position, WanderRadius, out potentialDestination))
                {
                    agent.SetDestination(potentialDestination);
                }
                else
                {
                 
                    ZombieAnimator.SetFloat("Speed", Mathf.Lerp(ZombieAnimator.GetFloat("Speed"), 0,Time.deltaTime * 10));
                    return;
                }
            }


            ZombieAnimator.SetFloat("Speed", agent.velocity.magnitude);
        
    }
    bool GetRandomPoint(Vector3 center, float range, out Vector3 result)
    {
        
        Vector3 randomPoint = center + Random.insideUnitSphere * range;

        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
        {
            
            NavMeshPath path = new NavMeshPath();
            agent.CalculatePath(hit.position, path);
          
            if (path.status == NavMeshPathStatus.PathComplete)
            {
                result = hit.position;
                return true;
            }
        }
        result = Vector3.zero;
        return false;
    }


    void Update()
    {
        if (agent.enabled) { 
            if (ChaseMode)
            {
                ZombieAnimator.SetFloat("Speed", chaseSpeed);
                agent.speed = chaseSpeed;
                Chase(PlayerTransform.position, agent.velocity.magnitude);
            }
            else {
                agent.speed = walkSpeed;
                Wander(walkSpeed);

            }
        }
    }

}
