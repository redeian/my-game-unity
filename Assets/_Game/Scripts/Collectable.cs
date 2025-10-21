using UnityEngine;

public class Collectable : MonoBehaviour
{
    GameController gameController;

    public GameObject particle;

    private void Awake()
    {
        gameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>();        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            gameController.AddCoin(1);
            gameObject.GetComponent<AudioSource>().Play();
            Instantiate(particle, transform);
            Destroy(gameObject, 0.5f);
        }
    }
}
