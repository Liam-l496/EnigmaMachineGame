using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectManagerScript : MonoBehaviour
{

    public static SoundEffectManagerScript Instance;
    [SerializeField] private AudioSource soundFXObject;

    [Header("Background music")]
    public AudioClip windSound1;
    public float windSound1Volume;
    public AudioClip windSound2;
    public float windSound2Volume;
    public AudioClip whiteNoise;
    public float whiteNoiseVolume;
    public AudioClip footStepNoise;
    public float footStepNoiseVolume;
    public AudioClip waterDropletSound;
    public float waterDropletSoundVolume;

    private List<AudioSource> activeLoops = new List<AudioSource>();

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

    void Start()
    {
        PlayLoopingClip(windSound1, windSound1Volume, false);
        PlayLoopingClip(windSound2, windSound2Volume, false);
        PlayLoopingClip(whiteNoise, whiteNoiseVolume, false);
        PlayLoopingClip(footStepNoise, footStepNoiseVolume, false);
        PlayLoopingClip(waterDropletSound, waterDropletSoundVolume, false);
    }

    public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = audioClip;
        audioSource.volume = volume;

        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }
    
    public void PlaySoundFXClip(AudioClip[] audioClipArray, Transform spawnTransform, float volume)
    {
        int randomIndex = Random.Range(0, audioClipArray.Length);

        AudioClip audioClip = audioClipArray[randomIndex];

        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = audioClip;
        audioSource.volume = volume;

        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
}
    public AudioSource PlayLoopingClip(AudioClip audioClip, float volume, bool stopExistingLoops = true)
    {
        if (stopExistingLoops)
        {
            StopAllLoops();
        }

        // Parent to 'transform' so it survives scene changes via DontDestroyOnLoad
        AudioSource loopSource = Instantiate(soundFXObject, transform.position, Quaternion.identity, transform);
        loopSource.clip = audioClip;
        loopSource.volume = volume;
        loopSource.loop = true;
        loopSource.spatialBlend = 0f; // Ensure 2D audio regardless of prefab settings
        loopSource.Play();

        activeLoops.Add(loopSource);
        return loopSource;
    }

    public void StopLoop(AudioSource sourceToStop)
    {
        if (sourceToStop != null && activeLoops.Contains(sourceToStop))
        {
            activeLoops.Remove(sourceToStop);
            Destroy(sourceToStop.gameObject);
        }
    }

    public void StopAllLoops()
    {
        foreach (AudioSource source in activeLoops)
        {
            if (source != null)
            {
                Destroy(source.gameObject);
            }
        }
        activeLoops.Clear();
    }

}
