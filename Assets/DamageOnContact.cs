using System.Data;
using UnityEngine;

public class DamageOnContact : MonoBehaviour
{

    public int damageLayerMask;
    public int damageAmount = 1;
    public Collider2D HurtBox;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //damageLayerMask = LayerMask.GetMask(damageLayerMask);
        HurtBox = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == damageLayerMask) {

            Debug.Log("WORKING!!!!");
            Destroy(gameObject);

            if (collision.gameObject.GetComponent<Damageable>())
            {
                Damageable HP = collision.gameObject.GetComponent<Damageable>();

                HP.takeDamage(1);

                Debug.Log("This Works Too!!");

            }
        }

        

    }
}
