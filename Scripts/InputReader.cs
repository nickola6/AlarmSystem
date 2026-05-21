using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";

    public float HorizontalDirection => Input.GetAxis(HorizontalAxis);
    public float VerticalDirection => Input.GetAxis(VerticalAxis);
}