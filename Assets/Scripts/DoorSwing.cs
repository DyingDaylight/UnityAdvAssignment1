using UnityEngine;

public class DoorSwing : MonoBehaviour
{
    [SerializeField] private Vector3 rotationOffset = new Vector3(0f, 90f, 0f);
    [SerializeField, Min(0f)] private float speed = 45f;
    [SerializeField, Min(0f)] private float waitTime = 1.5f;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Quaternion targetRotation;
    private float waitTimer;

    private void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(rotationOffset);
        targetRotation = openRotation;
    }

    private void Update()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRotation,
            speed * Time.deltaTime
        );

        if (Quaternion.Angle(transform.localRotation, targetRotation) < 0.1f)
        {
            transform.localRotation = targetRotation;
            targetRotation = (targetRotation == openRotation) ? closedRotation : openRotation;
            waitTimer = waitTime;
        }
    }
}