using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TargetArea : MonoBehaviour
{
    public float cx;
    public float cy;

    public float width = 10;
    public float height = 10;

    public Vector3 outlineMargin = new Vector3(0.3f, 0, 0.3f);
    public Vector3 areaMargin = new Vector3(0.1f, 0, 0.1f);

    public GameObject outline;
    public GameObject area;

    private BoxCollider box;

    void Awake()
    {
        box = GetComponent<BoxCollider>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Resize();
    }

    void Update()
    {
        Resize();
    }

    void LateUpdate()
    {
        if (GameManager.instance.state != GameState.Stop) return;
        
        BlockController last = GameManager.instance.last.GetComponent<BlockController>();

        Vector3 lastBlockBoundsMin = last.GetComponent<BoxCollider>().bounds.min;
        Vector3 lastBlockBoundsMax = last.GetComponent<BoxCollider>().bounds.max;

        Vector2 lastMin = new Vector2(lastBlockBoundsMin.x, lastBlockBoundsMin.z);
        Vector2 lastMax = new Vector2(lastBlockBoundsMax.x, lastBlockBoundsMax.z);

        Vector3 areaBoundsMin = box.bounds.min;
        Vector3 areaBoundsMax = box.bounds.max;

        Vector2 areaMin = new Vector2(areaBoundsMin.x, areaBoundsMin.z);
        Vector2 areaMax = new Vector2(areaBoundsMax.x, areaBoundsMax.z);

        Rect lastRect = new Rect(lastMin, lastMax - lastMin);
        Rect areaRect = new Rect(areaMin, areaMax - areaMin);

        if (!CheckIntersect(lastRect, areaRect))
        {
            GameManager.instance.state = GameState.End;
            return;
        }

        Vector2 min = new Vector2(
            (lastMin.x > areaMin.x) ? lastMin.x : areaMin.x,
            (lastMin.y > areaMin.y) ? lastMin.y : areaMin.y
            );
        Vector2 max = new Vector2(
            (lastMax.x < areaMax.x) ? lastMax.x : areaMax.x,
            (lastMax.y < areaMax.y) ? lastMax.y : areaMax.y
            );

        Rect rect = new Rect(min, max - min);

        cx = rect.center.x;
        cy = rect.center.y;
        width = rect.width;
        height = rect.height;

        last.transform.localScale = new Vector3(width, 3, height);
        last.transform.position = new Vector3(cx, -3, cy);

        GameManager.instance.currentSize = new Vector2(width, height);

        Resize();
    }

    bool CheckIntersect(Rect x, Rect y)
    {
        List<Vector2> xp = new List<Vector2>
        {
            x.min,
            new Vector2(x.xMin, x.yMax),
            x.max,
            new Vector2(x.xMax, x.yMin)
        };

        List<Vector2> yp = new List<Vector2>
        {
            y.min,
            new Vector2(y.xMin, y.yMax),
            y.max,
            new Vector2(y.xMax, y.yMin)
        };

        bool checkX = xp.ConvertAll((Vector2 p) =>
        {
            return y.Contains(p);
        }).Any((bool p)=>{ return p; });


        bool checkY = yp.ConvertAll((Vector2 p) =>
        {
            return x.Contains(p);
        }).Any((bool p)=>{ return p; });

        return checkX || checkY;
    }
    void Resize()
    {
        Vector3 size = new Vector3(width, 4, height);

        outline.transform.localScale = size + outlineMargin;
        area.transform.localScale = size + areaMargin;
        box.size = new Vector3(width, 4, height);

        transform.position = new Vector3(cx, 0, cy);
    }
}
