using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Nguồn phát âm thanh")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Nút Bật/Tắt Âm Thanh")]
    public Text muteButtonText;
    public Image muteButtonImage;

    [Header("File âm thanh (Audio Clips)")]
    public AudioClip bgmClip;
    public AudioClip shootClip;
    public AudioClip hitClip;
    public AudioClip expClip;
    public AudioClip levelUpClip;
    public AudioClip dashClip;

    [Header("Prefab Hiệu ứng")]
    public GameObject damagePopupPrefab;

    private bool isMuted = false;

    private void Awake()
    {
        Instance = this;
        isMuted = PlayerPrefs.GetInt("GameMuted", 0) == 1;
        ApplyMuteState();
    }

    private void Start()
    {
        if (bgmSource != null && bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            bgmSource.Play();
        }
        UpdateMuteUI();
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("GameMuted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMuteState();
        UpdateMuteUI();
    }

    private void ApplyMuteState()
    {
        AudioListener.volume = isMuted ? 0f : 1f;
        if (bgmSource != null) bgmSource.mute = isMuted;
        if (sfxSource != null) sfxSource.mute = isMuted;
    }

    private void UpdateMuteUI()
    {
        if (muteButtonText != null)
        {
            muteButtonText.text = isMuted ? "ÂM THANH: TẮT" : "ÂM THANH: BẬT";
        }

        if (muteButtonImage != null)
        {
            muteButtonImage.color = isMuted
                ? new Color(0.35f, 0.38f, 0.45f, 1f)
                : new Color(0.08f, 0.4f, 0.75f, 1f);
        }
    }

    public void PlaySFX(AudioClip clip, float volume = 0.7f)
    {
        if (isMuted) return;
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    public void PlayShoot() => PlaySFX(shootClip, 0.45f);
    public void PlayHit() => PlaySFX(hitClip, 0.55f);
    public void PlayExp() => PlaySFX(expClip, 0.5f);
    public void PlayLevelUp() => PlaySFX(levelUpClip, 0.8f);
    public void PlayDash() => PlaySFX(dashClip, 0.7f);

    public void ShowDamage(Vector3 worldPos, float damage, bool isCrit)
    {
        if (damagePopupPrefab == null) return;

        Vector3 spawnPos = worldPos + new Vector3(Random.Range(-0.25f, 0.25f), 0.5f, 0f);
        GameObject obj = Instantiate(damagePopupPrefab, spawnPos, Quaternion.identity);
        DamagePopup popup = obj.GetComponent<DamagePopup>();
        if (popup != null)
        {
            popup.Setup(damage, isCrit);
        }
    }
}