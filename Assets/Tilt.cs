using UnityEngine;

public class Tilt : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float XTilt = Input.GetAxis("Vertical")*4;
        float ZTilt = Input.GetAxis("Horizontal") *-4;
        transform.rotation = Quaternion.Euler(XTilt,0,ZTilt);
    }
}
