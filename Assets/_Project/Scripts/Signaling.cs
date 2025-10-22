using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Signaling : MonoBehaviour
{
    [SerializeField] private MotionDetector _detector;
    [SerializeField] private float _volumeSpeed;

    private AudioSource _audioSource;
    private Coroutine _changeVolumeJob;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        _audioSource.volume = 0;
    }

    private void OnEnable()
    {
        _detector.Entered += OnDetectorTurnedOn;
        _detector.Exited += OnDetectorTurnedOff;
    }

    private void OnDisable()
    {
        _detector.Entered -= OnDetectorTurnedOn;
        _detector.Exited -= OnDetectorTurnedOff;
    }

    private void OnDetectorTurnedOn()
    {
        float maxVolume = 1;

        if (_audioSource.isPlaying == false)
        {
            _audioSource.Play();
        }

        StartChangeVolumeCoroutine(maxVolume);
    }

    private void OnDetectorTurnedOff()
    {
        float minVolume = 0;

        StartChangeVolumeCoroutine(minVolume);
    }

    private IEnumerator ChangeSoundVolume(float targetVolume)
    {
        while (_audioSource.volume != targetVolume)
        {
            _audioSource.volume = Mathf.MoveTowards(_audioSource.volume, targetVolume, _volumeSpeed * Time.deltaTime);

            yield return null;
        }

        if (_audioSource.volume <= 0)
        {
            _audioSource.Stop();
        }
    }

    private void StartChangeVolumeCoroutine(float targetVolume)
    {
        if (_changeVolumeJob != null)
        {
            StopCoroutine(_changeVolumeJob);
        }

        _changeVolumeJob = StartCoroutine(ChangeSoundVolume(targetVolume));
    }
}
