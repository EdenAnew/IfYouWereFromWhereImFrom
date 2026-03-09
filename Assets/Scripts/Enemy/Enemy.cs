using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The number of seconds that the enemy knows where the player is post-losing line of sight")]
    private float continueTrackingTime = 0.5f;
    [SerializeField]
    private float wanderRange = 10f;
    [SerializeField]
    private float knockoutTime;
    private float updatesInSamePos = 0f, updatesAllowedToBeTheSamePos = 25f;
    private bool continueTracking, trackingStarted = false;
    private bool movementAllowed = true;

    private Vector3 positionLastFrame;
    protected Vector3 lastKnownPosition;
    private Vector3 wanderPosition;
    private Rigidbody rb;
    private NavMeshAgent navAgent;
    protected GameObject target;

    private SpriteRenderer spriteRenderer;
    [SerializeField]
    private Sprite alive;
    [SerializeField]
    private Sprite dead;
    // Start is called before the first frame update
    void Start()
    {
        Setup();
    }

    void FixedUpdate()
    {
        if(movementAllowed)
            HandleMovement();
    }

    public virtual void Setup()
    {
        rb = GetComponent<Rigidbody>();
        navAgent = GetComponent<NavMeshAgent>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = alive;

        // Might be best to change later
        if (GameObject.Find("Player"))
            target = GameObject.Find("Player");
        else
            Debug.LogError("THE PLAYER COULD NOT BE FOUND!");

        wanderPosition = Vector3.zero;
        lastKnownPosition = Vector3.zero;
    }

    void HandleMovement()
    {
        PreventBeingStuck();

        if (LineOfSight() || continueTracking)
            FollowTarget();
        else if (lastKnownPosition != Vector3.zero && !LastKnownLocationReached() && updatesInSamePos < updatesAllowedToBeTheSamePos)
            NavigateToNonTarget(lastKnownPosition);
        else
        {
            lastKnownPosition = Vector3.zero;
            // Using Vector3.zero as a null value should be unnoticeable during actual gameplay
            if (wanderPosition == Vector3.zero || EqualIgnoringHeight(wanderPosition, transform.position))
                wanderPosition = GetWanderPosition();
            NavigateToNonTarget(wanderPosition);
        }
    }

    bool LineOfSight()
    {
        RaycastHit hit;
        if(Physics.Raycast(transform.position, target.transform.position - transform.position, out hit, Mathf.Infinity))
        {
            Throwable heldObject = hit.transform.GetComponent<Throwable>();
            // If we hit the player or their held object
            if (hit.transform.position == target.transform.position || (heldObject != null && heldObject.rb.isKinematic == true))
            {
                wanderPosition = Vector3.zero;
                continueTracking = true;
                return true;
            }
        }

        if (!trackingStarted && continueTracking)
            StartCoroutine(nameof(ContinueTrackingPlayer));

        return false;
    }

    void FollowTarget()
    {
        lastKnownPosition = Vector3.zero;
        navAgent.SetDestination(target.transform.position);
    }

    void NavigateToNonTarget(Vector3 position)
    {
        navAgent.SetDestination(position);
    }

    // This section of code is a modified version of a function created by Selzier
    // https://discussions.unity.com/t/how-to-get-a-random-point-on-navmesh/73440/2
    Vector3 GetWanderPosition()
    {
        Vector3 finalPosition = Vector3.zero;
        Vector3 randomDirection;
        NavMeshHit hit;
        do
        {
            randomDirection = (Random.insideUnitSphere * wanderRange) + transform.position;
        }
        while (!NavMesh.SamplePosition(randomDirection, out hit, wanderRange, 1) && randomDirection != Vector3.zero);

        finalPosition = hit.position;
        return finalPosition;
    }

    bool LastKnownLocationReached()
    {
        if(EqualIgnoringHeight(transform.position, lastKnownPosition))
        {
            lastKnownPosition = Vector3.zero;
            return true;
        }

        return false;
    }

    bool EqualIgnoringHeight(Vector3 v1, Vector3 v2)
    {
        if (Mathf.Approximately(v1.x, v2.x) && Mathf.Approximately(v1.z, v2.z))
            return true;
        return false;
    }

    void PreventBeingStuck()
    {
        if (positionLastFrame == transform.position)
            updatesInSamePos++;
        else
            updatesInSamePos = 0;

        positionLastFrame = transform.position;
    }

    void Explode()
    {
        // Do particles
        Destroy(this.gameObject, 0.5f);
    }

    IEnumerator ContinueTrackingPlayer()
    {
        trackingStarted = true;
        yield return new WaitForSeconds(continueTrackingTime);
        continueTracking = false;
        trackingStarted = false;
        lastKnownPosition = target.transform.position;
    }

    IEnumerator Knockout()
    {
        yield return new WaitForSeconds(knockoutTime);
        spriteRenderer.color = new Color(1, 1, 1, 0.8f);
        spriteRenderer.sprite = alive;
        yield return new WaitForSeconds(1f);
        movementAllowed = true;
        spriteRenderer.color = new Color(1, 1, 1, 1);
        spriteRenderer.sprite = alive;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Add player killer
    }

    private void OnCollisionEnter(Collision collision)
    {
        Throwable throwObj = collision.gameObject.GetComponent<Throwable>();
        if (throwObj != null && throwObj.thrown && movementAllowed)
        {
            movementAllowed = false;
            spriteRenderer.sprite = dead;
            navAgent.SetDestination(transform.position);
            int random = Random.Range(0, 10);
            if (random == 0)
                Explode();
            else
                StartCoroutine(nameof(Knockout));
            throwObj.thrown = false;
        }
    }
}
