using UnityEngine;

public class Fireball : MonoBehaviour
{
    public GameObject hitEffectPrefab;

    void OnTriggerEnter(Collider other)
{
    Debug.Log("Fireball Trigger Hit: " + other.gameObject.name);
    Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
    Destroy(gameObject);
}

}
