using UnityEngine;

public class SliderAnum : MonoBehaviour
{
    Animator anim;
    private void Awake() 
    {
        anim = GetComponent<Animator>();
    }

    public void SliderOFF()
    {
        anim.SetTrigger("Over");
    }
}
