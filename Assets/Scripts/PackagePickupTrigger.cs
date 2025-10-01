using System;
using UnityEngine;

public class PackagePickupTrigger : MonoBehaviour
{
    [SerializeField] private float destroyDelay;
    private bool _hasPackage = false;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Package") && !_hasPackage)
        {
            _hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            Destroy(other.gameObject,destroyDelay);
            Debug.Log(other.gameObject.name + " has been destroyed");
        }

        if (_hasPackage && other.CompareTag("Client"))
        {
            _hasPackage = false;
            GetComponent<ParticleSystem>().Stop();
            
            Debug.Log(other.gameObject.name + " has been delivered");
            
        }
    }
}
