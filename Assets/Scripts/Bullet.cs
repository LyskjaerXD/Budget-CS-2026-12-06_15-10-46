using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject bulletImpactEffectPrefab;
    public GameObject bulletHolePrefab;

    public int damage = 25;

    private void OnCollisionEnter(Collision objectWeHit)
    {
        // Check if we hit an enemy
        if (objectWeHit.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth enemy = objectWeHit.gameObject.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            Destroy(gameObject);
            return;
        }

        // Check if we hit a wall or target
        if (objectWeHit.gameObject.CompareTag("Target") ||
            objectWeHit.gameObject.CompareTag("Wall"))
        {
            Debug.Log("Bullet hit: " + objectWeHit.gameObject.name);

            CreateBulletImpactEffect(objectWeHit);

            Destroy(gameObject);
        }
    }

    void CreateBulletImpactEffect(Collision objectWeHit)
    {
        ContactPoint contact = objectWeHit.contacts[0];

        Instantiate(
            bulletImpactEffectPrefab,
            contact.point,
            Quaternion.LookRotation(contact.normal)
        );

        GameObject hole = Instantiate(
            bulletHolePrefab,
            contact.point + contact.normal * 0.01f,
            Quaternion.LookRotation(contact.normal)
        );

        hole.transform.SetParent(objectWeHit.transform);

        Debug.Log("Bullet hole created!");
    }
}
