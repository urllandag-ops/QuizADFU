using UnityEngine;

public class Detection : MonoBehaviour
{
    [SerializeField] private  GameObject _quiz;
    [SerializeField] private GameObject _platforme;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        _quiz.SetActive(true);
        _platforme.SetActive(false);
    }



}