using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{

    public int MaxHitPoints = 3;
    public int HitPoints = 3;

    public UnityEngine.Events.UnityEvent onDeath;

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
            //onDeath.Invoke();
            Destroy(gameObject);

        }
    }

    public void takeDamage(int amount)
    {
        HitPoints -= amount;
    }

}
