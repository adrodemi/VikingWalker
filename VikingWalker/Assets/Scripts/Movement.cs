using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] CharacterController playerController;
    
    // Start is called before the first frame update
    void Start()
    {
        playerController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");
        transform.position = transform.position + new Vector3(v, 0, h);
        Vector3 direction = transform.forward * v + transform.right * h;
        Debug.Log("Current speed = " + playerController.velocity.magnitude);
    }
}
