using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BulletTracer : MonoBehaviour
{
    [SerializeField] private float Duration = 0.06f;
    [SerializeField] private float StartWidth = 0.045f;
    [SerializeField] private float EndWidth = 0.004f;

    private LineRenderer Line;
    private Coroutine ActiveRoutine;
    private void Awake()
    {
        Line = GetComponent<LineRenderer>();
        Line.positionCount = 2;
        Line.useWorldSpace = true;
        Line.startWidth = StartWidth;
        Line.endWidth = EndWidth;
        Line.enabled = false;
    }
    public void Show(Vector3 start, Vector3 end)
    {
        if (ActiveRoutine != null)
        {
            StopCoroutine(ActiveRoutine);
        }
        ActiveRoutine = StartCoroutine(AnimateTracer(start, end));
    }
    private IEnumerator AnimateTracer(Vector3 start, Vector3 end)
    {
        Line.SetPosition(0, start);
        Line.SetPosition(1, end);
        Line.enabled = true;
        float elapsed = 0f;
        while (elapsed < Duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / Duration);
            float width = Mathf.Lerp(StartWidth, EndWidth, t);
            Line.startWidth = width;
            Line.endWidth = EndWidth * (1f - t);
            yield return null;
        }
        Line.enabled = false;
        ActiveRoutine = null;
        Destroy(gameObject);
    }
}