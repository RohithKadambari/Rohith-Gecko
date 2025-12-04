using UnityEngine;
using UnityEngine.Splines;
using System.Collections;
using System.Collections.Generic;

public class Snake : MonoBehaviour
{
    public SplineContainer spline;
    public Transform exitPoint;
    public float speed = 2f;
    public float segmentDistance = 0.3f;
    public List<Transform> segments = new List<Transform>();

    private bool isMoving = false;
    private bool hasCompleted = false;
    private float distanceTraveled = 0f;
    private float splineLength;
    private float[] segmentStartProgress;

    private void Start()
    {
        splineLength = spline.CalculateLength();
        CalculateStartProgress();
        AddColliderForTap();
    }

    private void AddColliderForTap()
    {
        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(2f, 0.5f);
    }

    public void CalculateStartProgress()
    {
        segmentStartProgress = new float[segments.Count];
        for (int i = 0; i < segments.Count; i++)
        {
            if (segments[i] != null)
            {
                segmentStartProgress[i] = FindClosestProgress(segments[i].position);
            }
        }
    }

    private float FindClosestProgress(Vector3 position)
    {
        float closestProgress = 0f;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i <= 50; i++)
        {
            float progress = i / 50f;
            Vector3 splinePoint = spline.EvaluatePosition(progress);
            float distance = Vector3.Distance(position, splinePoint);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestProgress = progress;
            }
        }
        return closestProgress;
    }

    private void Update()
    {
        if (isMoving && !hasCompleted)
        {
            MoveSnake();
        }
    }

    public void StartMoving()
    {
        if (!isMoving && !hasCompleted)
        {
            isMoving = true;
            distanceTraveled = 0f;
            StartCoroutine(CheckForCompletion());
        }
    }

    private void MoveSnake()
    {
        distanceTraveled += speed * Time.deltaTime;

        for (int i = 0; i < segments.Count; i++)
        {
            if (segments[i] == null) continue;

            float segmentOffset = segmentDistance * i;
            float travelDistance = distanceTraveled - segmentOffset;

            if (travelDistance >= 0f)
            {
                float totalProgress = segmentStartProgress[i] + (travelDistance / splineLength);
                totalProgress = Mathf.Clamp01(totalProgress);

                segments[i].position = spline.EvaluatePosition(totalProgress);

                if (i == 0)
                {
                    Vector3 tangent = spline.EvaluateTangent(totalProgress);
                    if (tangent.magnitude > 0.1f)
                    {
                        float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
                        segments[i].rotation = Quaternion.Euler(0, 0, angle);
                    }
                }
            }
        }
    }

    private IEnumerator CheckForCompletion()
    {
        while (segmentStartProgress[0] + (distanceTraveled / splineLength) < 0.9f)
        {
            yield return new WaitForSeconds(0.1f);
        }

        while (!AllSegmentsNearExit())
        {
            yield return new WaitForSeconds(0.2f);
        }

        CompleteSnake();
    }

    private bool AllSegmentsNearExit()
    {
        foreach (Transform segment in segments)
        {
            if (segment != null)
            {
                float distance = Vector3.Distance(segment.position, exitPoint.position);
                if (distance > 1.5f)
                {
                    return false;
                }
            }
        }
        return true;
    }

    private void CompleteSnake()
    {
        if (hasCompleted) return;

        hasCompleted = true;
        isMoving = false;

        StartCoroutine(MoveOffscreenAndDestroy());
    }

    private IEnumerator MoveOffscreenAndDestroy()
    {
        Vector3 offscreenPos = exitPoint.position + (exitPoint.right * 5f);
        float duration = 1.0f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            foreach (Transform segment in segments)
            {
                if (segment != null)
                    segment.position = Vector3.Lerp(segment.position, offscreenPos, t);
            }
            yield return null;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.OnSnakeCompleted(this);

        gameObject.SetActive(false);
    }

    public void ResetSnake()
    {
        StopAllCoroutines();
        isMoving = false;
        hasCompleted = false;
        distanceTraveled = 0f;
        CalculateStartProgress();
        gameObject.SetActive(true);
    }

    public bool IsMoving() => isMoving;
    public bool HasCompleted() => hasCompleted;
}