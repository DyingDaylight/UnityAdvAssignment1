using UnityEngine;

public class ClickMarkerEffect : MonoBehaviour
{
    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * 3.5f);
        transform.Rotate(0f, 180f * Time.deltaTime, 0f);
    }
}