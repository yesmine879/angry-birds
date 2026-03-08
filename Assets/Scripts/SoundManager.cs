using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    private void Awake()
    {
        // Singleton pattern pour éviter les doublons
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Conserve entre les scènes
        }
        else
        {
            Destroy(gameObject); // Supprime les duplicatas
        }
    }

    // Joue un clip audio spécifique sur la source fournie
    public void PlayClip(AudioClip clip, AudioSource source)
    {
        if (clip == null || source == null)
        {
            Debug.LogWarning("SoundManager: clip ou source manquant.");
            return;
        }

        source.PlayOneShot(clip);
    }

    // Joue un clip audio aléatoire parmi une liste de clips
    public void PlayRandomClip(AudioClip[] clips, AudioSource source)
    {
        if (clips == null || clips.Length == 0 || source == null)
        {
            Debug.LogWarning("SoundManager: liste de clips vide ou source manquante.");
            return;
        }

        int randomIndex = Random.Range(0, clips.Length);
        source.PlayOneShot(clips[randomIndex]);
    }
}
