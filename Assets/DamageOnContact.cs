using System.Data;
using System.Numerics;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;

public class DamageOnContact : MonoBehaviour
{

    public int damageLayerMask;
    public int damageAmount = 1;
    public Collider2D HurtBox;

    public GameObject SpawnOnDamage = null; //Prefab to spawn hit when damage
    public GameObject SpawnOnContact = null;
    public bool destroySelfOnDamage = false;
    public bool destroySelfOnContact = false;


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

                HP.takeDamage(5);

                Debug.Log("This Works Too!!");

            }
            if (SpawnOnDamage)
            {
                //spawn prefab at our position
                Instantiate(SpawnOnDamage, transform.position, Quaternion.identity);
            }
            else
            {
                if(destroySelfOnContact)
                {
                    Destroy(gameObject);
                }

                if(SpawnOnContact) //hit something non damagable
                {
                    Instantiate(SpawnOnContact, transform.position, Quaternion.identity);
                }
            }
        }

        

    }
}
