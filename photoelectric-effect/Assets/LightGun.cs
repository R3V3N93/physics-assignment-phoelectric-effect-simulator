using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightGun : MonoBehaviour
{
    [SerializeField] private Transform lightSpawnPoint;
    [SerializeField] private GameObject lightParticlePrefab;

    public void OnMouseDown()
    {
        // Shoot light
        Debug.Log("Shooting the thang");
        float angle = lightSpawnPoint.eulerAngles.z * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        GameObject spawnedLight = Instantiate(lightParticlePrefab, lightSpawnPoint.position, lightSpawnPoint.rotation);
        spawnedLight.GetComponent<Rigidbody2D>().velocity = dir * 4f;
    }
}
