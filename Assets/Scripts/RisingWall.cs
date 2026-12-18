using System.Collections;
using UnityEngine;

public sealed class RisingWall : MonoBehaviour
{
    [SerializeField] private float liftHeight = 3.35f;
    [SerializeField] private float moveSpeed = 4.5f;

    private Vector3 loweredPosition;
    private Coroutine moveCoroutine;
    private bool raised;

    private void Awake()
    {
        loweredPosition = transform.position;
    }

    public void Open() => SetRaised(true);

    public void Close() => SetRaised(false);

    private void SetRaised(bool shouldRaise)
    {
        if (raised == shouldRaise && moveCoroutine == null) return;
        raised = shouldRaise;

        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        Vector3 target = loweredPosition + Vector3.up * (raised ? liftHeight : 0f);
        moveCoroutine = StartCoroutine(MoveTo(target));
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
