using UnityEngine;
using UnityEngine.UI;

public class MusicCat : MonoBehaviour
{
    private Animator animator;

    private Slider slider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();

        slider = GameObject.Find("Volume Slider").GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        if(slider.value == 0.3f)
        {
            animator.SetTrigger("MusicOff");
        }
    }
}
