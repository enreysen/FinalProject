using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using StarterAssets;

public class PigFoodShoot : MonoBehaviour
{
    public bool unlocked;
    public Transform attackPoint; // where the food bullet will originate from
    public FoodProjectile projectilePrefab;
    public float staminaCost = 15f;
    public float sizeCost = 0.1f;
    public float safeMinMargin = 0.05f;
    public float fireGap = 0.3f;
    public float baseDamage = 1f;

    public GameObject aimIndicator; // crosshair
    public float aimTurnSpeed = 15;
    public float aimRange = 50f;
    public LayerMask aimMask = ~0;
    public CinemachineCamera followCamera;
    public float aimFOV = 35f;
    public float zoomSpeed = 10f;
    private float normalFOV;
    private StarterAssets.ThirdPersonController controller;
    private bool aiming;
    private PigGrowth growth;
    private PigStamina stamina;
    private float nextFire;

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

    public void Unlock() => unlocked = true;

    private void Update()
    {
        if (!unlocked) { SetAiming(false); return; }

        SetAiming(Keyboard.current.fKey.isPressed);
        var lens = followCamera.Lens;
        lens.FieldOfView = Mathf.Lerp(lens.FieldOfView, aiming ? aimFOV : normalFOV, zoomSpeed * Time.deltaTime);
        followCamera.Lens = lens;

        if (!aiming) return;

        // turn pig toward where the camera is looking
        var cam = Camera.main.transform;
        Quaternion target = Quaternion.Euler(0f, cam.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, aimTurnSpeed * Time.deltaTime);

        if (Mouse.current.rightButton.wasPressedThisFrame && Time.time >= nextFire)
            TryFire();
    }

    private void SetAiming(bool value)
    {
        if (aiming == value) return;
        aiming = value;
        controller.StrafeMode = value;
        if (aimIndicator) aimIndicator.SetActive(value);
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
        dir.y = 0f;

        return dir.sqrMagnitude > 0.01f ? dir.normalized : transform.forward;
    }

    private void TryFire()
    {
        if (growth.TargetSize - sizeCost < growth.minSize + safeMinMargin) return;
        if (!stamina.TrySpend(staminaCost)) return;

        nextFire = Time.time + fireGap;
        growth.ChangeSize(-sizeCost);

        var projectile = Instantiate(projectilePrefab, attackPoint.position, Quaternion.LookRotation(GetAimDirection()));
        projectile.transform.localScale *= growth.Size; // bigger pig, bigger blob
        projectile.damage = baseDamage * Mathf.Lerp(0.7f, 1.5f, growth.Normalized);
        projectile.refundAmount = sizeCost * 0.5f;



    }

    void OnDisable() => SetAiming(false);
}
