using UnityEngine;

public class SelfDestruct : MonoBehaviour
{

    public float secondsTillDeath = 3f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 2f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
