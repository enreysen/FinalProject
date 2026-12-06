using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public Transform player;
    public SizePressurePlate plate;

    [Header("UI")]
    public HintUI hintUI;
    public DialogueUI dialogueUI;

    [Header("Larva")]
    public GameObject larvaPrefab;
    public Transform[] spawnPoints;
    public int larvaCount = 3;

    [Header("Hints")]
    [TextArea] public string movementTitle = "Movement";
    [TextArea] public string movementHint = "Use WASD to move, mouse to look.";
    [TextArea] public string combatTitle = "Combat";
    [TextArea] public string combatHint = "Left click to headbutt.";
    [TextArea] public string sizeTitle = "Size";
    [TextArea] public string sizeHint = "Eat larvae slime to grow in size.";
    bool hasShownSizeHint = false;
    [TextArea] public string dashTitle = "Dash";
    [TextArea] public string dashHint = "Press F to dash.";
    [TextArea] public string shrinkTitle = "Shrink";
    [TextArea] public string shrinkHint = "To fit through narrow spaces, hold Shift while moving to sprint and burn off size.";
    [TextArea] public string fedHint = "The old pig gives you food.";

    [Header("Dialogue")]
    public Transform npc;
    public string speaker = "Old Pig";
    [TextArea(2, 4)]
    public string[] introLines =
    {
        "intro lines blah blah blah"
    };
    [TextArea(2, 4)]
    public string[] afterFightLines =
    {
        "after fight blah blah blah"
    };
    [TextArea(2, 4)] public string[] offerLines = { "Here, have some slop." };

    DialogueSequence afterFight;
    DialogueSequence offer;
    PigGrowth growth;
    int alive;
    bool started;

    void Start()
    {
        if (!player)
        {
            var pig = FindAnyObjectByType<PigHealth>();
            if (pig) player = pig.transform;
        }
        growth = player.GetComponent<PigGrowth>();

        if (hintUI) hintUI.Hint(movementHint, movementTitle, 10f);

        BuildDialogue();

        // plate pressed -> unlock exit and teach shrinking
        if (plate) plate.onPressed.AddListener(Shrink);
    }

    DialogueSequence Make(string name, string[] texts, bool interact)
    {
        var g = new GameObject(name);
        g.transform.SetParent(transform, false);
        var d = g.AddComponent<DialogueSequence>();

        d.lines = new DialogueSequence.Line[texts.Length];
        for (int i = 0; i < texts.Length; i++)
            d.lines[i] = new DialogueSequence.Line
            {
                speaker = speaker,
                text = texts[i],
                onShown = new UnityEngine.Events.UnityEvent()
            };

        d.onFinished = new UnityEngine.Events.UnityEvent();
        d.startOnInteract = interact;
        d.npc = npc;
        d.player = player;
        d.ui = dialogueUI;
        return d;
    }

    void BuildDialogue()
    {
        var intro = Make("Dialogue_Intro", introLines, true);
        intro.onFinished.AddListener(StartAmbush);

        afterFight = Make("Dialogue_AfterFight", afterFightLines, false);
        afterFight.lines[0].onShown.AddListener(GiveDash);
        afterFight.onFinished.AddListener(ShowDashHint);
        afterFight.onFinished.AddListener(GiveSize);
        afterFight.onFinished.AddListener(EnableOffer);

        offer = Make("Dialogue_Offer", offerLines, true);
        offer.playOnce = false;
        offer.enabled = false;
        offer.onFinished.AddListener(GiveSize);
    }

    // after intro dialogue ends
    public void StartAmbush()
    {
        if (started) return;
        started = true;
        SpawnWorms();
    }

    void SpawnWorms()
    {
        if (hintUI) hintUI.Hint(combatHint, combatTitle, 8f);

        for (int i = 0; i < larvaCount; i++)
        {
            var p = spawnPoints[i % spawnPoints.Length];
            var go = Instantiate(larvaPrefab, p.position, p.rotation);
            var worm = go.GetComponentInChildren<WormController>();
            if (worm != null)
            {
                worm.SetPlayer(player);
                worm.Alert();
                alive++;
                worm.onDeath += OnLarvaDied;
                worm.ignoreDetectionRange = true;
            }
        }

        // don't leave the player stuck
        if (alive == 0) afterFight.Play();
    }

    void OnLarvaDied()
    {
        alive--;
        if (hintUI && !hasShownSizeHint)
        {
            hintUI.Hint(sizeHint, sizeTitle, 5f);
            hasShownSizeHint = true;
        }


        if (alive > 0) return;
        afterFight.Play();
    }

    // give dash
    public void GiveDash()
    {
        var dash = player.GetComponent<PigDash>();
        if (dash) dash.Unlock();
    }
    public void ShowDashHint()
    {
        if (hintUI) hintUI.Hint(dashHint, dashTitle, 7f);
    }

    // prevent player from soft-locking the tutorial
    public void GiveSize()
    {
        if (plate && growth.Normalized < plate.requiredNormalized + 0.02f)
        {
            growth.ChangeSize(growth.maxSize - growth.TargetSize);
            if (hintUI) hintUI.Hint(fedHint, "", 5f);
        }
    }

    public void EnableOffer()
    {
        if (offer) offer.enabled = true;
    }

    // plate pressed: unlock the exit and teach shrinking
    public void Shrink()
    {
        if (hintUI) hintUI.Hint(shrinkHint, shrinkTitle, 10f);
    }
}