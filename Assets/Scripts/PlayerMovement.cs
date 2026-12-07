using TMPro;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public float movementSpeed;

    public int score = 0;
    public TextMeshProUGUI healthTxt;

    public int health = 10;

    public float attackSpeed = 10f;

    private Rigidbody rb;

    private Transform targetObstacle;
    public bool isAttacking = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        // If the player is not attacking
        if (!isAttacking)
        {
            // Move the player normally
            float movementInput = Input.GetAxis("Horizontal");
            rb.linearVelocity = new Vector3(speed, rb.linearVelocity.y, -movementInput * movementSpeed);
        }

        // If the Z key is pressed
        if (Input.GetKeyDown(KeyCode.Z) && !isAttacking)
        {
            FindNearestObstacle("Pink Enemy");
        }

        // If the X key is pressed
        if (Input.GetKeyDown(KeyCode.X) && !isAttacking)
        {
            FindNearestObstacle("Green Enemy");
        }

        // If the C key is pressed
        if (Input.GetKeyDown(KeyCode.C) && !isAttacking)
        {
            FindNearestObstacle("Blue Enemy");
        }

    }

    // Fixed update runs at intervals rather than every frame and is used for physics based movement
    void FixedUpdate()
    {
        // If the player is attacking and has an obstacle to attack
        if (isAttacking && targetObstacle != null)
        {
            // Move the player towards the obstacle
            Vector3 direction = (targetObstacle.position - transform.position).normalized;
            rb.linearVelocity = direction * attackSpeed;
        }
    }

    // Finding the nearest obstacle
    void FindNearestObstacle(string enemyTag)
    {
        // Only looks through enemies with the correct colour
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag(enemyTag);
        //targetObstacle = null;
        float nearestDistance = Mathf.Infinity;

        // For every obstacle in the scene
        foreach (GameObject obstacle in obstacles)
        {
            // If the obstacle is in front of the player (greater x position)
            Vector3 directionToObstacle = obstacle.transform.position - transform.position;
            if (directionToObstacle.x > 0)
            {
                float distance = directionToObstacle.magnitude;

                // If the obstacle is the closest one so far
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    targetObstacle = obstacle.transform;
                }
            }
        }
        // If an obstacle was found
        if (targetObstacle != null)
        {
            isAttacking = true;
        }
    }

    // Called when the player touches another collider
    void OnCollisionEnter(Collision collision)
    {
        // If the player is colliding with the target obstacle
        if (targetObstacle != null && collision.transform == targetObstacle)
        {
            // Destroy the obstacle
            Destroy(collision.gameObject);
            targetObstacle = null;
            isAttacking = false;
            score++;
        }
    }

    // Called when the player passes by an obstacle
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Pink Enemy" || other.gameObject.tag == "Green Enemy" || other.gameObject.tag == "Blue Enemy")
        {
            health--;
            healthTxt.text = health.ToString();
        }
    }
}
