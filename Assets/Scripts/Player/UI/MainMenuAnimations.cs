using UnityEngine;

public class MainMenuAnimations : MonoBehaviour
{
    Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void SetSaves()
    {
        anim.SetTrigger("SetSaves");
    }

    public void SetMain()
    {
        anim.SetTrigger("SetMain");
    }

    public void SetOptions()
    {
        anim.SetTrigger("SetOptions");
    }
}
