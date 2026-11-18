using UnityEngine;

public class PigSprint : MonoBehaviour
{
    // how much size is lost per seconed of sprinting
    public float burnRate = 0.15f;
    PigGrowth growth;
    public bool IsSprinting {get; private set;}
    
    void Awake(){
        growth = GetComponent<PigGrowth>();
    }

    public void Sprint()
    {
        growth.ChangeSize(-burnRate * Time.deltaTime);
        Debug.Log("Sprinting! Size: " + growth.Size);
    }
}
