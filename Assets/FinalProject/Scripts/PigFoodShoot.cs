using System;
using UnityEngine;
using UnityEngine.InputSystem;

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

    StarterAssets.ThirdPersonController controller;
    bool aiming;

    PigGrowth growth;
    PigStamina stamina;
    float nextFire;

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
        controller.MovementLocked = value;
        if (aimIndicator) aimIndicator.SetActive(value);
    }

    private Vector3 GetAimDirection()
    {
        var cam = Camera.main.transform;
        Vector3 point = cam.position + cam.forward * aimRange;
        if (Physics.Raycast(cam.position, cam.forward, out var hit, aimRange, aimMask, QueryTriggerInteraction.Ignore))
            point = hit.point;

        Vector3 dir = point - attackPoint.position;
        dir.y = 0f;   // keep shots level

        if (Vector3.Dot(dir, transform.forward) < 0f) return transform.forward;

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
