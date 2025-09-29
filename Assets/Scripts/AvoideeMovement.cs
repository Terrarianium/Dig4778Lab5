using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AvoideeMovement : MonoBehaviour
{
    // Variables
    private NavMeshAgent agent;
    [SerializeField]
    private GameObject avoider; // GameObject that will avoid this GameObject.
    [SerializeField]
    private float radius; // Radius around avoider that Avoidee will move to.

    void Start()
    {
        agent = GetComponent<NavMeshAgent>(); // Get NavMeshAgent component.
        StartCoroutine("ChaseAvoider"); // Start chasing avoider.
    }

    // Change destination every 3 seconds when close to current destination.
    private IEnumerator ChaseAvoider()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);
            if (agent.remainingDistance < .5f)
            {
                agent.SetDestination(GetNewDestination());
            }
        }
    }

    // Get destination within a radius of where avoider is.
    private Vector3 GetNewDestination()
    {
        float newX = avoider.transform.position.x + Random.Range(-radius, radius);
        float newZ = avoider.transform.position.z + Random.Range(-radius, radius);
        Vector3 possibleDestination = new Vector3(newX, transform.position.y, newZ);
        return possibleDestination;
    }
}
