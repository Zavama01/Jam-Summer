using UnityEngine;

public class Room : MonoBehaviour
{
    
    [SerializeField] private Operations op;
    [SerializeField] private float value;

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //eventBus per comunicare avvenuto buff/nerf quando il player entra nella stanza

        // IL PROBLEMA E' CHE L'EVENTO LO MANDI A TUTTI QUANDO INVECE DOVRESTI MANDARLO SOLO ALLO SCRIPT INTERESSATO DA QUELLA MODIFICA
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
