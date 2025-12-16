using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightParticle : MonoBehaviour
{
    [SerializeField] GameObject electronPrefab;
    void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.layer == LayerMask.NameToLayer("Metal"))
        {
            GameObject spawnedElectron = Instantiate(electronPrefab, transform.position, transform.rotation * Quaternion.Euler(0, 0, 90));
            float angle = (transform.eulerAngles.z+90f) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            spawnedElectron.GetComponent<Rigidbody2D>().velocity = dir * 4f;
            Destroy(this.gameObject);
        }
    }
}
