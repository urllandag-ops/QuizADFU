using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraControl : MonoBehaviour
{
    [SerializeField]
    private Transform _Player;

    [SerializeField]
    private Vector3 _Offset;
    [SerializeField]
    private float _FollowSpeed = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, _Player.position + _Offset, _FollowSpeed * Time.deltaTime);
    }
}
