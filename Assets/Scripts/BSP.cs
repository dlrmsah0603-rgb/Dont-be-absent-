using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public static class ES
{
    public static List<T> Pick<T>(List<T> items, List<float> weights, int count)
    {
        var result = new List<T>();

        var itemList = new List<T>(items);
        var weightList = new List<float>(weights);

        count = Mathf.Min(count, itemList.Count);

        for (int c = 0; c < count; c++)
        {
            float totalWeight = weightList.Sum();
            float r = Random.value * totalWeight;

            float acc = 0f;
            for (int i = 0; i < itemList.Count; i++)
            {
                acc += weightList[i];
                if (r <= acc)
                {
                    result.Add(itemList[i]);
                    itemList.RemoveAt(i);
                    weightList.RemoveAt(i);
                    break;
                }
            }
        }

        return result;
    }
}

public static class ESRepeat
{
    public static List<T> Pick<T>(List<T> items, List<float> weights, int count)
    {
        List<T> result = new List<T>();

        for (int c = 0; c < count; c++)
        {
            float bestKey = -1f;
            T bestItem = default;

            for (int i = 0; i < items.Count; i++)
            {
                float r = Random.value;          // [0,1)
                float key = Mathf.Pow(r, 1f / weights[i]);

                if (key > bestKey)
                {
                    bestKey = key;
                    bestItem = items[i];
                }
            }

            result.Add(bestItem);
        }

        return result;
    }
}

public class BSP : MonoBehaviour
{
    [SerializeField]
    private ScriptableObject so_object;

    [SerializeField]
    private GameObject nodeParent;
    [SerializeField]
    private GameObject lineParent;

    public BSPTree tree = new BSPTree();
    private int depth = 4;
    private int totalNodeCount;

    void Awake()
    {
        totalNodeCount = (int)Mathf.Pow(2, depth) - 2;
    }

    void Start()
    {
        List<float> w = new List<float>();
        for (int i = 0; i < (so_object as SkillStat).skills.Count; ++i)
        {
            w.Add((so_object as SkillStat).skills[i].weight);
        }


        int count = Mathf.Min(totalNodeCount, (so_object as SkillStat).skills.Count);
        tree.skillList = ES.Pick((so_object as SkillStat).skills, w, count);

        tree.nodeParent = nodeParent;
        tree.lineParent = lineParent;
        tree.desiredMinValue = new Vector2(40.0F, 40.0F);

        tree.CreateRootNode(ref tree.root);

        tree.CreateNode(tree.root, depth);
        tree.DrawNode(tree.root, depth);
        tree.DrawLine(tree.root, depth);

        tree.FillZeroVisit(tree.root, depth);
        tree.ResetVisitMode(ref tree.root);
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
    public GameObject nodeObject; // GradientAnimator에서 쓰기위한 임시 오브젝트
    public GameObject nodeChildObject;

    public Image material;      // 노드의 마테리얼
    public Image cmaterial;     // 노드의 자식 마테리얼

    /*
     * 실제 visitMode 컨트롤은 GradientAnimator에서 관리하고, 여기선 초기값만 설정
     * visitMode = 0 : 방문 불가 노드
     * visitMode = 1 : 방문 가능 노드
     * * visitMode = 2 : 방문된 노드
     */
    public int visitMode = 0;

    public Image lmaterial;     // 왼쪽선 마테리얼
    public Image rmaterial;     // 오른쪽선 마테리얼
    public Image lcmaterial;    // 왼쪽선 자식 마테리얼
    public Image rcmaterial;    // 오른쪽선 자식 마테리얼
}

public static class UnitySpawner
{
    public static MonoBehaviour context;

    public static GameObject Spawn(GameObject prefab, Transform parent)
    {
        return Object.Instantiate(prefab, parent);
    }
}

public class ObjectGroup // SearchAndVisit함수전용
{
    public GameObject obj;
    public GameObject oneObj;
    public GameObject twoObj;
}

public class BSPTree
{
    // 만약에 스킬트리가 화면크기에 안맞는다 하면 이 함수에다가 원하는 스킬트리의 전체 크기 입력하시면됩니다.
    static private Vector2Int SKILLTREE_SCREEN_SIZE = new Vector2Int(1920, 1080); // origin: (992, 416)
    static private float CONSTANT_SCALE = 2.5F; // UI 크기 늘리기
    // ================================================================================================================
    // ================================================================================================================
    // ================================================================================================================

    public List<SkillStatData> skillList;
    private int cnt = 0;

    public GameObject nodeParent = null;
    public GameObject lineParent = null;
    public Vector2 desiredMinValue;

    public BSPNode root = null;

    private GameObject cachedRoot;
    private GameObject cachedRect;
    private GameObject cachedLine;

    public void ResetVisitMode(ref BSPNode node)
    {
        if (node.nodeObject.transform.Find("Button") != null)
            node.nodeObject.transform.Find("Button").GetComponent<GradientAnimator>().ConvertOn(2);
        node.one.nodeObject.transform.Find("Button").GetComponent<GradientAnimator>().ConvertOn(2);
        node.two.nodeObject.transform.Find("Button").GetComponent<GradientAnimator>().ConvertOn(2);

        node.one.nodeObject.GetComponent<IDRecognizer>().visit = 1;
        node.two.nodeObject.GetComponent<IDRecognizer>().visit = 1;
    }

    public ObjectGroup SearchAndCheckVisit(GameObject currentNode, BSPNode node)
    {
        if (node.parent != null)
        {
            if(node.nodeObject != null)
            {
                if (currentNode == node.nodeObject)
                {
                    node.nodeObject.GetComponent<IDRecognizer>().visit = 2;

                    if (node.one.nodeObject == null) // 마지막 노드에 왔다면
                    {
                        // 트리 초기화
                    }
                    else
                    {
                        node.one.nodeObject.GetComponent<IDRecognizer>().visit = 1;
                    }

                    if (node.two.nodeObject == null) // 마지막 노드에 왔다면
                    {
                        // 트리 초기화
                    }
                    else
                    {
                        node.two.nodeObject.GetComponent<IDRecognizer>().visit = 1;
                    }

                    ObjectGroup group = new ObjectGroup();
                    group.obj = node.nodeObject;
                    group.oneObj = node.one.nodeObject;
                    group.twoObj = node.two.nodeObject;

                    return group;
                }
            }
        }

        ObjectGroup result = null;

        // 왼쪽 subtree
        if (node.one != null)
        {
            result = SearchAndCheckVisit(currentNode, node.one);
            if (result != null) return result;
        }

        // 오른쪽 subtree
        if (node.two != null)
        {
            result = SearchAndCheckVisit(currentNode, node.two);
            if (result != null) return result;
        }

        return null;
    }

    public void CreateRootNode(ref BSPNode root)
    {
        root = new BSPNode();
        root.parent = null;
        root.one = null;
        root.two = null;

        root.point = Vector2Int.zero;
        root.size = SKILLTREE_SCREEN_SIZE;
        root.origin = root.size / 2 - root.point;
        root.type = false;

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
            }
            if (isCollidedTwo)
            {
                node.two.point = node.point + new Vector2Int(aSizeX, 0);
                node.two.size = new Vector2Int(bSizeX, node.size.y);
                node.two.origin.x = bSizeX / 2 + aSizeX + node.point.x;
                node.two.origin.y = (int)Mathf.Lerp(0.0F, node.size.y, Random.Range(C_RANDOMRANGE.x, C_RANDOMRANGE.y));
                node.two.type = node.type;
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
            }
            if (isCollidedTwo)
            {
                node.two.point = node.point + new Vector2Int(0, aSizeY);
                node.two.size = new Vector2Int(node.size.x, bSizeY);
                node.two.origin.x = (int)Mathf.Lerp(node.size.x, 0.0F, Random.Range(C_RANDOMRANGE.x, C_RANDOMRANGE.y));
                node.two.origin.y = bSizeY / 2 + aSizeY + node.point.y;
                node.two.type = node.type;
            }
        }

        if (isCollidedOne)
            CreateNode(node.one, depth - 1);
        if (isCollidedTwo)
            CreateNode(node.two, depth - 1);
    }

    public void UploadNodeShaderProperty(BSPNode node, int depth)
    {
        if (depth == 0 || node == null)
        {
            return;
        }

        if (node.material != null)
        {
            node.material.material.SetInteger("_visitMode", node.visitMode);
        }

        if (node.one != null)
            UploadNodeShaderProperty(node.one, depth - 1);
        if (node.two != null)
            UploadNodeShaderProperty(node.two, depth - 1);
    }

    public void DrawNode(BSPNode node, int depth)
    {
        if (depth == 0)
        {
            return;
        }

        node.nodeObject = UnitySpawner.Spawn(node.parent != null ? cachedRect : cachedRoot, nodeParent.transform);
        node.nodeObject.transform.localScale = new Vector3(CONSTANT_SCALE, CONSTANT_SCALE, CONSTANT_SCALE);

        node.material = node.nodeObject.GetComponent<Image>();
        Transform child = node.nodeObject.transform.Find("Button");
        if (child)
        {
            node.cmaterial = child.GetComponent<Image>();
            child.GetComponent<AutoSelector>().UploadSprite(skillList[cnt++]);
            node.nodeChildObject = child.gameObject;
        }
        RectTransform trans = node.nodeObject.GetComponent<RectTransform>();
        trans.anchoredPosition = node.origin;

        if (node.one != null)
            DrawNode(node.one, depth - 1);
        if (node.two != null)
            DrawNode(node.two, depth - 1);
    }

    public void FillZeroVisit(BSPNode node, int depth)
    {
        if (depth == 0)
        {
            return;
        }

        node.visitMode = 0;

        if (node.one != null)
            FillZeroVisit(node.one, depth - 1);
        if (node.two != null)
            FillZeroVisit(node.two, depth - 1);
    }

    public void DrawLine(BSPNode node, int depth)
    {
        if (depth == 1)
        {
            return;
        }

        if (node.one != null)
        {
            Vector2 dir = node.one.origin - node.origin;
            float theta = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            GameObject clone = UnitySpawner.Spawn(cachedLine, lineParent.transform);
            clone.transform.localScale = new Vector3(clone.transform.localScale.x, clone.transform.localScale.y * CONSTANT_SCALE, clone.transform.localScale.z);

            GameObject child = clone.transform.Find("Bar").gameObject;
            node.lmaterial = clone.GetComponent<Image>();
            node.lcmaterial = child.GetComponent<Image>();

            GradientAnimator ga = node.one.nodeChildObject.GetComponent<GradientAnimator>();
            if (ga)
            {
                ga.nodeShaderOuterImage = node.one.material;
                ga.nodeShaderInnerImage = node.one.cmaterial;
                ga.lineShaderOuterImage = node.lmaterial;
                ga.lineShaderInnerImage = node.lcmaterial;

                ga.dir = (node.one.nodeObject.transform.position - node.nodeObject.transform.position).normalized;
                ga.center = (node.one.nodeObject.transform.position + node.nodeObject.transform.position) * 0.5F;
            }

            RectTransform RectTrans = clone.GetComponent<RectTransform>();
            RectTrans.anchoredPosition = node.origin + dir.normalized * dir.magnitude * 0.5F;
            RectTrans.sizeDelta = new Vector2(dir.magnitude, RectTrans.sizeDelta.y);
            RectTrans.localEulerAngles = new Vector3(RectTrans.localEulerAngles.x, RectTrans.localEulerAngles.y, theta);

            RectTransform ChildRectTrans = child.GetComponent<RectTransform>();
            ChildRectTrans.sizeDelta = new Vector2(ChildRectTrans.sizeDelta.x * (dir.magnitude / RectTrans.sizeDelta.y), ChildRectTrans.sizeDelta.y);

            DrawLine(node.one, depth - 1);
        }
        if (node.two != null)
        {
            Vector2 dir = node.two.origin - node.origin;
            float theta = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            GameObject clone = UnitySpawner.Spawn(cachedLine, lineParent.transform);
            clone.transform.localScale = new Vector3(clone.transform.localScale.x, clone.transform.localScale.y * CONSTANT_SCALE, clone.transform.localScale.z);

            GameObject child = clone.transform.Find("Bar").gameObject;
            node.rmaterial = clone.GetComponent<Image>();
            node.rcmaterial = child.GetComponent<Image>();

            GradientAnimator ga = node.two.nodeChildObject.GetComponent<GradientAnimator>();
            if (ga)
            {
                ga.nodeShaderOuterImage = node.two.material;
                ga.nodeShaderInnerImage = node.two.cmaterial;
                ga.lineShaderOuterImage = node.rmaterial;
                ga.lineShaderInnerImage = node.rcmaterial;

                ga.dir = (node.two.nodeObject.transform.position - node.nodeObject.transform.position).normalized;
                ga.center = (node.two.nodeObject.transform.position + node.nodeObject.transform.position) * 0.5F;
            }

            RectTransform RectTrans = clone.GetComponent<RectTransform>();
            RectTrans.anchoredPosition = node.origin + dir.normalized * dir.magnitude * 0.5F;
            RectTrans.sizeDelta = new Vector2(dir.magnitude, RectTrans.sizeDelta.y);
            RectTrans.localEulerAngles = new Vector3(RectTrans.localEulerAngles.x, RectTrans.localEulerAngles.y, theta);

            RectTransform ChildRectTrans = child.GetComponent<RectTransform>();
            ChildRectTrans.sizeDelta = new Vector2(ChildRectTrans.sizeDelta.x * (dir.magnitude / RectTrans.sizeDelta.y), ChildRectTrans.sizeDelta.y);

            DrawLine(node.two, depth - 1);
        }
    }
}
