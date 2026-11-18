using UnityEngine;
using Unity.Cinemachine;

// adjust zoom based on pig size
public class CameraSizeZoom : MonoBehaviour
{
    public PigGrowth growth;
    public float minDistance = 3f;
    public float maxDistance = 10f;
    public float smoothing = 3f;

    CinemachineThirdPersonFollow follow;

    void Awake()
    {
        follow = GetComponent<CinemachineThirdPersonFollow>();
    }

    void LateUpdate()
    {
        if (follow == null) return;
        float target = Mathf.Lerp(minDistance, maxDistance, growth.Normalized);
        follow.CameraDistance = Mathf.Lerp(follow.CameraDistance, target, smoothing * Time.deltaTime);
    }
}