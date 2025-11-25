using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ZoneMessage : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;
    public string message;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player")) 
        {
            messageText.text = message;
            messageText.gameObject.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            messageText.gameObject.SetActive(false);
        }
    }
}
