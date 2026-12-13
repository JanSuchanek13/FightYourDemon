using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class AudioSettings : MonoBehaviour
{
    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;

    [Header("Slider")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider uiSlider;



    [Header("Beispiel-Sound")]
    [SerializeField] private AudioClip sfxPreviewClip;
    [SerializeField] private AudioClip uiPreviewClip;
    [SerializeField] private AudioClip musicPreviewClip;

    private const string MASTER = "MasterVol";
    private const string MUSIC = "MusicVol";
    private const string SFX = "SFXVol";
    private const string UI = "UIVol";


    void Start()
    {
        float master = PlayerPrefs.GetFloat(MASTER, 1f);
        float music = PlayerPrefs.GetFloat(MUSIC, 1f);
        float sfx = PlayerPrefs.GetFloat(SFX, 1f);
        float ui = PlayerPrefs.GetFloat(UI, 1f);

        masterSlider.SetValueWithoutNotify(master);
        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);
        uiSlider.SetValueWithoutNotify(ui);

        ApplyVolume(MASTER, master);
        ApplyVolume(MUSIC, music);
        ApplyVolume(SFX, sfx);
        ApplyVolume(UI, ui);

        masterSlider.onValueChanged.AddListener(v => SetMaster(v));
        musicSlider.onValueChanged.AddListener(v => SetMusic(v));
        sfxSlider.onValueChanged.AddListener(v => SetSfx(v));
        uiSlider.onValueChanged.AddListener(v => SetUI(v));

        // Beispiel-Sounds beim Loslassen (jeder Slider sein eigener)
        AddReleaseListener(masterSlider, PlaySfxPreview);   // Master ueber SFX hoerbar machen
        AddReleaseListener(musicSlider, PlayMusicPreview);
        AddReleaseListener(sfxSlider, PlaySfxPreview);
        AddReleaseListener(uiSlider, PlayUIPreview);
    }

    

    public void SetMaster(float value) => ChangeAndSave(MASTER, value);
    public void SetMusic(float value) => ChangeAndSave(MUSIC, value);
    public void SetSfx(float value) => ChangeAndSave(SFX, value);
    public void SetUI(float value) => ChangeAndSave(UI, value);

    private void ChangeAndSave(string param, float value)
    {
        ApplyVolume(param, value);
        PlayerPrefs.SetFloat(param, value);
        PlayerPrefs.Save();
    }

    private void ApplyVolume(string param, float value)
    {
        float dB = (value <= 0.0001f) ? -80f : Mathf.Log10(value) * 20f;
        mixer.SetFloat(param, dB);
    }

    // haengt an einen Slider ein "losgelassen"-Event mit einer bestimmten Aktion
    private void AddReleaseListener(Slider slider, UnityEngine.Events.UnityAction action)
    {
        var trigger = slider.gameObject.GetComponent<EventTrigger>();
        if (trigger == null) trigger = slider.gameObject.AddComponent<EventTrigger>();

        var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }

    private void PlaySfxPreview()
    {
        if (sfxPreviewClip != null && AudioManager.Instance != null)
            AudioManager.Instance.Play2D(sfxPreviewClip);
    }

    private void PlayMusicPreview()
    {
        if (musicPreviewClip != null && AudioManager.Instance != null)
            AudioManager.Instance.PlayMusicPreview(musicPreviewClip);
    }

    private void PlayUIPreview()
    {
        if (uiPreviewClip != null && AudioManager.Instance != null)
            AudioManager.Instance.PlayUI(uiPreviewClip);
    }
}