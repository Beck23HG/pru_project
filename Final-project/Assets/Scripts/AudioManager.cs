using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;

    public AudioClip BackGround4;

    private void Start()
    {
        musicSource.clip = BackGround4;
        musicSource.loop = true;
        musicSource.Play();
    }
}
