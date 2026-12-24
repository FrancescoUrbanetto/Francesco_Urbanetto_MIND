using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {
    [SerializeField] private float speed = 5f; // metri/secondi

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
    }

    // Update is called once per frame
    void Update() {
        // faccio con il vettore senza farmi le variabili
        float directionx = 0f;
        float directionz = 0f;

        Vector3 direction = Vector3.zero;


        // QUESTI CONTROLLI NON VANNO NEL FIXEDUPDATE
        // .isPressed se è stato premuto, ritorna true finche è premuto; .wasPressedThisFrame ritorno true solo nel frame premuto
        if (Keyboard.current.dKey.isPressed) {
            direction.x += 1f;
        }

        if (Keyboard.current.aKey.isPressed) {
            direction.x -= 1f;
        }

        if (Keyboard.current.wKey.isPressed) {
            direction.z += 1f;
        }

        if (Keyboard.current.sKey.isPressed) {
            direction.z -= 1f;
        }

        if (Keyboard.current.spaceKey.isPressed) {
            direction.y += 1f;
        }

        // questo verra segnato come deprecato, sistema legacy vecchio
        /*if (Input.GetKey(KeyCode.D)) {
            Debug.Log("pressed D");
        }*/

        Vector3 position = transform.position;
        // posto di speed 5f m/s
        // con la normalizzazione del vettore non faccio andare piu veloce nelle diagonali
        position += speed * Time.deltaTime * direction.normalized;
        // property transform e property position
        transform.position = position;
    }
}