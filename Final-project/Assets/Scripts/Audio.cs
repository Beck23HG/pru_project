using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;


    public AudioClip BackGround1;
    public AudioClip BackGround2;
    public AudioClip BackGround3;
    public AudioClip BackGround4;

    private void Start()
    {
        musicSource.clip = BackGround4;
        musicSource.Play();
    }
    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
