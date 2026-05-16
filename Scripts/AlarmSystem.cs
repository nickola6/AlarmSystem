using UnityEngine;

public class AlarmSystem : MonoBehaviour
{
    private const float MinVolume = 0f;
    private const float MaxVolume = 1f;

    [SerializeField] private AudioSource _alarm;
    [SerializeField] private float _changeSpeed = 1f;

    private float _targetVolume;

    private void Start()
    {
        _alarm.loop = true;
        _alarm.volume = MinVolume;
        _alarm.Play();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Intruder>(out _))
            _targetVolume = MaxVolume;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Intruder>(out _))
            _targetVolume = MinVolume;
    }

    private void Update()
    {
        _alarm.volume = Mathf.MoveTowards(_alarm.volume, _targetVolume, _changeSpeed * Time.deltaTime);
    }
}