using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Volume Slide Elements")]
    [SerializeField] private GameObject masterVolume;
    [SerializeField] private GameObject musicVolume;
    [SerializeField] private GameObject effectsVolume;
    [SerializeField] private GameObject voiceVolume;
    [SerializeField] private GameObject ambienceVolume;
    [SerializeField] private GameObject uiVolume;
    [SerializeField] private GameObject combatVolume;

    [Header("Default Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float defaultVolume = 0f;

    [Header("Save Settings")]
    [Min(0f)]
    [SerializeField] private float saveDelay = 0.5f;

    private const string SliderPath = "Element/Slider";
    private const string SavePrefix = "Audio.";

    private bool pendingSave;
    private float saveTime;

    private readonly Dictionary<Slider, UnityAction<float>> sliderListeners = new Dictionary<Slider, UnityAction<float>>();

    private void Start()
    {
        if (audioMixer == null)
        {
            Debug.LogError("[AudioSettings] Audio Mixer no asignado.", this);
            return;
        }

        // Hay que inicializar los parámetros expuesto del mixer
        InitializeVolume(masterVolume, "MasterVolume");
        InitializeVolume(musicVolume, "MusicVolume");
        InitializeVolume(effectsVolume, "EffectsVolume");
        InitializeVolume(voiceVolume, "VoiceVolume");
        InitializeVolume(ambienceVolume, "AmbienceVolume");
        InitializeVolume(uiVolume, "UIVolume");
        InitializeVolume(combatVolume, "CombatVolume");
    }

    private void InitializeVolume(GameObject volumeElement, string parameterName)
    {
        // Recuperar el volumen guardado.
        float savedVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SavePrefix + parameterName, defaultVolume));

        ApplyVolume(parameterName, savedVolume);

        if (volumeElement == null)
        {
            Debug.LogWarning("[AudioSettings] Elemento no asignado: " + parameterName, this);
            return;
        }

        Transform sliderTransform = volumeElement.transform.Find(SliderPath);

        if (sliderTransform == null)
        {
            Debug.LogWarning("[AudioSettings] No se encuentra " + SliderPath + " en " + volumeElement.name, this);
            return;
        }

        Slider slider = sliderTransform.GetComponent<Slider>();

        if (slider == null)
        {
            Debug.LogWarning("[AudioSettings] Componente Slider no encontrado en " + volumeElement.name, this);
            return;
        }

        // Así evitamos asignar un mismo Slider varias veces.
        if (sliderListeners.ContainsKey(slider))
        {
            Debug.LogWarning("[AudioSettings] Slider asignado más de una vez: " + volumeElement.name, this);
            return;
        }

        slider.SetValueWithoutNotify(savedVolume);

        UnityAction<float> listener = value => { ChangeVolume(parameterName, value); };

        slider.onValueChanged.AddListener(listener);
        sliderListeners.Add(slider, listener);
    }

    private void ChangeVolume(string parameterName, float volume)
    {
        volume = Mathf.Clamp01(volume);
        if (!ApplyVolume(parameterName, volume))
        {
            return;
        }

        PlayerPrefs.SetFloat(SavePrefix + parameterName, volume);

        // Guardado en disco.
        pendingSave = true;
        saveTime = Time.unscaledTime + saveDelay;
    }

    private bool ApplyVolume(string parameterName, float volume)
    {
        // Convertir el valor lineal del Slider a decibelios usando la formula logaritmica
        float decibels = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;

        if (!audioMixer.SetFloat(parameterName, decibels))
        {
            Debug.LogWarning("[AudioSettings] No se pudo modificar el parámetro: " + parameterName, this);
            return false;
        }

        return true;
    }

    private void Update()
    {
        if (pendingSave && Time.unscaledTime >= saveTime)
        {
            SaveSettings();
        }
    }

    public void SaveSettings()
    {
        if (!pendingSave)
        {
            return;
        }

        PlayerPrefs.Save();
        pendingSave = false;
    }

    private void OnApplicationQuit()
    {
        SaveSettings();
    }

    private void OnDestroy()
    {
        foreach (var entry in sliderListeners)
        {
            if (entry.Key != null)
            {
                entry.Key.onValueChanged.RemoveListener(entry.Value);
            }
        }

        sliderListeners.Clear();

        SaveSettings();
    }
}