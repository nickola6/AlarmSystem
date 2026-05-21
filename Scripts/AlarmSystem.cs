using System.Collections;
using UnityEngine;

public class AlarmSystem : MonoBehaviour
{
    private const float MinVolume = 0f;
    private const float MaxVolume = 1f;

    [SerializeField] private AlarmTrigger _trigger;
    [SerializeField] private AudioSource _alarm;
    [SerializeField] private float _changeSpeed = 1f;

    private Coroutine _volumeChanging;

    private void OnEnable()
    {
        _trigger.IntruderEntered += OnIntruderEntered;
        _trigger.IntruderExited += OnIntruderExited;
    }

    private void OnDisable()
    {
        _trigger.IntruderEntered -= OnIntruderEntered;
        _trigger.IntruderExited -= OnIntruderExited;
    }

    private void Start()
    {
        _alarm.loop = true;
        _alarm.volume = MinVolume;
        _alarm.Play();
    }

    private void OnIntruderEntered()
    {
        ChangeVolume(MaxVolume);
    }

    private void OnIntruderExited()
    {
        ChangeVolume(MinVolume);
    }

    private void ChangeVolume(float targetVolume)
    {
        if (_volumeChanging != null)
            StopCoroutine(_volumeChanging);

        _volumeChanging =
            StartCoroutine(ChangeVolumeCoroutine(targetVolume));
    }

    private IEnumerator ChangeVolumeCoroutine(float targetVolume)
    {
        while (_alarm.volume != targetVolume)
        {
            _alarm.volume = Mathf.MoveTowards(_alarm.volume, targetVolume, _changeSpeed * Time.deltaTime);

            yield return null;
        }
    }
}