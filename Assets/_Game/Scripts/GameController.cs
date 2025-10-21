using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{

    public int coin = 0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddCoin(int coin)
    {
        this.coin += coin;
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(0);
    }
}
