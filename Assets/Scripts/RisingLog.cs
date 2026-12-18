using System.Collections;
using UnityEngine;

public sealed class RisingLog : MonoBehaviour
{
    [SerializeField] private float liftHeight = 2f;
    [SerializeField] private float moveSpeed = 4f;

    private Vector3 loweredPosition;
    private Vector3 raisedPosition;
    private Coroutine moveCoroutine;

    private void Awake()
    {
        loweredPosition = transform.position;
        raisedPosition = loweredPosition + Vector3.up * liftHeight;
    }

    public void Open() => SetRaised(true);

    public void Close() => SetRaised(false);

    private void SetRaised(bool raised)
    {
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveTo(raised ? raisedPosition : loweredPosition));
    }

    private IEnumerator MoveTo(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = target;
        moveCoroutine = null;
    }
}
