using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class UIManager : MonoBehaviour
{
    public Canvas canvas;
    public TextMeshProUGUI initText;
    public TextMeshProUGUI endText;
    public TextMeshProUGUI scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        switch (GameManager.instance.state)
        {
            case GameState.Init:
                initText.gameObject.SetActive(true);
                endText.gameObject.SetActive(false);
                scoreText.gameObject.SetActive(false);
                break;
            case GameState.End:
                initText.gameObject.SetActive(false);
                endText.gameObject.SetActive(true);
                break;
            default:
                initText.gameObject.SetActive(false);
                endText.gameObject.SetActive(false);
                scoreText.gameObject.SetActive(true);
                
                scoreText.text = "Score : " + GameManager.instance.lastId;
                break;
        }
    }
}
