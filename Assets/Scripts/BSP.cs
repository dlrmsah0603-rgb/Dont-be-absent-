using System.Drawing;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class BSP : MonoBehaviour
{
    [SerializeField]
    private GameObject parent;

    private BSPTree tree = new BSPTree();

    void Start()
    {
        tree.parent = parent;
        tree.spaceMin = new Vector2(70.0F, 70.0F);

        tree.Generate();
        tree.Draw();
    }

    void Update()
    {
        
    }
}

public class BSPNode
{
    public BSPNode parent = null;
    public BSPNode one = null; // left/top
    public BSPNode two = null; // right/bottom

    public Vector2Int point = Vector2Int.zero;
    public Vector2Int size = Vector2Int.zero;

    public float lerpT = -1.0F;
    public bool type;
}

public class BSPTreeProto
{

}

public class BSPTree
{
    public GameObject parent = null;
    public Vector2 spaceMin = Vector2Int.zero;

    private GameObject rect = null;
    private BSPNode root = new BSPNode();
    private int maxDepth = 0;

    public void Generate()
    {
        Random.InitState(System.Environment.TickCount);

        root.parent = null;
        root.point = Vector2Int.zero;
        root.size = new Vector2Int(992, 416);
        root.type = false;

        maxDepth = 8;
        Create(root, root.point, root.size, maxDepth, false);
    }

    // left bottom aligned
    // count = false: left/right
    // count = true; bottom/top
    public void Create(BSPNode node, Vector2Int point, Vector2Int size, int depth, bool count = false)
    {
        if (depth == 0)
            return;

        if (count == false)
        {
            node.lerpT = 0.5F;

            node.one = new BSPNode();
            node.one.parent = node;
            node.one.point = point;
            node.one.size = new Vector2Int(size.x / 2, size.y);
            node.one.type = !count;
            node.one.lerpT = 0.5F;
            CreateRd(node.one, node.one.point, node.one.size, depth - 1, node.one.type);

            node.two = new BSPNode();
            node.two.parent = node;
            node.two.point = new Vector2Int(point.x + size.x / 2, point.y);
            node.two.size = new Vector2Int(size.x / 2, size.y);
            node.two.type = !count;
            node.two.lerpT = 0.5F;
            CreateRd(node.two, node.two.point, node.two.size, depth - 1, node.two.type);
        }
        else if (count == true)
        {
            node.lerpT = 0.5F;

            node.one = new BSPNode();
            node.one.parent = node;
            node.one.point = point;
            node.one.size = new Vector2Int(size.x, size.y / 2);
            node.one.type = !count;
            node.one.lerpT = 0.5F;
            CreateRd(node.one, node.one.point, node.one.size, depth - 1, node.one.type);

            node.two = new BSPNode();
            node.two.parent = node;
            node.two.point = new Vector2Int(point.x, point.y + size.y / 2);
            node.two.size = new Vector2Int(size.x, size.y / 2);
            node.two.type = !count;
            node.two.lerpT = 0.5F;
            CreateRd(node.two, node.two.point, node.two.size, depth - 1, node.two.type);
        }
    }

    public void CreateRd(BSPNode node, Vector2Int point, Vector2Int size, int depth, bool count = false)
    {
        if (depth == 0)
            return;

        float tuning = 2.0F;

        if (count == false)
        {
            float t = Random.Range(0.1F, 0.9F);
            int halfX = (int)Mathf.Lerp(0.0F, size.x, t);

            node.lerpT = -1.0F;

            if (spaceMin.x * tuning < halfX && spaceMin.y * tuning < size.y)
            {
                node.lerpT = t;

                node.one = new BSPNode();
                node.one.parent = node;
                node.one.point = point;
                node.one.size = new Vector2Int(halfX, size.y);
                node.one.type = !count;

                CreateRd(node.one, node.one.point, node.one.size, depth - 1, node.one.type);
            }

            if (spaceMin.x * tuning < size.x - (float)halfX && spaceMin.y * tuning < size.y)
            {
                node.two = new BSPNode();
                node.two.parent = node;
                node.two.point = new Vector2Int(point.x + halfX, point.y);
                node.two.size = new Vector2Int(size.x - halfX, size.y);
                node.two.type = !count;

                CreateRd(node.two, node.two.point, node.two.size, depth - 1, node.two.type);
            }
        }
        else if (count == true)
        {
            float t = Random.Range(0.1F, 0.9F);
            int halfY = (int)Mathf.Lerp(0.0F, size.y, t);

            node.lerpT = -1.0F;

            if (spaceMin.y * tuning < halfY && spaceMin.x * tuning < size.x)
            {
                node.lerpT = t;

                node.one = new BSPNode();
                node.one.parent = node;
                node.one.point = point;
                node.one.size = new Vector2Int(size.x, halfY);
                node.one.type = !count;

                CreateRd(node.one, node.one.point, node.one.size, depth - 1, node.one.type);
            }

            if (spaceMin.y * tuning < size.y - (float)halfY && spaceMin.x * tuning < size.x)
            {
                node.two = new BSPNode();
                node.two.parent = node;
                node.two.point = new Vector2Int(point.x, point.y + halfY);
                node.two.size = new Vector2Int(size.x, size.y - halfY);
                node.two.type = !count;

                CreateRd(node.two, node.two.point, node.two.size, depth - 1, node.two.type);
            }
        }
    }

    public void Draw()
    {
        DrawRect(root, 3);
    }

    public void DrawRect(BSPNode node, int depth)
    {
        if (depth > maxDepth || depth == 0 || node == null)
        {
            return;
        }

        if (node.lerpT < 0.0F)
        {
            return;
        }

        float x = node.point.x + node.size.x * 0.5F;
        float y = node.point.y + node.size.y * 0.5F;

        GameObject clone1 = Object.Instantiate(Resources.Load<GameObject>("Rect"), parent.transform);
        RectTransform trans1 = clone1.GetComponent<RectTransform>();
        trans1.anchoredPosition = new Vector2(x, y);

        DrawRect(node.one, depth - 1);
        DrawRect(node.two, depth - 1);
    }
}
