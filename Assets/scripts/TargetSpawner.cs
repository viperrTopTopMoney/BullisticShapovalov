using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public List<GameObject> targets;  
    public float respawnDelay = 3f;   
    private List<MovingTarget> activeTargets = new List<MovingTarget>();

    private void Start()
    {
        
        foreach (var t in targets)
            t.SetActive(false);

      
        int startActive = Mathf.Min(3, targets.Count);
        for (int i = 0; i < startActive; i++)
            ActivateRandomTarget();
    }

    private void ActivateRandomTarget()
    {
        var inactiveTargets = targets.FindAll(t => !t.activeInHierarchy);

        if (inactiveTargets.Count == 0)
            return;

        var toActivate = inactiveTargets[Random.Range(0, inactiveTargets.Count)];
        toActivate.SetActive(true);

        
        var moving = toActivate.GetComponent<MovingTarget>();
        if (moving == null)
        {
            moving = toActivate.AddComponent<MovingTarget>();
            moving.SetupMovement(5f, 10f);
        }
        else
        {
            moving.ResetPosition();
        }

        activeTargets.Add(moving);
    }

    public void OnTargetDestroyed(GameObject target)
    {
        target.SetActive(false);

        MovingTarget moving = target.GetComponent<MovingTarget>();
        if (moving != null)
        {
            activeTargets.Remove(moving);
        }

        StartCoroutine(RespawnCoroutine());
    }

    private IEnumerator RespawnCoroutine()
    {
        yield return new WaitForSeconds(respawnDelay);
        ActivateRandomTarget();
    }
}

public class MovingTarget : MonoBehaviour
{
    private float moveRangeMin;
    private float moveRangeMax;
    private float moveDistance;
    private float moveSpeed = 2f;
    private Vector3 startPosition;
    private int direction = 1;

    public void SetupMovement(float minRange, float maxRange)
    {
        moveRangeMin = minRange;
        moveRangeMax = maxRange;

        startPosition = transform.position;

        
        moveDistance = Random.Range(moveRangeMin, moveRangeMax);

        direction = 1;
    }

    public void ResetPosition()
    {
        transform.position = startPosition;
        moveDistance = Random.Range(moveRangeMin, moveRangeMax);
        direction = 1;
    }

    private void Update()
    {
        if (moveDistance < 0.1f) return;

        transform.position += Vector3.right * direction * moveSpeed * Time.deltaTime;

        if (Vector3.Distance(transform.position, startPosition) >= moveDistance)
        {
            direction *= -1;  
        }
    }
}
