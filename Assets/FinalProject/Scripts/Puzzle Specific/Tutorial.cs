using System.Collections;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public Transform player;
    public SizePressurePlate plate;
    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip dialogueSound;

    [Header("UI")]
    public HintUI hintUI;
    public DialogueUI dialogueUI;

    [Header("Larva")]
    public GameObject larvaPrefab;
    public GameObject[] spawnPoints;
    public int larvaCount = 3;
    public WormSpawner wormSpawner;

    [Header("Hints")]
    [TextArea] public string movementTitle = "Movement";
    [TextArea] public string movementHint = "Use WASD to move, mouse to look.";
    [TextArea] public string healthTitle = "Health & Stamina";
    [TextArea] public string healtHint = "Your health (green bar) and stamina (yellow bar) are visible in the top left HUD";
    [TextArea] public string combatTitle = "Combat";
    [TextArea] public string combatHint = "Left click to headbutt.";
    [TextArea] public string sizeTitle = "Size";
    [TextArea] public string sizeHint = "Eat larvae slime to grow in size.";
    bool hasShownSizeHint = false;
    [TextArea] public string dashTitle = "Dash";
    [TextArea] public string dashHint = "Press F to dash.";
    [TextArea] public string shrinkTitle = "Shrink";
    [TextArea] public string shrinkHint = "To fit through narrow spaces, hold Shift while moving to sprint and burn off size.";
    [TextArea] public string shrinkTitle2 = "Size";
    [TextArea] public string shrinkHint2 = "Size affects your strength and speed. Gaining size will increase your strength, but lower your speed.";
    [TextArea] public string fedHint = "The old pig offers you food.";
    [TextArea] public string tooFullHint = "The old pig offers you food, but you cannot bring yourself to eat more...";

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

    [TextArea(2, 4)]
    public string[] offerLines =
    {
        "Back for more? Here, have some slop.",
    };

    DialogueSequence afterFight;
    DialogueSequence offer;
    PigGrowth growth;
    bool afterFightStarted = false;
    bool afterFightFinished = false;
    bool started;
    bool tooSmallShown;
    bool plateDone;

    void Start()
    {
        if (!player)
        {
            var pig = FindAnyObjectByType<PigHealth>();
            if (pig) player = pig.transform;
        }
        growth = player.GetComponent<PigGrowth>();

        if (hintUI)
        {
            StartCoroutine(ShowStartInformation());
        }

        BuildDialogue();

        // plate pressed -> unlock exit and teach shrinking
        if (plate) plate.onPressed.AddListener(Shrink);
    }

    void Update()
    {
        if (wormSpawner.killedStopAmount) wormSpawner.StopSpawning();

        if (wormSpawner.killedStopAmount && !afterFightStarted && wormSpawner.alive == 0)
        {
            afterFightStarted = true;
            afterFight.Play();

            for (int i = 0; i < spawnPoints.Length; i++) // remove fire
            {
                spawnPoints[i].SetActive(false);
            }
        }

        if (plateDone || !plate || !growth) return;

        bool nearPlate = Vector3.Distance(player.position, plate.transform.position) < 6f;
        bool tooSmall = growth.Normalized < plate.requiredNormalized;

        if (nearPlate && tooSmall && !tooSmallShown && afterFightFinished) // show hint if player too small to press down plate

        {
            hintUI.Hint("You're too small to press the plate. Eat food, or ask the old pig for more slop.", "Pressure Plate", 6f);
            tooSmallShown = true;
        }
        if (!nearPlate || !tooSmall) tooSmallShown = false;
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
        d.lockMovement = true;
        d.player = player;
        d.ui = dialogueUI;
        d.soundTrigger = soundTrigger;
        d.dialogueSound = dialogueSound;
        return d;
    }

    void BuildDialogue()
    {
        var intro = Make("Dialogue_Intro", introLines, true);
        intro.onFinished.AddListener(StartAmbush);

        afterFight = Make("Dialogue_AfterFight", afterFightLines, false);
        afterFight.lines[3].onShown.AddListener(GiveDash); // give dash line
        afterFight.lines[4].onShown.AddListener(GiveSize); // give size line
        afterFight.onFinished.AddListener(EnableOffer);

        offer = Make("Dialogue_Offer", offerLines, true);
        offer.playOnce = false;
        offer.enabled = false;
        offer.lines[0].onShown.AddListener(GiveSize);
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

        if (hintUI) StartCoroutine(ShowCombatHints());

        for (int i = 0; i < spawnPoints.Length; i++) // get the fire
        {
            spawnPoints[i].SetActive(true);
        }

        wormSpawner.spawning = true;

        // don't leave the player stuck
        if (wormSpawner.killedStopAmount & wormSpawner.alive == 0) afterFight.Play();
    }
    IEnumerator ShowStartInformation()
    {
        if (hintUI) hintUI.Hint(movementHint, movementTitle, 6f);
        yield return new WaitForSeconds(6.5f);
        hintUI.Hint(healtHint, healthTitle, 6f);

    }

    IEnumerator ShowCombatHints()
    {
        hintUI.Hint(combatHint, combatTitle, 6f);
        yield return new WaitForSeconds(6.5f);
        hintUI.Hint(sizeHint, sizeTitle, 6f);

    }

    // give dash
    public void GiveDash()
    {
        var dash = player.GetComponent<PigDash>();
        if (dash) dash.Unlock();
        if (hintUI) hintUI.Hint(dashHint, dashTitle, 7f);

        // set tutorial to complete
        GameProgress.Complete("Tutorial");
    }

    // prevent player from soft-locking the tutorial
    public void GiveSize()
    {
        if (plate && growth.Normalized < plate.requiredNormalized + 0.02f)
        {
            growth.ChangeSize(growth.maxSize - growth.TargetSize);
            if (hintUI) hintUI.Hint(fedHint, "", 5f);
        }
        else
        {
            if (hintUI) hintUI.Hint(tooFullHint, "", 5f);
        }
    }

    public void EnableOffer()
    {
        afterFightFinished = true;
        if (offer) offer.enabled = true;
    }

    // plate pressed: unlock the exit and teach shrinking
    public void Shrink()
    {
        plateDone = true;
        if (hintUI) StartCoroutine(ShowShrinkHints());
    }

    IEnumerator ShowShrinkHints()
    {
        hintUI.Hint(shrinkHint, shrinkTitle, 6);
        yield return new WaitForSeconds(6.5f);
        hintUI.Hint(shrinkHint2, shrinkTitle2, 6);
    }
}