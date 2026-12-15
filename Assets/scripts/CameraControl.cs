using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField]
    private Transform _Player;

    [SerializeField]
    private Vector3 _Offset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = _Player.position +_Offset ;
    }
}
