using UnityEngine;

public class VectorUtils
{
    public static Vector3 ClampVector3(Vector3 value, Vector3 min, Vector3 max)
    {
        float clampedX = Mathf.Clamp(value.x, min.x, max.x);
        float clampedY = Mathf.Clamp(value.y, min.y, max.y);
        float clampedZ = Mathf.Clamp(value.z, min.z, max.z);

        return new Vector3(clampedX, clampedY, clampedZ);
    }

    public static Vector2 ClampVector2(Vector2 value, Vector2 min, Vector2 max)
    {
        float clampedX = Mathf.Clamp(value.x, min.x, max.x);
        float clampedY = Mathf.Clamp(value.y, min.y, max.y);

        return new Vector2(clampedX, clampedY);
    }
}
