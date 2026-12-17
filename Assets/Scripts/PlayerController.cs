using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 6;
    [SerializeField] private float jumpForce = 10;

    //cuantas veces puede saltar en una partida
    [SerializeField] private int numberOfJumps = 3;

    private Rigidbody rb;

    private Vector3 input;

    //Cuenta cuántos saltos lleva hechos

    private int jumpCount;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if(IsLocalPlayer == true)
        {
            GetComponent<Renderer>().material.color = Color.cornflowerBlue;
        }
    }

    void Update()
    {
        if (IsLocalPlayer == false) return;

        input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        //Botón de emergencia para salvarse al principio del juego
        if (Input.GetKeyDown(KeyCode.F1))
        {
            rb.linearVelocity = Vector3.zero;
            transform.position = new Vector3(0, 10, 0);
        }

        //Saltar con nº de saltos limitado
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < numberOfJumps)
        {
            jumpCount++;
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }
    }

    private void FixedUpdate()
    {
        if (IsLocalPlayer == false) return;

        Vector3 velocity = input.normalized * moveSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }

    private void OnLevelWasLoaded(int level)
    {
        jumpCount = 0;
    }
}
