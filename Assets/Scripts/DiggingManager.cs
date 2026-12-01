using System;
using Unity.VisualScripting;
using UnityEngine;

public class DiggingManager : MonoBehaviour
{
    private InputManager _inputManager;
    private TrailRenderer _trailRenderer;
    [SerializeField] private bool _isEmitting;
    private PolygonCollider2D _terrainCollider;

    private void Start()
    {
        _trailRenderer = GetComponentInChildren<TrailRenderer>();
        _inputManager = GetComponent<InputManager>();
        _isEmitting = false;
    }

    private void Update()
    {
        _trailRenderer.emitting = _isEmitting;
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Contact");
        if (other.gameObject.tag == "Terrain")
        {
            Debug.Log("Terrain Contact");
            _inputManager.isDigging = true;
            _isEmitting = true;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        Debug.Log("Contact In Progress");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log("Contact Ended");

        if (other.gameObject.tag == "Terrain")
        {
            _inputManager.isDigging = false;
            _isEmitting = false;
        }
    }
}
