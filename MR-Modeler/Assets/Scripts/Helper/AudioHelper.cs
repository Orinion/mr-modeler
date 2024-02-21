using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioHelper : MonoBehaviour
{
    public static AudioHelper Instance;
    public AudioHelper() { Instance = this; }

    [SerializeField]
    private AudioTrigger pokeSound;

    [SerializeField]
    private AudioTrigger pressSound;

    public void PlayPress()
    {
        pressSound.PlayAudio();
    }

    public void PlayPoke()
    {
        pokeSound.PlayAudio();
    }
}
