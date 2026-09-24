using UnityEngine;

public class CharacterScript : MonoBehaviour
{
    public GameObject bulletCloneTemplate;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletCloneTemplate, transform.position, transform.rotation);
        }
    }
}