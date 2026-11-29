using System.Collections;
using UnityEngine;

public class FishSwimming : MonoBehaviour
{
    public float speed = 2.0f;
    public float boundaryLimit = 6.0f;
    public float jumpDistance = 0.5f;
    private int direction = 1;

    private Coroutine swimCoroutine;

    void Start()
    {
        swimCoroutine = StartCoroutine(Swim());
    }

    public void GotCaught()
    {
        speed = 0.0f;
        if (swimCoroutine != null)
        {
            StopCoroutine(swimCoroutine);
        }
    }

    IEnumerator Swim()
    {
        while (true)
        {
            transform.Translate(Vector3.right * speed * direction * Time.deltaTime);

            if (Mathf.Abs(transform.localPosition.x) > boundaryLimit)
            {
                FlipFishDirection();
            }

            yield return null;
        }
    }

    void FlipFishDirection()
    {
        direction *= -1;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;

        transform.localPosition = new Vector3(
            transform.localPosition.x + (jumpDistance * direction),
            transform.localPosition.y,
            transform.localPosition.z
        );
    }
}
