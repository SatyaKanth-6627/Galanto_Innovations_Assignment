using System.Collections;
using UnityEngine;

public class MoveKnife : MonoBehaviour
{
    [Header("Chop Settings")]
    [SerializeField] private float moveDistance = 0.5f;    // uniform movement distance
    [SerializeField] private float moveSpeed = 3f;         // uniform speed for knife and slice
    private bool isChopping = false;
    private Vector3 originalPosition;

    [SerializeField] AudioClip choppingClip;

    void Start()
    {
        originalPosition = transform.position;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow) && !isChopping)
        {
            StartCoroutine(ChopMotion());
            AudioManager.Instance?.PlayKnifeSound(choppingClip);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            StartCoroutine(MoveRightMotion());
        }
    }

    public void SliceAction()
    {
        StartCoroutine(ChopMotion());
        AudioManager.Instance?.PlayKnifeSound(choppingClip);

        MeshSlicer nearest = FindClosestSlicer();
        if (nearest != null)
            nearest.StartCoroutine(nearest.SliceObject());
        else
            Debug.LogWarning("⚠ No active slicer found near knife!");
    }

    public void MoveAction()
    {
        StartCoroutine(MoveRightMotion());
    }

    private MeshSlicer FindClosestSlicer()
    {
        MeshSlicer[] all = FindObjectsOfType<MeshSlicer>();
        MeshSlicer closest = null;
        float minDist = Mathf.Infinity;

        foreach (MeshSlicer s in all)
        {
            float d = Vector3.Distance(transform.position, s.transform.position);
            if (d < minDist)
            {
                minDist = d;
                closest = s;
            }
        }
        return closest;
    }

    private IEnumerator ChopMotion()
    {
        isChopping = true;
        Vector3 downPosition = originalPosition - new Vector3(0f, moveDistance, 0f);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            transform.position = Vector3.Lerp(originalPosition, downPosition, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        yield return new WaitForSeconds(0.1f);

        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            transform.position = Vector3.Lerp(downPosition, originalPosition, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        transform.position = originalPosition;
        isChopping = false;
    }

    private IEnumerator MoveRightMotion()
    {
        float pauseTime = 0.2f;
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + Vector3.right * moveDistance;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMoveSound();

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            transform.position = Vector3.Lerp(startPos, endPos, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        yield return new WaitForSeconds(pauseTime);

        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            transform.position = Vector3.Lerp(endPos, startPos, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        transform.position = startPos;
    }
}
