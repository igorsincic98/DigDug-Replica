using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private Vector2 _lastPosition;
    private Vector2 _currentPosition;
    private Vector2 Move;
    [SerializeField] private float _speed;
    [SerializeField] private float _digSpeed;
    public bool isDigging;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(" Is Dig Dug digging ? : " + isDigging);
        _lastPosition = gameObject.transform.position;
        //if (isDigging) Move = Move * _digSpeed;
        gameObject.transform.Translate(Move* Time.deltaTime * _speed);
        _currentPosition = gameObject.transform.position;
    }

    public void OnMove(InputValue value)
    {
       Move = value.Get<Vector2>();
    }
}
