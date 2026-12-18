
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class WarSoundScript : MonoBehaviour
{

    public static WarSoundScript Instance;

    [SerializeField] AudioClip initialExplosionSound;
    [SerializeField] AudioClip[] repeatedExplosionSound;
    [SerializeField] private float minDelay = 1f;
    [SerializeField] private float maxDelay = 3f;
    [SerializeField] AudioClip continuedExplosionSound;
    [SerializeField] AudioClip BootFootStepSound;
    [SerializeField] AudioClip clothFootStepSound;
    [SerializeField] AudioClip WoodBootFootStepSound;
    [SerializeField] AudioClip screamSound1;
    [SerializeField] AudioClip screamSound2;
    [SerializeField] AudioClip SirenSound;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayInitialExplosionSound()
    {
        SoundEffectManagerScript.Instance.PlaySoundFXClip(initialExplosionSound, transform, 1f);
    }

    public void PlaySingleExplosionSound(float volume=0.5f)
    {
        SoundEffectManagerScript.Instance.PlaySoundFXClip(repeatedExplosionSound, SoundEffectManagerScript.Instance.GetRandomTransform(), volume);
    }

    public void PlayRepeatedExplosionSound()
    {
        StartCoroutine(PlayExplosionWithRandomRepeat());
    }

    private IEnumerator PlayExplosionWithRandomRepeat()
    {
        // Play the initial explosion immediately
        SoundEffectManagerScript.Instance.PlaySoundFXClip(repeatedExplosionSound, SoundEffectManagerScript.Instance.GetRandomTransform(), 0.7f);

        // Wait for a random amount of time
        float randomDelay = Random.Range(minDelay, maxDelay);
        yield return new WaitForSeconds(randomDelay);

        PlayRepeatedExplosionSound();
    }

    public void PlayContinuedExplosionSound()
    {
        SoundEffectManagerScript.Instance.PlayLoopingClip(continuedExplosionSound, 0.5f, false, SoundEffectManagerScript.Instance.GetRandomTransform());
        
    }

    public void PlayScreamSound1(float volume=0.35f)
    {
        SoundEffectManagerScript.Instance.PlayLoopingClip(screamSound1, volume, false, SoundEffectManagerScript.Instance.GetRandomTransform());
    }

    public void PlayScreamSound2(float volume=0.25f)
    {
        SoundEffectManagerScript.Instance.PlayLoopingClip(screamSound2, volume, false, SoundEffectManagerScript.Instance.GetRandomTransform());
    }

    public void PlaySirenSound()
    {
        SoundEffectManagerScript.Instance.PlayLoopingClip(SirenSound, 0.2f, false, SoundEffectManagerScript.Instance.GetRandomTransform());
    }

    public void PlayWoodFootStep()
    {
        SoundEffectManagerScript.Instance.PlayLoopingClip(WoodBootFootStepSound, 0.25f, false, SoundEffectManagerScript.Instance.GetRandomTransform());
    }
    public void PlayFootStep()
    {
        SoundEffectManagerScript.Instance.PlayLoopingClip(BootFootStepSound, 0.3f, false, SoundEffectManagerScript.Instance.GetRandomTransform());
    }    
    public void PlayClothFootStep()
    {
        SoundEffectManagerScript.Instance.PlayLoopingClip(clothFootStepSound, 0.4f, false, SoundEffectManagerScript.Instance.GetRandomTransform());
    }

}