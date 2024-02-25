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

    [SerializeField]
    private AudioTrigger stopSound;

    public static void PlayPress()
    {
        Instance.pressSound.PlayAudio();
    }

    public static void PlayPoke()
    {
        Instance.pokeSound.PlayAudio();
    }

    public static void PlayStop()
    {
        Instance.stopSound.PlayAudio();
    }
}
