using UnityEngine;

public class LightFader : MonoBehaviour
{
    public Light controlledLight;
    public float fadeMultiplier = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void FadeIn()
    {
        controlledLight.intensity += fadeMultiplier;
        Debug.Log("Intensity = " + controlledLight.intensity);
    }
    public void FadeOut()
    {
        controlledLight.intensity -= fadeMultiplier;
        Debug.Log("Intensity = " + controlledLight.intensity);
    }
}