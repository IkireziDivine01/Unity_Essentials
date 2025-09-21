using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("The number of real-time seconds it takes for a full in-game day to pass.")]
    public float dayLengthInSeconds = 120f; // Default: 2 minutes per full rotation

    private void Update()
    {
        // How many degrees per second the sun should rotate (360 degrees in a day)
        float rotationPerSecond = 360f / dayLengthInSeconds;

        // Apply rotation around the X axis (to simulate sun rising/setting)
        transform.Rotate(Vector3.right * rotationPerSecond * Time.deltaTime);
    }
}
