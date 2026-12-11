using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int _speed;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private SpriteRenderer _sr;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            _sr.flipX = true;
            _rb.velocity = new Vector2(Input.GetAxis("Horizontal") * _speed, _rb.velocity.y);
        }

        else if (Input.GetKey(KeyCode.RightArrow))
        {
            _sr.flipX = false;
            _rb.velocity = new Vector2(Input.GetAxis("Horizontal") * _speed, _rb.velocity.y);
        }

        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {

        }

        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {

        }
    }
}
