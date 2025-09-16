using UnityEngine;

public class Methods1 : MonoBehaviour
{
    public float x;

    void Add()
    {
        x++;
    }

    void Start()
    {
        Add();
        Debug.Log("x = " + x);
    }
}
