using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    [SerializeField] private PlayerInput player;
    private float speed = 2f;
    private float lifeTime = 2f;
    private float actualTimer;
    [SerializeField]private bool inside = false;
    void Start()
    {
        
    }
    void Update()
    {
        if (inside && player.withKey) 
        {
            actualTimer += Time.deltaTime;
            transform.Translate(Vector3.down * speed * Time.deltaTime);
            if (actualTimer > lifeTime) 
            {
                Destroy(gameObject);
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            inside = true;
        }
    }
}
