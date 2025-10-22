using UnityEngine;
using UnityEngine.Events;

public class MotionDetector : MonoBehaviour
{
    public UnityAction Entered;
    public UnityAction Exited;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Player player))
        {
            Entered?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Player player))
        {
            Exited?.Invoke();
        }
    }
}
