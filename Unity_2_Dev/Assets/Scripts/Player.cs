using UnityEngine;

//namespace DevTest

public class Player : MonoBehaviour
{
    float moveSpeed = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // if (input.GetAxis(W))

        float hoizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("vertical");

        Vector3 MoveInput = new Vector3(hoizontal, 0, vertical);

        // 속도와 관련된 movespeed 만들어보세요. 사칙연산이동

        transform.position += MoveInput * moveSpeed * Time.deltaTime;

        // transform.poistion +=    매우 빠르다.  frame - Time.deltatime

        //if (Input.GetKey(KeyCode.W))
        //{
        //    transform.position = transform.position + Vector3.forward;
        //}
    }
}



