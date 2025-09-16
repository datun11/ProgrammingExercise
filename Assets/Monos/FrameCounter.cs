using UnityEngine;

public class FrameCounter : MonoBehaviour
{
    public float frames;
    public float increment;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        frames = 0;
        increment = -1;
    }
    // Update is called once per frame
    void Update()
    {
        frames += frames + increment;
        Debug.Log("Frame = " + frames);
    }
}
