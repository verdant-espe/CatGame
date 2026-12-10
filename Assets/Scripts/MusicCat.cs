using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class MusicCat : MonoBehaviour
{
    private Animator animator;

    [SerializeField] private Slider musicSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();

        musicSlider = GameObject.Find("Music Slider").GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        if(musicSlider.value == 0)
        {
            animator.SetTrigger("MusicOff");
        }
    }
}
