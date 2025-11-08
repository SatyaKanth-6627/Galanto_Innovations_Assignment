using EzySlice;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshSlicer : MonoBehaviour
{
    public static MeshSlicer instance;
    [SerializeField] private GameObject knifePlane;
    [SerializeField] private Material crossSectionMaterial;
    [SerializeField] private bool canSlice = true;

    [Header("Motion Settings")]
    [SerializeField] private float moveDistance = 0.5f;
    [SerializeField] private float moveDuration = 0.8f;
    [SerializeField] private float fallAngle = 0f;

    private static List<Transform> allPieces = new List<Transform>();
    [SerializeField] AudioClip moveClip;

    void Awake() => instance = this;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow) && canSlice)
            StartCoroutine(SliceObject());

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            StartCoroutine(MoveAllPiecesRight());
            ScoreManager.instance.UpdateScore(1);
        }
    }

    public IEnumerator SliceObject()
    {
        if (!canSlice) yield break;
        canSlice = false;

        Vector3 planePos = knifePlane.transform.position;
        Vector3 planeNormal = knifePlane.transform.up;

        SlicedHull hull = gameObject.Slice(planePos, planeNormal, crossSectionMaterial);
        if (hull == null)
        {
            Debug.LogWarning("? Slice failed — Plane missed mesh or mesh not readable.");
            canSlice = true;
            yield break;
        }

        GameObject upper = hull.CreateUpperHull(gameObject, crossSectionMaterial);
        GameObject lower = hull.CreateLowerHull(gameObject, crossSectionMaterial);

        SetupPiece(upper);
        SetupPiece(lower);

        yield return null;
        Destroy(gameObject);

        upper.GetComponent<MeshSlicer>().StartCoroutine(upper.GetComponent<MeshSlicer>().MoveUpper(upper.transform));
        lower.GetComponent<MeshSlicer>().StartCoroutine(lower.GetComponent<MeshSlicer>().MoveAndFallLower(lower.transform));
    }

    private void SetupPiece(GameObject obj)
    {
        obj.layer = gameObject.layer;
        obj.transform.position = transform.position;
        obj.transform.rotation = transform.rotation;

        var col = obj.AddComponent<MeshCollider>();
        col.convex = true;

        var rb = obj.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        var slicer = obj.AddComponent<MeshSlicer>();
        slicer.knifePlane = knifePlane;
        slicer.crossSectionMaterial = crossSectionMaterial;
        slicer.moveDistance = moveDistance;
        slicer.moveDuration = moveDuration;
        slicer.fallAngle = fallAngle;

        if (!allPieces.Contains(obj.transform))
            allPieces.Add(obj.transform);
    }

    private IEnumerator MoveUpper(Transform target)
    {
        Vector3 startPos = target.position;
        Vector3 endPos = startPos + Vector3.right * moveDistance;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / moveDuration;
            target.position = Vector3.Lerp(startPos, endPos, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }

        target.position = endPos;
    }

    private IEnumerator MoveAndFallLower(Transform target)
    {
        Vector3 startPos = target.position;
        Vector3 endPos = startPos + Vector3.right * moveDistance;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / moveDuration);
            target.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        target.position = endPos;
    }

    private IEnumerator MoveAllPiecesRight()
    {
        if (allPieces.Count == 0) yield break;

        float duration = 0.5f;
        float distance = 0.5f;
        float t = 0f;

        AudioManager.Instance.PlayMoveSound();

        Dictionary<Transform, Vector3> startPositions = new Dictionary<Transform, Vector3>();
        foreach (Transform piece in allPieces)
            if (piece != null)
                startPositions[piece] = piece.position;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float s = Mathf.SmoothStep(0f, 1f, t);
            foreach (Transform piece in startPositions.Keys)
                if (piece != null)
                    piece.position = Vector3.Lerp(startPositions[piece], startPositions[piece] + Vector3.right * distance, s);
            yield return null;
        }

        foreach (Transform piece in allPieces)
        {
            if (piece == null) continue;
            Rigidbody rb = piece.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }
        }

        allPieces.Clear();
    }
}
