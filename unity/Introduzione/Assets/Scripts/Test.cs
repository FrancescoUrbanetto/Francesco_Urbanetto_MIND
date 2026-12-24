using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Test : MonoBehaviour {
    
    // doc delle funzioni: https://docs.unity.com/en-us/engine/6000.5/manual/scripting/managing-update-order/execution-order
        
    public float speed = 2f;
    public Test() {
        // mio costruttore
        // viene sostituito dal awake, in unity non si possono creare nuovi oggetti della stessa classe oppure utilizzare il costruttore
    }
    
    // viene chiamato come primo metodo nel momento che viene invocato l oggetto in scena contenente lo script
    private void Awake() {
        Debug.Log("Awake richiamato");
    }

    // nel momento in cui l oggetto in scena viene attivato
    private void OnEnable() {
        Debug.Log("Oggetto abilitato");
    }

    // start viene richiamato dopo awake -> onEnable -> Start() 
    void Start()
    {
        
    }

    // viene eseguito prima del Update(), ed è quello dove vai a gestire operazioni fisiche indipendenti dal calcolo della CPU ma in base al Fixed Timestamp
    private void FixedUpdate() {
       // transform.position += speed * Time.fixedDeltaTime * Vector3.forward;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += speed * Time.deltaTime * Vector3.forward;
    }

    // viene eseguito obbligatoriamente dopo l'update()
    private void LateUpdate() {
        Debug.Log("Late Update");
    }

    // nel momento in cui viene disabilitato, e poi viene disabilitato anche il corrente update()
    private void OnDisable() {
        Debug.Log("Oggetto disabilitato");
    }
    
    private void OnDestroy() {
        Debug.Log("oggetto distrutto");
    }

    // questo metodo serve per fare il reset custom di un oggetto, quindi serve solo nell editor di unity, nel inspector
    private void Reset() {
        Debug.Log("Reset");
    }

    // serve su engine per disegnare figure e debuggare
    private void OnDrawGizmos() {
        float radius = 2f;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    // come il metodo precedente ma solo se l oggetto viene selezionato
    void OnDrawGizmosSelected() {
        return;
    }
}
