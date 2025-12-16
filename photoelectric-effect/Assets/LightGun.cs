using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LightGun : MonoBehaviour
{
    [SerializeField] private Transform lightSpawnPoint;
    [SerializeField] private GameObject lightParticlePrefab;
    
    [SerializeField] bool gunOn = false;
    float timer;
    void Awake()
    {

    }
    public void FixedUpdate()
    {
        if(gunOn)
        {
            if(EventHandler.obj.frequency.text == "" || EventHandler.obj.thresholdFrequency.text == "" || EventHandler.obj.intensity.text == "")
                return;

            timer += Time.fixedDeltaTime;
            float result;
            float.TryParse(EventHandler.obj.intensity.text, out result);

            Debug.Log(timer);
            if(timer >= (1f / result)) 
            {
                timer = 0;
                float angle = lightSpawnPoint.eulerAngles.z * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

                GameObject spawnedLight = Instantiate(lightParticlePrefab, lightSpawnPoint.position, lightSpawnPoint.rotation);
                spawnedLight.GetComponent<Rigidbody2D>().velocity = dir * 4f;
            }
        }
    }

    public void OnMouseDown()
    {
        // Shoot light
        Debug.Log("Shooting the thang");
        gunOn ^= true;
    }
}
