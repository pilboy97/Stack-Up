using System.Collections;
using System.Data.Common;
using UnityEngine;
public class BlockController : MonoBehaviour
{
    private GoForward goToTarget;
    public int id;

    public float width = 10;
    public float height = 10;

    void Awake()
    {
        goToTarget = GetComponent<GoForward>();
        goToTarget.enabled = false;
    }

    void Start()
    {
        Resize();
    }

    void Update()
    {
        switch (GameManager.instance.state)
        {
            case GameState.Ready:
                goToTarget.enabled = false;
                break;
            case GameState.Move:
                goToTarget.enabled = true;
                break;
            case GameState.Stop:
                goToTarget.enabled = false;
                break;
        }

        Resize();
    }

    void Resize()
    {
        transform.localScale = new Vector3(width, 3, height);
    }


    void OnTriggerExit(Collider other)
    {
        TargetArea area = other.GetComponent<TargetArea>();
        if (area != null && GameManager.instance.current == gameObject)
        {
            StartCoroutine("KillAfterSeconds");
        }
    }

    IEnumerator KillAfterSeconds()
    {
        yield return new WaitForSeconds(0.2f);
        
        GameManager.instance.state = GameState.End;
        Destroy(gameObject);
    }
}
