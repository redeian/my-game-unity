using UnityEngine;

public class Rotatable : MonoBehaviour
{
    public int x = 1;
    public int y = 0;
    public int z = 0;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(x, y, z);
    }
}
