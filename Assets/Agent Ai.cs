using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
public class AgentAi : MonoBehaviour
{

      private NavMeshAgent agent;

    public Transform pointA,pointB;
    public bool destiationReached;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(pointA.position);
        agent.SetDestination(pointB.position);
        destiationReached = false;
    }
    // Update is called once per frame
    void Update()
    {
        //checks distance
        if (agent.remainingDistance <= agent.stoppingDistance)
        {   // checks what is the velocity of our agent
            if (agent.velocity.sqrMagnitude == 0)
            {
                //checks if agent has no path
                if (agent.hasPath)
                {
                    // checks if ai has next destination
                    if (!agent.pathPending)
                    {
                        destiationReached = true;
                       // GopointB;

                    }
                }
                
            }
        }
    }

   // public void GopointB()
    //{


       // if(destiationReached == true);
       // {
            //agent.SetDestination(pointB.position);
       // }
    //}
}


