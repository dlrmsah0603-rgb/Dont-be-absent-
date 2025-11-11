using NUnit.Framework.Interfaces;
using System.Drawing;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class BSP : MonoBehaviour
{
    [SerializeField]
    private GameObject nodeParent;
    [SerializeField]
    private GameObject lineParent;

    private BSPTree tree = new BSPTree();

    void Start()
    {
        tree.nodeParent = nodeParent;
        tree.lineParent = lineParent;
        tree.desiredMinValue = new Vector2(40.0F, 40.0F);

        tree.CreateRootNode(ref tree.root);

        int depth = 4;
        tree.CreateNode(tree.root, depth);
        tree.DrawLine(this, tree.root, depth);
        tree.DrawNode(this, tree.root, depth);
        tree.UploadNodeShaderProperty(tree.root, depth);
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

    public Vector2Int origin = Vector2Int.zero;
    public Vector2Int point = Vector2Int.zero;
    public Vector2Int size = Vector2Int.zero;

    public bool type;

    // Shader
    public Image material;
    public bool visit = false;

    // data
    public uint id;
}

public class BSPTree
{
    public GameObject nodeParent = null;
    public GameObject lineParent = null;
    public Vector2 desiredMinValue;

    public BSPNode root = null;

    private GameObject cachedRoot;
    private GameObject cachedRect;
    private GameObject cachedLine;

    private uint globalID = 0;

    public void CreateRootNode(ref BSPNode root)
    {
        root = new BSPNode();
        root.parent = null;
        root.one = null;
        root.two = null;

        root.point = Vector2Int.zero;
        root.size = new Vector2Int(992, 416);
        root.origin = root.size / 2 - root.point;
        root.type = false;
        root.id = globalID = 0;
        globalID++;

        cachedRoot = Resources.Load<GameObject>("Root");
        cachedRect = Resources.Load<GameObject>("Rect");
        cachedLine = Resources.Load<GameObject>("Line");
    }

    public void CreateNode(BSPNode node, int depth)
    {
        if (depth == 0)
            return;

        // 사전 충돌 테스트
        bool isCollidedOne = false;
        bool isCollidedTwo = false;

        int aSizeX = node.origin.x - node.point.x;
        int bSizeX = node.size.x - aSizeX;
        int aSizeY = node.origin.y - node.point.y;
        int bSizeY = node.size.y - aSizeY;
        if (aSizeX > desiredMinValue.x && aSizeY > desiredMinValue.y)
            isCollidedOne = true;
        if (bSizeX > desiredMinValue.x && bSizeY > desiredMinValue.y)
            isCollidedTwo = true;

        if (isCollidedOne)
        {
            node.one = new BSPNode();
            node.one.parent = node;
            node.one.one = null;
            node.one.two = null;
        }

        if (isCollidedTwo)
        {
            node.two = new BSPNode();
            node.two.parent = node;
            node.two.one = null;
            node.two.two = null;
        }

        Vector2 C_RANDOMRANGE = new Vector2(0.2F, 0.8F);

        if (node.type == false)
        {
            if (isCollidedOne)
            {
                node.one.point = node.point;
                node.one.size = new Vector2Int(aSizeX, node.size.y);
                node.one.origin.x = aSizeX / 2 + node.point.x;
                node.one.origin.y = (int)Mathf.Lerp(0.0F, node.size.y, Random.Range(C_RANDOMRANGE.x, C_RANDOMRANGE.y));
                node.one.type = node.type;
                node.one.id = globalID++;
            }
            if (isCollidedTwo)
            {
                node.two.point = node.point + new Vector2Int(aSizeX, 0);
                node.two.size = new Vector2Int(bSizeX, node.size.y);
                node.two.origin.x = bSizeX / 2 + aSizeX + node.point.x;
                node.two.origin.y = (int)Mathf.Lerp(0.0F, node.size.y, Random.Range(C_RANDOMRANGE.x, C_RANDOMRANGE.y));
                node.two.type = node.type;
                node.two.id = globalID++;
            }
        }
        else if (node.type == true)
        {
            if (isCollidedOne)
            {
                node.one.point = node.point;
                node.one.size = new Vector2Int(node.size.x, aSizeY);
                node.one.origin.x = (int)Mathf.Lerp(node.size.x, 0.0F, Random.Range(C_RANDOMRANGE.x, C_RANDOMRANGE.y));
                node.one.origin.y = aSizeY / 2 + node.point.y;
                node.one.type = node.type;
                node.one.id = globalID++;
            }
            if (isCollidedTwo)
            {
                node.two.point = node.point + new Vector2Int(0, aSizeY);
                node.two.size = new Vector2Int(node.size.x, bSizeY);
                node.two.origin.x = (int)Mathf.Lerp(node.size.x, 0.0F, Random.Range(C_RANDOMRANGE.x, C_RANDOMRANGE.y));
                node.two.origin.y = bSizeY / 2 + aSizeY + node.point.y;
                node.two.type = node.type;
                node.two.id = globalID++;
            }
        }

        if (isCollidedOne)
            CreateNode(node.one, depth - 1);
        if (isCollidedTwo)
            CreateNode(node.two, depth - 1);
    }

    public void UploadNodeShaderProperty(BSPNode node, int depth)
    {
        if (depth == 0)
        {
            return;
        }

        node.material.material.SetInteger("_visit", node.visit ? 1 : 0);

        if (node.one != null)
            UploadNodeShaderProperty(node.one, depth - 1);
        if (node.two != null)
            UploadNodeShaderProperty(node.two, depth - 1);
    }

    public void DrawNode(MonoBehaviour context, BSPNode node, int depth)
    {
        if (depth == 0)
        {
            return;
        }

        GameObject clone = Object.Instantiate(node.parent != null ? cachedRect : cachedRoot, nodeParent.transform);
        clone.GetComponent<IDRecognizer>().id = node.id;

        node.material = clone.GetComponent<Image>();
        RectTransform trans = clone.GetComponent<RectTransform>();
        trans.anchoredPosition = node.origin;

        if (node.one != null)
            DrawNode(context, node.one, depth - 1);
        if (node.two != null)
            DrawNode(context, node.two, depth - 1);
    }

    public void DrawLine(MonoBehaviour context, BSPNode node, int depth)
    {
        if (depth == 1)
        {
            return;
        }

        if (node.one != null)
        {
            Vector2 dir = node.one.origin - node.origin;
            float theta = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            GameObject clone = Object.Instantiate(cachedLine, lineParent.transform);

            RectTransform RectTrans = clone.GetComponent<RectTransform>();
            RectTrans.anchoredPosition = node.origin + dir.normalized * dir.magnitude * 0.5F;
            RectTrans.sizeDelta = new Vector2(dir.magnitude, RectTrans.sizeDelta.y);
            RectTrans.localEulerAngles = new Vector3(RectTrans.localEulerAngles.x, RectTrans.localEulerAngles.y, theta);

            RectTransform ChildRectTrans = clone.transform.Find("Bar").gameObject.GetComponent<RectTransform>();
            ChildRectTrans.sizeDelta = new Vector2(ChildRectTrans.sizeDelta.x * (dir.magnitude / RectTrans.sizeDelta.y), ChildRectTrans.sizeDelta.y);

            DrawLine(context, node.one, depth - 1);
        }
        if (node.two != null)
        {
            Vector2 dir = node.two.origin - node.origin;
            float theta = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            GameObject clone = Object.Instantiate(cachedLine, lineParent.transform);

            RectTransform RectTrans = clone.GetComponent<RectTransform>();
            RectTrans.anchoredPosition = node.origin + dir.normalized * dir.magnitude * 0.5F;
            RectTrans.sizeDelta = new Vector2(dir.magnitude, RectTrans.sizeDelta.y);
            RectTrans.localEulerAngles = new Vector3(RectTrans.localEulerAngles.x, RectTrans.localEulerAngles.y, theta);

            RectTransform ChildRectTrans = clone.transform.Find("Bar").gameObject.GetComponent<RectTransform>();
            ChildRectTrans.sizeDelta = new Vector2(ChildRectTrans.sizeDelta.x * (dir.magnitude / RectTrans.sizeDelta.y), ChildRectTrans.sizeDelta.y);

            DrawLine(context, node.two, depth - 1);
        }
    }
}
