using UnityEngine;

public class Room : MonoBehaviour
{
    
    [SerializeField] private Operations op;
    [SerializeField] private float value;

    [SerializeField] private string obj_to_modify;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        // controllo che sia il player ad aver fatto collisione e chimao l'interfaccia
        if (collision != null && collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            //evento che avvisa il manager dei buff/nerf
            // l'evento contiene l'oggetto (player o bullet) a cui far fare la modifica delle stats + l'operazione 
            // il manager ha un riferimento ad entrambi e chiama l'applyMod che va a modificare gli SO
 
        }
    }

    private void OnEnable()
    {

    }

    private void OnDisable()
    {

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
