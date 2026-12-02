using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Class that provides helper methods for playing audio clips in the game. 
/// It allows for easy playback of sound effects at specific positions in the game world, 
/// and manages audio mixer groups for better audio control and displays on menus.
/// </summary>
public static class AudioHelper {

    // Store the volume levels for different audio categories
    public static float MasterVolume = 1f;
    public static float MusicVolume = 1f;
    public static float SFXVolume = 1f;

    /// <summary>
    /// Plays a sound effect at a specific position in the game world.
    /// </summary>
    /// <param name="clip">The audio clip to play.</param>
    /// <param name="position">The position in the game world where the sound should originate.</param>
    /// <param name="group">The audio mixer group to which the sound belongs.</param>
    public static void PlaySound(
        AudioClip clip, 
        Vector3 position, 
        AudioMixerGroup group
    ){
        if (clip == null) return;

        // Create a temporary object with AudioSource component
        GameObject soundObject = new GameObject("TemporaryAudio");
        soundObject.transform.position = position;
        AudioSource source = soundObject.AddComponent<AudioSource>();

        // Assign audiomixer group and play
        source.outputAudioMixerGroup = group;
        source.clip = clip;
        source.Play();

        // Destroy after the clip finished playing
        Object.Destroy(soundObject, clip.length);
    }
}
