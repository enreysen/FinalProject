using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.UI;

public class PigFoodShoot : MonoBehaviour
{
    public bool unlocked;
    public HintUI hintUI;

    public Transform attackPoint; // where the food bullet will originate from
    public FoodProjectile projectilePrefab;
    public float staminaCost = 15f;
    public float sizeCost = 0.1f;
    public float safeMinMargin = 0.05f;
    public float fireGap = 0.3f;
    public float baseDamage = 1f;

    public float aimTurnSpeed = 15;
    public float aimRange = 50f;
    public LayerMask aimMask = ~0;
    public CinemachineCamera followCamera;
    public float aimFOV = 35f;
    public float zoomSpeed = 10f;
    private float normalFOV;
    private StarterAssets.ThirdPersonController controller;
    public bool aiming;
    private PigGrowth growth;
    private PigStamina stamina;
    private float nextFire;

    [Header("Visual")]
    public GameObject crosshair;
    public Image crosshairImage;
    public Transform visual;
    public float windUpTime = 0.15f;
    public float strikeTime = 0.08f;
    public float recoverTime = 0.2f;
    public float windUpDistance = 0.25f;
    public float strikeDistance = 0.5f;
    public float windUpTilt = 10f;
    public Vector3 forwardAxis = Vector3.forward;
    private Vector3 startPos;
    private Quaternion startRot;
    bool firing;

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip shootSound;
    public AudioClip unlockSound;


    private void Start()
    {
        normalFOV = followCamera.Lens.FieldOfView;
    }
    private void Awake()
    {
        growth = GetComponent<PigGrowth>();
        stamina = GetComponent<PigStamina>();
        controller = GetComponent<StarterAssets.ThirdPersonController>();
    }

    public void Unlock()
    {
        unlocked = true;
        soundTrigger.PlaySound(unlockSound);
        StartCoroutine(ShowHints());
    }

    IEnumerator ShowHints()
    {
        hintUI.Hint("Hold Right Click to aim, then Left Click to fire. \n\nShots cost size and stamina. Missed shots drop edible leftovers.", "Food Shoot Upgrade", 6f);
        yield return new WaitForSeconds(7.5f);
        hintUI.Hint("Stun each head with melee attacks, then force feed with Food Shoot to kill.", "Combat", 6f);
    }

    private void Update()
    {
        if (!unlocked || controller.DialogueLocked || controller.MovementLocked) { SetAiming(false); crosshair.SetActive(false); return; }

        SetAiming(Mouse.current.rightButton.isPressed);
        var lens = followCamera.Lens;
        lens.FieldOfView = Mathf.Lerp(lens.FieldOfView, aiming ? aimFOV : normalFOV, zoomSpeed * Time.deltaTime);
        followCamera.Lens = lens;

        if (!aiming)
        {
            crosshair.SetActive(false);

            // reset clamps to original valuess
            controller.TopClamp = 70.0f; // look down
            controller.BottomClamp = -30.0f; // look up
            return;
        }

        // turn pig toward where the camera is looking
        var cam = Camera.main.transform;
        Quaternion target = Quaternion.Euler(0f, cam.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, aimTurnSpeed * Time.deltaTime);

        // edit clamp values so player can only look so far up/down
        controller.TopClamp = 30.0f; // look down
        controller.BottomClamp = -5.0f; // look up


        // crosshair color changes when aiming at enemy
        bool onEnemy = Physics.Raycast(cam.position + cam.forward * 3f, cam.forward, out var h, aimRange, aimMask) && (h.collider.GetComponentInParent<IBossDamageable>() != null || h.collider.GetComponentInParent<WormController>() != null);
        bool enoughResources = stamina.Current >= staminaCost && (growth.TargetSize - sizeCost > growth.minSize + safeMinMargin);

        Color c;
        if (onEnemy && enoughResources) c = Color.red;
        else if (enoughResources) c = Color.white;
        else { c = Color.dimGray; }

        // crosshair color changes when not enough stamina or size and/or aiming at enemy
        crosshairImage.color = c;

        crosshair.SetActive(true);

        if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextFire)
            StartCoroutine(TryFire());
    }

    private void SetAiming(bool value)
    {
        if (aiming == value) return;
        aiming = value;
        controller.StrafeMode = value;
    }

    private Vector3 GetAimDirection()
    {
        var cam = Camera.main.transform;
        float skip = Vector3.Distance(cam.position, transform.position) + 0.5f;
        Vector3 origin = cam.position + cam.forward * skip;

        Vector3 point = origin + cam.forward * aimRange;
        if (Physics.Raycast(origin, cam.forward, out var hit, aimRange, aimMask, QueryTriggerInteraction.Ignore))
            point = hit.point;

        Vector3 dir = point - attackPoint.position;

        // allow player to shoot a bit upwards/downwards
        float pitch = Mathf.Asin(dir.normalized.y) * Mathf.Rad2Deg;
        if (Mathf.Abs(pitch) > 40f)
            dir = Quaternion.AngleAxis(0f, Vector3.up) * new Vector3(dir.x, Mathf.Tan(Mathf.Sign(pitch) * 40f * Mathf.Deg2Rad) * new Vector2(dir.x, dir.z).magnitude, dir.z);

        return dir.sqrMagnitude > 0.01f ? dir.normalized : transform.forward;
    }

    IEnumerator TryFire()
    {
        if (growth.TargetSize - sizeCost < growth.minSize + safeMinMargin) yield break;
        if (!stamina.TrySpend(staminaCost)) yield break;
        nextFire = Time.time + fireGap;
        if (firing) yield break;
        firing = true;
        soundTrigger.PlaySound(shootSound);

        startPos = visual.localPosition;
        startRot = visual.localRotation;
        Vector3 facing = startRot * forwardAxis;

        Vector3 back = startPos - facing * windUpDistance;
        Vector3 front = startPos + facing * strikeDistance;
        Quaternion tilted = startRot * Quaternion.Euler(-windUpTilt, 0f, 0f);

        // wind up visual
        for (float t = 0f; t < 1f; t += Time.deltaTime / windUpTime)
        {
            float e = Mathf.SmoothStep(0f, 1f, t);
            visual.localPosition = Vector3.Lerp(startPos, back, e);
            visual.localRotation = Quaternion.Slerp(startRot, tilted, e);
            yield return null;
        }

        // shoot projectile and change size
        // visual
        for (float t = 0f; t < 1f; t += Time.deltaTime / strikeTime)
        {
            visual.localPosition = Vector3.Lerp(back, front, t * t);
            visual.localRotation = Quaternion.Slerp(tilted, startRot, t);
            yield return null;
        }

        growth.ChangeSize(-sizeCost);

        var projectile = Instantiate(projectilePrefab, attackPoint.position, Quaternion.LookRotation(GetAimDirection()));
        projectile.transform.localScale *= growth.Size; // bigger pig, bigger blob
        projectile.damage = baseDamage * Mathf.Lerp(0.7f, 1.5f, growth.Normalized);
        projectile.refundAmount = sizeCost * 0.5f;

        // recover visual
        for (float t = 0f; t < 1f; t += Time.deltaTime / recoverTime)
        {
            visual.localPosition = Vector3.Lerp(front, startPos, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        ResetVisual(); // reset after visual
    }

    private void ResetVisual()
    {
        visual.localPosition = startPos;
        visual.localRotation = startRot;
        firing = false;
    }

    void OnDisable() => SetAiming(false);
}
