using System;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DiggingManager : MonoBehaviour
{
    private InputManager _inputManager;
    private TrailRenderer _trailRenderer;
    [SerializeField] private bool _isEmitting;
    private PolygonCollider2D _terrainCollider;
    private TilemapCollider2D _tilemapCollider;
    private ContactFilter2D _contactFilter;
    private List<Collider2D> contact;

    private void Start()
    {
        //_trailRenderer = GetComponentInChildren<TrailRenderer>();
        _inputManager = GetComponent<InputManager>();
        //_isEmitting = false;
    }

    private void Update()
    {
        //_trailRenderer.emitting = _isEmitting;
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Contact");
        if (other.gameObject.tag == "Terrain")
        {
            Debug.Log("Terrain Contact");
            _inputManager.isDigging = true;
            var _cellContactList = other.GetContacts(contact);
            for (int i = 0; i <= contact.Count; i++)
            {
                var _cellPosition = contact[i].transform.position;
                other.gameObject.GetComponent<Tilemap>()
                    .SetTile(new Vector3Int(Mathf.RoundToInt(_cellPosition.x), Mathf.RoundToInt(_cellPosition.y), 0),
                        null);
            } //_isEmitting = true;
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
            //_isEmitting = false;
        }
    }
}
