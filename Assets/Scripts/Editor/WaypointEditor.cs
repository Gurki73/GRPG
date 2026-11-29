using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(OceanMap))]
public class OceanMapEditor : Editor
{
    private Sprite defaultOceanSprite;
    private OceanMap oceanMap;
    private Transform parentScene;
    void OnEnable()
    {
        oceanMap = (OceanMap)target;
        parentScene = GameObject.Find("OceanMapEditorStuff").transform;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        OceanMap scriptableObject = (OceanMap)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Load scriptable Object"))
        {
            oceanMap.LoadScriptableObject();
            for (int i = parentScene.childCount - 1; i >= 0; i--)
            {
                GameObject.DestroyImmediate(parentScene.GetChild(i).gameObject);
            }
        }

        if (oceanMap != null)
        {
            if (oceanMap.allPorts != null && oceanMap.allPorts.Count > 0)
            {
                GUILayout.Space(10);

                foreach (var pair in oceanMap.allPorts)
                {
                    EditorGUILayout.BeginHorizontal();

                    Location location = pair.Key;
                    Vector2 coords = pair.Value;

                    string name = location.name;
                    Sprite flag = location.Flag;

                    EditorGUILayout.LabelField(name);

                    if (GUILayout.Button("Create"))
                    {
                        CreatePort(name, coords, flag);
                    }
                    if (GUILayout.Button("Retrieve"))
                    {
                        RetrieveCoordsForPort(name);
                    }

                    EditorGUILayout.EndHorizontal();
                }

            }

            if (oceanMap.transitToBorderingSeas != null && oceanMap.transitToBorderingSeas.Length > 0)
            {
                GUILayout.Space(10);

                for (int i = 0; i < oceanMap.transitToBorderingSeas.Length; i++)
                {
                    EditorGUILayout.BeginHorizontal();

                    string name = scriptableObject.transitToBorderingSeas[i].borderingSea.name;
                    
                    EditorGUILayout.LabelField(name);
                    if (GUILayout.Button("Create"))
                    {
                        CreateSquare(name, i);
                    }
                    if (GUILayout.Button("Retrieve"))
                    {
                        RetrieveCoordsFromSquare(name, i);
                    }
                    EditorGUILayout.EndHorizontal();
                }
            }

        }
    }
    private void CreatePort(string name, Vector2 coords, Sprite flag)
    {

    }

    private void RetrieveCoordsForPort( string name )
    {

    }
    private void CreateSquare(string name, int index)
    {
        defaultOceanSprite = Resources.Load<Sprite>("Assets/Resources/DefaultSeaTransit.png");
        string objectName = name + index;
        GameObject existingObject = GameObject.Find(objectName);
        if (existingObject != null)
        {
            Debug.LogWarning("Object " + objectName + " already exists. Skipping creation.");
            return;
        }
        GameObject newGameObject = new GameObject(objectName);
        Vector2 topLeft = oceanMap.transitToBorderingSeas[index].boundaryPoints[0];
        Vector2 bottomRight = oceanMap.transitToBorderingSeas[index].boundaryPoints[1];
        Vector3 center = new Vector3((topLeft.x + bottomRight.x) / 2f, (topLeft.y + bottomRight.y) / 2f, 0f);
        Vector2 size = new Vector2(Mathf.Abs(topLeft.x - bottomRight.x), Mathf.Abs(topLeft.y - bottomRight.y));
        newGameObject.transform.SetParent(parentScene);

        newGameObject.transform.position = center;
        newGameObject.transform.localScale = size;

        SpriteRenderer spriteRenderer = newGameObject.AddComponent<SpriteRenderer>();

        spriteRenderer.sprite = defaultOceanSprite;
        spriteRenderer.sortingOrder = 10;
    }

    private void RetrieveCoordsFromSquare(string name, int index)
    {
        GameObject squareGameObject = GameObject.Find(name + index);
        SpriteRenderer spriteRenderer = squareGameObject.GetComponent<SpriteRenderer>();

        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            Bounds bounds = spriteRenderer.sprite.bounds;

            float width = bounds.size.x;
            float height = bounds.size.y;

            Vector3 center = squareGameObject.transform.position;
            Vector2 topLeft = new Vector2(center.x - width / 2f, center.y - height / 2f);
            Vector2 bottomRight = new Vector2(center.x + width / 2f, center.y + height / 2f);

            oceanMap.transitToBorderingSeas[index].boundaryPoints[0] = topLeft;
            oceanMap.transitToBorderingSeas[index].boundaryPoints[1] = bottomRight;
        }
        else
        {
            Debug.LogWarning("SpriteRenderer or sprite not found on GameObject: " + squareGameObject.name);
        }
    }
    private void CreateGameObjectAtWaypoint(string name, int index)
    {
        GameObject newGameObject = new GameObject(name + index);
        newGameObject.transform.SetParent(parentScene);
        newGameObject.transform.position = new Vector3(oceanMap.possibleWaypoints[index].x, oceanMap.possibleWaypoints[index].y, 0f);
    }

    private void RetrieveCoordsFromGameObject(string name, int index)
    {
        GameObject waypointGameObject = GameObject.Find(name + index);
        if (waypointGameObject != null)
        {
            oceanMap.possibleWaypoints[index] = new Vector2(waypointGameObject.transform.position.x, waypointGameObject.transform.position.y);
        }
    }
}
