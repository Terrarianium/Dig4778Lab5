using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System.Linq;

[RequireComponent(typeof(NavMeshAgent))]
public class COROAvoiderDLL : MonoBehaviour
{
    // Variables
    private NavMeshAgent agent;
    [SerializeField]
    private GameObject avoidee; // GameObject to avoid.
    [SerializeField]
    private float speed; // Movement speed.
    [SerializeField]
    private float range; // Visibility range.
    [SerializeField]
    private bool drawGizmos; // Should gizmos be visibile.
    private List<Vector3> hidingSpots = new List<Vector3>(); // List of possible hiding spots.
    private Vector3 hidingSpot; // Closest hiding spot.

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>(); // Get NavMeshAgent component.
        StartCoroutine("HideFromAvoidee"); // Start checking for avoidee.
    }

    // Checks if avoider needs to hide from avoidee and gets closest hiding spot before moving there.
    // Continously runs every second.
    private IEnumerator HideFromAvoidee()
    {
        while (true)
        {
            if (AvoideeVisibleInRange()) // Check for avoidee visible and within range.
            {
                FaceAvoidee(); // Face avoidee.
                GetHidingSpots(); // Get Possible hiding spots.
                if (hidingSpots.Count > 0)
                {
                    GetClosestHidingSpot(); // Get closest hiding spot.
                    agent.SetDestination(hidingSpot); // Set closest hiding spot as destination.
                    yield return new WaitForSeconds(.1f);
                }
                else
                {
                    yield return new WaitForSeconds(.1f);
                }
            }
            else
            {
                yield return new WaitForSeconds(.1f);
            }
        }
    }

    // Returns true if the avoidee is both within range and line of sight. Returns false otherwise.
    private bool AvoideeVisibleInRange()
    {
        // Get distance to the avoidee.
        Vector3 avoideeOffset = avoidee.transform.position - transform.position;
        float distanceToAvoideeSquared = Vector3.SqrMagnitude(avoideeOffset);

        // Check if distance is within range.
        if (distanceToAvoideeSquared < Mathf.Pow(range, 2))
        {
            // Check if avoidee is within line of sight.
            if (AvoideeInLineOfSight(transform.position))
            { 
                return true;
            }
        }
        return false;
    }

    // Returns true if avoidee is within line of sight of the accepted transform. Returns false otherwis.
    private bool AvoideeInLineOfSight(Vector3 position)
    {
        Vector3 avoideeDirection = avoidee.transform.position - position; // Get direction to avoidee.

        // Raycast to check for line of sight to avoidee.
        RaycastHit hit;
        if (Physics.Raycast(position, avoideeDirection, out hit, range))
        {
            if (hit.transform == avoidee.transform)
            {
                if (drawGizmos)
                {
                    Debug.DrawLine(position, avoidee.transform.position, Color.red, .1f);
                }
                return true;
            }
        }
        if (drawGizmos)
        {
            Debug.DrawLine(position, avoidee.transform.position, Color.green, .1f);
        }
        return false;
    }

    // Makes the avoider look at the avoidee.
    private void FaceAvoidee()
    {
        transform.LookAt(avoidee.transform.position);
    }

    // Uses a Poisson Disc to get spots that are out of line of sight of the avoidee and adds them to a list.
    private void GetHidingSpots()
    {
        PoissonDiscSampler sampler = new PoissonDiscSampler(10, 10, 1f); // Create Poisson Disc Sampler.
        // Add all possible hiding spots to a list.
        hidingSpots.AddRange(from Vector2 sample in sampler.Samples()
                             // Create and offset sampled spots from avoider position.
                             let avoiderOffset = new Vector3(transform.position.x - 5, transform.position.y, transform.position.z - 5)
                             let PossibleHidingSpot = new Vector3(avoiderOffset.x + sample.x, transform.position.y, avoiderOffset.z + sample.y)
                             // Only use hiding spots that are out of sight.
                             where !AvoideeInLineOfSight(PossibleHidingSpot)
                             // Only use hiding spots the don't overlap with anything.
                             let hitColliders = Physics.OverlapSphere(PossibleHidingSpot, 0.5f)
                             where hitColliders.Length == 0
                             select PossibleHidingSpot);   
    }

    // Sorts the hiding spots by distance, then checks each spot if valid for Nav Mesh.
    // If valid, set as the hiding spot and return.
    private void GetClosestHidingSpot()
    {
        // Sort the hiding spots based on distance from avoider.
        hidingSpots.Sort((a, b) =>
        {
            float distSqA = (a - transform.position).sqrMagnitude;
            float distSqB = (b - transform.position).sqrMagnitude;
            return distSqA.CompareTo(distSqB);
        });

        foreach (var spot in hidingSpots)
        {
            // Check spot if valid on NavMesh.
            NavMeshHit hit;
            if (NavMesh.SamplePosition(spot, out hit, transform.position.y, NavMesh.AllAreas))
            {
                hidingSpot = spot; // Sets spot as hiding spot.
                hidingSpots.Clear(); // Clear possbile hiding spots list.
                return;
            }
        }
    }
}
