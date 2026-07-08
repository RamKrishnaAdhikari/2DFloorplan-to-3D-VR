using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class FloorplanItem
{
    public string type;
    public string subtype;
    public int minX;
    public int maxX;
    public int minY;
    public int maxY;
    public int[] points;
}

[System.Serializable]
public class FloorplanRoom
{
    public string room_type;
    public int minX;
    public int maxX;
    public int minY;
    public int maxY;
}

[System.Serializable]
public class FloorplanData
{
    public FloorplanItem[] items;
    public FloorplanRoom[] rooms;
}

public class FloorPlanGenerator : MonoBehaviour
{
    [Header("Datenquelle (Leer lassen um runtime file zu bestimmen)")]
    [Tooltip("Ziehe hier die .json Datei aus dem Projektfenster hinein")]
    public TextAsset jsonFile;
    private string jsonText;

    public static event System.Action OnStartFinished;

    [Header("Skalierung (Pixel zu Meter)")]
    [Range(0.001f, 0.1f)]
    public float scale = 0.02f;

    [Header("Wandhoehe (in Metern)")]
    public float wallHeight = 2.8f;

    [Header("Fenster-Einstellungen")]
    [Range(0f, 1f)] public float windowHeightRatio = 0.4f;
    [Range(0f, 1f)] public float windowBottomRatio  = 0.3f;

    [Header("Tuer-Einstellungen")]
    [Range(0f, 1f)] public float doorHeightRatio = 0.75f;
    [Tooltip("Maximale Tuerbreite in Metern (Standardtuer ~0.9m)")]
    public float maxDoorWidth = 0.9f;

    private string path;

    void Awake()
    {
        path = Path.Combine(Application.persistentDataPath, "floorplan.json");
    }

    void Start()
    {
        if (jsonFile == null)
        {
            Debug.Log($"jsonFile leer. Suche in {path}");
            if (File.Exists(path))
            {
                jsonText = File.ReadAllText(path);
                Debug.Log($"Used json: {jsonText}");
            }
            else
            {
                Debug.LogError($"Couldn't find {path}");
                return;
            }
        }
        else
            jsonText = jsonFile.text;

        FloorplanData data = JsonUtility.FromJson<FloorplanData>(jsonText);
        Generate3D(data);
        OnStartFinished?.Invoke();
        
    }

    void Generate3D(FloorplanData data)
    {
        var openings = new List<FloorplanItem>();
        var walls    = new List<FloorplanItem>();

        foreach (var item in data.items)
        {
            if (item == null) continue;
            if (item.type == "door" || item.type == "window")
                openings.Add(item);
            else if (item.type == "wall")
                walls.Add(item);
        }

        // Tueren auf realistische Breite begrenzen, BEVOR die Wand geschnitten wird,
        // damit Wandoeffnung und Tuerblatt exakt gleich breit sind (kein Spalt).
        foreach (var item in data.items)
        {
            if (item == null) continue;
            if (item.type == "door")
            {
                float w = item.maxX - item.minX;
                float d = item.maxY - item.minY;
                bool isH = w >= d;
                int cap = Mathf.RoundToInt(maxDoorWidth / scale);
                if (isH) item.maxX = item.minX + Mathf.Min((int)w, cap);
                else     item.maxY = item.minY + Mathf.Min((int)d, cap);
            }
        }

        foreach (var wall in walls)
        {
            var wallOpenings = FindOverlappingOpenings(wall, openings);
            if (wallOpenings.Count == 0)
                SpawnSegmentIfValid(wall.minX, wall.maxX, wall.minY, wall.maxY, 0, wallHeight);
            else
                SpawnWallWithOpenings(wall, wallOpenings);
        }
        
        var spawnedOpenings = new HashSet<FloorplanItem>();

        foreach (var opening in openings)
        {
            if (spawnedOpenings.Contains(opening)) continue;
    
            if (opening.type == "window") SpawnWindow(opening);
            else if (opening.type == "door") SpawnDoor(opening);
    
            spawnedOpenings.Add(opening);
        }
        
        if (data.rooms != null)
            foreach (var room in data.rooms)
                if (room != null) SpawnRoom(room);
    }
    
    List<FloorplanItem> FindOverlappingOpenings(FloorplanItem wall, List<FloorplanItem> openings)
    {
        var result = new List<FloorplanItem>();
        foreach (var o in openings)
        {
            if (o.minX < wall.maxX && o.maxX > wall.minX &&
                o.minY < wall.maxY && o.maxY > wall.minY)
                result.Add(o);
        }
        return result;
    }
    

    void SpawnWallWithOpenings(FloorplanItem wall, List<FloorplanItem> openings)
    {
        bool isHorizontal = (wall.maxX - wall.minX) > (wall.maxY - wall.minY);

        if (isHorizontal)
        {
            // Alle belegten X-Bereiche sammeln und sortieren
            var cuts = new List<(int min, int max)>();
            foreach (var o in openings)
                cuts.Add((Mathf.Max(o.minX, wall.minX), Mathf.Min(o.maxX, wall.maxX)));
            cuts.Sort((a, b) => a.min.CompareTo(b.min));
            
            int cursor = wall.minX;
            foreach (var cut in cuts)
            {
                SpawnSegmentIfValid(cursor, cut.min, wall.minY, wall.maxY, 0, wallHeight);
                cursor = cut.max;
            }
            SpawnSegmentIfValid(cursor, wall.maxX, wall.minY, wall.maxY, 0, wallHeight);
            
            foreach (var o in openings)
            {
                int oMinX = Mathf.Max(o.minX, wall.minX);
                int oMaxX = Mathf.Min(o.maxX, wall.maxX);
                float topOfOpening = (o.type == "door")
                    ? wallHeight * doorHeightRatio
                    : wallHeight * (windowBottomRatio + windowHeightRatio);

                SpawnSegmentIfValid(oMinX, oMaxX, wall.minY, wall.maxY, topOfOpening, wallHeight);
                if (o.type == "window")
                    SpawnSegmentIfValid(oMinX, oMaxX, wall.minY, wall.maxY, 0, wallHeight * windowBottomRatio);
            }
        }
        else
        {
            var cuts = new List<(int min, int max)>();
            foreach (var o in openings)
                cuts.Add((Mathf.Max(o.minY, wall.minY), Mathf.Min(o.maxY, wall.maxY)));
            cuts.Sort((a, b) => a.min.CompareTo(b.min));

            int cursor = wall.minY;
            foreach (var cut in cuts)
            {
                SpawnSegmentIfValid(wall.minX, wall.maxX, cursor, cut.min, 0, wallHeight);
                cursor = cut.max;
            }
            SpawnSegmentIfValid(wall.minX, wall.maxX, cursor, wall.maxY, 0, wallHeight);

            foreach (var o in openings)
            {
                int oMinY = Mathf.Max(o.minY, wall.minY);
                int oMaxY = Mathf.Min(o.maxY, wall.maxY);
                float topOfOpening = (o.type == "door")
                    ? wallHeight * doorHeightRatio
                    : wallHeight * (windowBottomRatio + windowHeightRatio);

                SpawnSegmentIfValid(wall.minX, wall.maxX, oMinY, oMaxY, topOfOpening, wallHeight);
                if (o.type == "window")
                    SpawnSegmentIfValid(wall.minX, wall.maxX, oMinY, oMaxY, 0, wallHeight * windowBottomRatio);
            }
        }
    }
    

    void SpawnSegmentIfValid(int minX, int maxX, int minY, int maxY,
                             float yBot, float yTop)
    {
        if (maxX <= minX || maxY <= minY || yTop <= yBot) return;

        float w  = maxX - minX;
        float d  = maxY - minY;
        float h  = yTop - yBot;
        float cx = minX + w / 2f;
        float cz = -(minY + d / 2f);
        float cy = yBot + h / 2f;

        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.transform.parent        = this.transform;
        obj.name                    = "wall_segment";
        obj.tag                     = "wall";
        obj.transform.localScale    = new Vector3(w, h, d);
        obj.transform.localPosition = new Vector3(cx, cy, cz);
        obj.GetComponent<Renderer>().material.color = Color.gray;

        var rb = obj.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        var col = obj.GetComponent<BoxCollider>();
        if (col != null)
        {
            col.center  = Vector3.zero;
            col.size    = Vector3.one;
            col.isTrigger = false;
        }
    }

    void SpawnWindow(FloorplanItem item)
    {
        float w  = item.maxX - item.minX;
        float d  = item.maxY - item.minY;
        float cx = item.minX + w / 2f;
        float cz = -(item.minY + d / 2f);

        float winH   = wallHeight * windowHeightRatio;
        float winBot = wallHeight * windowBottomRatio;
        float cy     = winBot + winH / 2f;

        bool isHorizontal = w >= d; // Fensterachse entlang der Wand

        // Gemeinsame Gruppe für Glas + Rahmen
        GameObject group = new GameObject("window_group");
        group.transform.parent        = this.transform;
        group.transform.localPosition = Vector3.zero;

        // --- Glasscheibe ---
        // Versatz senkrecht zur Wand, um Z-Fighting mit der Wandfläche zu vermeiden.
        float frameOffset = 0.01f / scale; // 1cm in Pixeln (Rahmen)
        float glassOffset = 0.02f / scale; // 2cm in Pixeln (Glas, liegt vor dem Rahmen)
        float glassX = cx + (isHorizontal ? 0f : glassOffset);
        float glassZ = cz + (isHorizontal ? -glassOffset : 0f);

        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.transform.parent        = group.transform;
        obj.name                    = "window";
        obj.tag                     = "window";
        obj.transform.localScale    = new Vector3(w, winH, d);
        obj.transform.localPosition = new Vector3(glassX, cy, glassZ);

        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.SetColor("_BaseColor", new Color(0.6f, 0.8f, 1f, 0.15f)); // helleres, durchsichtigeres Blau
        mat.SetFloat("_Metallic", 0.2f);
        mat.SetFloat("_Smoothness", 0.9f);
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.EnableKeyword("_ALPHABLEND_ON");

        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

        obj.GetComponent<Renderer>().material = mat;

        // --- Fensterrahmen ---
        // Y bleibt in Metern (Generator skaliert nur X/Z), X/Z in Pixeln.
        float frameY  = 0.05f;         // 5cm Rahmenstärke in Y
        float framePx = 0.05f / scale; // 5cm Rahmenstärke in X/Z (Pixel)

        var frameMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        frameMat.SetColor("_BaseColor", new Color(0.2f, 0.2f, 0.2f)); // dunkelgrau

        // Gleicher Versatz senkrecht zur Wand wie beim Glas, um Z-Fighting an den Rändern zu vermeiden.
        Vector3 perpOffset = isHorizontal
            ? new Vector3(0f, 0f, -frameOffset)
            : new Vector3(frameOffset, 0f, 0f);

        // Oben / Unten: spannen die volle Fensterbreite, dünn in Y
        SpawnWindowFrameBar(group.transform, frameMat,
            new Vector3(w, frameY, d), new Vector3(cx, cy + winH / 2f, cz), perpOffset);
        SpawnWindowFrameBar(group.transform, frameMat,
            new Vector3(w, frameY, d), new Vector3(cx, cy - winH / 2f, cz), perpOffset);

        // Links / Rechts: dünn entlang der Wandachse, volle Fensterhöhe
        if (isHorizontal)
        {
            SpawnWindowFrameBar(group.transform, frameMat,
                new Vector3(framePx, winH, d), new Vector3(cx - w / 2f, cy, cz), perpOffset);
            SpawnWindowFrameBar(group.transform, frameMat,
                new Vector3(framePx, winH, d), new Vector3(cx + w / 2f, cy, cz), perpOffset);
        }
        else
        {
            SpawnWindowFrameBar(group.transform, frameMat,
                new Vector3(w, winH, framePx), new Vector3(cx, cy, cz - d / 2f), perpOffset);
            SpawnWindowFrameBar(group.transform, frameMat,
                new Vector3(w, winH, framePx), new Vector3(cx, cy, cz + d / 2f), perpOffset);
        }
    }

    void SpawnWindowFrameBar(Transform parent, Material mat, Vector3 localScale, Vector3 localPos, Vector3 perpOffset)
    {
        localPos += perpOffset; // Versatz senkrecht zur Wand gegen Z-Fighting
        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.transform.parent        = parent;
        bar.name                    = "window_frame";
        bar.transform.localScale    = localScale;
        bar.transform.localPosition = localPos;
        bar.GetComponent<Renderer>().material = mat;
    }
    
    void SpawnDoor(FloorplanItem item)
    {
        float w = item.maxX - item.minX;
        float d = item.maxY - item.minY;
        bool isHorizontal = w >= d;

        float doorH = wallHeight * doorHeightRatio;
        // Breite ist bereits in Generate3D auf maxDoorWidth begrenzt (= Wandoeffnung)
        float doorWidth = isHorizontal ? w : d; // Türbreite entlang der Wandachse
        float doorThickness = 0.05f / scale; // 5cm in Pixeln

        // Pivot-Position: immer am "minX/minY"-Ende der Tür, auf Wandmittellinie.
        // Zusätzlich um doorThickness/2 senkrecht zur Wand nach innen versetzt, damit die
        // Türblatt-Kante auf der Scharnierseite bei 90°-Öffnung nicht mit der Wand z-fightet.
        Vector3 pivotPos = isHorizontal
            ? new Vector3(item.minX,                        0, -(item.minY + d / 2f) - doorThickness / 2f)
            : new Vector3(item.minX + w / 2f + doorThickness / 2f, 0, -item.minY);

        // Türblatt-Höhe knapp unter die Öffnungs-Oberkante setzen: Der Sturz (Wandsegment
        // über der Tür) beginnt exakt bei Y = doorH, und der obere Rahmenbalken reicht bis
        // doorH - frameY/2 herunter. Lägen Türblatt-Oberkante und Sturz-Unterkante beide auf
        // Y = doorH, wären sie koplanar -> Z-Fighting, das KEIN X/Z-Versatz beheben kann
        // (die Drehung um die Y-Achse ändert die Y-Koordinate nicht). Daher ein kleiner
        // vertikaler Spalt, der Sturz UND oberen Rahmenbalken frei lässt.
        float topGap   = 0.03f;          // 3cm Luft zur Öffnungs-Oberkante (Y in Metern)
        float panelH   = doorH - topGap; // tatsächliche Türblatt-Höhe

        // Swing-Richtung: Tür hängt vom Pivot weg entlang der Wandachse
        Vector3 panelOffset = isHorizontal
            ? new Vector3(doorWidth / 2f, panelH / 2f, 0)
            : new Vector3(0, panelH / 2f, -doorWidth / 2f);

        Vector3 panelScale = isHorizontal
            ? new Vector3(doorWidth, panelH, doorThickness)
            : new Vector3(doorThickness, panelH, doorWidth);

        // Türblatt aus der Wandmittellinie versetzen (Dickenrichtung), damit es auf der
        // Scharnierseite weder mit dem Rahmenbalken noch mit der Wand-Laibung z-fightet.
        // Nach der 90°-Pivot-Drehung liegt die Türblatt-Dicke in der Versatzrichtung; die
        // Rückseite des Blatts liegt daher bei (Pivot + panelPerp - doorThickness/2).
        // Damit diese Fläche die Laibungsebene (auf Pivot-Höhe) klar verlässt, muss
        // panelPerp > doorThickness/2 sein – plus 2cm Sicherheitsabstand.
        float panelPerp = doorThickness / 2f + 0.02f / scale;
        Vector3 panelPerpOffset = isHorizontal
            ? new Vector3(0f, 0f, panelPerp)
            : new Vector3(panelPerp, 0f, 0f);

        GameObject pivot = new GameObject("Door_Pivot");
        pivot.transform.parent        = this.transform;
        pivot.transform.localPosition = pivotPos;

        float wallThicknessPx = isHorizontal ? d : w;
        GameObject entryPoint = GameObject.CreatePrimitive(PrimitiveType.Cube);
        entryPoint.transform.parent        = this.transform;
        entryPoint.name                    = "door_entrypoint";
        entryPoint.tag                     = "door_entrypoint";
        entryPoint.transform.localScale    = isHorizontal
            ? new Vector3(doorWidth, panelH, wallThicknessPx)
            : new Vector3(wallThicknessPx, panelH, doorWidth);
        entryPoint.transform.localPosition = pivot.transform.localPosition + (panelOffset + panelPerpOffset);
        entryPoint.layer = LayerMask.NameToLayer("MinimapDoorEntrypoint");
        if (entryPoint.layer < 0)
            entryPoint.layer = 31;

        var entryPointMat = new Material(Shader.Find("Standard"));
        entryPointMat.color = Color.red;
        entryPointMat.renderQueue = 2500;
        entryPoint.GetComponent<Renderer>().material = entryPointMat;

        var entryPointCol = entryPoint.GetComponent<Collider>();
        if (entryPointCol != null)
            Destroy(entryPointCol);

        var entryPointRb = entryPoint.GetComponent<Rigidbody>();
        if (entryPointRb != null)
            Destroy(entryPointRb);

        GameObject doorPanel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        doorPanel.transform.parent        = pivot.transform;
        doorPanel.name                    = "door_panel";
        doorPanel.tag                     = "door";
        doorPanel.transform.localScale    = panelScale;
        doorPanel.transform.localPosition = panelOffset + panelPerpOffset;

        var mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.6f, 0.4f, 0.2f);
        mat.SetFloat("_Glossiness", 0.3f); // leicht glänzendes Türblatt
        doorPanel.GetComponent<Renderer>().material = mat;

        var col = doorPanel.GetComponent<Collider>();
        if (col != null)
            Destroy(col);

        var rb = doorPanel.GetComponent<Rigidbody>();
        if (rb != null)
            Destroy(rb);

        // --- Türgriff: kleiner dunkler Würfel am freien (Öffnungs-)Rand auf 0,9 m Höhe ---
        // Kind des Pivots, damit der Griff mit der Tür mitschwingt.
        // Y bleibt in Metern (Generator skaliert nur X/Z), X/Z in Pixeln.
        float handleM      = 0.05f;          // 5cm Würfelkante
        float handlePx     = 0.05f / scale;  // 5cm in Pixeln (X/Z)
        float handleHeight = 0.9f;           // Griffhöhe ab Boden in Metern
        float handleInset  = 0.1f / scale;   // Abstand vom freien Rand (10cm)

        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        handle.transform.parent     = pivot.transform;
        handle.name                 = "door_handle";
        handle.transform.localScale = new Vector3(handlePx, handleM, handlePx);
        handle.transform.localPosition = isHorizontal
            ? new Vector3(doorWidth - handleInset, handleHeight, doorThickness / 2f + handlePx / 2f)
            : new Vector3(doorThickness / 2f + handlePx / 2f, handleHeight, -(doorWidth - handleInset));

        var handleMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        handleMat.SetColor("_BaseColor", new Color(0.2f, 0.2f, 0.2f)); // dunkelgrau
        handle.GetComponent<Renderer>().material = handleMat;

        var handleCol = handle.GetComponent<Collider>();
        if (handleCol != null)
            Destroy(handleCol);

        var handleRb = handle.GetComponent<Rigidbody>();
        if (handleRb != null)
            Destroy(handleRb);

        // --- Türrahmen: 3 dünne dunkelgraue Balken (oben, links, rechts) ---
        // An den Generator gehängt (nicht ans Pivot), damit der Rahmen beim Öffnen stehen bleibt.
        float frameY  = 0.05f;         // 5cm Rahmenstärke in Y (Meter)
        float framePx = 0.05f / scale; // 5cm Rahmenstärke in X/Z (Pixel)

        var frameMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        frameMat.SetColor("_BaseColor", new Color(0.2f, 0.2f, 0.2f)); // dunkelgrau

        // Versatz senkrecht zur Wand gegen Z-Fighting an den Rändern.
        Vector3 perpOffset = isHorizontal
            ? new Vector3(0f, 0f, -0.01f / scale)
            : new Vector3(0.01f / scale, 0f, 0f);

        if (isHorizontal)
        {
            float cx = item.minX + doorWidth / 2f;
            float cz = -(item.minY + d / 2f);
            SpawnDoorFrameBar(frameMat, new Vector3(doorWidth, frameY, d), new Vector3(cx, doorH, cz), perpOffset);                    // oben
            // Scharnierseite (links) ohne Rahmenbalken: Türblatt sitzt dort ohnehin bündig an der Wand.
            SpawnDoorFrameBar(frameMat, new Vector3(framePx, doorH, d),   new Vector3(item.minX + doorWidth, doorH / 2f, cz), perpOffset); // rechts
        }
        else
        {
            float cx = item.minX + w / 2f;
            float z1 = -(item.minY + doorWidth);
            float czc = -(item.minY + doorWidth / 2f);
            SpawnDoorFrameBar(frameMat, new Vector3(w, frameY, doorWidth), new Vector3(cx, doorH, czc), perpOffset);        // oben
            // Scharnierseite (links) ohne Rahmenbalken: Türblatt sitzt dort ohnehin bündig an der Wand.
            SpawnDoorFrameBar(frameMat, new Vector3(w, doorH, framePx),    new Vector3(cx, doorH / 2f, z1), perpOffset);    // rechts
        }

        var controller = pivot.AddComponent<DoorController>();
        pivot.AddComponent<DoorTrigger>();
        pivot.transform.localRotation = isHorizontal
            ? Quaternion.Euler(0, 90, 0)
            : Quaternion.Euler(0, -90, 0);
    }

    void SpawnDoorFrameBar(Material mat, Vector3 localScale, Vector3 localPos, Vector3 perpOffset)
    {
        localPos += perpOffset; // Versatz senkrecht zur Wand gegen Z-Fighting
        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.transform.parent        = this.transform;
        bar.name                    = "door_frame";
        bar.transform.localScale    = localScale;
        bar.transform.localPosition = localPos;
        bar.GetComponent<Renderer>().material = mat;

        var frameCol = bar.GetComponent<Collider>();
        if (frameCol != null)
            Destroy(frameCol);

        var frameRb = bar.GetComponent<Rigidbody>();
        if (frameRb != null)
            Destroy(frameRb);
    }
    

    
    void SpawnRoom(FloorplanRoom room)
    {
        if (string.IsNullOrEmpty(room.room_type) || room.room_type == "outdoor")
            return;

        float w  = room.maxX - room.minX;
        float d  = room.maxY - room.minY;
        float cx = room.minX + w / 2f;
        float cz = -(room.minY + d / 2f);

        // Get Material and Color
        Shader urpLitShader = Shader.Find("Universal Render Pipeline/Lit");
        Material roomMat = new Material(urpLitShader != null ? urpLitShader : Shader.Find("Standard"));
        
        Color c = room.room_type switch
        {
            "kitchen"     => new Color(1f,   0.8f, 0f),
            "living_room" => new Color(0.8f, 0.6f, 0.4f),
            "bedroom"     => new Color(0.7f, 0.7f, 1f),
            "bath"        => new Color(0.4f, 0.8f, 1f),
            _             => new Color(0.9f, 0.9f, 0.9f),
        };
        roomMat.color = c;

        // Floor
        GameObject roomObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roomObj.name = room.room_type + "_floor";
        roomObj.transform.parent        = this.transform;
        roomObj.transform.localPosition = new Vector3(cx, 0.01f, cz);
        roomObj.transform.localScale    = new Vector3(w, 0.02f, d);
        roomObj.tag = "floor";
        roomObj.GetComponent<MeshRenderer>().material = roomMat;

        // Roof
        GameObject roofObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roofObj.name = room.room_type + "_roof";
        roofObj.transform.parent        = this.transform;
        roofObj.transform.localPosition = new Vector3(cx, wallHeight + 0.01f, cz);
        roofObj.transform.localScale    = new Vector3(w, 0.02f, d);
        roofObj.tag = "roof";
        roofObj.GetComponent<MeshRenderer>().material = roomMat;
    }

    // 

    void Update()
    {
        transform.localScale = new Vector3(scale, 1, scale);
    }
}