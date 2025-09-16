using UnityEngine;

public class LightController : MonoBehaviour
{
    public Light controlledLight;
    public float newIntesity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void turnIntesity()
    {
        if(controlledLight.intensity == newIntesity)
        {
            controlledLight.intensity = 0;
        }
        else
        {
            controlledLight.intensity = newIntesity;
        }
    }
}
