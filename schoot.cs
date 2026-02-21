using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class schoot : MonoBehaviour
{
    public Camera cam;
    public float range = 100f;
    public ParticleSystem partic;
    public GameObject obj;
    void Update()
    {
        Debug.DrawRay(cam.transform.position, cam.transform.forward * 100f, Color.green);

        RaycastHit hit;   // <-- правильный тип

        if (Input.GetButtonDown("Fire1")){
           float x = Random.Range(-8.75f, 8.76f);
           float z = Random.Range(-9.38f, 9.29f);
            partic.Play();
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, range)){
                if(hit.transform.gameObject.tag=="target"){
                    Destroy(hit.transform.gameObject);   // <-- удаляем только если попали
                    Instantiate(obj, new Vector3(x, 1.8f, z), Quaternion.identity);

                   
                }
                
            }
        }
    }
}
