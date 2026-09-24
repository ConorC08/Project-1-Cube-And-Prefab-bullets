using UnityEngine;

public class CharacterScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public GameObject bulletCloneTemplate;

    // Update is called once per frame
    void Update()
    {
      if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletCloneTemplate, transform.position, transform.rotation);
        }
    }
}
