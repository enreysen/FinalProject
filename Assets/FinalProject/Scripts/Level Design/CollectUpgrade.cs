using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;


public class CollectUpgrade : MonoBehaviour
{
    public GameObject pedestalObject;
    public Transform pedestal;
    public float raisePedestalHeight;
    public float lowerSpeed = 3f;
    public float raiseSpeed = 1.5f;
    public float lowerPedestalHeight;

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip pedestalMovingSound;

    public void RaisePedestal()
    {
        soundTrigger.PlaySound(pedestalMovingSound, volume: 0.4f);
        StartCoroutine(MoveHeight(raisePedestalHeight, raiseSpeed, false));

    }
    public void LowerPedestal()
    {
        soundTrigger.PlaySound(pedestalMovingSound, volume: 0.4f);
        StartCoroutine(MoveHeight(lowerPedestalHeight, lowerSpeed, true));
    }

    private IEnumerator MoveHeight(float height, float speed, bool lower = false)
    {
        Vector3 target = new Vector3(pedestal.position.x, height, pedestal.position.z);

        while (Vector3.Distance(pedestal.position, target) > 0.01f)
        {
            Debug.Log("moving pedestal");
            pedestal.position = Vector3.MoveTowards(pedestal.position, target, speed * Time.deltaTime);
            yield return null;
        }

        pedestal.position = target;
        if (lower) pedestalObject.SetActive(false);

        Debug.Log("made it to target");
    }
}
