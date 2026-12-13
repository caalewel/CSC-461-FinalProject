using System.Collections;
using UnityEngine;

public class AnimalAnimation : MonoBehaviour
{
    public float jumpHeight = 0.4f;
    public float jumpDuration = 0.5f;
    public int numberOfJumps = 3;

    [Header("Randomization (so the crowd doesn't jump in sync)")]
    [Tooltip("Each animal waits a random time up to this many seconds before it starts jumping.")]
    public float maxStartDelay = 0.6f;
    [Tooltip("Jump height varies by this fraction, e.g. 0.3 = 70% to 130% of Jump Height.")]
    [Range(0f, 1f)] public float heightVariation = 0.3f;
    [Tooltip("Jump duration varies by this fraction, e.g. 0.2 = 80% to 120% of Jump Duration.")]
    [Range(0f, 1f)] public float durationVariation = 0.2f;
    [Tooltip("Adds 0 to this many extra jumps at random.")]
    public int maxExtraJumps = 2;
    [Tooltip("Random pause between jumps, up to this many seconds.")]
    public float maxPauseBetweenJumps = 0.15f;

    Vector3 startPosition;

    void Awake()
    {
        startPosition = transform.localPosition;
    }

    public void Celebrate()
    {
        Debug.Log("CELEBRATE CALLED: " + gameObject.name);

        StopAllCoroutines();
        transform.localPosition = startPosition;
        StartCoroutine(JumpRoutine());
    }

    float Vary(float value, float variation)
    {
        return value * Random.Range(1f - variation, 1f + variation);
    }

    IEnumerator JumpRoutine()
    {
        yield return new WaitForSeconds(Random.Range(0f, maxStartDelay));

        int jumps = numberOfJumps + Random.Range(0, maxExtraJumps + 1);

        for (int i = 0; i < jumps; i++)
        {
            // Every jump gets its own height and speed
            float height = Vary(jumpHeight, heightVariation);
            float duration = Mathf.Max(0.05f, Vary(jumpDuration, durationVariation));
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;

                float y = Mathf.Sin(Mathf.Clamp01(elapsed / duration) * Mathf.PI) * height;
                transform.localPosition = startPosition + Vector3.up * y;

                yield return null;
            }

            transform.localPosition = startPosition;

            if (maxPauseBetweenJumps > 0f)
                yield return new WaitForSeconds(Random.Range(0f, maxPauseBetweenJumps));
        }
    }
}
