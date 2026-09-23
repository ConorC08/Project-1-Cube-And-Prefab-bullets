using UnityEngine;

public class bulletScript : MonoBehaviour
{
    private float bulletspeed = 20f; // Speed of bullet
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Move the bullet forward frame by frame
        transform.position += bulletspeed * transform.forward * Time.deltaTime;
    }
}
