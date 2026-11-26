using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public enum HeadState
{
    Idle,
    WindUp,
    Attacking,
    Recover
}

public class CerebrusHead : MonoBehaviour
{
    public Transform player;
    public Animator animator;
    public GameObject slamIndicator;
    public Transform body;
    public float facingOffset = 0f;
    public float pitchOffset = 0f;
    public float maxPitch = 30f;
    public bool aimDown = true;

    [Header("Slam")]
    public float slamRadius = 3f;
    public float slamDamge = 1f;
    public float slamWindUp = 0.8f;
    public float impactDelay = 0.3f;
    public float recoverTime = 1.5f;
    public float slamHitWindow = 0.25f;
    public float slamStartDelay = 0.1f;

    public Vector2 idleTimeRange = new Vector2(2f, 3f);
    public HeadState State { get; private set; } = HeadState.Idle;
    Vector3 lockedTarget;
    private bool windUpDone;
    private bool impactDone;

    [Header("Grab")]
    public Transform grabPoint;
    public float grabRadius = 1.2f;
    public float grabWindUp = 0.45f;
    public float grabReachDelay = 0.15f;
    public float grabDamage = 1f;
    public float grabRecover = 1f;
    public float grabAimAngle = 35f;
    public float grabHitWindow = 5f;

    bool lastWasSlam;


    private void Start()
    {
        if (slamIndicator) slamIndicator.SetActive(false);
        StartCoroutine(Loop());
    }

    public void OnWindUpDone() => windUpDone = true;

    private IEnumerator Loop()
    {
        while (true)
        {
            State = HeadState.Idle;
            float wait = Random.Range(idleTimeRange.x, idleTimeRange.y);
            for (float t = 0f; t < wait; t += Time.deltaTime)
            {
                FacePlayer();
                yield return null;
            }

            bool useGrab = lastWasSlam ? Random.value < 0.7f : false;
            lastWasSlam = !useGrab;
            yield return useGrab ? Grab() : Slam();

        }
    }

    private IEnumerator Slam()
    {
        // wind up so player can dodge
        windUpDone = false;
        Debug.Log("WIND UP");
        State = HeadState.WindUp;
        lockedTarget = player.position;
        if (animator) animator.SetTrigger("SlamWindUp");
        if (slamIndicator)
        {
            slamIndicator.transform.position = new Vector3(lockedTarget.x, lockedTarget.y + 0.05f, lockedTarget.z);
            slamIndicator.transform.localScale = new Vector3(slamRadius * 2f, 0.02f, slamRadius * 2f);
            slamIndicator.SetActive(true);
        }

        float timeout = Time.time + 3f;
        while (!windUpDone && Time.time < timeout)
        {
            FacePlayer();
            yield return null;
        }

        // slam down
        impactDone = false;
        Debug.Log("SLAM DOWN");
        State = HeadState.Attacking;
        if (animator) animator.SetTrigger("Slam");

        yield return new WaitForSeconds(slamStartDelay);

        float end = Time.time + slamHitWindow;
        while (Time.time < end)
        {
            if (TrySlamHit()) break;
            Debug.Log("try slam");
            yield return null;
        }

        // recover
        Debug.Log("Recover");
        State = HeadState.Recover;
        if (slamIndicator) slamIndicator.SetActive(false);
        yield return new WaitForSeconds(recoverTime);
    }

    bool TrySlamHit()
    {
        Vector3 center = new Vector3(lockedTarget.x, lockedTarget.y + 0.5f, lockedTarget.z);
        foreach (var hit in Physics.OverlapSphere(center, slamRadius, ~0, QueryTriggerInteraction.Ignore))
        {
            var health = hit.GetComponentInParent<PigHealth>();
            if (health)
            {
                health.TakeDamage(slamDamge);
                Debug.Log("SLAM HIT");
                return true;
            }
        }
        return false;
    }

    private IEnumerator Grab()
    {
        State = HeadState.WindUp;
        if (animator) animator.SetTrigger("GrabWindUp");

        for (float t = 0f; t < grabWindUp; t += Time.deltaTime)
        {
            FacePlayer();
            yield return null;
        }

        State = HeadState.Attacking;
        if (animator) animator.SetTrigger("Grab");

        float end = Time.time + grabHitWindow;
        while (Time.time < end)
        {
            if (TryGrabHit()) break;
            yield return null;
        }
    }

    bool TryGrabHit()
    {
        foreach (var hit in Physics.OverlapSphere(grabPoint.position, grabRadius, ~0, QueryTriggerInteraction.Ignore))
        {
            var health = hit.GetComponentInParent<PigHealth>();
            if (health)
            {
                health.TakeDamage(grabDamage);
                return true;
            }
        }
        return false;
    }

    private void FacePlayer()
    {
        Vector3 d = player.position - body.position;
        Vector3 flat = new Vector3(d.x, 0f, d.z);
        if (flat.sqrMagnitude < 0.01f) return;

        Quaternion yaw = Quaternion.LookRotation(flat) * Quaternion.Euler(0f, facingOffset, 0f);

        // pitch toward the player's height
        float pitch = 0f;
        if (aimDown)
        {
            pitch = Mathf.Atan2(-d.y, flat.magnitude) * Mathf.Rad2Deg;
            pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);
        }

        Quaternion target = yaw * Quaternion.Euler(pitch + pitchOffset, 0f, 0f);
        body.rotation = Quaternion.Slerp(body.rotation, target, 8f * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Application.isPlaying ? lockedTarget : transform.position, slamRadius);
        Gizmos.DrawWireSphere(grabPoint.position, grabRadius);

    }
}
