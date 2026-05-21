using System;
using UnityEngine;

public class AlarmTrigger : MonoBehaviour
{
    public event Action IntruderEntered;
    public event Action IntruderExited;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Intruder>(out _))
            IntruderEntered?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Intruder>(out _))
            IntruderExited?.Invoke();
    }
}