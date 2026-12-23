using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SceneMusicController : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] private AudioSource MusicSource;
    [SerializeField] private float BaseVolume = 0.35f;
    [SerializeField] private float FadeInDuration = 1.5f;
    [Header("Optional Bullet Time Ducking")]
    [SerializeField] private SuperSoldierAbilities AbilitiesComponent;
    [SerializeField] private float BulletTimeVolumeMultiplier = 0.65f;
    [SerializeField] private float DuckSpeed = 6f;
    private float Elapsed;
    private float CurrentMultiplier = 1f;
    private void Awake()
    {
        if (MusicSource == null)
        {
            MusicSource = GetComponent<AudioSource>();
        }
        MusicSource.loop = true;
        MusicSource.playOnAwake = false;
        MusicSource.spatialBlend = 0f;
        MusicSource.volume = 0f;
    }
    private void Start()
    {
        if (MusicSource.clip != null && !MusicSource.isPlaying)
        {
            MusicSource.Play();
        }
    }
    private void Update()
    {
        if (MusicSource == null || !MusicSource.isPlaying)
        {
            return;
        }
        float fadeFactor = FadeInDuration > 0.01f
            ? Mathf.Clamp01((Elapsed += Time.unscaledDeltaTime) / FadeInDuration)
            : 1f;
        bool isSlowMo = AbilitiesComponent != null && AbilitiesComponent.IsBulletTimeEnabled;
        float targetMultiplier = isSlowMo ? BulletTimeVolumeMultiplier : 1f;
        CurrentMultiplier = Mathf.Lerp(CurrentMultiplier, targetMultiplier, Time.unscaledDeltaTime * DuckSpeed);
        MusicSource.volume = BaseVolume * fadeFactor * CurrentMultiplier;
    }
}