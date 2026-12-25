using System.Collections.Generic;
using System.IO;
using System.Text;
using cherrydev;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ShopWorkshopSceneBuilder
{
    private const string ShopScenePath = "Assets/Scenes/ShopWorkshopScene.unity";
    private const string PartsConnectingScenePath = "Assets/Scenes/PartsConnecting.unity";
    private const string CharacterControllerPrefabPath = "Assets/Code/Scripts/CharacterController/CharacterController.prefab";
    private const string QuestNpcPrefabPath = "Assets/Prefabs/NPC/QuestClientNPC.prefab";
    private const string TemplateGraphPath = "Assets/DialogNodeBasedSystem/DialogGraphs/ClientQuestTemplate.asset";
    private const string PolishFontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans PL SDF.asset";
    private const string ShopMaterialsFolder = "Assets/Materials/Shop";
    private const string WorkshopMaterialsFolder = "Assets/Materials/Workshop";
    private const string AnimalPartsFolder = "Assets/Scriptable Objects/Animal Parts";
    private const string BestiaryDbPath = "Assets/Scriptable Objects/Bestiary/BestiaryDatabase.asset";
    private const string QuestsFolder = "Assets/Scriptable Objects/Quests";
    private const string OutlineMaskMatPath = "Assets/Materials/Outline/Pickable_OutlineMask.mat";
    private const string OutlineShellMatPath = "Assets/Materials/Outline/Pickable_OutlineShell.mat";

    private const string DuckHeadPartPath = AnimalPartsFolder + "/AP_H Duck.asset";
    private const string GooseWingsPartPath = AnimalPartsFolder + "/AP_W Goose.asset";

    private static readonly Vector3 WorkshopOffset = new(200f, -60f, 200f);

    [MenuItem("Tools/Project Skubany/3. Build ShopWorkshopScene (Full Loop)")]
    public static void MenuBuildShopWorkshopScene()
    {
        Debug.Log(CreateBirdPartsAndBuildShopWorkshopScene());
    }

    public static string CreateBirdPartsAndBuildShopWorkshopScene()
    {
        var sb = new StringBuilder();

        // 1. Create the 2 new bird AnimalPartData assets (leaving all original mascotMakingPrototype assets untouched!)
        var dogHeadPrefabGo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Animal Maker/Animal Parts/AnimalPart Head Dog.prefab");
        var angelWingsPrefabGo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Animal Maker/Animal Parts/AnimalPart Wings Angel.prefab");
        var dogHeadPart = dogHeadPrefabGo != null ? dogHeadPrefabGo.GetComponent<AnimalPart>() : null;
        var angelWingsPart = angelWingsPrefabGo != null ? angelWingsPrefabGo.GetComponent<AnimalPart>() : null;

        if (dogHeadPart == null || angelWingsPart == null)
            return "ERROR: Could not load source AnimalPart prefabs for AP_H Duck / AP_W Goose.";

        CreateOrUpdateAnimalPartData(DuckHeadPartPath, "Head Duck", EPartCategory.Head, dogHeadPart, EAnimalSpecies.Duck, 10);
        CreateOrUpdateAnimalPartData(GooseWingsPartPath, "Wings Goose", EPartCategory.Wings, angelWingsPart, EAnimalSpecies.Goose, 8);
        AssetDatabase.SaveAssets();
        sb.AppendLine("Bird parts ready: Head Duck (Duck: 10), Wings Goose (Goose: 8).");

        // 2. Create brand-new ShopWorkshopScene FIRST (NewScene unloads unused asset handles loaded beforehand!)
        Scene shopScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Load required shared assets AFTER NewScene so every UnityEngine.Object reference stays valid!
        var apDuckHead = AssetDatabase.LoadAssetAtPath<AnimalPartData>(DuckHeadPartPath);
        var apGooseWings = AssetDatabase.LoadAssetAtPath<AnimalPartData>(GooseWingsPartPath);
        var fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PolishFontPath);
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterControllerPrefabPath);
        var questNpcPrefabGo = AssetDatabase.LoadAssetAtPath<GameObject>(QuestNpcPrefabPath);
        var questNpcPrefab = questNpcPrefabGo != null ? questNpcPrefabGo.GetComponent<QuestNpcController>() : null;
        var templateGraph = AssetDatabase.LoadAssetAtPath<DialogNodeGraph>(TemplateGraphPath);
        var bestiaryDb = AssetDatabase.LoadAssetAtPath<BestiaryDatabase>(BestiaryDbPath);
        var outlineMaskMat = AssetDatabase.LoadAssetAtPath<Material>(OutlineMaskMatPath);
        var outlineShellMat = AssetDatabase.LoadAssetAtPath<Material>(OutlineShellMatPath);

        var questBazyliszek = AssetDatabase.LoadAssetAtPath<QuestData>($"{QuestsFolder}/Quest_Bazyliszek.asset");
        var quest1 = AssetDatabase.LoadAssetAtPath<QuestData>($"{QuestsFolder}/Quest_Potwor1.asset");
        var quest2 = AssetDatabase.LoadAssetAtPath<QuestData>($"{QuestsFolder}/Quest_Potwor2.asset");
        var quest3 = AssetDatabase.LoadAssetAtPath<QuestData>($"{QuestsFolder}/Quest_Potwor3.asset");

        if (playerPrefab == null || questNpcPrefab == null || templateGraph == null || bestiaryDb == null ||
            questBazyliszek == null || quest1 == null || quest2 == null || quest3 == null)
        {
            return "ERROR: Missing core prefabs or ScriptableObjects. Ensure Bestiary & Quest assets exist.";
        }

        // Lighting & Global Volume
        var dirLightGo = new GameObject("Directional Light");
        var dirLight = dirLightGo.AddComponent<Light>();
        dirLight.type = LightType.Directional;
        dirLight.intensity = 1.15f;
        dirLight.color = new Color(1.0f, 0.96f, 0.89f, 1f);
        dirLight.shadows = LightShadows.Soft;
        dirLightGo.transform.SetPositionAndRotation(new Vector3(0f, 12f, 0f), Quaternion.Euler(42f, 328f, 0f));

        var volProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/DefaultVolumeProfile.asset");
        if (volProfile != null)
        {
            var volGo = new GameObject("Global Volume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = volProfile;
        }

        // EventSystem
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<InputSystemUIInputModule>();

        int interactableLayer = LayerMask.NameToLayer("Interactable");
        if (interactableLayer < 0) interactableLayer = 6;

        // 3. Build Shop Environment (Yard + Shop Room + Counter Station + Empty Showcase + Bestiary Book + Workshop Door)
        BuildShopEnvironment(
            interactableLayer,
            fontAsset,
            out Transform counterCameraAnchor,
            out BaitShowcase baitShowcase,
            out BestiaryBookInteractable bestiaryBook);

        // 4. Spawn Player (CharacterController) inside Shop behind Counter looking toward Counter & Entrance
        var playerGo = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        playerGo.name = "CharacterController";
        playerGo.transform.position = new Vector3(0.45f, 0.96f, 3.65f);
        playerGo.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        var baitHoldController = playerGo.GetComponent<BaitHoldController>() ?? playerGo.AddComponent<BaitHoldController>();
        var mainCamT = playerGo.transform.Find("Main Camera");
        Camera playerCam = mainCamT != null ? mainCamT.GetComponent<Camera>() : null;
        CinemachineBrain cmBrain = mainCamT != null ? mainCamT.GetComponent<CinemachineBrain>() : null;

        Transform holdAnchor = null;
        if (mainCamT != null)
        {
            holdAnchor = mainCamT.Find("BaitHoldAnchor");
            if (holdAnchor == null)
            {
                var anchorGo = new GameObject("BaitHoldAnchor");
                anchorGo.transform.SetParent(mainCamT, false);
                holdAnchor = anchorGo.transform;
            }
            holdAnchor.localPosition = new Vector3(0.36f, -0.24f, 0.70f);
            holdAnchor.localRotation = Quaternion.identity;
            holdAnchor.localScale = Vector3.one;
        }

        // Add bottom-left HeldBaitHUD on Player Canvas
        var playerCanvasT = playerGo.transform.Find("UI Controllers/Canvas");
        GameObject playerCrosshair = null;
        GameObject playerPromptObj = null;
        GameObject playerHudObj = null;
        TextMeshProUGUI hudTmp = null;

        if (playerCanvasT != null)
        {
            var crossT = playerCanvasT.Find("Image");
            if (crossT != null) playerCrosshair = crossT.gameObject;

            var promptT = playerCanvasT.Find("InteractionPrompt");
            if (promptT != null) playerPromptObj = promptT.gameObject;

            var hudGo = new GameObject("HeldBaitHUD", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            hudGo.transform.SetParent(playerCanvasT, false);
            playerHudObj = hudGo;

            var hudRect = hudGo.GetComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0f, 0f);
            hudRect.anchorMax = new Vector2(0f, 0f);
            hudRect.pivot = new Vector2(0f, 0f);
            hudRect.anchoredPosition = new Vector2(20f, 18f);
            hudRect.sizeDelta = new Vector2(540f, 38f);

            var hudBg = hudGo.GetComponent<Image>();
            hudBg.color = new Color(0.06f, 0.08f, 0.11f, 0.80f);
            hudBg.raycastTarget = false;

            hudTmp = CreateTmp("Text", hudGo.transform, fontAsset,
                "Ręce wolne  |  [E] Interakcja  |  [B] Bestiariusz",
                15f, FontStyles.Normal, new Color(0.92f, 0.94f, 0.97f, 1f), TextAlignmentOptions.MidlineLeft);
            hudTmp.rectTransform.anchorMin = Vector2.zero;
            hudTmp.rectTransform.anchorMax = Vector2.one;
            hudTmp.rectTransform.offsetMin = new Vector2(14f, 4f);
            hudTmp.rectTransform.offsetMax = new Vector2(-14f, -4f);
        }

        {
            var bhSo = new SerializedObject(baitHoldController);
            bhSo.FindProperty("holdAnchor").objectReferenceValue = holdAnchor;
            bhSo.FindProperty("heldBaitHudText").objectReferenceValue = hudTmp;
            bhSo.FindProperty("defaultRespawnDelay").floatValue = 1.5f;
            bhSo.ApplyModifiedPropertiesWithoutUndo();
        }

        var outlineController = playerGo.GetComponent<PickableOutlineController>() ?? playerGo.AddComponent<PickableOutlineController>();
        {
            var ocSo = new SerializedObject(outlineController);
            ocSo.FindProperty("interactionController").objectReferenceValue = playerGo.GetComponent<InteractionController>();
            ocSo.FindProperty("outlineMaskMaterial").objectReferenceValue = outlineMaskMat;
            ocSo.FindProperty("outlineShellMaterial").objectReferenceValue = outlineShellMat;
            ocSo.ApplyModifiedPropertiesWithoutUndo();
        }

        // 5. Build Waypoints & Quest/Bestiary Systems (First client = Bazyliszek!)
        var waypointsRoot = new GameObject("ClientWaypoints");
        var spawnOutside = CreateWaypoint(waypointsRoot.transform, "SpawnOutside", new Vector3(0.0f, 0.02f, -7.2f), Quaternion.Euler(0f, 0f, 0f));
        var doorway = CreateWaypoint(waypointsRoot.transform, "Doorway", new Vector3(0.0f, 0.16f, -1.2f), Quaternion.Euler(0f, 0f, 0f));
        var clientSpot = CreateWaypoint(waypointsRoot.transform, "ClientSpot", new Vector3(0.0f, 0.16f, 0.85f), Quaternion.Euler(0f, 0f, 0f));
        var exitOutside = CreateWaypoint(waypointsRoot.transform, "ExitOutside", new Vector3(0.0f, 0.02f, -7.2f), Quaternion.Euler(0f, 180f, 0f));

        var systemsRoot = new GameObject("ShopSystems");

        var bestiaryManager = systemsRoot.AddComponent<BestiaryManager>();
        {
            var bmSo = new SerializedObject(bestiaryManager);
            bmSo.FindProperty("database").objectReferenceValue = bestiaryDb;
            bmSo.ApplyModifiedPropertiesWithoutUndo();
        }

        var queueManager = systemsRoot.AddComponent<ClientQueueManager>();
        {
            var qmSo = new SerializedObject(queueManager);
            qmSo.FindProperty("npcPrefab").objectReferenceValue = questNpcPrefab;
            qmSo.FindProperty("defaultClientDialogGraph").objectReferenceValue = templateGraph;
            qmSo.FindProperty("baitHoldController").objectReferenceValue = baitHoldController;
            qmSo.FindProperty("loopQueue").boolValue = true;
            qmSo.FindProperty("spawnOutsidePoint").objectReferenceValue = spawnOutside;
            qmSo.FindProperty("doorwayPoint").objectReferenceValue = doorway;
            qmSo.FindProperty("clientSpotPoint").objectReferenceValue = clientSpot;
            qmSo.FindProperty("exitOutsidePoint").objectReferenceValue = exitOutside;
            qmSo.FindProperty("initialSpawnDelay").floatValue = 0.4f;
            qmSo.FindProperty("nextClientDelay").floatValue = 1.5f;

            var listProp = qmSo.FindProperty("questQueue");
            listProp.arraySize = 4;
            listProp.GetArrayElementAtIndex(0).objectReferenceValue = questBazyliszek;
            listProp.GetArrayElementAtIndex(1).objectReferenceValue = quest1;
            listProp.GetArrayElementAtIndex(2).objectReferenceValue = quest2;
            listProp.GetArrayElementAtIndex(3).objectReferenceValue = quest3;
            qmSo.ApplyModifiedPropertiesWithoutUndo();
        }

        // 6. Build BestiaryCanvas (sortingOrder 30 -> ALWAYS on top in FPP, CounterStation, and Workshop!)
        var bestiaryUI = BuildBestiaryCanvas(bestiaryManager, playerGo.GetComponent<CameraController>(), fontAsset);
        if (bestiaryBook != null)
        {
            var bookSo = new SerializedObject(bestiaryBook);
            bookSo.FindProperty("bestiaryUI").objectReferenceValue = bestiaryUI;
            bookSo.ApplyModifiedPropertiesWithoutUndo();
        }

        // 7. Build CounterStationCanvas (Top bar + Bottom SplitDialogueAnswerBar + Edge Snap Cues!)
        BuildCounterStationCanvas(
            fontAsset,
            out GameObject counterStationUiRoot,
            out Button leaveStationBtn,
            out Button stationBestiaryBtn,
            out Button stationTalkBtn,
            out TextMeshProUGUI stationStatusText,
            out SplitDialogueAnswerBar splitAnswerBar,
            out GameObject rightEdgeHint,
            out GameObject leftEdgeHint);

        // 8. Build Workshop Room & Import Working AnimalMaker Rig from PartsConnecting.unity!
        BuildWorkshopBackdrop(WorkshopOffset);
        var workshopController = ImportAndWireAnimalMakerWorkshop(
            shopScene,
            WorkshopOffset,
            fontAsset,
            apDuckHead,
            apGooseWings,
            out string workshopReport);
        sb.AppendLine(workshopReport);

        // 9. Wire ShopModeManager
        var modeManager = systemsRoot.AddComponent<ShopModeManager>();
        {
            var mmSo = new SerializedObject(modeManager);
            mmSo.FindProperty("playerRoot").objectReferenceValue = playerGo;
            mmSo.FindProperty("playerCamera").objectReferenceValue = playerCam;
            mmSo.FindProperty("cinemachineBrain").objectReferenceValue = cmBrain;
            mmSo.FindProperty("cameraController").objectReferenceValue = playerGo.GetComponent<CameraController>();
            mmSo.FindProperty("movementController").objectReferenceValue = playerGo.GetComponent<MovementController>();
            mmSo.FindProperty("playerInputController").objectReferenceValue = playerGo.GetComponent<PlayerInputController>();
            mmSo.FindProperty("interactionController").objectReferenceValue = playerGo.GetComponent<InteractionController>();
            mmSo.FindProperty("playerCrosshairObject").objectReferenceValue = playerCrosshair;
            mmSo.FindProperty("playerInteractionPromptObject").objectReferenceValue = playerPromptObj;
            mmSo.FindProperty("playerHudObject").objectReferenceValue = playerHudObj;

            mmSo.FindProperty("counterCameraAnchor").objectReferenceValue = counterCameraAnchor;
            mmSo.FindProperty("counterStationUiRoot").objectReferenceValue = counterStationUiRoot;
            mmSo.FindProperty("rightEdgeHintObject").objectReferenceValue = rightEdgeHint;
            mmSo.FindProperty("leftEdgeHintObject").objectReferenceValue = leftEdgeHint;
            mmSo.FindProperty("leaveStationButton").objectReferenceValue = leaveStationBtn;
            mmSo.FindProperty("stationBestiaryButton").objectReferenceValue = stationBestiaryBtn;
            mmSo.FindProperty("stationTalkButton").objectReferenceValue = stationTalkBtn;
            mmSo.FindProperty("stationStatusText").objectReferenceValue = stationStatusText;
            mmSo.FindProperty("splitAnswerBar").objectReferenceValue = splitAnswerBar;

            mmSo.FindProperty("workshopController").objectReferenceValue = workshopController;
            mmSo.FindProperty("bestiaryUI").objectReferenceValue = bestiaryUI;
            mmSo.FindProperty("clientQueueManager").objectReferenceValue = queueManager;
            mmSo.ApplyModifiedPropertiesWithoutUndo();
        }

        // Save ShopWorkshopScene & make it Build Scene #0 (preserving GreyboxScene.unity intact!)
        EditorSceneManager.MarkSceneDirty(shopScene);
        EditorSceneManager.SaveScene(shopScene, ShopScenePath);
        EnsureSceneFirstInBuildSettings(ShopScenePath);

        sb.AppendLine($"SUCCESS: Saved '{ShopScenePath}' and set as Build Settings #0 (empty Witryna with {baitShowcase.SlotCount} slots, Bestiary book on counter, Counter Station + split dialogue, Workshop Door -> AnimalMaker).");
        return sb.ToString();
    }

    private static AnimalPartData CreateOrUpdateAnimalPartData(
        string assetPath, string partName, EPartCategory category, AnimalPart partPrefab, EAnimalSpecies species, int points)
    {
        var data = AssetDatabase.LoadAssetAtPath<AnimalPartData>(assetPath);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<AnimalPartData>();
            AssetDatabase.CreateAsset(data, assetPath);
        }

        var so = new SerializedObject(data);
        so.FindProperty("<Name>k__BackingField").stringValue = partName;
        so.FindProperty("<Category>k__BackingField").enumValueIndex = (int)category;
        so.FindProperty("<Part>k__BackingField").objectReferenceValue = partPrefab;

        var arr = so.FindProperty("<SpeciesPoints>k__BackingField.m_array");
        arr.arraySize = 1;
        var el = arr.GetArrayElementAtIndex(0);
        el.FindPropertyRelative("key").enumValueIndex = (int)species;
        el.FindPropertyRelative("value").intValue = points;

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(data);
        return data;
    }

    private static void BuildShopEnvironment(
        int interactableLayer,
        TMP_FontAsset fontAsset,
        out Transform counterCameraAnchor,
        out BaitShowcase baitShowcase,
        out BestiaryBookInteractable bestiaryBook)
    {
        var envRoot = new GameObject("Environment");

        Material groundMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_YardGround.mat", new Color(0.32f, 0.44f, 0.28f, 1f));
        Material pathMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_YardPath.mat", new Color(0.64f, 0.56f, 0.44f, 1f));
        Material floorMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_FloorWood.mat", new Color(0.48f, 0.36f, 0.25f, 1f));
        Material wallMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_WallPlaster.mat", new Color(0.84f, 0.81f, 0.74f, 1f));
        Material roofMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_RoofDark.mat", new Color(0.26f, 0.17f, 0.14f, 1f));
        Material counterMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_CounterWood.mat", new Color(0.36f, 0.24f, 0.16f, 1f));
        Material counterTopMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_CounterTop.mat", new Color(0.52f, 0.37f, 0.24f, 1f));
        Material showcaseWoodMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_ShowcaseWood.mat", new Color(0.30f, 0.22f, 0.17f, 1f));
        Material doorMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_WorkshopDoor.mat", new Color(0.40f, 0.25f, 0.15f, 1f));
        Material brassMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_Brass.mat", new Color(0.85f, 0.68f, 0.28f, 1f));
        Material bookCoverMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_BookCover.mat", new Color(0.45f, 0.13f, 0.14f, 1f));
        Material bookPagesMat = GetOrCreateUrpLitMaterial($"{ShopMaterialsFolder}/Shop_BookPages.mat", new Color(0.92f, 0.87f, 0.75f, 1f));

        // Yard
        var yard = new GameObject("Yard");
        yard.transform.SetParent(envRoot.transform, false);
        CreateBox(yard.transform, "Ground", new Vector3(0f, -0.1f, 0f), new Vector3(44f, 0.2f, 44f), groundMat, true, true);
        CreateBox(yard.transform, "Path", new Vector3(0f, 0.01f, -5.2f), new Vector3(2.2f, 0.02f, 8.0f), pathMat, true, true);

        // Shop Room (X: -3.8..+3.8, Z: -1.2..+5.4, Floor top Y=0.16)
        var shop = new GameObject("ShopRoom");
        shop.transform.SetParent(envRoot.transform, false);
        CreateBox(shop.transform, "Floor", new Vector3(0f, 0.08f, 2.1f), new Vector3(7.8f, 0.16f, 6.8f), floorMat, true, true);
        CreateBox(shop.transform, "BackWall", new Vector3(0f, 1.76f, 5.4f), new Vector3(7.8f, 3.2f, 0.2f), wallMat, true, true);
        CreateBox(shop.transform, "LeftWall", new Vector3(-3.8f, 1.76f, 2.1f), new Vector3(0.2f, 3.2f, 6.6f), wallMat, true, true);
        CreateBox(shop.transform, "RightWall", new Vector3(3.8f, 1.76f, 2.1f), new Vector3(0.2f, 3.2f, 6.6f), wallMat, true, true);
        CreateBox(shop.transform, "FrontWall_Left", new Vector3(-2.4f, 1.76f, -1.2f), new Vector3(2.8f, 3.2f, 0.2f), wallMat, true, true);
        CreateBox(shop.transform, "FrontWall_Right", new Vector3(2.4f, 1.76f, -1.2f), new Vector3(2.8f, 3.2f, 0.2f), wallMat, true, true);
        CreateBox(shop.transform, "FrontWall_Top", new Vector3(0f, 2.98f, -1.2f), new Vector3(2.2f, 0.76f, 0.2f), wallMat, true, true);
        CreateBox(shop.transform, "Roof", new Vector3(0f, 3.46f, 2.1f), new Vector3(8.2f, 0.22f, 7.2f), roofMat, true, true);

        var shopLightGo = new GameObject("ShopInteriorLight");
        shopLightGo.transform.SetParent(shop.transform, false);
        shopLightGo.transform.position = new Vector3(0f, 2.95f, 2.2f);
        var shopLight = shopLightGo.AddComponent<Light>();
        shopLight.type = LightType.Point;
        shopLight.range = 12f;
        shopLight.intensity = 4.2f;
        shopLight.color = new Color(1.0f, 0.92f, 0.78f, 1f);

        // --- STACJA STOLIK / LADA NA WEJŚCIU ---
        var counterStation = new GameObject("ShopCounterStation");
        counterStation.transform.SetParent(shop.transform, false);
        counterStation.transform.position = new Vector3(0f, 0.16f, 1.95f);
        counterStation.layer = interactableLayer;

        CreateBox(counterStation.transform, "CounterBase", new Vector3(0f, 0.44f, 0f), new Vector3(2.4f, 0.88f, 0.72f), counterMat, true, false);
        CreateBox(counterStation.transform, "CounterTop", new Vector3(0f, 0.91f, 0f), new Vector3(2.54f, 0.08f, 0.84f), counterTopMat, true, false);

        var counterCollider = counterStation.AddComponent<BoxCollider>();
        counterCollider.center = new Vector3(0f, 0.50f, 0f);
        counterCollider.size = new Vector3(2.54f, 1.0f, 0.86f);
        counterStation.AddComponent<CounterStationInteractable>();

        // Camera anchor when seated at the counter station (slightly higher, facing client at Z=0.85 across counter Z=1.95!)
        var anchorGo = new GameObject("CounterCameraAnchor");
        anchorGo.transform.SetParent(counterStation.transform, false);
        anchorGo.transform.position = new Vector3(0.0f, 1.72f, 3.16f);
        anchorGo.transform.rotation = Quaternion.Euler(2.5f, 180f, 0f);
        counterCameraAnchor = anchorGo.transform;

        // --- KSIĄŻKA BESTIARIUSZA 3D (na rogu lady obok stacji, widoczna w FPP i w kadrze stacji!) ---
        var bookGo = new GameObject("BestiaryBook3D");
        bookGo.transform.SetParent(counterStation.transform, false);
        bookGo.transform.localPosition = new Vector3(-0.88f, 0.95f, 0.06f);
        bookGo.transform.localRotation = Quaternion.Euler(0f, -22f, 0f);
        bookGo.layer = interactableLayer;

        var bCoverBottom = CreateBox(bookGo.transform, "CoverBottom", new Vector3(0f, 0.01f, 0f), new Vector3(0.28f, 0.018f, 0.36f), bookCoverMat, false, false);
        var bPages = CreateBox(bookGo.transform, "Pages", new Vector3(0.008f, 0.036f, 0f), new Vector3(0.255f, 0.042f, 0.335f), bookPagesMat, false, false);
        var bCoverTop = CreateBox(bookGo.transform, "CoverTop", new Vector3(0f, 0.064f, 0f), new Vector3(0.28f, 0.018f, 0.36f), bookCoverMat, false, false);
        var bSpine = CreateBox(bookGo.transform, "Spine", new Vector3(-0.135f, 0.037f, 0f), new Vector3(0.022f, 0.074f, 0.362f), brassMat, false, false);
        var bClasp = CreateBox(bookGo.transform, "Emblem", new Vector3(0.01f, 0.076f, 0f), new Vector3(0.11f, 0.008f, 0.14f), brassMat, false, false);
        bCoverBottom.layer = interactableLayer;
        bPages.layer = interactableLayer;
        bCoverTop.layer = interactableLayer;
        bSpine.layer = interactableLayer;
        bClasp.layer = interactableLayer;

        var bookLabel = CreateWorldTmp(bookGo.transform, "BookLabel", new Vector3(0f, 0.17f, 0f), Quaternion.Euler(0f, 180f, 0f),
            fontAsset, "Bestiariusz [B]", 0.90f, new Color(0.98f, 0.89f, 0.65f, 1f), new Vector2(1.25f, 0.22f));
        bookLabel.gameObject.layer = 0;

        var bookCol = bookGo.AddComponent<BoxCollider>();
        bookCol.center = new Vector3(0f, 0.05f, 0f);
        bookCol.size = new Vector3(0.36f, 0.14f, 0.44f);
        bestiaryBook = bookGo.AddComponent<BestiaryBookInteractable>();

        // --- WITRYNA NA GOTOWE PRZYNĘTY (PUSTA NA START, 6 SLOTÓW!) ---
        var showcaseGo = new GameObject("BaitShowcase");
        showcaseGo.transform.SetParent(shop.transform, false);
        showcaseGo.transform.position = new Vector3(-3.12f, 0.16f, 2.25f);
        showcaseGo.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        showcaseGo.layer = interactableLayer;

        // Cabinet structure (wide 2.2m, deep 0.66m, tall 2.05m, open shelves facing +Z -> into shop +X!)
        CreateBox(showcaseGo.transform, "BaseCabinet", new Vector3(0f, 0.36f, 0f), new Vector3(2.2f, 0.72f, 0.64f), showcaseWoodMat, true, false);
        CreateBox(showcaseGo.transform, "Shelf_Lower", new Vector3(0f, 0.74f, 0.02f), new Vector3(2.14f, 0.05f, 0.60f), counterTopMat, true, false);
        CreateBox(showcaseGo.transform, "Shelf_Upper", new Vector3(0f, 1.38f, 0.02f), new Vector3(2.14f, 0.05f, 0.60f), counterTopMat, true, false);
        CreateBox(showcaseGo.transform, "TopCrown", new Vector3(0f, 2.04f, 0f), new Vector3(2.26f, 0.08f, 0.68f), showcaseWoodMat, true, false);
        CreateBox(showcaseGo.transform, "BackPanel", new Vector3(0f, 1.36f, -0.30f), new Vector3(2.2f, 1.34f, 0.05f), showcaseWoodMat, true, false);
        CreateBox(showcaseGo.transform, "SidePost_L", new Vector3(-1.07f, 1.36f, 0f), new Vector3(0.06f, 1.34f, 0.64f), showcaseWoodMat, true, false);
        CreateBox(showcaseGo.transform, "SidePost_R", new Vector3(1.07f, 1.36f, 0f), new Vector3(0.06f, 1.34f, 0.64f), showcaseWoodMat, true, false);

        CreateWorldTmp(showcaseGo.transform, "ShowcaseSign", new Vector3(0f, 2.22f, 0.25f), Quaternion.Euler(0f, 180f, 0f),
            fontAsset, "WITRYNA PRZYNĘT", 1.35f, new Color(0.95f, 0.90f, 0.78f, 1f), new Vector2(1.8f, 0.3f));

        // 6 Empty physical shelf slots (3 on lower shelf Y=0.77, 3 on upper shelf Y=1.41)
        var slotTransforms = new List<Transform>();
        float[] slotXs = { -0.68f, 0.0f, 0.68f };
        float[] slotYs = { 0.77f, 1.41f };
        int slotIdx = 1;
        for (int row = 0; row < slotYs.Length; row++)
        {
            for (int col = 0; col < slotXs.Length; col++)
            {
                var slot = new GameObject($"Slot_{slotIdx++}");
                slot.transform.SetParent(showcaseGo.transform, false);
                slot.transform.localPosition = new Vector3(slotXs[col], slotYs[row], 0.06f);
                slot.transform.localRotation = Quaternion.identity;
                slotTransforms.Add(slot.transform);
            }
        }

        // Cabinet interactable collider positioned slightly recessed at back/sides so baits in slots are hit FIRST by SphereCast!
        var showcaseCol = showcaseGo.AddComponent<BoxCollider>();
        showcaseCol.center = new Vector3(0f, 1.10f, -0.14f);
        showcaseCol.size = new Vector3(2.16f, 1.90f, 0.34f);

        baitShowcase = showcaseGo.AddComponent<BaitShowcase>();
        {
            var scSo = new SerializedObject(baitShowcase);
            var sProp = scSo.FindProperty("slots");
            sProp.arraySize = slotTransforms.Count;
            for (int i = 0; i < slotTransforms.Count; i++)
                sProp.GetArrayElementAtIndex(i).objectReferenceValue = slotTransforms[i];
            scSo.ApplyModifiedPropertiesWithoutUndo();
        }

        // --- DRZWI DO WARSZTATU (obok stacji na prawej ścianie) ---
        var doorGo = new GameObject("WorkshopDoor");
        doorGo.transform.SetParent(shop.transform, false);
        doorGo.transform.position = new Vector3(3.66f, 0.16f, 2.15f);
        doorGo.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
        doorGo.layer = interactableLayer;

        CreateBox(doorGo.transform, "DoorFrame_L", new Vector3(-0.62f, 1.15f, 0f), new Vector3(0.10f, 2.30f, 0.16f), showcaseWoodMat, false, false);
        CreateBox(doorGo.transform, "DoorFrame_R", new Vector3(0.62f, 1.15f, 0f), new Vector3(0.10f, 2.30f, 0.16f), showcaseWoodMat, false, false);
        CreateBox(doorGo.transform, "DoorFrame_Top", new Vector3(0f, 2.34f, 0f), new Vector3(1.34f, 0.12f, 0.16f), showcaseWoodMat, false, false);
        CreateBox(doorGo.transform, "DoorLeaf", new Vector3(0f, 1.12f, 0.02f), new Vector3(1.14f, 2.24f, 0.08f), doorMat, true, false);
        CreateBox(doorGo.transform, "DoorHandle", new Vector3(0.42f, 1.02f, 0.09f), new Vector3(0.14f, 0.04f, 0.08f), brassMat, false, false);

        CreateWorldTmp(doorGo.transform, "WorkshopSign", new Vector3(0f, 2.58f, 0.10f), Quaternion.Euler(0f, 180f, 0f),
            fontAsset, "WARSZTAT [E]", 1.4f, new Color(0.96f, 0.85f, 0.58f, 1f), new Vector2(1.5f, 0.32f));

        var doorCol = doorGo.AddComponent<BoxCollider>();
        doorCol.center = new Vector3(0f, 1.15f, 0.06f);
        doorCol.size = new Vector3(1.25f, 2.30f, 0.24f);
        doorGo.AddComponent<WorkshopDoorInteractable>();
    }

    private static void BuildWorkshopBackdrop(Vector3 offset)
    {
        var backdrop = new GameObject("WorkshopRoomBackdrop");
        backdrop.transform.position = offset;

        Material wallMat = GetOrCreateUrpLitMaterial($"{WorkshopMaterialsFolder}/Workshop_WallDark.mat", new Color(0.28f, 0.24f, 0.21f, 1f));
        Material ceilingMat = GetOrCreateUrpLitMaterial($"{WorkshopMaterialsFolder}/Workshop_CeilingDark.mat", new Color(0.20f, 0.17f, 0.15f, 1f));
        Material floorMat = GetOrCreateUrpLitMaterial($"{WorkshopMaterialsFolder}/Workshop_FloorWood.mat", new Color(0.26f, 0.19f, 0.14f, 1f));
        Material benchMat = GetOrCreateUrpLitMaterial($"{WorkshopMaterialsFolder}/Workshop_BenchWood.mat", new Color(0.42f, 0.30f, 0.20f, 1f));

        // Fully enclosed 6-sided studio room (22m x 11m x 22m) far from the shop; camera ZoomMax=9 keeps camera >4.5m inside all walls!
        // Keep Layer 0 (Default) and no colliders so Layer 6 AnimalMaker raycasts never hit room geometry!
        CreateBox(backdrop.transform, "Floor", new Vector3(0f, -3.2f, 0f), new Vector3(22.8f, 0.4f, 22.8f), floorMat, false, true);
        CreateBox(backdrop.transform, "Ceiling", new Vector3(0f, 8.2f, 0f), new Vector3(22.8f, 0.4f, 22.8f), ceilingMat, false, true);
        CreateBox(backdrop.transform, "Wall_Back", new Vector3(0f, 2.5f, 11.2f), new Vector3(22.8f, 11.8f, 0.4f), wallMat, false, true);
        CreateBox(backdrop.transform, "Wall_Front", new Vector3(0f, 2.5f, -11.2f), new Vector3(22.8f, 11.8f, 0.4f), wallMat, false, true);
        CreateBox(backdrop.transform, "Wall_Left", new Vector3(-11.2f, 2.5f, 0f), new Vector3(0.4f, 11.8f, 22.8f), wallMat, false, true);
        CreateBox(backdrop.transform, "Wall_Right", new Vector3(11.2f, 2.5f, 0f), new Vector3(0.4f, 11.8f, 22.8f), wallMat, false, true);

        // Sturdy craftsman workbench directly underneath Root (1.5, 0, 0)
        CreateBox(backdrop.transform, "WorkbenchTop", new Vector3(1.5f, -1.75f, 0f), new Vector3(6.2f, 0.35f, 4.2f), benchMat, false, true);
        CreateBox(backdrop.transform, "WorkbenchLeg_FL", new Vector3(-1.3f, -2.5f, -1.8f), new Vector3(0.3f, 1.3f, 0.3f), floorMat, false, true);
        CreateBox(backdrop.transform, "WorkbenchLeg_FR", new Vector3(4.3f, -2.5f, -1.8f), new Vector3(0.3f, 1.3f, 0.3f), floorMat, false, true);
        CreateBox(backdrop.transform, "WorkbenchLeg_BL", new Vector3(-1.3f, -2.5f, 1.8f), new Vector3(0.3f, 1.3f, 0.3f), floorMat, false, true);
        CreateBox(backdrop.transform, "WorkbenchLeg_BR", new Vector3(4.3f, -2.5f, 1.8f), new Vector3(0.3f, 1.3f, 0.3f), floorMat, false, true);

        // Warm 4-point interior studio lighting inside the sealed box (visible from every orbit/zoom angle!)
        CreateWorkshopPointLight(backdrop.transform, "WorkshopKeyLight", new Vector3(-1.5f, 4.2f, -3.5f), 26f, 22f, new Color(1.0f, 0.94f, 0.84f, 1f));
        CreateWorkshopPointLight(backdrop.transform, "WorkshopFillLight", new Vector3(5.5f, 3.2f, -3.0f), 26f, 14f, new Color(0.86f, 0.92f, 1.0f, 1f));
        CreateWorkshopPointLight(backdrop.transform, "WorkshopRimLight", new Vector3(3.5f, 3.8f, 5.5f), 26f, 15f, new Color(1.0f, 0.88f, 0.72f, 1f));
        CreateWorkshopPointLight(backdrop.transform, "WorkshopCeilingLight", new Vector3(0f, 6.8f, 0f), 30f, 18f, new Color(1.0f, 0.95f, 0.88f, 1f));
    }

    private static void CreateWorkshopPointLight(Transform parent, string name, Vector3 localPos, float range, float intensity, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = range;
        light.intensity = intensity;
        light.color = color;
    }

    private static WorkshopStationController ImportAndWireAnimalMakerWorkshop(
        Scene targetScene,
        Vector3 workshopOffset,
        TMP_FontAsset fontAsset,
        AnimalPartData apDuckHead,
        AnimalPartData apGooseWings,
        out string report)
    {
        var workshopParent = new GameObject("WorkshopStation");
        var rigRoot = new GameObject("WorkshopRig");
        rigRoot.transform.SetParent(workshopParent.transform, false);

        Scene partsScene = EditorSceneManager.OpenScene(PartsConnectingScenePath, OpenSceneMode.Additive);
        if (!partsScene.IsValid())
        {
            report = "ERROR: Could not open PartsConnecting.unity additively.";
            return workshopParent.AddComponent<WorkshopStationController>();
        }

        var namesToMove = new HashSet<string>
        {
            "Communicate Manager",
            "PartPreview",
            "AnimalMakerController",
            "Camera Holder",
            "Root"
        };

        var movedRoots = new List<GameObject>();
        foreach (var root in partsScene.GetRootGameObjects())
        {
            if (!namesToMove.Contains(root.name))
                continue;

            SceneManager.MoveGameObjectToScene(root, targetScene);
            movedRoots.Add(root);
        }

        EditorSceneManager.CloseScene(partsScene, true);

        Camera workshopCam = null;
        AnimalMakerCameraController makerCamCtrl = null;

        foreach (var go in movedRoots)
        {
            go.transform.SetParent(rigRoot.transform, true);

            // Shift spatial 3D objects into the isolated Workshop room
            if (go.name == "Camera Holder" || go.name == "Root" || go.name == "PartPreview")
            {
                go.transform.position += workshopOffset;
            }

            if (go.name == "Camera Holder")
            {
                workshopCam = go.GetComponentInChildren<Camera>(true);
                if (workshopCam != null)
                {
                    workshopCam.tag = "Untagged";
                    workshopCam.enabled = false;
                }
            }

            if (go.name == "AnimalMakerController")
            {
                // Clamp workshop camera zoom strictly inside the enclosed 22x11x22 box!
                makerCamCtrl = go.GetComponent<AnimalMakerCameraController>();
                if (makerCamCtrl != null)
                {
                    var mcSo = new SerializedObject(makerCamCtrl);
                    mcSo.FindProperty("<ZoomMin>k__BackingField").floatValue = 2.5f;
                    mcSo.FindProperty("<ZoomMax>k__BackingField").floatValue = 9.0f;
                    mcSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // Apply Polish font across all cloned AnimalMaker UI texts!
            if (fontAsset != null)
            {
                foreach (var tmp in go.GetComponentsInChildren<TMP_Text>(true))
                {
                    tmp.font = fontAsset;
                    EditorUtility.SetDirty(tmp);
                }
            }
        }

        // Convert imported rig components cleanly onto isolated *Dawid classes (leaving original AnimalMaker files 100% untouched!)
        AnimalMakerDawid animalMaker = ConvertImportedRigToDawid(rigRoot, makerCamCtrl);

        // Add AP_H Duck & AP_W Goose to AnimalMakerDawid's DEBUGpartsToAdd pool so Bazyliszek is 100% craftable!
        if (animalMaker != null)
        {
            var amSo = new SerializedObject(animalMaker);
            var debugPartsProp = amSo.FindProperty("DEBUGpartsToAdd");
            if (debugPartsProp != null)
            {
                var existing = new List<AnimalPartData>();
                for (int i = 0; i < debugPartsProp.arraySize; i++)
                {
                    var obj = debugPartsProp.GetArrayElementAtIndex(i).objectReferenceValue as AnimalPartData;
                    if (obj != null && !existing.Contains(obj))
                        existing.Add(obj);
                }

                if (apDuckHead != null && !existing.Contains(apDuckHead)) existing.Add(apDuckHead);
                if (apGooseWings != null && !existing.Contains(apGooseWings)) existing.Add(apGooseWings);

                debugPartsProp.arraySize = existing.Count;
                for (int i = 0; i < existing.Count; i++)
                    debugPartsProp.GetArrayElementAtIndex(i).objectReferenceValue = existing[i];

                amSo.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // Build clean Workshop Top Action Bar Canvas (sortingOrder 15)
        var barCanvasGo = new GameObject("WorkshopActionBarCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        barCanvasGo.transform.SetParent(workshopParent.transform, false);
        var canvas = barCanvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 15;

        var scaler = barCanvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        var topBar = CreateUiRect("TopActionBar", barCanvasGo.transform);
        topBar.anchorMin = new Vector2(0.5f, 1f);
        topBar.anchorMax = new Vector2(0.5f, 1f);
        topBar.pivot = new Vector2(0.5f, 1f);
        topBar.anchoredPosition = new Vector2(0f, -12f);
        topBar.sizeDelta = new Vector2(980f, 52f);
        var barBg = topBar.gameObject.AddComponent<Image>();
        barBg.color = new Color(0.07f, 0.09f, 0.12f, 0.90f);
        var barOutline = topBar.gameObject.AddComponent<Outline>();
        barOutline.effectColor = new Color(0.28f, 0.34f, 0.42f, 0.8f);
        barOutline.effectDistance = new Vector2(1f, -1f);

        var hlg = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(10, 10, 6, 6);
        hlg.spacing = 10f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        // Base Badge / Change Base Button (shows colored swatch + active filling name!)
        var changeBaseGo = new GameObject("ChangeBaseButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
        changeBaseGo.transform.SetParent(topBar, false);
        var changeBaseLe = changeBaseGo.GetComponent<LayoutElement>();
        changeBaseLe.flexibleWidth = 1.35f;
        var changeBaseImg = changeBaseGo.GetComponent<Image>();
        changeBaseImg.color = new Color(0.15f, 0.19f, 0.25f, 1f);
        var changeBaseOutline = changeBaseGo.AddComponent<Outline>();
        changeBaseOutline.effectColor = new Color(0.84f, 0.70f, 0.38f, 0.55f);
        changeBaseOutline.effectDistance = new Vector2(1f, -1f);
        var changeBaseBtn = changeBaseGo.GetComponent<Button>();
        changeBaseBtn.targetGraphic = changeBaseImg;
        var cbColors = changeBaseBtn.colors;
        cbColors.normalColor = Color.white;
        cbColors.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
        cbColors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        changeBaseBtn.colors = cbColors;

        var swatchRect = CreateUiRect("BaseSwatch", changeBaseGo.transform);
        swatchRect.anchorMin = new Vector2(0f, 0.5f);
        swatchRect.anchorMax = new Vector2(0f, 0.5f);
        swatchRect.pivot = new Vector2(0f, 0.5f);
        swatchRect.anchoredPosition = new Vector2(10f, 0f);
        swatchRect.sizeDelta = new Vector2(22f, 22f);
        var currentBaseSwatch = swatchRect.gameObject.AddComponent<Image>();
        currentBaseSwatch.color = new Color(0.55f, 0.58f, 0.64f, 1f);
        currentBaseSwatch.raycastTarget = false;
        var swOutline = swatchRect.gameObject.AddComponent<Outline>();
        swOutline.effectColor = new Color(1f, 1f, 1f, 0.45f);
        swOutline.effectDistance = new Vector2(1f, -1f);

        var currentBaseLabel = CreateTmp("Label", changeBaseGo.transform, fontAsset, "Wybierz bazę", 16f, FontStyles.Bold, Color.white, TextAlignmentOptions.MidlineLeft);
        currentBaseLabel.rectTransform.anchorMin = Vector2.zero;
        currentBaseLabel.rectTransform.anchorMax = Vector2.one;
        currentBaseLabel.rectTransform.offsetMin = new Vector2(40f, 0f);
        currentBaseLabel.rectTransform.offsetMax = new Vector2(-8f, 0f);

        var finishBtn = CreateActionButton(topBar, "FinishAndTakeButton", fontAsset, "Gotowe - weź przynętę", new Color(0.18f, 0.48f, 0.29f, 1f));
        var bestiaryBtn = CreateActionButton(topBar, "BestiaryButton", fontAsset, "Bestiariusz [B]", new Color(0.42f, 0.34f, 0.16f, 1f));
        var returnBtn = CreateActionButton(topBar, "ReturnToShopButton", fontAsset, "Wróć do sklepu", new Color(0.22f, 0.26f, 0.33f, 1f));

        // Build Bait Base / Filling Selection Modal Canvas (sortingOrder 20 -> above Workshop UI, below Bestiary 30!)
        BuildWorkshopBaseSelectionCanvas(
            workshopParent.transform,
            fontAsset,
            out GameObject baseSelectionOverlayRoot,
            out Transform baseSelectionTopRow,
            out Transform baseSelectionBottomRow,
            out Button baseSelectionBestiaryBtn,
            out Button baseSelectionSecondaryBtn,
            out TextMeshProUGUI baseSelectionSecondaryLabel);

        // Wire WorkshopStationController
        var controller = workshopParent.AddComponent<WorkshopStationController>();
        {
            var wsSo = new SerializedObject(controller);
            wsSo.FindProperty("workshopCamera").objectReferenceValue = workshopCam;
            wsSo.FindProperty("workshopRigRoot").objectReferenceValue = rigRoot;
            wsSo.FindProperty("animalMaker").objectReferenceValue = animalMaker;
            wsSo.FindProperty("workshopActionBarRoot").objectReferenceValue = barCanvasGo;
            wsSo.FindProperty("changeBaseButton").objectReferenceValue = changeBaseBtn;
            wsSo.FindProperty("currentBaseSwatchImage").objectReferenceValue = currentBaseSwatch;
            wsSo.FindProperty("currentBaseLabelText").objectReferenceValue = currentBaseLabel;
            wsSo.FindProperty("finishAndTakeButton").objectReferenceValue = finishBtn;
            wsSo.FindProperty("returnToShopButton").objectReferenceValue = returnBtn;
            wsSo.FindProperty("bestiaryButton").objectReferenceValue = bestiaryBtn;
            wsSo.FindProperty("baseSelectionOverlayRoot").objectReferenceValue = baseSelectionOverlayRoot;
            wsSo.FindProperty("baseSelectionTopRow").objectReferenceValue = baseSelectionTopRow;
            wsSo.FindProperty("baseSelectionBottomRow").objectReferenceValue = baseSelectionBottomRow;
            wsSo.FindProperty("baseSelectionBestiaryButton").objectReferenceValue = baseSelectionBestiaryBtn;
            wsSo.FindProperty("baseSelectionSecondaryButton").objectReferenceValue = baseSelectionSecondaryBtn;
            wsSo.FindProperty("baseSelectionSecondaryLabel").objectReferenceValue = baseSelectionSecondaryLabel;
            wsSo.FindProperty("labelFontAsset").objectReferenceValue = fontAsset;
            wsSo.ApplyModifiedPropertiesWithoutUndo();
        }

        // Keep workshop rig, action bar & base modal inactive at scene start
        rigRoot.SetActive(false);
        barCanvasGo.SetActive(false);
        baseSelectionOverlayRoot.SetActive(false);

        report = $"Imported AnimalMaker rig ({movedRoots.Count} roots) into WorkshopRoom at {workshopOffset}; WorkshopCamera={(workshopCam != null ? workshopCam.name : "NULL")}; AnimalMakerDawid={(animalMaker != null ? "OK" : "NULL")}.";
        return controller;
    }

    private static AnimalMakerDawid ConvertImportedRigToDawid(GameObject rigRoot, AnimalMakerCameraController makerCamCtrl)
    {
        var oldRot = rigRoot.GetComponentInChildren<ObjectRotationController>(true);
        var oldAnimalCtrl = rigRoot.GetComponentInChildren<AnimalController>(true);
        var oldInfoUi = rigRoot.GetComponentInChildren<AnimalInfoUI>(true);
        var oldInfoCtrl = rigRoot.GetComponentInChildren<AnimalInfoController>(true);
        var oldPreview = rigRoot.GetComponentInChildren<PreviewController>(true);
        var oldStateMachine = rigRoot.GetComponentInChildren<MakerStateMachine>(true);
        var oldMakerUi = rigRoot.GetComponentInChildren<MakerUI>(true);
        var oldMaker = rigRoot.GetComponentInChildren<AnimalMaker>(true);
        var oldInput = rigRoot.GetComponentInChildren<AnimalMakerInputController>(true);

        // 1. ObjectRotationController -> ObjectRotationControllerDawid
        ObjectRotationControllerDawid newRot = null;
        if (oldRot != null)
        {
            newRot = oldRot.gameObject.AddComponent<ObjectRotationControllerDawid>();
            var src = new SerializedObject(oldRot);
            var dst = new SerializedObject(newRot);
            dst.FindProperty("objTransform").objectReferenceValue = src.FindProperty("objTransform").objectReferenceValue;
            dst.FindProperty("maxRotationSpeed").floatValue = src.FindProperty("maxRotationSpeed").floatValue;
            dst.FindProperty("rotationDrag").floatValue = src.FindProperty("rotationDrag").floatValue;
            dst.ApplyModifiedPropertiesWithoutUndo();
        }

        // 2. AnimalController -> AnimalControllerDawid
        AnimalControllerDawid newAnimalCtrl = null;
        if (oldAnimalCtrl != null)
        {
            newAnimalCtrl = oldAnimalCtrl.gameObject.AddComponent<AnimalControllerDawid>();
            var src = new SerializedObject(oldAnimalCtrl);
            var dst = new SerializedObject(newAnimalCtrl);
            dst.FindProperty("objectRotationController").objectReferenceValue = newRot;
            dst.FindProperty("rotationSpeed").floatValue = src.FindProperty("rotationSpeed").floatValue;
            dst.ApplyModifiedPropertiesWithoutUndo();
        }

        // 3. AnimalInfoUI -> AnimalInfoUIDawid
        AnimalInfoUIDawid newInfoUi = null;
        if (oldInfoUi != null)
        {
            newInfoUi = oldInfoUi.gameObject.AddComponent<AnimalInfoUIDawid>();
            var src = new SerializedObject(oldInfoUi);
            var dst = new SerializedObject(newInfoUi);
            dst.FindProperty("infoText").objectReferenceValue = src.FindProperty("infoText").objectReferenceValue;
            dst.ApplyModifiedPropertiesWithoutUndo();
        }

        // 4. AnimalInfoController -> AnimalInfoControllerDawid
        AnimalInfoControllerDawid newInfoCtrl = null;
        if (oldInfoCtrl != null)
        {
            newInfoCtrl = oldInfoCtrl.gameObject.AddComponent<AnimalInfoControllerDawid>();
            var src = new SerializedObject(oldInfoCtrl);
            var dst = new SerializedObject(newInfoCtrl);
            dst.FindProperty("uiController").objectReferenceValue = newInfoUi;
            dst.FindProperty("infoMode").enumValueIndex = src.FindProperty("infoMode").enumValueIndex;
            dst.FindProperty("changeInfoModeButton").objectReferenceValue = src.FindProperty("changeInfoModeButton").objectReferenceValue;
            dst.ApplyModifiedPropertiesWithoutUndo();
        }

        // 5. PreviewController -> PreviewControllerDawid
        PreviewControllerDawid newPreview = null;
        if (oldPreview != null)
        {
            newPreview = oldPreview.gameObject.AddComponent<PreviewControllerDawid>();
            var src = new SerializedObject(oldPreview);
            var dst = new SerializedObject(newPreview);
            dst.FindProperty("partPreview").objectReferenceValue = src.FindProperty("partPreview").objectReferenceValue;
            dst.FindProperty("previewMaterial").objectReferenceValue = src.FindProperty("previewMaterial").objectReferenceValue;
            dst.FindProperty("colors.normal").colorValue = src.FindProperty("colors.normal").colorValue;
            dst.FindProperty("colors.wrongPlacement").colorValue = src.FindProperty("colors.wrongPlacement").colorValue;
            dst.FindProperty("refreshRate").floatValue = src.FindProperty("refreshRate").floatValue;
            dst.ApplyModifiedPropertiesWithoutUndo();
        }

        // 6. MakerStateMachine -> MakerStateMachineDawid
        MakerStateMachineDawid newStateMachine = null;
        if (oldStateMachine != null)
        {
            newStateMachine = oldStateMachine.gameObject.AddComponent<MakerStateMachineDawid>();
            var src = new SerializedObject(oldStateMachine);
            var dst = new SerializedObject(newStateMachine);
            dst.FindProperty("stateName").objectReferenceValue = src.FindProperty("stateName").objectReferenceValue;
            dst.ApplyModifiedPropertiesWithoutUndo();
        }

        // 7. MakerUI -> MakerUIDawid
        MakerUIDawid newMakerUi = null;
        if (oldMakerUi != null)
        {
            newMakerUi = oldMakerUi.gameObject.AddComponent<MakerUIDawid>();
            var src = new SerializedObject(oldMakerUi);
            var dst = new SerializedObject(newMakerUi);
            dst.FindProperty("wrongPlacementColor").colorValue = src.FindProperty("wrongPlacementColor").colorValue;
            dst.ApplyModifiedPropertiesWithoutUndo();
        }

        // 8. AnimalMaker -> AnimalMakerDawid
        AnimalMakerDawid newMaker = null;
        if (oldMaker != null)
        {
            newMaker = oldMaker.gameObject.AddComponent<AnimalMakerDawid>();
            var src = new SerializedObject(oldMaker);
            var dst = new SerializedObject(newMaker);
            dst.FindProperty("previewController").objectReferenceValue = newPreview;
            dst.FindProperty("partsBank").objectReferenceValue = src.FindProperty("partsBank").objectReferenceValue;
            dst.FindProperty("filtersController").objectReferenceValue = src.FindProperty("filtersController").objectReferenceValue;
            dst.FindProperty("animalInfoController").objectReferenceValue = newInfoCtrl;
            dst.FindProperty("placementRules").objectReferenceValue = src.FindProperty("placementRules").objectReferenceValue;
            dst.FindProperty("rootParent").objectReferenceValue = src.FindProperty("rootParent").objectReferenceValue;
            dst.FindProperty("uiController").objectReferenceValue = newMakerUi;
            dst.FindProperty("rootPart").objectReferenceValue = src.FindProperty("rootPart").objectReferenceValue;
            dst.FindProperty("stateMachine").objectReferenceValue = newStateMachine;
            dst.FindProperty("partLayer").intValue = src.FindProperty("partLayer").intValue;
            dst.FindProperty("rotationValueModifier").floatValue = src.FindProperty("rotationValueModifier").floatValue;

            var srcParts = src.FindProperty("DEBUGpartsToAdd");
            var dstParts = dst.FindProperty("DEBUGpartsToAdd");
            if (srcParts != null && dstParts != null)
            {
                dstParts.arraySize = srcParts.arraySize;
                for (int i = 0; i < srcParts.arraySize; i++)
                {
                    dstParts.GetArrayElementAtIndex(i).objectReferenceValue = srcParts.GetArrayElementAtIndex(i).objectReferenceValue;
                }
            }

            dst.ApplyModifiedPropertiesWithoutUndo();
        }

        // 9. AnimalMakerInputController -> AnimalMakerInputControllerDawid
        if (oldInput != null)
        {
            var newInput = oldInput.gameObject.AddComponent<AnimalMakerInputControllerDawid>();
            var src = new SerializedObject(oldInput);
            var dst = new SerializedObject(newInput);
            dst.FindProperty("inputActionAsset").objectReferenceValue = src.FindProperty("inputActionAsset").objectReferenceValue;
            dst.FindProperty("mapName").stringValue = src.FindProperty("mapName").stringValue;
            dst.FindProperty("placeObject").stringValue = src.FindProperty("placeObject").stringValue;
            dst.FindProperty("rotateTrigger").stringValue = src.FindProperty("rotateTrigger").stringValue;
            dst.FindProperty("rotateDelta").stringValue = src.FindProperty("rotateDelta").stringValue;
            dst.FindProperty("scroll").stringValue = src.FindProperty("scroll").stringValue;
            dst.FindProperty("modifyRotation").stringValue = src.FindProperty("modifyRotation").stringValue;
            dst.ApplyModifiedPropertiesWithoutUndo();

            if (newMaker != null)
            {
                UnityEventTools.AddPersistentListener(newInput.OnStartAction, newMaker.StartAction);
                UnityEventTools.AddPersistentListener(newInput.OnEndAction, newMaker.EndAction);
                UnityEventTools.AddPersistentListener(newInput.OnRotationModified, newMaker.ModifyRotation);
            }

            if (newAnimalCtrl != null)
            {
                UnityEventTools.AddPersistentListener(newInput.OnRotate, newAnimalCtrl.Rotate);
            }

            if (makerCamCtrl != null)
            {
                UnityEventTools.AddPersistentListener(newInput.OnScroll, makerCamCtrl.Zoom);
            }

            EditorUtility.SetDirty(newInput);
        }

        // 10. Rewire Add / Remove / Move mode buttons from old MakerStateMachine to MakerStateMachineDawid
        if (oldStateMachine != null && newStateMachine != null)
        {
            foreach (var btn in rigRoot.GetComponentsInChildren<Button>(true))
            {
                for (int i = btn.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                {
                    if (btn.onClick.GetPersistentTarget(i) == oldStateMachine)
                    {
                        string methodName = btn.onClick.GetPersistentMethodName(i);
                        UnityEventTools.RemovePersistentListener(btn.onClick, i);

                        if (methodName == nameof(MakerStateMachine.SwitchToAddObject))
                            UnityEventTools.AddPersistentListener(btn.onClick, newStateMachine.SwitchToAddObject);
                        else if (methodName == nameof(MakerStateMachine.SwitchToRemoveObject))
                            UnityEventTools.AddPersistentListener(btn.onClick, newStateMachine.SwitchToRemoveObject);
                        else if (methodName == nameof(MakerStateMachine.SwitchToMoveObject))
                            UnityEventTools.AddPersistentListener(btn.onClick, newStateMachine.SwitchToMoveObject);

                        EditorUtility.SetDirty(btn);
                    }
                }
            }
        }

        // 11. Remove the 9 original components from the cloned Workshop rig
        if (oldInput != null) Object.DestroyImmediate(oldInput);
        if (oldMaker != null) Object.DestroyImmediate(oldMaker);
        if (oldMakerUi != null) Object.DestroyImmediate(oldMakerUi);
        if (oldStateMachine != null) Object.DestroyImmediate(oldStateMachine);
        if (oldPreview != null) Object.DestroyImmediate(oldPreview);
        if (oldInfoCtrl != null) Object.DestroyImmediate(oldInfoCtrl);
        if (oldInfoUi != null) Object.DestroyImmediate(oldInfoUi);
        if (oldAnimalCtrl != null) Object.DestroyImmediate(oldAnimalCtrl);
        if (oldRot != null) Object.DestroyImmediate(oldRot);

        return newMaker;
    }

    private static void BuildWorkshopBaseSelectionCanvas(
        Transform parent,
        TMP_FontAsset fontAsset,
        out GameObject overlayRoot,
        out Transform topRow,
        out Transform bottomRow,
        out Button bestiaryButton,
        out Button secondaryButton,
        out TextMeshProUGUI secondaryLabel)
    {
        var canvasGo = new GameObject("WorkshopBaseSelectionCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(parent, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        overlayRoot = canvasGo;

        // Fullscreen dim backdrop (blocks clicks to AnimalMaker behind it)
        var backdrop = CreateUiRect("Backdrop", canvasGo.transform);
        StretchFull(backdrop);
        var backdropImg = backdrop.gameObject.AddComponent<Image>();
        backdropImg.color = new Color(0.03f, 0.04f, 0.06f, 0.86f);

        // Centered Modal Card
        var modal = CreateUiRect("BaseSelectionModal", backdrop);
        modal.anchorMin = new Vector2(0.5f, 0.5f);
        modal.anchorMax = new Vector2(0.5f, 0.5f);
        modal.pivot = new Vector2(0.5f, 0.5f);
        modal.sizeDelta = new Vector2(1010f, 550f);

        var modalBg = modal.gameObject.AddComponent<Image>();
        modalBg.color = new Color(0.07f, 0.09f, 0.12f, 0.98f);
        var modalOutline = modal.gameObject.AddComponent<Outline>();
        modalOutline.effectColor = new Color(0.84f, 0.70f, 0.38f, 0.65f);
        modalOutline.effectDistance = new Vector2(1.5f, -1.5f);

        var title = CreateTmp("Title", modal, fontAsset, "WYBIERZ BAZĘ (WYPEŁNIENIE) PRZYNĘTY", 26f, FontStyles.Bold,
            new Color(0.96f, 0.90f, 0.74f, 1f), TextAlignmentOptions.Center);
        title.rectTransform.anchorMin = new Vector2(0f, 1f);
        title.rectTransform.anchorMax = new Vector2(1f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.offsetMin = new Vector2(24f, -56f);
        title.rectTransform.offsetMax = new Vector2(-24f, -18f);

        var subtitle = CreateTmp("Subtitle", modal, fontAsset,
            "Zanim zaczniesz składać nową przynętę, wybierz czym wypchasz jej korpus. Baza zmienia kolor tułowia i działanie na potwory.",
            15.5f, FontStyles.Normal, new Color(0.76f, 0.81f, 0.88f, 1f), TextAlignmentOptions.Center);
        subtitle.rectTransform.anchorMin = new Vector2(0f, 1f);
        subtitle.rectTransform.anchorMax = new Vector2(1f, 1f);
        subtitle.rectTransform.pivot = new Vector2(0.5f, 1f);
        subtitle.rectTransform.offsetMin = new Vector2(30f, -88f);
        subtitle.rectTransform.offsetMax = new Vector2(-30f, -58f);

        var divider = CreateUiRect("Divider", modal);
        divider.anchorMin = new Vector2(0f, 1f);
        divider.anchorMax = new Vector2(1f, 1f);
        divider.pivot = new Vector2(0.5f, 1f);
        divider.offsetMin = new Vector2(28f, -98f);
        divider.offsetMax = new Vector2(-28f, -96f);
        var divImg = divider.gameObject.AddComponent<Image>();
        divImg.color = new Color(0.28f, 0.34f, 0.42f, 0.75f);

        // Two Centered Rows (4 cards on top row, 3 centered cards on bottom row)
        var rowsHolder = CreateUiRect("CardRows", modal);
        rowsHolder.anchorMin = new Vector2(0f, 0f);
        rowsHolder.anchorMax = new Vector2(1f, 1f);
        rowsHolder.offsetMin = new Vector2(24f, 84f);
        rowsHolder.offsetMax = new Vector2(-24f, -112f);

        var rowsVlg = rowsHolder.gameObject.AddComponent<VerticalLayoutGroup>();
        rowsVlg.spacing = 18f;
        rowsVlg.childAlignment = TextAnchor.MiddleCenter;
        rowsVlg.childControlWidth = true;
        rowsVlg.childControlHeight = true;
        rowsVlg.childForceExpandWidth = true;
        rowsVlg.childForceExpandHeight = false;

        var topRowRect = CreateUiRect("TopRow", rowsHolder);
        var topRowLe = topRowRect.gameObject.AddComponent<LayoutElement>();
        topRowLe.minHeight = 156f;
        topRowLe.preferredHeight = 156f;
        var topRowHlg = topRowRect.gameObject.AddComponent<HorizontalLayoutGroup>();
        topRowHlg.spacing = 16f;
        topRowHlg.childAlignment = TextAnchor.MiddleCenter;
        topRowHlg.childControlWidth = true;
        topRowHlg.childControlHeight = true;
        topRowHlg.childForceExpandWidth = false;
        topRowHlg.childForceExpandHeight = false;
        topRow = topRowRect;

        var bottomRowRect = CreateUiRect("BottomRow", rowsHolder);
        var bottomRowLe = bottomRowRect.gameObject.AddComponent<LayoutElement>();
        bottomRowLe.minHeight = 156f;
        bottomRowLe.preferredHeight = 156f;
        var bottomRowHlg = bottomRowRect.gameObject.AddComponent<HorizontalLayoutGroup>();
        bottomRowHlg.spacing = 16f;
        bottomRowHlg.childAlignment = TextAnchor.MiddleCenter;
        bottomRowHlg.childControlWidth = true;
        bottomRowHlg.childControlHeight = true;
        bottomRowHlg.childForceExpandWidth = false;
        bottomRowHlg.childForceExpandHeight = false;
        bottomRow = bottomRowRect;

        // Footer Action Row
        var footer = CreateUiRect("FooterRow", modal);
        footer.anchorMin = new Vector2(0.5f, 0f);
        footer.anchorMax = new Vector2(0.5f, 0f);
        footer.pivot = new Vector2(0.5f, 0f);
        footer.anchoredPosition = new Vector2(0f, 20f);
        footer.sizeDelta = new Vector2(460f, 44f);

        var footerHlg = footer.gameObject.AddComponent<HorizontalLayoutGroup>();
        footerHlg.spacing = 14f;
        footerHlg.childAlignment = TextAnchor.MiddleCenter;
        footerHlg.childControlWidth = true;
        footerHlg.childControlHeight = true;
        footerHlg.childForceExpandWidth = true;
        footerHlg.childForceExpandHeight = true;

        bestiaryButton = CreateActionButton(footer, "BaseBestiaryButton", fontAsset, "Bestiariusz [B]", new Color(0.42f, 0.34f, 0.16f, 1f));
        secondaryButton = CreateActionButton(footer, "BaseSecondaryButton", fontAsset, "Wróć do sklepu", new Color(0.22f, 0.26f, 0.33f, 1f));
        secondaryLabel = secondaryButton.GetComponentInChildren<TextMeshProUGUI>(true);
    }

    private static void BuildCounterStationCanvas(
        TMP_FontAsset fontAsset,
        out GameObject uiRoot,
        out Button leaveButton,
        out Button bestiaryButton,
        out Button talkButton,
        out TextMeshProUGUI statusText,
        out SplitDialogueAnswerBar splitAnswerBar,
        out GameObject rightEdgeHint,
        out GameObject leftEdgeHint)
    {
        var canvasGo = new GameObject("CounterStationCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 12;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        var rootRect = CreateUiRect("CounterStationUIRoot", canvasGo.transform);
        StretchFull(rootRect);
        uiRoot = rootRect.gameObject;

        // Top Control Bar (Status + Talk + Bestiary + Leave Station)
        var topBar = CreateUiRect("TopStationBar", rootRect);
        topBar.anchorMin = new Vector2(0f, 1f);
        topBar.anchorMax = new Vector2(1f, 1f);
        topBar.pivot = new Vector2(0.5f, 1f);
        topBar.offsetMin = new Vector2(20f, -66f);
        topBar.offsetMax = new Vector2(-20f, -14f);

        var topBg = topBar.gameObject.AddComponent<Image>();
        topBg.color = new Color(0.07f, 0.09f, 0.12f, 0.88f);
        var topOutline = topBar.gameObject.AddComponent<Outline>();
        topOutline.effectColor = new Color(0.28f, 0.34f, 0.42f, 0.7f);
        topOutline.effectDistance = new Vector2(1f, -1f);

        statusText = CreateTmp("StationStatusText", topBar, fontAsset, "Stacja obsługi klienta", 18f, FontStyles.Normal,
            new Color(0.93f, 0.94f, 0.97f, 1f), TextAlignmentOptions.MidlineLeft);
        statusText.rectTransform.anchorMin = new Vector2(0f, 0f);
        statusText.rectTransform.anchorMax = new Vector2(0.45f, 1f);
        statusText.rectTransform.offsetMin = new Vector2(18f, 0f);
        statusText.rectTransform.offsetMax = Vector2.zero;

        var btnGroup = CreateUiRect("TopButtons", topBar);
        btnGroup.anchorMin = new Vector2(0.46f, 0f);
        btnGroup.anchorMax = new Vector2(1f, 1f);
        btnGroup.offsetMin = new Vector2(0f, 6f);
        btnGroup.offsetMax = new Vector2(-10f, -6f);

        var hlg = btnGroup.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 10f;
        hlg.childAlignment = TextAnchor.MiddleRight;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        talkButton = CreateActionButton(btnGroup, "TalkButton", fontAsset, "Porozmawiaj", new Color(0.22f, 0.44f, 0.34f, 1f));
        bestiaryButton = CreateActionButton(btnGroup, "BestiaryButton", fontAsset, "Bestiariusz [B]", new Color(0.42f, 0.34f, 0.16f, 1f));
        leaveButton = CreateActionButton(btnGroup, "LeaveStationButton", fontAsset, "Odejdź od lady [Q]", new Color(0.26f, 0.24f, 0.30f, 1f));

        // Bottom Split Dialogue Answer Bar (player answers on bottom, NPC speech bubble on top!)
        var answerBarRect = CreateUiRect("SplitDialogueAnswerBar", rootRect);
        answerBarRect.anchorMin = new Vector2(0.5f, 0f);
        answerBarRect.anchorMax = new Vector2(0.5f, 0f);
        answerBarRect.pivot = new Vector2(0.5f, 0f);
        answerBarRect.anchoredPosition = new Vector2(0f, 18f);
        answerBarRect.sizeDelta = new Vector2(880f, 52f);

        var answerBarBg = answerBarRect.gameObject.AddComponent<Image>();
        answerBarBg.color = new Color(0.06f, 0.08f, 0.11f, 0.92f);
        var abOutline = answerBarRect.gameObject.AddComponent<Outline>();
        abOutline.effectColor = new Color(0.84f, 0.70f, 0.38f, 0.60f);
        abOutline.effectDistance = new Vector2(1.5f, -1.5f);

        var barContentFitter = answerBarRect.gameObject.AddComponent<ContentSizeFitter>();
        barContentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var barVlg = answerBarRect.gameObject.AddComponent<VerticalLayoutGroup>();
        barVlg.padding = new RectOffset(14, 14, 12, 12);
        barVlg.spacing = 8f;
        barVlg.childControlWidth = true;
        barVlg.childControlHeight = true;
        barVlg.childForceExpandWidth = true;
        barVlg.childForceExpandHeight = false;

        // Continue row (while NPC speaks)
        var continueRow = CreateUiRect("ContinueRow", answerBarRect);
        var crLe = continueRow.gameObject.AddComponent<LayoutElement>();
        crLe.minHeight = 42f;
        crLe.preferredHeight = 42f;
        var crImg = continueRow.gameObject.AddComponent<Image>();
        crImg.color = new Color(0.16f, 0.20f, 0.27f, 0.95f);
        var continueBtn = continueRow.gameObject.AddComponent<Button>();
        continueBtn.targetGraphic = crImg;
        var continueLabel = CreateTmp("Label", continueRow, fontAsset, "[E / Spacja / Klik] Dalej", 18f, FontStyles.Bold,
            new Color(0.95f, 0.85f, 0.56f, 1f), TextAlignmentOptions.Center);
        StretchFull(continueLabel.rectTransform);

        // Answers list container
        var answersContainer = CreateUiRect("AnswersContainer", answerBarRect);
        var ansVlg = answersContainer.gameObject.AddComponent<VerticalLayoutGroup>();
        ansVlg.spacing = 7f;
        ansVlg.childControlWidth = true;
        ansVlg.childControlHeight = true;
        ansVlg.childForceExpandWidth = true;
        ansVlg.childForceExpandHeight = false;

        splitAnswerBar = canvasGo.AddComponent<SplitDialogueAnswerBar>();
        {
            var sbSo = new SerializedObject(splitAnswerBar);
            sbSo.FindProperty("barRoot").objectReferenceValue = answerBarRect.gameObject;
            sbSo.FindProperty("continueRow").objectReferenceValue = continueRow.gameObject;
            sbSo.FindProperty("continueButton").objectReferenceValue = continueBtn;
            sbSo.FindProperty("continueButtonLabel").objectReferenceValue = continueLabel;
            sbSo.FindProperty("answersContainer").objectReferenceValue = answersContainer;
            sbSo.FindProperty("fontAsset").objectReferenceValue = fontAsset;
            sbSo.ApplyModifiedPropertiesWithoutUndo();
        }

        answerBarRect.gameObject.SetActive(false);

        // Subtle Left/Right Edge Snap Cues (non-raycast so mouse edge detection works right through them!)
        rightEdgeHint = CreateEdgeHint(rootRect, "RightEdgeHint", fontAsset, "Witryna\n>", isRightEdge: true);
        leftEdgeHint = CreateEdgeHint(rootRect, "LeftEdgeHint", fontAsset, "Klient\n<", isRightEdge: false);
        leftEdgeHint.SetActive(false);

        uiRoot.SetActive(false);
    }

    private static GameObject CreateEdgeHint(Transform parent, string name, TMP_FontAsset fontAsset, string text, bool isRightEdge)
    {
        var rect = CreateUiRect(name, parent);
        float xAnchor = isRightEdge ? 1f : 0f;
        rect.anchorMin = new Vector2(xAnchor, 0.5f);
        rect.anchorMax = new Vector2(xAnchor, 0.5f);
        rect.pivot = new Vector2(xAnchor, 0.5f);
        rect.anchoredPosition = new Vector2(isRightEdge ? -12f : 12f, 0f);
        rect.sizeDelta = new Vector2(92f, 76f);

        var bg = rect.gameObject.AddComponent<Image>();
        bg.color = new Color(0.07f, 0.09f, 0.12f, 0.62f);
        bg.raycastTarget = false;

        var outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.92f, 0.78f, 0.44f, 0.45f);
        outline.effectDistance = new Vector2(1f, -1f);

        var label = CreateTmp("Label", rect, fontAsset, text, 16f, FontStyles.Bold,
            new Color(0.95f, 0.86f, 0.60f, 0.92f), TextAlignmentOptions.Center);
        StretchFull(label.rectTransform);
        return rect.gameObject;
    }

    private static BestiaryUI BuildBestiaryCanvas(BestiaryManager bestiaryManager, CameraController cameraController, TMP_FontAsset fontAsset)
    {
        var canvasGo = new GameObject("BestiaryCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        var bestiaryUI = canvasGo.AddComponent<BestiaryUI>();

        var panelRoot = CreateUiRect("PanelRoot", canvasGo.transform);
        StretchFull(panelRoot);
        var backdropImg = panelRoot.gameObject.AddComponent<Image>();
        backdropImg.color = new Color(0.03f, 0.04f, 0.06f, 0.78f);

        var window = CreateUiRect("BestiaryWindow", panelRoot);
        window.anchorMin = new Vector2(0.5f, 0.5f);
        window.anchorMax = new Vector2(0.5f, 0.5f);
        window.pivot = new Vector2(0.5f, 0.5f);
        window.sizeDelta = new Vector2(1040f, 590f);
        var windowBg = window.gameObject.AddComponent<Image>();
        windowBg.color = new Color(0.09f, 0.11f, 0.14f, 0.98f);
        var windowOutline = window.gameObject.AddComponent<Outline>();
        windowOutline.effectColor = new Color(0.28f, 0.34f, 0.42f, 0.85f);
        windowOutline.effectDistance = new Vector2(2f, -2f);

        var header = CreateUiRect("Header", window);
        header.anchorMin = new Vector2(0f, 1f);
        header.anchorMax = new Vector2(1f, 1f);
        header.pivot = new Vector2(0.5f, 1f);
        header.sizeDelta = new Vector2(0f, 64f);
        header.anchoredPosition = Vector2.zero;
        var headerBg = header.gameObject.AddComponent<Image>();
        headerBg.color = new Color(0.07f, 0.08f, 0.11f, 1f);

        var titleText = CreateTmp("HeaderTitle", header, fontAsset, "BESTIARIUSZ", 30f, FontStyles.Bold, new Color(0.95f, 0.90f, 0.78f, 1f), TextAlignmentOptions.MidlineLeft);
        titleText.rectTransform.anchorMin = new Vector2(0f, 0f);
        titleText.rectTransform.anchorMax = new Vector2(0.55f, 1f);
        titleText.rectTransform.offsetMin = new Vector2(28f, 0f);
        titleText.rectTransform.offsetMax = Vector2.zero;

        var hintText = CreateTmp("HeaderHint", header, fontAsset, "[B / ESC] Zamknij", 18f, FontStyles.Normal, new Color(0.68f, 0.74f, 0.82f, 1f), TextAlignmentOptions.MidlineRight);
        hintText.rectTransform.anchorMin = new Vector2(0.50f, 0f);
        hintText.rectTransform.anchorMax = new Vector2(1f, 1f);
        hintText.rectTransform.offsetMin = Vector2.zero;
        hintText.rectTransform.offsetMax = new Vector2(-74f, 0f);

        var closeBtnRect = CreateUiRect("CloseButton", header);
        closeBtnRect.anchorMin = new Vector2(1f, 0.5f);
        closeBtnRect.anchorMax = new Vector2(1f, 0.5f);
        closeBtnRect.pivot = new Vector2(1f, 0.5f);
        closeBtnRect.anchoredPosition = new Vector2(-16f, 0f);
        closeBtnRect.sizeDelta = new Vector2(42f, 42f);
        var closeBtnImg = closeBtnRect.gameObject.AddComponent<Image>();
        closeBtnImg.color = new Color(0.20f, 0.22f, 0.27f, 1f);
        var closeBtn = closeBtnRect.gameObject.AddComponent<Button>();
        closeBtn.targetGraphic = closeBtnImg;
        var closeBtnLabel = CreateTmp("X", closeBtnRect, fontAsset, "X", 22f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
        StretchFull(closeBtnLabel.rectTransform);

        var body = CreateUiRect("Body", window);
        body.anchorMin = Vector2.zero;
        body.anchorMax = Vector2.one;
        body.offsetMin = new Vector2(20f, 20f);
        body.offsetMax = new Vector2(-20f, -80f);

        var leftCol = CreateUiRect("LeftColumn", body);
        leftCol.anchorMin = new Vector2(0f, 0f);
        leftCol.anchorMax = new Vector2(0f, 1f);
        leftCol.pivot = new Vector2(0f, 0.5f);
        leftCol.sizeDelta = new Vector2(280f, 0f);
        leftCol.anchoredPosition = Vector2.zero;
        var leftBg = leftCol.gameObject.AddComponent<Image>();
        leftBg.color = new Color(0.07f, 0.09f, 0.12f, 1f);

        var leftHeader = CreateTmp("LeftHeader", leftCol, fontAsset, "ODBLOKOWANE WPISY", 16f, FontStyles.Bold, new Color(0.64f, 0.71f, 0.80f, 1f), TextAlignmentOptions.MidlineLeft);
        leftHeader.rectTransform.anchorMin = new Vector2(0f, 1f);
        leftHeader.rectTransform.anchorMax = new Vector2(1f, 1f);
        leftHeader.rectTransform.pivot = new Vector2(0.5f, 1f);
        leftHeader.rectTransform.offsetMin = new Vector2(16f, -40f);
        leftHeader.rectTransform.offsetMax = new Vector2(-12f, 0f);

        var listContainer = CreateUiRect("MonsterListContainer", leftCol);
        listContainer.anchorMin = Vector2.zero;
        listContainer.anchorMax = Vector2.one;
        listContainer.offsetMin = new Vector2(12f, 12f);
        listContainer.offsetMax = new Vector2(-12f, -46f);
        var vlg = listContainer.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 10f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var rightCol = CreateUiRect("RightColumn", body);
        rightCol.anchorMin = Vector2.zero;
        rightCol.anchorMax = Vector2.one;
        rightCol.offsetMin = new Vector2(300f, 0f);
        rightCol.offsetMax = Vector2.zero;
        var rightBg = rightCol.gameObject.AddComponent<Image>();
        rightBg.color = new Color(0.11f, 0.13f, 0.17f, 1f);

        var monsterTitle = CreateTmp("MonsterTitle", rightCol, fontAsset, "Bazyliszek", 34f, FontStyles.Bold, new Color(0.96f, 0.91f, 0.78f, 1f), TextAlignmentOptions.TopLeft);
        monsterTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
        monsterTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
        monsterTitle.rectTransform.pivot = new Vector2(0.5f, 1f);
        monsterTitle.rectTransform.offsetMin = new Vector2(26f, -66f);
        monsterTitle.rectTransform.offsetMax = new Vector2(-26f, -18f);

        var thresholdText = CreateTmp("ThresholdText", rightCol, fontAsset, "Próg akceptacji przynęty: >= 70%", 20f, FontStyles.Bold, new Color(0.56f, 0.88f, 0.62f, 1f), TextAlignmentOptions.TopLeft);
        thresholdText.rectTransform.anchorMin = new Vector2(0f, 1f);
        thresholdText.rectTransform.anchorMax = new Vector2(1f, 1f);
        thresholdText.rectTransform.pivot = new Vector2(0.5f, 1f);
        thresholdText.rectTransform.offsetMin = new Vector2(26f, -98f);
        thresholdText.rectTransform.offsetMax = new Vector2(-26f, -68f);

        var descText = CreateTmp("DescriptionText", rightCol, fontAsset, "Opis potwora...", 17f, FontStyles.Normal, new Color(0.88f, 0.91f, 0.95f, 1f), TextAlignmentOptions.TopLeft);
        descText.textWrappingMode = TextWrappingModes.Normal;
        descText.rectTransform.anchorMin = new Vector2(0f, 1f);
        descText.rectTransform.anchorMax = new Vector2(1f, 1f);
        descText.rectTransform.pivot = new Vector2(0.5f, 1f);
        descText.rectTransform.offsetMin = new Vector2(26f, -198f);
        descText.rectTransform.offsetMax = new Vector2(-26f, -98f);

        var divider = CreateUiRect("Divider", rightCol);
        divider.anchorMin = new Vector2(0f, 1f);
        divider.anchorMax = new Vector2(1f, 1f);
        divider.pivot = new Vector2(0.5f, 1f);
        divider.offsetMin = new Vector2(26f, -206f);
        divider.offsetMax = new Vector2(-26f, -204f);
        var divImg = divider.gameObject.AddComponent<Image>();
        divImg.color = new Color(0.28f, 0.34f, 0.42f, 0.7f);

        var reqText = CreateTmp("RequirementsText", rightCol, fontAsset, "Wymagania...", 16.5f, FontStyles.Normal, new Color(0.93f, 0.95f, 0.98f, 1f), TextAlignmentOptions.TopLeft);
        reqText.textWrappingMode = TextWrappingModes.Normal;
        reqText.lineSpacing = 2.5f;
        reqText.rectTransform.anchorMin = new Vector2(0f, 0f);
        reqText.rectTransform.anchorMax = new Vector2(1f, 1f);
        reqText.rectTransform.offsetMin = new Vector2(26f, 14f);
        reqText.rectTransform.offsetMax = new Vector2(-26f, -214f);

        var so = new SerializedObject(bestiaryUI);
        so.FindProperty("bestiaryManager").objectReferenceValue = bestiaryManager;
        so.FindProperty("cameraController").objectReferenceValue = cameraController;
        so.FindProperty("panelRoot").objectReferenceValue = panelRoot.gameObject;
        so.FindProperty("monsterListContainer").objectReferenceValue = listContainer;
        so.FindProperty("closeButton").objectReferenceValue = closeBtn;
        so.FindProperty("monsterTitleText").objectReferenceValue = monsterTitle;
        so.FindProperty("monsterThresholdText").objectReferenceValue = thresholdText;
        so.FindProperty("monsterDescriptionText").objectReferenceValue = descText;
        so.FindProperty("monsterRequirementsText").objectReferenceValue = reqText;
        so.FindProperty("fontAsset").objectReferenceValue = fontAsset;
        so.ApplyModifiedPropertiesWithoutUndo();

        panelRoot.gameObject.SetActive(false);
        return bestiaryUI;
    }

    private static void EnsureSceneFirstInBuildSettings(string scenePath)
    {
        var scenes = new List<EditorBuildSettingsScene>();
        scenes.Add(new EditorBuildSettingsScene(scenePath, true));
        foreach (var existing in EditorBuildSettings.scenes)
        {
            if (existing != null && !string.Equals(existing.path, scenePath, System.StringComparison.OrdinalIgnoreCase))
            {
                scenes.Add(existing);
            }
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static Button CreateActionButton(Transform parent, string name, TMP_FontAsset fontAsset, string text, Color bgColor)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(parent, false);

        var img = go.GetComponent<Image>();
        img.color = bgColor;

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        btn.colors = colors;

        var label = CreateTmp("Label", go.transform, fontAsset, text, 17f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
        StretchFull(label.rectTransform);
        return btn;
    }

    private static GameObject CreateBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat, bool keepCollider, bool isStatic)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.isStatic = isStatic;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        if (!keepCollider)
        {
            var col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
        }
        var rend = go.GetComponent<Renderer>();
        if (rend != null && mat != null) rend.sharedMaterial = mat;
        return go;
    }

    private static TextMeshPro CreateWorldTmp(Transform parent, string name, Vector3 localPos, Quaternion localRot,
        TMP_FontAsset fontAsset, string text, float fontSize, Color color, Vector2 sizeDelta)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;

        var tmp = go.AddComponent<TextMeshPro>();
        if (fontAsset != null) tmp.font = fontAsset;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.rectTransform.sizeDelta = sizeDelta;
        return tmp;
    }

    private static Transform CreateWaypoint(Transform parent, string name, Vector3 pos, Quaternion rot)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(pos, rot);
        return go.transform;
    }

    private static Material GetOrCreateUrpLitMaterial(string assetPath, Color baseColor)
    {
        EnsureFolder(Path.GetDirectoryName(assetPath).Replace("\\", "/"));
        var mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, assetPath);
        }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", baseColor);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static RectTransform CreateUiRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static TextMeshProUGUI CreateTmp(string name, Transform parent, TMP_FontAsset fontAsset, string text, float size, FontStyles style, Color color, TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (fontAsset != null) tmp.font = fontAsset;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
