using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Audio;

public class CollisionManager : MonoBehaviour {
    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosionAudioClip;
    [SerializeField] private AudioClip landingSuccessAudioClip;
    [SerializeField] private AudioClip enemyHitSound;
    [SerializeField] private AudioClip mineExplosionSound;
    [SerializeField] private AudioMixerGroup sfxGroup;

    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem explosionParticles;
    [SerializeField] private ParticleSystem landingParticles;

    [Header("HUD elements")]
    [SerializeField] private TextMeshProUGUI healthHUD;

    [Header("Win/Loss")]
    [SerializeField] private PauseManager pauseManager;

    PlayerHealth playerHealth;
    bool isControllable = true;

    void Start(){
        playerHealth = GetComponent<PlayerHealth>();

        UpdateHealth();
    }

    void OnCollisionEnter(Collision collision){
        if (!isControllable) return;

        switch (collision.gameObject.tag){
            case "LandingPad":
                DieOrSuccess(landingSuccessAudioClip, landingParticles, collision.gameObject);
                // Allow to show the winning panel
                pauseManager.SeeEndGamePanel(true);
                break;
            case "Explosion":
                playerHealth.TakeDamage(playerHealth.currentHealth);
                DieOrSuccess(explosionAudioClip, explosionParticles, collision.gameObject);
                break;
            case "Enemy":
                EnemyHit(collision.gameObject);
                break;                      
        }

        UpdateHealth();
    }

    /// For the mine explosion
    void OnTriggerEnter(Collider other){
        if(other.CompareTag("Mine")){
            EnterMineZone(other.gameObject);
            UpdateHealth();    
        }
    }

    private void PlayAudio(AudioClip audioClip, GameObject obj){
        AudioHelper.PlaySound(audioClip, obj.transform.position, sfxGroup);
    }

    /// <summary>
    /// Set the current health in the HUD
    /// </summary>
    private void UpdateHealth(){
        healthHUD.SetText(
            "Health -> " + playerHealth.currentHealth + 
            "/" + playerHealth.maxHealth
        );
    }

    /// <summary>
    /// Manages when the player enters the explosion range of a mine
    /// </summary>
    private void EnterMineZone(GameObject mineObj){
        playerHealth = GetComponent<PlayerHealth>();
        playerHealth.TakeDamage(playerHealth.currentHealth);

        PlayAudio(mineExplosionSound, mineObj);

        mineObj.GetComponent<EnemyHealth>().TakeDamage(mineObj.GetComponent<EnemyHealth>().currenthealth);
    }

    /// <summary>
    /// Manages the enemy collision
    /// </summary>
    /// <param name="obj">the gameobject to get the enemy damage</param>
    private void EnemyHit(GameObject obj){
        PlayAudio(enemyHitSound, obj);

        GetComponent<PlayerHealth>().TakeDamage(
            obj.GetComponent<EnemyHealth>().enemyData.damage
        );
    }

    /// <summary>
    /// Manages the collision event, disabling player control, reproducing the audioClip.
    /// </summary>
    /// <param name="audioClip">the audio played when the collision occurs</param>
    private void DieOrSuccess(AudioClip audioClip, ParticleSystem particleSystem, GameObject obj){
        isControllable = false;

        PlayAudio(audioClip, obj);

        particleSystem.Play();

        GetComponent<PlayerMovement>().enabled = false;
    }

    /// <summary>
    /// The player deactivates when it dies so shows the losing panel
    /// </summary>
    void OnDisable(){
        pauseManager.SeeEndGamePanel(false);
    }
}
