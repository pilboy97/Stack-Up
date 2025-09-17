using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public enum GameState
{
    Init,
    Ready,
    Move,
    Stop,
    End
}
public class GameManager : MonoBehaviour
{
    private static GameManager _instance = null;
    public static GameManager instance
    {
        get { return _instance; }
    }
    public int lastId = 0;

    public GameState state = GameState.Init;
    public List<Vector2> spawnList;
    public int spId = 0;

    public Vector2 currentSize = new Vector2(10, 10);

    public GameObject blockPrefab;
    public GameObject current = null;
    public GameObject last = null;
    public GameObject stack;
    public TargetArea area;

    public float defaultSpeed = 6;
    public float currentSpeed = 6;
    public float speedRate = 1.2f;


    void Awake()
    {
        if (_instance != null)
        {
            Destroy(this);
            return;
        }

        _instance = this;
    }

    void Start()
    {
        Init();
    }

    void Update()
    {
        switch (state)
        {
            case GameState.Init:
                UpdateInit();
                break;
            case GameState.Ready:
                UpdateReady();
                break;
            case GameState.Move:
                UpdateMove();
                break;
            case GameState.Stop:
                UpdateStop();
                break;
            case GameState.End:
                UpdateEnd();
                break;
        }
    }

    void UpdateInit()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            state = GameState.Ready;
        }
    }
    void UpdateReady()
    {
        if (current == null)
        {
            NewBlock();
        }

        state = GameState.Move;
    }
    void UpdateMove()
    {
        if (InputManager.instance.stop)
        {
            current.GetComponent<BlockController>().enabled = false;
            current.GetComponent<GoForward>().enabled = false;
            current.transform.SetParent(stack.transform);
            stack.transform.position -= new Vector3(0, 3, 0);

            last = current;

            current = null;
            state = GameState.Stop;
        }
    }
    void UpdateStop()
    {
        state = GameState.Ready;
    }
    void UpdateEnd()
    {
        if (!InputManager.instance.stop) return;

        Init();
    }

    Vector2 GetSpawnPoint()
    {
        Vector2 ret = spawnList[spId];

        spId = (spId + 1) % spawnList.Count;

        return ret;
    }

    void Init()
    {
        state = GameState.Init;
        last = null;
        current = null;

        lastId = 0;

        currentSize = new Vector2(10, 10);

        area.cx = 0;
        area.cy = 0;
        area.width = 10;
        area.height = 10;

        currentSpeed = defaultSpeed;

        NewBlock();

        BlockController[] childs = stack.GetComponentsInChildren<BlockController>();
        List<GameObject> stacks = childs.ToList().ConvertAll((BlockController t) => { return t.gameObject; });

        foreach (GameObject obj in stacks)
        {
            Destroy(obj);
        }
    }

    void NewBlock()
    {
        Vector2 sp = GetSpawnPoint();
        current = Instantiate(blockPrefab, new Vector3(area.cx, 0, area.cy) + new Vector3(sp.x, 0, sp.y), Quaternion.identity);

        BlockController block = current.GetComponent<BlockController>();
        block.id = ++lastId;
        block.width = currentSize.x;
        block.height = currentSize.y;

        GoForward goForward = block.GetComponent<GoForward>();

        goForward.target = new Vector3(area.cx, 0, area.cy);
        goForward.speed = currentSpeed;

        currentSpeed *= speedRate;
    }
}
