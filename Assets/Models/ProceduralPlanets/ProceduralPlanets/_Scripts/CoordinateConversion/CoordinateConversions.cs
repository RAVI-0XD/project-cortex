using UnityEngine;

public static class CoordinateConversions
{
    public static Vector3 CartesianToSpherical(float x, float y, float z)
    {
        float rho = Mathf.Sqrt((y * y) + (z * z) + (x * x));
        float theta = Mathf.Atan2(x, z);
        float phi = Mathf.Atan2(Mathf.Sqrt((z * z) + (x * x)), y);

        Vector3 output = new Vector3(rho, theta, phi);

        return output;
    }

    public static Vector3 CartesianToSpherical(Vector3 position)
    {
        float rho = Mathf.Sqrt((position.y * position.y) + (position.z * position.z) + (position.x * position.x));
        float theta = Mathf.Atan2(position.x, position.z);
        float phi = Mathf.Atan2(Mathf.Sqrt((position.z * position.z) + (position.x * position.x)), position.y);

        Vector3 output = new Vector3(rho, theta, phi);

        return output;
    }

    // Origin is the 'object's' local transform position
    // Rho is the the 3D radius
    // Theta is the angle from the x-axis
    // Phi is the angle from the y-axis

    public static Vector3 SphericalToCartesian(float rho, float theta, float phi)
    {
        float x = rho * Mathf.Sin(phi) * Mathf.Sin(theta);
        float y = rho * Mathf.Cos(phi);
        float z = rho * Mathf.Sin(phi) * Mathf.Cos(theta);

        Vector3 output = new Vector3(x, y, z);

        return output;
    }

    public static Vector3 SphericalToCartesian(Vector3 sphericalCoordinates)
    {
        float x = sphericalCoordinates.x * Mathf.Sin(sphericalCoordinates.z) * Mathf.Sin(sphericalCoordinates.y);
        float y = sphericalCoordinates.x * Mathf.Cos(sphericalCoordinates.z);
        float z = sphericalCoordinates.x * Mathf.Sin(sphericalCoordinates.z) * Mathf.Cos(sphericalCoordinates.y);

        Vector3 output = new Vector3(x, y, z);

        return output;
    }
}