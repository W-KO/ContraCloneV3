using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{

    public int MaxHitPoints = 3;
    public int HitPoints = 3;

    public UnityEngine.Events.UnityEvent onDeath;


    public Camera MainCam;
    public GameObject LoseScreen;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {

        HitPoints = MaxHitPoints;

    }

    // Update is called once per frame
    public void Update()
    {
        if (HitPoints <= 0)
        {
            if (gameObject.tag == "Player")
            {
                onDeath.Invoke();
                onPlayerDeath();
            }
            
            Destroy(gameObject);

        }
    }

    public void takeDamage(int amount)
    {
        HitPoints -= amount;
    }


    void onPlayerDeath()
    {
        MainCam.transform.SetParent(null, false);
        LoseScreen.SetActive(true);
        Destroy(gameObject);
    }


}
