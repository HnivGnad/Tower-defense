using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour {
    [SerializeField] float moveSpeed = 3f;

    private Path _currentPath;
    private Vector3 _targetPosition;
    private int _currentWaypoint;

    private void Awake() {
        _currentPath = GameObject.Find("Path1").GetComponent<Path>();
    }

    private void OnEnable() {
        _currentWaypoint = 0;
        _targetPosition = _currentPath.GetPosition(_currentWaypoint);
    }

    // Update is called once per frame
    void Update() {
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition, moveSpeed * Time.deltaTime);
        float relativeDistance = (transform.position - _targetPosition).magnitude;
        if (relativeDistance < 0.1f) {
            if (_currentWaypoint < _currentPath.waypoints.Length - 1) {
                _currentWaypoint++;
                _targetPosition = _currentPath.GetPosition(_currentWaypoint);
            }
            else {
                gameObject.SetActive(false);
            }
        }
    }
}
