using System.Collections;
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

    [Header("Slam")]
    public float slamRadius = 3f;
    public float slamDamge = 1f;
    public float windUpTime = 0.8f;
    public float impactDelay = 0.3f;
    public float recoverTime = 1.5f;

    public Vector2 idleTimeRange = new Vector2(2f, 3f);
    public HeadState State { get; private set; } = HeadState.Idle;
    Vector3 lockedTarget;
    private bool windUpDone;
    private bool impactDone;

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

            yield return Slam();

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

        timeout = Time.time + 1.2f;
        while (!impactDone && Time.time < timeout) yield return null;
        SlamImpact();

        // recover
        Debug.Log("Recover");
        State = HeadState.Recover;
        if (slamIndicator) slamIndicator.SetActive(false);
        yield return new WaitForSeconds(recoverTime);
    }

    public void SlamImpact()
    {
        Debug.Log("here!");
        impactDone = true;
        Vector3 flat = player.position - lockedTarget;
        flat.y = 0f;
        if (flat.magnitude > slamRadius) return;

        var health = player.GetComponentInParent<PigHealth>();
        if (health) health.TakeDamage(slamDamge);
    }

    private void FacePlayer()
    {
        Vector3 d = player.position - body.position;
        d.y = 0f;
        if (d.sqrMagnitude > 0.01f)
            body.rotation = Quaternion.Slerp(body.rotation,
                Quaternion.LookRotation(d) * Quaternion.Euler(0f, facingOffset, 0f),
                5f * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Application.isPlaying ? lockedTarget : transform.position, slamRadius);
    }
}
