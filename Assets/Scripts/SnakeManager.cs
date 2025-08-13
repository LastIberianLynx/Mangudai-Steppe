using System.Collections;
using System.Collections.Generic;
using UnityEngine;  // This is required for SerializeField
using System;
using UnityEngine.SceneManagement;



public class SnakeManager : MonoBehaviour
{
    [SerializeField] float distanceBetween = 0.8f;
    [SerializeField] float speed = 1f; // Movement speed in units per second (lower for smooth)
    [SerializeField] float followSpeed = 1f; // Speed body parts follow
    [SerializeField] Vector3 CurRotation;
    [SerializeField] public List<GameObject> bodyParts = new List<GameObject>();

    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 5f;

    public List<GameObject> snakeBody = new List<GameObject>();

    float CurRotationZ = 0f; // class-level field, initial 0
    float countUp = 0;

    Vector3 basePosition;
    Vector3 baseScale;
    private Vector3 movementPosition;

    public float Ammo = 3;

    public int Lives = 3;
    public float Score = 0;

    // Define the event
    public event Action<int> OnLivesChanged;
    public event Action<float> OnScoreChanged;
    void Start()
    {
        //CreateBodyParts();
        movementPosition = transform.position;
        baseScale = transform.localScale;
        float spacing = 1.0f;  // distance between units

        // Spawn all units in a line to the right of the SnakeManager's position

        for (int i = 0; i < bodyParts.Count; i++)
        {
            Vector3 spawnPos = transform.position + new Vector3(spacing * i, 0, 0);
            GameObject temp;
            if (i == 0) //only the first instanc becomes child of the snakemanager? dont know if this is smart...
                temp = CreateUnit(bodyParts[i], spawnPos, true);
            else
            {
                temp = CreateUnit(bodyParts[i], spawnPos, false);
            }
            snakeBody.Add(temp);
        }

        // Clear the original bodyParts list as we moved all to snakeBody
        //bodyParts.Clear();

    }

    //void CreateBodyParts()
    //{
        //Deprecated.
        //if (snakeBody.Count == 0)
        //{
        //    GameObject temp1 = Instantiate(bodyParts[0], transform.position, transform.rotation, transform);
        //    if (!temp1.GetComponent<MarkerManager>())
        //        temp1.AddComponent<MarkerManager>();

        //    if (!temp1.GetComponent<Rigidbody2D>())
        //    {
        //        temp1.AddComponent<Rigidbody2D>();
        //        temp1.GetComponent<Rigidbody2D>().gravityScale = 0;
        //    }
        //    snakeBody.Add(temp1);
        //    bodyParts.RemoveAt(0);
        //}

        //MarkerManager markM = snakeBody[snakeBody.Count - 1].GetComponent<MarkerManager>();
        //if (countUp == 0)
        //{
        //    markM.ClearMarkerList();
        //}

        //if (countUp >= distanceBetween)
        //{
        //    if (bodyParts.Count == 0) return; // safeguard

        //    GameObject temp = Instantiate(bodyParts[0], transform.position, transform.rotation, transform);
        //    if (!temp.GetComponent<MarkerManager>())
        //        temp.AddComponent<MarkerManager>();

        //    if (!temp.GetComponent<Rigidbody2D>())
        //    {
        //        temp.AddComponent<Rigidbody2D>();
        //        temp.GetComponent<Rigidbody2D>().gravityScale = 0;
        //    }
        //    snakeBody.Add(temp);
        //    bodyParts.RemoveAt(0);
        //    temp.GetComponent<MarkerManager>().ClearMarkerList();
        //    countUp = 0;
        //    baseScales.Add(temp.transform.localScale);     // store base scale
        //    prevPositions.Add(temp.transform.position);    // store initial position
        //}
    //}

    void Update()
    {
        //CreateBodyParts();          // Keep adding body parts when distance is enough
        MoveSnakeForwardAndTurn();  // Leader movement and flip
        ApplyBreathingAnimation(transform, baseScale, 0.05f, 2f, 0.03f, 2f); // Leader breathe
        MoveFollowers();            // Followers move, breathe, and flip

        // Fire when pressing space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //FireFromAllUnits();
            FireFromAllUnitsToMouse();
        }
    }

    void MoveFollowers()
    {
        float followSpeedLocal = 1.6f; // tweak if needed
        float breathingSpeed = 2f;     // how fast it "breathes"
        float breathingAmount = 0.05f; // how much it scales

        for (int i = 1; i < snakeBody.Count; i++)
        {
            Transform follower = snakeBody[i].transform;
            Vector3 targetPos = snakeBody[i - 1].transform.position;
            Vector3 currentPos = follower.position;

            // Smooth follow
            follower.position = Vector3.Lerp(currentPos, targetPos, followSpeedLocal * Time.deltaTime);

            // Calculate movement direction (delta position)

            SnakeUnit SnakeUnit = snakeBody[i].GetComponent<SnakeUnit>();
            //Vector3 movementDir = follower.position - prevPositions[i];            
            Vector3 movementDir = follower.position - SnakeUnit.prevPosition;
            SnakeUnit.prevPosition = follower.position;  // update position for next frame

            // -------- FLIP --------

            Vector3 baseScale = SnakeUnit.baseScale; // the original size without breathing
            if (movementDir.x < 0)
                baseScale.x = -Mathf.Abs(baseScale.x);
            else if (movementDir.x > 0)
                baseScale.x = Mathf.Abs(baseScale.x);
            // If no horizontal movement, keep last flip

            // -------- BREATHING --------
            float breathe = 1f + Mathf.Sin(Time.time * breathingSpeed) * breathingAmount;
            Vector3 breathingScale = new Vector3(baseScale.x, baseScale.y * breathe, baseScale.z);

            // Apply both
            follower.localScale = breathingScale;
        }
    }


    void MoveSnakeForwardAndTurn()
    {
        float turnInput = 0f;
        if (Input.GetKey(KeyCode.A)) turnInput = 1f;
        if (Input.GetKey(KeyCode.D)) turnInput = -1f;

        float turnSpeed = 150f;
        float speed = 2f;

        CurRotationZ += turnInput * turnSpeed * Time.deltaTime;

        float angleRad = CurRotationZ * Mathf.Deg2Rad;
        Vector3 direction = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0);

        movementPosition += direction * speed * Time.deltaTime;

        // --- CLAMP TO CAMERA BOUNDS ---
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(movementPosition);
        viewportPos.x = Mathf.Clamp(viewportPos.x, 0f, 1f);
        viewportPos.y = Mathf.Clamp(viewportPos.y, 0f, 1f);
        movementPosition = Camera.main.ViewportToWorldPoint(viewportPos);
        movementPosition.z = 0f; // make sure z stays 0

        // Flip sprite horizontally
        Vector3 localScale = transform.localScale;
        localScale.x = direction.x < 0 ? -Mathf.Abs(localScale.x) : Mathf.Abs(localScale.x);
        transform.localScale = localScale;
    }

    void ApplyBreathingAnimation(Transform target, Vector3 baseScale,
                             float breathAmplitude, float breathFrequency,
                             float bobAmplitude, float bobFrequency)
    {
        float time = Time.time;

        float scaleOffset = Mathf.Sin(time * breathFrequency) * breathAmplitude;
        float yOffset = Mathf.Sin(time * bobFrequency) * bobAmplitude;

        // Apply breathing offset on top of movement position
        target.position = movementPosition + new Vector3(0, yOffset, 0);

        // Apply breathing scale on top of base scale, keep x sign (flip)
        float scaleXSign = Mathf.Sign(target.localScale.x);
        Vector3 newScale = baseScale + new Vector3(scaleOffset, scaleOffset, 0);
        newScale.x = Mathf.Abs(newScale.x) * scaleXSign; // preserve flip
        target.localScale = newScale;
    }

    public void OnFoodCollected()
    {
        // not working so far.

        return;
        return;
        return;
        //deprecated

        Debug.Log("Apple collected — grow the snake!");

        // Example growth logic:
        if (bodyParts.Count > 0)
        {
            // Duplicate last body part
            GameObject tail = snakeBody[snakeBody.Count - 1];
            Vector3 spawnPos = tail.transform.position;

            GameObject newPart = Instantiate(tail, spawnPos, Quaternion.identity);
            snakeBody.Add(newPart);

            // Keep scales & positions lists updated
            //baseScales.Add(newPart.transform.localScale);
            //prevPositions.Add(newPart.transform.position);
        }
    }


   public GameObject CreateUnit(GameObject prefab, Vector3 position, bool isHead)
    {
        GameObject temp;

        if (isHead)
        {
            // Make head a child of the SnakeManager transform
            temp = Instantiate(prefab, position, Quaternion.identity, transform);
        }
        else
        {
            temp = Instantiate(prefab, position, Quaternion.identity);
        }

        // Assign manager if SnakeUnit component exists
        SnakeUnit unitScript = temp.GetComponent<SnakeUnit>();
        unitScript.baseScale = temp.transform.localScale;
        unitScript.prevPosition = temp.transform.position;

        if (unitScript != null)
        {
            unitScript.manager = this;
        }

        // Add MarkerManager if missing
        if (!temp.GetComponent<MarkerManager>())
        {
            temp.AddComponent<MarkerManager>();
        }

        // Add Rigidbody2D if missing, with gravity disabled
        Rigidbody2D rb = temp.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = temp.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
        }

        //baseScales.Add(temp.transform.localScale);
        //prevPositions.Add(temp.transform.position);

        return temp;
    }


        public void RemoveUnit(GameObject unit)
        {
            if (snakeBody.Contains(unit))
            {
                // Remove from snakeBody list
                snakeBody.Remove(unit);

                // Destroy the unit GameObject
                Destroy(unit);
            }
        }




    void FireFromAllUnits()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        if (enemies.Length == 0) return;

        foreach (GameObject unit in snakeBody)
        {
            Transform unitTransform = unit.transform;
            Enemy nearestEnemy = GetClosestEnemy(unitTransform.position, enemies);

            if (nearestEnemy != null)
            {
                Vector3 dir = (nearestEnemy.transform.position - unitTransform.position).normalized;

                GameObject proj = Instantiate(projectilePrefab, unitTransform.position, Quaternion.identity);
                Projectile p = proj.GetComponent<Projectile>();
                p.direction = dir;
                p.speed = projectileSpeed;
                //orient arrow towards enemies.
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                proj.transform.rotation = Quaternion.Euler(0f, 0f, angle);

            }
        }
    }

    void FireFromAllUnitsToMouse()
    {
        if (Ammo <= 0)
            return;
        Ammo--;
        // Get mouse position in world space
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f; // make sure z is zero if working in 2D

        foreach (GameObject unit in snakeBody)
        {
            Transform unitTransform = unit.transform;

            Vector3 dir = (mouseWorldPos - unitTransform.position).normalized;

            GameObject proj = Instantiate(projectilePrefab, unitTransform.position, Quaternion.identity);
            Projectile p = proj.GetComponent<Projectile>();
            p.direction = dir;
            p.speed = projectileSpeed;

            // Rotate projectile to face direction
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            proj.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }


    Enemy GetClosestEnemy(Vector3 fromPos, Enemy[] enemies)
    {
        Enemy closest = null;
        float minDist = Mathf.Infinity;

        foreach (Enemy enemy in enemies)
        {
            float dist = Vector3.Distance(fromPos, enemy.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = enemy;
            }
        }
        return closest;
    }

    public void LoseLife()
    {
        Lives = Mathf.Max(Lives - 1, 0);

        OnLivesChanged?.Invoke(Lives); // Fire the event
        if (Lives == 0)
        {
            //restart
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    // Example method to increase lives
    public void GainLife()
    {
        Lives++;
        OnLivesChanged?.Invoke(Lives);
    }

    public void GainScore()
    {
        Score++;
        OnScoreChanged?.Invoke(Score);
    }



}
