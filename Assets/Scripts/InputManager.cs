using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private Vector2 _lastPosition;
    private Vector2 _currentPosition;
    [SerializeField] private Vector2 Move;
    [SerializeField] private Vector2 _gridSnap;
    [SerializeField] private Vector2 _storedMove;
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _digSpeed;
    [SerializeField] private Sprite _spriteHorizontal;
    [SerializeField] private Sprite _spriteVertical;
    public bool isDigging;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(" Is Dig Dug digging ? : " + isDigging);
        _lastPosition = gameObject.transform.position;
        //if (isDigging) Move = Move * _digSpeed;
        /*
        if (Move != new Vector2(0, 0))
        {
            if (gameObject.transform.position.x == Mathf.RoundToInt(gameObject.transform.position.x) &&
                gameObject.transform.position.y == Mathf.RoundToInt(gameObject.transform.position.y))
            {
                Debug.Log("Movement");
                gameObject.transform.Translate(Move * Time.deltaTime * _speed);
                Move = new Vector2(0, 0);
            }
            gameObject.transform.Translate(Move * Time.deltaTime * _speed);
            Move = new Vector2(0, 0);
            /*else
            {
                Debug.Log("Snapping");
                gameObject.transform.Translate(Vector2.MoveTowards(transform.position, _gridSnap, 000.1f) * Time.deltaTime * _speed);
                //Move = new Vector2(0,0);
            }#1#
        }
        */
        gameObject.transform.Translate(Move * Time.deltaTime * _speed);
        if (!Keyboard.current.anyKey.isPressed) Move = Vector2.zero;
        _currentPosition = gameObject.transform.position;
    }

    public void OnMove(InputValue value)
    {
        while (Keyboard.current.wKey.isPressed)
        {

            Move = new Vector2(0, 0);
            _spriteRenderer.sprite = _spriteVertical;
            _spriteRenderer.flipX = false;
            _spriteRenderer.flipY = true;
            Move.y = value.Get<Vector2>().y;
            _gridSnap.x = Mathf.RoundToInt(gameObject.transform.position.x);
            _gridSnap.y = Mathf.RoundToInt(gameObject.transform.position.y) + 1;
            return;
        }

        while (Keyboard.current.aKey.isPressed)
            {
                
                    Move = new Vector2(0, 0);
                    _spriteRenderer.sprite = _spriteHorizontal;
                    _spriteRenderer.flipY = false;
                    _spriteRenderer.flipX = true;
                    Move.x = value.Get<Vector2>().x;
                    _gridSnap.x = Mathf.RoundToInt(gameObject.transform.position.x) - 1;
                    _gridSnap.y = Mathf.RoundToInt(gameObject.transform.position.y);
                    return;
                
            }

            while (Keyboard.current.sKey.isPressed)
            {
               

                    Move = new Vector2(0, 0);
                    _spriteRenderer.sprite = _spriteVertical;
                    _spriteRenderer.flipX = false;
                    _spriteRenderer.flipY = false;
                    Move.y = value.Get<Vector2>().y;
                    _gridSnap.x = Mathf.RoundToInt(gameObject.transform.position.x);
                    _gridSnap.y = Mathf.RoundToInt(gameObject.transform.position.y) - 1;
                    return;
                
            }

            while (Keyboard.current.dKey.isPressed)
            {
              
                    Move = new Vector2(0, 0);
                    _spriteRenderer.sprite = _spriteHorizontal;
                    _spriteRenderer.flipX = false;
                    _spriteRenderer.flipY = false;
                    Move.x = value.Get<Vector2>().x;
                    _gridSnap.x = Mathf.RoundToInt(gameObject.transform.position.x) + 1;
                    _gridSnap.y = Mathf.RoundToInt(gameObject.transform.position.y);
                    return;
                
            }
        }
    }
