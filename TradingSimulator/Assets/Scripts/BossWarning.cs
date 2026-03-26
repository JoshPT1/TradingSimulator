using UnityEngine;

/// <summary>
/// Watches LookRight and triggers a boss warning via DialogueSystem
/// if the player has been looking at the monitor for too long.
/// Attach to any GameObject (e.g. GameManager).
/// </summary>
public class BossWarning : MonoBehaviour
{
    [Header("References")]
    public LookRight      lookRight;
    public DialogueSystem dialogueSystem;

    [Header("Settings")]
    [Tooltip("Seconds the player can look right before the boss interrupts")]
    public float lookTimeLimit = 5f;
    [Tooltip("Seconds before the boss can warn again after a previous warning")]
    public float cooldownTime  = 15f;

    [Header("Warning Lines")]
    [TextArea(1, 3)]
    public string[] warningLines = new string[]
    {
        "Hey! What are you doing? Eyes on your screen.",
        "I'm paying you to trade, not to stare at the wall.",
        "Focus! Keep your eyes on the monitor in front of you.",
        "Is there a problem? Get back to work.",
        "Last warning — stop looking around and focus."
    };

    private float _lookTimer    = 0f;
    private float _cooldownTimer = 0f;
    private int   _warningIndex  = 0;

    void Update()
    {
        // Only active after intro is done
        if (!dialogueSystem.IntroDone) return;

        // Count down cooldown
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= Time.deltaTime;
            return;
        }

        if (lookRight.IsLookingRight)
        {
            _lookTimer += Time.deltaTime;

            if (_lookTimer >= lookTimeLimit)
            {
                TriggerNextWarning();
                _lookTimer     = 0f;
                _cooldownTimer = cooldownTime;
            }
        }
        else
        {
            // Reset timer as soon as they look back
            _lookTimer = 0f;
        }
    }

    void TriggerNextWarning()
    {
        if (warningLines.Length == 0) return;

        string line = warningLines[_warningIndex % warningLines.Length];
        _warningIndex++;

        dialogueSystem.TriggerWarning(line);
    }
}
