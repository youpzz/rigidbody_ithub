using UnityEngine;

public class PlayerShoot : MonoBehaviour
{

    [SerializeField] private Transform bulletTransform;
    [SerializeField] private GameObject bulltetPrefab;


    void Update()
    {
        HandleShoot();
    }

    void HandleShoot()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0)) Instantiate(bulltetPrefab, bulletTransform.position, Quaternion.identity);
    }
}
