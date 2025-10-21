using TMPro;
using UnityEngine;

public class CountScoreUI : MonoBehaviour
{
    TMP_Text textBox;
    GameController gameController;
    void Start()
    {
        textBox = GetComponent<TMP_Text>();
        gameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>();
    }

    // Update is called once per frame
    void Update()
    {
        textBox.text = "Score: " + gameController.coin;
    }
}
