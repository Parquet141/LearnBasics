using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyPicker : MonoBehaviour
{
    [SerializeField]private PlayerInput player;
    [SerializeField] private GameObject key;
    [SerializeField] private Collider playerBody;
    void Start()
    {
        
    }


    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player")) {
        player.withKey = true;
        Destroy(key);
        }
    }
}
