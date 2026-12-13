using UnityEngine;

// No XR Interaction Toolkit needed. Meta's Interactable Unity Event Wrapper
// calls Press(), Hover() and Unhover() through UnityEvents in the Inspector.

public enum ButtonKind { True, False, AI, Human, LockIn, PlayAgain }

public class PodiumButton : MonoBehaviour
{
    [Header("Quiz")]
    public ButtonKind kind;
    public QuizManager quiz;
    public PodiumButton partner;          // False for True, Human for AI. Empty for Lock In

    [Header("Look")]
    public Renderer rend;                 // auto-found if left empty
    public Color idleColor = Color.gray;
    public Color hoverColor = Color.white;
    public Color selectedColor = Color.yellow;

    [Header("Press Animation")]
    public Transform visual;              // the part that moves (mesh + label). Defaults to this object
    public float pressDepth = 0.012f;     // 1.2 cm
    public float moveSpeed = 0.15f;       // meters per second
    public float tapDuration = 0.15f;     // how long Lock In stays down
    public AudioClip clickSound;

    [Header("Scale Animation")]
    public float hoverScale = 1.08f;      // grows a little when a hand hovers over it
    public float pressSquash = 0.2f;      // how much it squishes on a press (0.2 = 20%)
    public float squashDuration = 0.2f;   // seconds for the squish-and-bounce
    public float scaleSpeed = 12f;        // how quickly it eases toward the hover size

    bool isSelected, isHovered;
    float tapTimer;
    float squashTimer;
    float hoverAmount;                    // 0 = idle size, 1 = hover size
    Vector3 restPos;
    Vector3 restScale;

    void Awake()
    {
        if (visual == null) visual = transform;
        if (rend == null) rend = GetComponentInChildren<Renderer>();
        if (rend != null) idleColor = rend.material.color;
        restPos = visual.localPosition;
        restScale = visual.localScale;
        UpdateColor();
    }

    void Update()
    {
        if (tapTimer > 0f) tapTimer -= Time.deltaTime;

        bool down = isSelected || tapTimer > 0f;
        Vector3 target = restPos + (down ? Vector3.down * pressDepth : Vector3.zero);
        visual.localPosition = Vector3.MoveTowards(
            visual.localPosition, target, moveSpeed * Time.deltaTime);

        // Ease toward the hover size
        hoverAmount = Mathf.MoveTowards(hoverAmount, isHovered ? 1f : 0f, scaleSpeed * Time.deltaTime);
        float scale = Mathf.Lerp(1f, hoverScale, hoverAmount);

        // Squish flat and wide, then bounce back
        Vector3 squash = Vector3.one;
        if (squashTimer > 0f)
        {
            squashTimer -= Time.deltaTime;
            float p = 1f - Mathf.Clamp01(squashTimer / squashDuration);
            float s = Mathf.Sin(p * Mathf.PI) * pressSquash;
            squash = new Vector3(1f + s * 0.5f, 1f - s, 1f + s * 0.5f);
        }

        visual.localScale = Vector3.Scale(restScale * scale, squash);
    }

    // ---- Hook these up in the Inspector (see steps below) ----

    public void Press()
    {
        Debug.Log(name + " Press called");   // use "Hover called" in Hover()
        if (quiz == null) { Debug.LogWarning(name + ": Quiz slot is empty"); return; }
        if (!quiz.CanAnswer && kind != ButtonKind.PlayAgain) return;

        if (partner != null)
        {
            isSelected = true;
            partner.SetSelected(false);
        }

        tapTimer = tapDuration;
        squashTimer = squashDuration;
        if (clickSound != null) AudioSource.PlayClipAtPoint(clickSound, transform.position);

        quiz.OnButtonPressed(kind);
        UpdateColor();
    }

    public void Hover() { isHovered = true; UpdateColor();
        Debug.Log(name + " hover called");   }
    public void Unhover() { isHovered = false; UpdateColor(); }

    // ---- Called by QuizManager ----

    public void SetSelected(bool value)
    {
        isSelected = value;
        UpdateColor();
    }

    void UpdateColor()
    {
        if (rend == null) return;
        rend.material.color = isSelected ? selectedColor : isHovered ? hoverColor : idleColor;
    }


}