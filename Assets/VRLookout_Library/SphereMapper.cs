using UnityEngine;

public class SphereMapper
{
    public static Vector3 GetPosition(float u, float v, float radius)
    {
        float theta = u * Mathf.PI * 2;
        float phi = v * Mathf.PI;

        float x = radius * Mathf.Sin(phi) * Mathf.Cos(theta);
        float y = radius * Mathf.Cos(phi);
        float z = radius * Mathf.Sin(phi) * Mathf.Sin(theta);

        return new Vector3(x, y, z);
    }
}