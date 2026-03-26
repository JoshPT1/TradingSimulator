using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Drives the intro boss dialogue and boss warning interrupts.
///
/// UI LAYOUT:
///   DialogueCanvas
///   └── DialogueBox          (UI > Image)
///       ├── TxtSpeakerName   (TextMeshPro - Text)
///       ├── TxtDialogue      (TextMeshPro - Text)
///       └── TxtContinue      (TextMeshPro - Text — e.g. "[ E ] Continue")
/// </summary>
public class DialogueSystem : MonoBehaviour
{
    [Header("References")]
    public StockSimulator stock;

    [Header("HUD")]
    [Tooltip("The HUD canvas containing the slider and look right button")]
    public GameObject hudCanvas;

    [Header("Player Movement")]
    [Tooltip("The Main Camera")]
    public Transform playerTransform;
    [Tooltip("Empty GameObjects placed along the route from boss to desk, in order")]
    public Transform[] waypoints;
    [Tooltip("How fast the camera moves between waypoints")]
    public float moveSpeed = 2f;
    [Tooltip("So LookRight resets its home position after arriving at the desk")]
    public LookRight lookRight;

    [Header("Dialogue UI")]
    public GameObject      dialogueBox;
    public TextMeshProUGUI txtSpeakerName;
    public TextMeshProUGUI txtDialogue;
    public TextMeshProUGUI txtContinue;

    [Header("Intro Dialogue")]
    public string speakerName = "Ms. Harlow";
    [TextArea(2, 4)]
    public string[] introLines = new string[]
    {
        "Welcome to your first day at Harlow Capital. I hope you're ready to work.",
        "Your task is simple: take the $1,000 in your account and turn it into $3,000.",
        "You have one stock to trade. Watch it closely — it moves fast.",
        "One piece of advice: don't panic when it drops. It always comes back.",
        "Now get to your desk and get started."
    };

    [Header("Typewriter Settings")]
    public float typeSpeed = 0.03f;

    [Header("Input")]
    public KeyCode advanceKey = KeyCode.E;

    // --- State ---
    public bool IntroDone { get; private set; } = false;

    private int  _currentLine  = 0;
    private bool _lineComplete = false;
    private bool _busy         = false;   // true while a warning is showing

    void Start()
    {
        if (hudCanvas)      hudCanvas.SetActive(false);
        if (txtSpeakerName) txtSpeakerName.text = speakerName;
        if (txtContinue)    txtContinue.gameObject.SetActive(false);
        if (dialogueBox)    dialogueBox.SetActive(true);

        StartCoroutine(TypeLine(introLines[0]));
    }

    void Update()
    {
        if (IntroDone && !_busy) return;

        if (Input.GetKeyDown(advanceKey))
        {
            if (!_lineComplete)
            {
                // Skip typewriter — show full line immediately
                StopAllCoroutines();
                txtDialogue.text = _busy ? _warningLine : introLines[_currentLine];
                _lineComplete    = true;
                if (txtContinue) txtContinue.gameObject.SetActive(true);
            }
            else
            {
                if (_busy)
                    EndWarning();
                else
                    AdvanceLine();
            }
        }
    }

    // ---------------------------------------------------------------
    //  Intro flow
    // ---------------------------------------------------------------

    void AdvanceLine()
    {
        _currentLine++;

        if (_currentLine >= introLines.Length)
        {
            EndIntro();
            return;
        }

        _lineComplete = false;
        if (txtContinue) txtContinue.gameObject.SetActive(false);
        StartCoroutine(TypeLine(introLines[_currentLine]));
    }

    void EndIntro()
    {
        IntroDone = true;

        if (dialogueBox) dialogueBox.SetActive(false);

        if (waypoints != null && waypoints.Length > 0)
            StartCoroutine(MoveAlongWaypoints());
        else
        {
            OnArrived();
        }
    }

    IEnumerator MoveAlongWaypoints()
    {
        foreach (Transform waypoint in waypoints)
        {
            if (waypoint == null) continue;

            // Move and rotate toward this waypoint until we're close enough
            while (Vector3.Distance(playerTransform.position, waypoint.position) > 0.01f)
            {
                playerTransform.position = Vector3.MoveTowards(
                    playerTransform.position,
                    waypoint.position,
                    moveSpeed * Time.deltaTime
                );

                playerTransform.rotation = Quaternion.Lerp(
                    playerTransform.rotation,
                    waypoint.rotation,
                    Time.deltaTime * moveSpeed
                );

                yield return null;
            }

            // Snap exactly to waypoint
            playerTransform.position = waypoint.position;
            playerTransform.rotation = waypoint.rotation;
        }

        OnArrived();
    }

    void OnArrived()
    {
        if (hudCanvas)  hudCanvas.SetActive(true);
        if (lookRight != null) lookRight.RecordDefault();
        if (stock) stock.StartSimulation();
    }

    // ---------------------------------------------------------------
    //  Boss warning (called by BossWarning.cs)
    // ---------------------------------------------------------------

    private string _warningLine = "";

    public void TriggerWarning(string line)
    {
        if (_busy || !IntroDone) return;

        _busy        = true;
        _warningLine = line;
        _lineComplete = false;

        if (txtSpeakerName) txtSpeakerName.text = speakerName;
        if (txtContinue)    txtContinue.gameObject.SetActive(false);
        if (dialogueBox)    dialogueBox.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(TypeLine(line));
    }

    void EndWarning()
    {
        _busy = false;
        if (dialogueBox) dialogueBox.SetActive(false);
    }

    // ---------------------------------------------------------------
    //  Shared
    // ---------------------------------------------------------------

    IEnumerator TypeLine(string line)
    {
        txtDialogue.text = "";

        foreach (char c in line)
        {
            txtDialogue.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        _lineComplete = true;
        if (txtContinue) txtContinue.gameObject.SetActive(true);
    }
}
