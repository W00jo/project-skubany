using System.Collections.Generic;
using System.IO;
using System.Text;
using cherrydev;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public static class BestiaryAndQuestsSetup
{
    private const string BestiaryFolder = "Assets/Scriptable Objects/Bestiary";
    private const string BaitsFolder = "Assets/Scriptable Objects/Baits";
    private const string QuestsFolder = "Assets/Scriptable Objects/Quests";
    private const string MaterialsFolder = "Assets/Materials/Greybox";
    private const string BaitMaterialsFolder = "Assets/Materials/Baits";
    private const string OutlineMaterialsFolder = "Assets/Materials/Outline";

    private const string TemplateGraphPath = "Assets/DialogNodeBasedSystem/DialogGraphs/ClientQuestTemplate.asset";
    private const string BazyliszekGraphPath = "Assets/DialogNodeBasedSystem/DialogGraphs/QuestBazyliszekDialogue.asset";
    private const string StickmanPrefabPath = "Assets/Prefabs/NPC/StickmanNPC.prefab";
    private const string QuestNpcPrefabPath = "Assets/Prefabs/NPC/QuestClientNPC.prefab";
    private const string WorldBubblePrefabPath = "Assets/Prefabs/UI/WorldDialogueBubble.prefab";
    private const string CharacterControllerPrefabPath = "Assets/Code/Scripts/CharacterController/CharacterController.prefab";
    private const string GreyboxScenePath = "Assets/Scenes/GreyboxScene.unity";
    private const string SourceTtfPath = "Assets/TextMesh Pro/Fonts/LiberationSans.ttf";
    private const string LegacyFontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    private const string DefaultFontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans PL SDF.asset";
    private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
    private const string OutlineMaskMatPath = "Assets/Materials/Outline/Pickable_OutlineMask.mat";
    private const string OutlineShellMatPath = "Assets/Materials/Outline/Pickable_OutlineShell.mat";

    [MenuItem("Tools/Project Skubany/0. Generate Polish TMP Font & Pickable Outline")]
    public static void MenuGeneratePolishFontAndOutline()
    {
        Debug.Log(CreatePolishFontAndOutlineAssets());
    }

    [MenuItem("Tools/Project Skubany/1. Create Bestiary & Quest Assets")]
    public static void MenuCreateAllAssets()
    {
        Debug.Log(CreateAllAssetsAndVerify());
    }

    [MenuItem("Tools/Project Skubany/2. Setup GreyboxScene")]
    public static void MenuSetupGreyboxScene()
    {
        Debug.Log(SetupGreyboxScene());
    }

    public static string CreateAllAssetsAndVerify()
    {
        EnsureFolder(BestiaryFolder);
        EnsureFolder(BaitsFolder);
        EnsureFolder(QuestsFolder);

        var apRoot = AssetDatabase.LoadAssetAtPath<AnimalPartData>("Assets/Scriptable Objects/Animal Parts/AP_Root 1.asset");
        var apBear = AssetDatabase.LoadAssetAtPath<AnimalPartData>("Assets/Scriptable Objects/Animal Parts/AP_H Bear.asset");
        var apDog = AssetDatabase.LoadAssetAtPath<AnimalPartData>("Assets/Scriptable Objects/Animal Parts/AP_H Dog.asset");
        var apTiger = AssetDatabase.LoadAssetAtPath<AnimalPartData>("Assets/Scriptable Objects/Animal Parts/AP_H Tiger.asset");
        var apLeg = AssetDatabase.LoadAssetAtPath<AnimalPartData>("Assets/Scriptable Objects/Animal Parts/AP_L  1.asset");
        var apTail = AssetDatabase.LoadAssetAtPath<AnimalPartData>("Assets/Scriptable Objects/Animal Parts/AP_T Devil.asset");
        var apWAngel = AssetDatabase.LoadAssetAtPath<AnimalPartData>("Assets/Scriptable Objects/Animal Parts/AP_W Angel.asset");
        var apWDem1 = AssetDatabase.LoadAssetAtPath<AnimalPartData>("Assets/Scriptable Objects/Animal Parts/AP_W Demon 1.asset");
        var apWDem2 = AssetDatabase.LoadAssetAtPath<AnimalPartData>("Assets/Scriptable Objects/Animal Parts/AP_W Demon 2.asset");

        if (apRoot == null || apBear == null || apDog == null || apTiger == null ||
            apLeg == null || apTail == null || apWAngel == null || apWDem1 == null || apWDem2 == null)
        {
            return "ERROR: One or more AnimalPartData assets failed to load.";
        }

        var monster1 = ConfigureMonster(
            $"{BestiaryFolder}/Monster_Potwor1.asset",
            "potwor_1",
            "POTWÓR 1",
            "Testowy potwór leśny. Reaguje najsilniej na zapach psa i niedźwiedzia oraz wyraźny ogon. Nie znosi skrzydeł.",
            70f,
            new[]
            {
                new SpeciesPointRequirement { species = EAnimalSpecies.Dog, minPoints = 12, maxPoints = 16, tolerance = 0f, weight = 2.0f },
                new SpeciesPointRequirement { species = EAnimalSpecies.Bear, minPoints = 8, maxPoints = 12, tolerance = 0f, weight = 2.0f }
            },
            new[]
            {
                new PartCategoryRequirement { category = EPartCategory.Head, mustHave = true, minCount = 1, weight = 1.0f },
                new PartCategoryRequirement { category = EPartCategory.Tail, mustHave = true, minCount = 1, weight = 1.5f },
                new PartCategoryRequirement { category = EPartCategory.Wings, mustHave = false, minCount = 1, weight = 1.0f }
            },
            new[] { EBaitFilling.PoisonedMeat, EBaitFilling.Sulfur },
            new[] { EBaitFilling.Saltpeter, EBaitFilling.Tar, EBaitFilling.Lime },
            new[] { EBaitFilling.Glass, EBaitFilling.MetalStakes },
            4.5f);

        var monster2 = ConfigureMonster(
            $"{BestiaryFolder}/Monster_Potwor2.asset",
            "potwor_2",
            "POTWÓR 2",
            "Testowy potwór drapieżny. Ma chrapkę na silny trop tygrysa i wilka, przynajmniej dwie nogi oraz skrzydła.",
            70f,
            new[]
            {
                new SpeciesPointRequirement { species = EAnimalSpecies.Tiger, minPoints = 10, maxPoints = 16, tolerance = 0f, weight = 2.0f },
                new SpeciesPointRequirement { species = EAnimalSpecies.Wolf, minPoints = 10, maxPoints = 16, tolerance = 0f, weight = 2.0f }
            },
            new[]
            {
                new PartCategoryRequirement { category = EPartCategory.Head, mustHave = true, minCount = 1, weight = 1.0f },
                new PartCategoryRequirement { category = EPartCategory.Leg, mustHave = true, minCount = 2, weight = 1.5f },
                new PartCategoryRequirement { category = EPartCategory.Wings, mustHave = true, minCount = 1, weight = 1.5f }
            },
            new[] { EBaitFilling.Tar, EBaitFilling.Saltpeter },
            new[] { EBaitFilling.Sulfur, EBaitFilling.PoisonedMeat, EBaitFilling.Glass },
            new[] { EBaitFilling.Lime, EBaitFilling.MetalStakes },
            4.5f);

        var monster3 = ConfigureMonster(
            $"{BestiaryFolder}/Monster_Potwor3.asset",
            "potwor_3",
            "POTWÓR 3",
            "Testowy potwór mechaniczny. Pożąda wysokiej zawartości cech robota, domieszki niedźwiedzia, pary skrzydeł i nóg — bez ogona.",
            70f,
            new[]
            {
                new SpeciesPointRequirement { species = EAnimalSpecies.Robot, minPoints = 16, maxPoints = 24, tolerance = 0f, weight = 2.5f },
                new SpeciesPointRequirement { species = EAnimalSpecies.Bear, minPoints = 8, maxPoints = 12, tolerance = 0f, weight = 1.5f }
            },
            new[]
            {
                new PartCategoryRequirement { category = EPartCategory.Wings, mustHave = true, minCount = 2, weight = 1.5f },
                new PartCategoryRequirement { category = EPartCategory.Leg, mustHave = true, minCount = 1, weight = 1.5f },
                new PartCategoryRequirement { category = EPartCategory.Tail, mustHave = false, minCount = 1, weight = 1.0f }
            },
            new[] { EBaitFilling.MetalStakes, EBaitFilling.Lime },
            new[] { EBaitFilling.Sulfur, EBaitFilling.Saltpeter, EBaitFilling.Tar },
            new[] { EBaitFilling.PoisonedMeat, EBaitFilling.Glass },
            4.5f);

        var monsterBazyliszek = ConfigureMonster(
            $"{BestiaryFolder}/Monster_Bazyliszek.asset",
            "bazyliszek",
            "Bazyliszek",
            "Młody gad wykluwający się z czarnego jaja bez żółtka w ciemnych, wilgotnych piwnicach i kurnikach. Zdradza go jednoczesne pianie koguta i syczenie węża oraz przeraźliwe spojrzenie, od którego ofiary „kamienieją”. Poluje na małe gryzonie i ptactwo; źle reaguje na własne odbicie.",
            70f,
            new[]
            {
                new SpeciesPointRequirement { species = EAnimalSpecies.Duck, minPoints = 8, maxPoints = 14, tolerance = 0f, weight = 2.5f },
                new SpeciesPointRequirement { species = EAnimalSpecies.Goose, minPoints = 6, maxPoints = 12, tolerance = 0f, weight = 2.0f }
            },
            new[]
            {
                new PartCategoryRequirement { category = EPartCategory.Wings, mustHave = true, minCount = 1, weight = 1.5f },
                new PartCategoryRequirement { category = EPartCategory.Head, mustHave = true, minCount = 1, weight = 1.0f },
                new PartCategoryRequirement { category = EPartCategory.Leg, mustHave = true, minCount = 1, weight = 1.0f }
            },
            new[] { EBaitFilling.Glass, EBaitFilling.Lime },
            new[] { EBaitFilling.Saltpeter, EBaitFilling.MetalStakes, EBaitFilling.Sulfur },
            new[] { EBaitFilling.Tar, EBaitFilling.PoisonedMeat },
            4.5f);

        var database = LoadOrCreateAsset<BestiaryDatabase>($"{BestiaryFolder}/BestiaryDatabase.asset");
        {
            var so = new SerializedObject(database);
            var prop = so.FindProperty("monsters");
            prop.arraySize = 4;
            prop.GetArrayElementAtIndex(0).objectReferenceValue = monsterBazyliszek;
            prop.GetArrayElementAtIndex(1).objectReferenceValue = monster1;
            prop.GetArrayElementAtIndex(2).objectReferenceValue = monster2;
            prop.GetArrayElementAtIndex(3).objectReferenceValue = monster3;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(database);
        }

        var baitBazyliszek = ConfigureBait(
            $"{BaitsFolder}/Bait_Bazyliszek.asset",
            "bait_bazyliszek",
            "Ptasia Przynęta (Szkło)",
            "Przynęta z cechami ptactwa (Kaczka + Gęś, głowa, nogi, skrzydła) wypchana szkłem — idealna na Bazyliszka.",
            new Color(0.54f, 0.88f, 0.96f, 1f),
            new[] { apRoot, apDog, apLeg, apWAngel },
            new[] { (EAnimalSpecies.Duck, 10), (EAnimalSpecies.Goose, 8) },
            EBaitFilling.Glass);

        var bait1 = ConfigureBait(
            $"{BaitsFolder}/Bait_Potwor1.asset",
            "bait_potwor_1",
            "Pies-Niedźwiedź (Zatrute mięso)",
            "Dopasowana pod POTWÓR 1 (Pies + Niedźwiedź + Ogon, bez skrzydeł, baza: Zatrute mięso).",
            new Color(0.80f, 0.49f, 0.24f, 1f),
            new[] { apRoot, apDog, apBear, apTail },
            null,
            EBaitFilling.PoisonedMeat);

        var bait2 = ConfigureBait(
            $"{BaitsFolder}/Bait_Potwor2.asset",
            "bait_potwor_2",
            "Skrzydlaty Tygrys (Smoła)",
            "Dopasowana pod POTWÓR 2 (Tygrys + Wilk + 2x Noga + Skrzydła, baza: Smoła).",
            new Color(0.22f, 0.70f, 0.56f, 1f),
            new[] { apRoot, apTiger, apLeg, apLeg, apWAngel },
            null,
            EBaitFilling.Tar);

        var bait3 = ConfigureBait(
            $"{BaitsFolder}/Bait_Potwor3.asset",
            "bait_potwor_3",
            "Mecha-Niedźwiedź (Metalowe pale)",
            "Dopasowana pod POTWÓR 3 (Robot + Niedźwiedź + 2x Skrzydła + Noga, bez ogona, baza: Metalowe pale).",
            new Color(0.35f, 0.54f, 0.88f, 1f),
            new[] { apRoot, apBear, apLeg, apWDem1, apWDem2 },
            null,
            EBaitFilling.MetalStakes);

        var baitWeak = ConfigureBait(
            $"{BaitsFolder}/Bait_WeakMixed.asset",
            "bait_weak_mixed",
            "Mieszany Składak (Saletra)",
            "Słaba/mieszana przynęta testowa (~35-45% dopasowania do każdego potwora).",
            new Color(0.62f, 0.58f, 0.65f, 1f),
            new[] { apRoot, apDog, apLeg, apWAngel },
            null,
            EBaitFilling.Saltpeter);

        var graph = BuildTemplateDialogGraph();
        var bazyliszekGraph = BuildBazyliszekDialogGraph();

        ConfigureQuest($"{QuestsFolder}/Quest_Bazyliszek.asset", "quest_bazyliszek", "Roztrzęsiony Gospodarz", monsterBazyliszek, new Color(0.56f, 0.74f, 0.42f, 1f), bazyliszekGraph);
        ConfigureQuest($"{QuestsFolder}/Quest_Potwor1.asset", "quest_potwor_1", "Klient #1", monster1, new Color(0.84f, 0.67f, 0.44f, 1f), null);
        ConfigureQuest($"{QuestsFolder}/Quest_Potwor2.asset", "quest_potwor_2", "Klient #2", monster2, new Color(0.42f, 0.72f, 0.68f, 1f), null);
        ConfigureQuest($"{QuestsFolder}/Quest_Potwor3.asset", "quest_potwor_3", "Klient #3", monster3, new Color(0.76f, 0.48f, 0.48f, 1f), null);

        BuildQuestNpcPrefab(graph);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        var sb = new StringBuilder();
        sb.AppendLine("=== BAIT EVALUATOR 4x5 VERIFICATION MATRIX ===");
        var monsters = new[] { monsterBazyliszek, monster1, monster2, monster3 };
        var baits = new[] { baitBazyliszek, bait1, bait2, bait3, baitWeak };
        foreach (var m in monsters)
        {
            sb.AppendLine($"[{m.MonsterName}] (threshold {m.SuccessThresholdPercent}%):");
            foreach (var b in baits)
            {
                var r = BaitEvaluator.Evaluate(m, b);
                sb.AppendLine($"  - {b.DisplayName,-18} => {r.matchPercentRounded,3}% ({(r.isSuccess ? "PASS" : "FAIL")}) | {r.feedback}");
            }
        }

        return sb.ToString();
    }

    public static string SetupGreyboxScene()
    {
        var scene = EditorSceneManager.OpenScene(GreyboxScenePath, OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            return "ERROR: Could not open GreyboxScene.unity";
        }

        var database = AssetDatabase.LoadAssetAtPath<BestiaryDatabase>($"{BestiaryFolder}/BestiaryDatabase.asset");
        var templateGraph = AssetDatabase.LoadAssetAtPath<DialogNodeGraph>(TemplateGraphPath);
        var questNpcPrefabGo = AssetDatabase.LoadAssetAtPath<GameObject>(QuestNpcPrefabPath);
        var questNpcPrefab = questNpcPrefabGo != null ? questNpcPrefabGo.GetComponent<QuestNpcController>() : null;

        var questBazyliszek = AssetDatabase.LoadAssetAtPath<QuestData>($"{QuestsFolder}/Quest_Bazyliszek.asset");
        var quest1 = AssetDatabase.LoadAssetAtPath<QuestData>($"{QuestsFolder}/Quest_Potwor1.asset");
        var quest2 = AssetDatabase.LoadAssetAtPath<QuestData>($"{QuestsFolder}/Quest_Potwor2.asset");
        var quest3 = AssetDatabase.LoadAssetAtPath<QuestData>($"{QuestsFolder}/Quest_Potwor3.asset");

        var baitBazyliszek = AssetDatabase.LoadAssetAtPath<BaitData>($"{BaitsFolder}/Bait_Bazyliszek.asset");
        var bait1 = AssetDatabase.LoadAssetAtPath<BaitData>($"{BaitsFolder}/Bait_Potwor1.asset");
        var bait2 = AssetDatabase.LoadAssetAtPath<BaitData>($"{BaitsFolder}/Bait_Potwor2.asset");
        var bait3 = AssetDatabase.LoadAssetAtPath<BaitData>($"{BaitsFolder}/Bait_Potwor3.asset");
        var baitWeak = AssetDatabase.LoadAssetAtPath<BaitData>($"{BaitsFolder}/Bait_WeakMixed.asset");
        var fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(DefaultFontPath);

        if (database == null || templateGraph == null || questNpcPrefab == null ||
            questBazyliszek == null || quest1 == null || quest2 == null || quest3 == null ||
            baitBazyliszek == null || bait1 == null || bait2 == null || bait3 == null || baitWeak == null)
        {
            return "ERROR: Required ScriptableObjects or QuestClientNPC prefab missing. Run CreateAllAssetsAndVerify first.";
        }

        // 1. Remove old static StickmanNPC from GreyboxScene (clients now enter dynamically via ClientQueueManager)
        var oldNpc = GameObject.Find("StickmanNPC");
        if (oldNpc != null)
        {
            Object.DestroyImmediate(oldNpc);
        }

        // 2. Configure Player (CharacterController) inside the cottage looking toward ClientSpot & Doorway
        var playerGo = GameObject.Find("CharacterController");
        if (playerGo == null)
        {
            return "ERROR: CharacterController not found in GreyboxScene.";
        }

        playerGo.transform.position = new Vector3(0.35f, 0.96f, 3.35f);
        playerGo.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        var baitHoldController = playerGo.GetComponent<BaitHoldController>();
        if (baitHoldController == null)
        {
            baitHoldController = playerGo.AddComponent<BaitHoldController>();
        }

        // Wire PickableOutlineController on Player
        var outlineMaskMat = AssetDatabase.LoadAssetAtPath<Material>(OutlineMaskMatPath);
        var outlineShellMat = AssetDatabase.LoadAssetAtPath<Material>(OutlineShellMatPath);
        var outlineController = playerGo.GetComponent<PickableOutlineController>();
        if (outlineController == null)
        {
            outlineController = playerGo.AddComponent<PickableOutlineController>();
        }
        {
            var ocSo = new SerializedObject(outlineController);
            ocSo.FindProperty("interactionController").objectReferenceValue = playerGo.GetComponent<InteractionController>();
            ocSo.FindProperty("outlineMaskMaterial").objectReferenceValue = outlineMaskMat;
            ocSo.FindProperty("outlineShellMaterial").objectReferenceValue = outlineShellMat;
            ocSo.ApplyModifiedPropertiesWithoutUndo();
        }

        var mainCameraT = playerGo.transform.Find("Main Camera");
        Transform holdAnchor = null;
        if (mainCameraT != null)
        {
            holdAnchor = mainCameraT.Find("BaitHoldAnchor");
            if (holdAnchor == null)
            {
                var anchorGo = new GameObject("BaitHoldAnchor");
                anchorGo.transform.SetParent(mainCameraT, false);
                holdAnchor = anchorGo.transform;
            }
            holdAnchor.localPosition = new Vector3(0.38f, -0.27f, 0.78f);
            holdAnchor.localRotation = Quaternion.identity;
            holdAnchor.localScale = Vector3.one;
        }

        // Add subtle bottom-left Held Bait HUD on Player's UI Canvas
        var playerCanvasT = playerGo.transform.Find("UI Controllers/Canvas");
        TextMeshProUGUI hudTmp = null;
        if (playerCanvasT != null)
        {
            var oldHud = playerCanvasT.Find("HeldBaitHUD");
            if (oldHud != null)
                Object.DestroyImmediate(oldHud.gameObject);

            var hudGo = new GameObject("HeldBaitHUD", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            hudGo.transform.SetParent(playerCanvasT, false);
            var hudRect = hudGo.GetComponent<RectTransform>();
            hudRect.anchorMin = new Vector2(0f, 0f);
            hudRect.anchorMax = new Vector2(0f, 0f);
            hudRect.pivot = new Vector2(0f, 0f);
            hudRect.anchoredPosition = new Vector2(20f, 18f);
            hudRect.sizeDelta = new Vector2(560f, 38f);

            var hudBg = hudGo.GetComponent<Image>();
            hudBg.color = new Color(0.06f, 0.08f, 0.11f, 0.78f);
            hudBg.raycastTarget = false;

            var textGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(hudGo.transform, false);
            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(14f, 4f);
            textRect.offsetMax = new Vector2(-14f, -4f);

            hudTmp = textGo.GetComponent<TextMeshProUGUI>();
            if (fontAsset != null) hudTmp.font = fontAsset;
            hudTmp.fontSize = 15f;
            hudTmp.color = new Color(0.92f, 0.94f, 0.97f, 1f);
            hudTmp.alignment = TextAlignmentOptions.MidlineLeft;
            hudTmp.text = "Ręce wolne  |  [E] Podnieś przynętę / Porozmawiaj  |  [B] Bestiariusz";
            hudTmp.raycastTarget = false;
        }

        {
            var bhSo = new SerializedObject(baitHoldController);
            bhSo.FindProperty("holdAnchor").objectReferenceValue = holdAnchor;
            bhSo.FindProperty("heldBaitHudText").objectReferenceValue = hudTmp;
            bhSo.FindProperty("defaultRespawnDelay").floatValue = 1.5f;
            bhSo.ApplyModifiedPropertiesWithoutUndo();
        }

        // 3. Build ClientWaypoints
        DestroyRootIfExists("ClientWaypoints");
        var waypointsRoot = new GameObject("ClientWaypoints");
        var spawnOutside = CreateWaypoint(waypointsRoot.transform, "SpawnOutside", new Vector3(0.0f, 0.02f, -7.2f), Quaternion.Euler(0f, 0f, 0f));
        var doorway = CreateWaypoint(waypointsRoot.transform, "Doorway", new Vector3(0.0f, 0.16f, -1.0f), Quaternion.Euler(0f, 0f, 0f));
        var clientSpot = CreateWaypoint(waypointsRoot.transform, "ClientSpot", new Vector3(0.0f, 0.16f, 1.35f), Quaternion.Euler(0f, 0f, 0f));
        var exitOutside = CreateWaypoint(waypointsRoot.transform, "ExitOutside", new Vector3(0.0f, 0.02f, -7.2f), Quaternion.Euler(0f, 180f, 0f));

        // 4. Build Systems (BestiaryManager + ClientQueueManager)
        DestroyRootIfExists("QuestAndBestiarySystems");
        var systemsRoot = new GameObject("QuestAndBestiarySystems");

        var bestiaryManager = systemsRoot.AddComponent<BestiaryManager>();
        {
            var bmSo = new SerializedObject(bestiaryManager);
            bmSo.FindProperty("database").objectReferenceValue = database;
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

        // 5. Build TestBaitStation (Workbench + 5 Test Baits inside Cottage along LeftWall)
        DestroyRootIfExists("TestBaitStation");
        BuildTestBaitStation(new[] { baitBazyliszek, bait1, bait2, bait3, baitWeak }, fontAsset);

        // 6. Build BestiaryCanvas (Two-Column Bestiary UI toggled by 'B', closed by 'Esc')
        DestroyRootIfExists("BestiaryCanvas");
        var cameraController = playerGo.GetComponent<CameraController>();
        BuildBestiaryCanvas(bestiaryManager, cameraController, fontAsset);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        return "SUCCESS: GreyboxScene wired cleanly (Player, BaitHoldController, ClientWaypoints, ClientQueueManager, BestiaryManager, TestBaitStation with 4 baits, BestiaryCanvas).";
    }

    private static void BuildTestBaitStation(BaitData[] baits, TMP_FontAsset fontAsset)
    {
        var stationRoot = new GameObject("TestBaitStation");
        int interactableLayer = LayerMask.NameToLayer("Interactable");
        if (interactableLayer < 0) interactableLayer = 6;

        // Workbench material
        Material woodMat = GetOrCreateUrpLitMaterial($"{MaterialsFolder}/Greybox_Workbench.mat", new Color(0.42f, 0.30f, 0.20f, 1f));

        // Table positioned along LeftWall (X = -2.15, Z = 2.25), floor top is Y = 0.16, table top at Y = 0.96
        var tableRoot = new GameObject("BaitWorkbench");
        tableRoot.transform.SetParent(stationRoot.transform, false);
        tableRoot.transform.position = new Vector3(-2.15f, 0.16f, 2.25f);

        CreateStyledCube(tableRoot.transform, "TableTop", new Vector3(0f, 0.76f, 0f), new Vector3(0.88f, 0.08f, 3.65f), woodMat, true);
        CreateStyledCube(tableRoot.transform, "Leg_FL", new Vector3(-0.36f, 0.36f, -1.68f), new Vector3(0.08f, 0.72f, 0.08f), woodMat, true);
        CreateStyledCube(tableRoot.transform, "Leg_FR", new Vector3(0.36f, 0.36f, -1.68f), new Vector3(0.08f, 0.72f, 0.08f), woodMat, true);
        CreateStyledCube(tableRoot.transform, "Leg_BL", new Vector3(-0.36f, 0.36f, 1.68f), new Vector3(0.08f, 0.72f, 0.08f), woodMat, true);
        CreateStyledCube(tableRoot.transform, "Leg_BR", new Vector3(0.36f, 0.36f, 1.68f), new Vector3(0.08f, 0.72f, 0.08f), woodMat, true);

        float[] zPositions = { 0.85f, 1.55f, 2.25f, 2.95f, 3.65f };
        for (int i = 0; i < baits.Length && i < zPositions.Length; i++)
        {
            var data = baits[i];
            var baitGo = new GameObject($"TestBait_{i + 1}_{data.BaitId}");
            baitGo.transform.SetParent(stationRoot.transform, false);
            baitGo.transform.position = new Vector3(-2.08f, 0.96f, zPositions[i]);
            baitGo.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            baitGo.layer = interactableLayer;

            var collider = baitGo.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.22f, 0f);
            collider.size = new Vector3(0.42f, 0.44f, 0.42f);

            var interactable = baitGo.AddComponent<TestBaitInteractable>();

            // Create clean color-coded 3D mascot figurine reflecting the bait's actual EPartCategory parts!
            Material bodyMat = GetOrCreateUrpLitMaterial($"{BaitMaterialsFolder}/Bait_{data.BaitId}.mat", data.AccentColor);
            Material accentMat = GetOrCreateUrpLitMaterial($"{BaitMaterialsFolder}/Bait_{data.BaitId}_Accent.mat", Color.Lerp(data.AccentColor, Color.white, 0.35f));

            var visual = new GameObject("Visual");
            visual.transform.SetParent(baitGo.transform, false);
            visual.layer = interactableLayer;

            var cats = data.GetPartCategoryCounts();

            // Base pedestal / torso (Body)
            var torso = CreateStyledPrimitive(visual.transform, "Body", PrimitiveType.Capsule, new Vector3(0f, 0.16f, 0f), new Vector3(0.18f, 0.14f, 0.22f), bodyMat, false);
            torso.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            torso.layer = interactableLayer;

            // Head(s)
            int heads = cats.TryGetValue(EPartCategory.Head, out int hc) ? hc : 0;
            if (heads >= 1)
            {
                var head = CreateStyledPrimitive(visual.transform, "Head_1", PrimitiveType.Sphere, new Vector3(heads > 1 ? -0.055f : 0f, 0.25f, 0.13f), new Vector3(0.13f, 0.13f, 0.13f), accentMat, false);
                head.layer = interactableLayer;
            }
            if (heads >= 2)
            {
                var head2 = CreateStyledPrimitive(visual.transform, "Head_2", PrimitiveType.Sphere, new Vector3(0.055f, 0.25f, 0.13f), new Vector3(0.12f, 0.12f, 0.12f), bodyMat, false);
                head2.layer = interactableLayer;
            }

            // Legs
            int legs = cats.TryGetValue(EPartCategory.Leg, out int lc) ? lc : 0;
            if (legs >= 1)
            {
                var l1 = CreateStyledPrimitive(visual.transform, "Leg_1", PrimitiveType.Cylinder, new Vector3(-0.07f, 0.06f, 0.06f), new Vector3(0.045f, 0.06f, 0.045f), accentMat, false);
                var l2 = CreateStyledPrimitive(visual.transform, "Leg_2", PrimitiveType.Cylinder, new Vector3(0.07f, 0.06f, 0.06f), new Vector3(0.045f, 0.06f, 0.045f), accentMat, false);
                l1.layer = interactableLayer;
                l2.layer = interactableLayer;
            }
            if (legs >= 2)
            {
                var l3 = CreateStyledPrimitive(visual.transform, "Leg_3", PrimitiveType.Cylinder, new Vector3(-0.07f, 0.06f, -0.08f), new Vector3(0.045f, 0.06f, 0.045f), accentMat, false);
                var l4 = CreateStyledPrimitive(visual.transform, "Leg_4", PrimitiveType.Cylinder, new Vector3(0.07f, 0.06f, -0.08f), new Vector3(0.045f, 0.06f, 0.045f), accentMat, false);
                l3.layer = interactableLayer;
                l4.layer = interactableLayer;
            }

            // Tail
            if (cats.TryGetValue(EPartCategory.Tail, out int tc) && tc > 0)
            {
                var tail = CreateStyledPrimitive(visual.transform, "Tail", PrimitiveType.Cylinder, new Vector3(0f, 0.20f, -0.18f), new Vector3(0.04f, 0.12f, 0.04f), accentMat, false);
                tail.transform.localRotation = Quaternion.Euler(-48f, 0f, 0f);
                tail.layer = interactableLayer;
            }

            // Wings
            int wings = cats.TryGetValue(EPartCategory.Wings, out int wc) ? wc : 0;
            if (wings >= 1)
            {
                var wL = CreateStyledCube(visual.transform, "Wing_L1", new Vector3(-0.16f, 0.23f, -0.01f), new Vector3(0.22f, 0.025f, 0.11f), accentMat, false);
                wL.transform.localRotation = Quaternion.Euler(0f, 0f, -24f);
                wL.layer = interactableLayer;

                var wR = CreateStyledCube(visual.transform, "Wing_R1", new Vector3(0.16f, 0.23f, -0.01f), new Vector3(0.22f, 0.025f, 0.11f), accentMat, false);
                wR.transform.localRotation = Quaternion.Euler(0f, 0f, 24f);
                wR.layer = interactableLayer;
            }
            if (wings >= 2)
            {
                var wL2 = CreateStyledCube(visual.transform, "Wing_L2", new Vector3(-0.15f, 0.29f, -0.06f), new Vector3(0.19f, 0.022f, 0.09f), bodyMat, false);
                wL2.transform.localRotation = Quaternion.Euler(0f, 0f, -38f);
                wL2.layer = interactableLayer;

                var wR2 = CreateStyledCube(visual.transform, "Wing_R2", new Vector3(0.15f, 0.29f, -0.06f), new Vector3(0.19f, 0.022f, 0.09f), bodyMat, false);
                wR2.transform.localRotation = Quaternion.Euler(0f, 0f, 38f);
                wR2.layer = interactableLayer;
            }

            // Crisp World-Space TMP Label facing into the room (+X -> local +Z after 90deg Y rotation)
            var labelGo = new GameObject("WorldLabel");
            labelGo.transform.SetParent(baitGo.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 0.48f, 0f);
            labelGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            var tmp = labelGo.AddComponent<TextMeshPro>();
            if (fontAsset != null) tmp.font = fontAsset;
            tmp.text = data.DisplayName;
            tmp.fontSize = 1.15f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.rectTransform.sizeDelta = new Vector2(0.70f, 0.22f);

            var so = new SerializedObject(interactable);
            so.FindProperty("baitData").objectReferenceValue = data;
            so.FindProperty("heldLocalPositionOffset").vector3Value = new Vector3(0f, -0.10f, 0f);
            so.FindProperty("heldLocalEulerAngles").vector3Value = new Vector3(0f, 145f, 0f);
            so.FindProperty("heldLocalScaleMultiplier").floatValue = 0.56f;
            so.FindProperty("worldLabel").objectReferenceValue = tmp;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void BuildBestiaryCanvas(BestiaryManager bestiaryManager, CameraController cameraController, TMP_FontAsset fontAsset)
    {
        var canvasGo = new GameObject("BestiaryCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        var bestiaryUI = canvasGo.AddComponent<BestiaryUI>();

        // Fullscreen dim backdrop (PanelRoot)
        var panelRoot = CreateUiRect("PanelRoot", canvasGo.transform);
        StretchFull(panelRoot);
        var backdropImg = panelRoot.gameObject.AddComponent<Image>();
        backdropImg.color = new Color(0.03f, 0.04f, 0.06f, 0.76f);

        // Main Centered Window (1040 x 590 on 1280x720 ref -> crisp at every viewport size)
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

        // Header Bar (height 64)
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

        // Close [X] Button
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

        // Body Area below header
        var body = CreateUiRect("Body", window);
        body.anchorMin = Vector2.zero;
        body.anchorMax = Vector2.one;
        body.offsetMin = new Vector2(20f, 20f);
        body.offsetMax = new Vector2(-20f, -80f);

        // Left Column (width 280)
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
        leftHeader.rectTransform.sizeDelta = new Vector2(0f, 40f);
        leftHeader.rectTransform.anchoredPosition = Vector2.zero;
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

        // Right Column (Details)
        var rightCol = CreateUiRect("RightColumn", body);
        rightCol.anchorMin = Vector2.zero;
        rightCol.anchorMax = Vector2.one;
        rightCol.offsetMin = new Vector2(300f, 0f);
        rightCol.offsetMax = Vector2.zero;
        var rightBg = rightCol.gameObject.AddComponent<Image>();
        rightBg.color = new Color(0.11f, 0.13f, 0.17f, 1f);

        var monsterTitle = CreateTmp("MonsterTitle", rightCol, fontAsset, "POTWÓR 1", 34f, FontStyles.Bold, new Color(0.96f, 0.91f, 0.78f, 1f), TextAlignmentOptions.TopLeft);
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

        // Thin Divider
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

        // Wire BestiaryUI SerializedFields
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
    }

    private static DialogNodeGraph BuildTemplateDialogGraph()
    {
        if (AssetDatabase.LoadAssetAtPath<DialogNodeGraph>(TemplateGraphPath) != null)
        {
            AssetDatabase.DeleteAsset(TemplateGraphPath);
        }

        var graph = ScriptableObject.CreateInstance<DialogNodeGraph>();
        AssetDatabase.CreateAsset(graph, TemplateGraphPath);

        T AddNode<T>(string nodeName, Rect rect) where T : Node
        {
            var n = ScriptableObject.CreateInstance<T>();
            n.Initialise(rect, nodeName, graph);
            graph.nodesList.Add(n);
            AssetDatabase.AddObjectToAsset(n, graph);
            return n;
        }

        var nGreeting = AddNode<SentenceNode>("Sentence_Greeting", new Rect(40, 220, 300, 180));
        nGreeting.SetCharacterName("{NPC_NAME}");
        nGreeting.SetSentenceText("Dzień dobry! Mam zlecenie na: {MONSTER_NAME}.\nPotrzebuję dobrze dobranej przynęty (min. {THRESHOLD}% dopasowania).");

        var nAnswers = AddNode<AnswerNode>("Answer_ClientActions", new Rect(400, 220, 240, 220));
        nAnswers.answers = new List<AnswerData>
        {
            new AnswerData
            {
                answer = "Oddaj trzymaną przynętę ({HELD_BAIT})",
                showOnCondition = true,
                conditionName = QuestNpcController.ConditionHasBait,
                conditionValue = 1,
                comparisonType = ComparisonType.Equal
            },
            new AnswerData
            {
                answer = "Odeślij klienta",
                showOnCondition = false,
                conditionName = string.Empty,
                conditionValue = 0,
                comparisonType = ComparisonType.Equal
            },
            new AnswerData
            {
                answer = "Jeszcze moment (Anuluj)",
                showOnCondition = false,
                conditionName = string.Empty,
                conditionValue = 0,
                comparisonType = ComparisonType.Equal
            }
        };
        nAnswers.CalculateAmountOfAnswers();

        var nTriggerEval = AddNode<TriggerNode>("Trigger_EvaluateBait", new Rect(720, 100, 260, 130));
        ConfigureSingleTrigger(nTriggerEval, QuestNpcController.TriggerEvaluateBait);

        var nChoiceEval = AddNode<ChoiceNode>("Choice_EvalSuccess", new Rect(1040, 100, 220, 130));
        {
            var so = new SerializedObject(nChoiceEval);
            so.FindProperty("amountOfConditions").intValue = 1;
            so.ApplyModifiedPropertiesWithoutUndo();
            nChoiceEval.conditionNames[0] = QuestNpcController.ConditionEvalSuccess;
            nChoiceEval.conditionValues[0] = "1";
        }

        var nSuccess = AddNode<SentenceNode>("Sentence_Success", new Rect(1340, 40, 300, 180));
        nSuccess.SetCharacterName("{NPC_NAME}");
        nSuccess.SetSentenceText("Świetna robota! Dopasowanie: {MATCH_PERCENT}%.\nTa przynęta nada się idealnie na {MONSTER_NAME}. Dzięki i do zobaczenia!");

        var nTriggerComplete = AddNode<TriggerNode>("Trigger_CompleteQuest", new Rect(1700, 40, 260, 130));
        ConfigureSingleTrigger(nTriggerComplete, QuestNpcController.TriggerCompleteQuest);

        var nFailure = AddNode<SentenceNode>("Sentence_Failure", new Rect(1340, 260, 300, 200));
        nFailure.SetCharacterName("{NPC_NAME}");
        nFailure.SetSentenceText("Niestety, tylko {MATCH_PERCENT}% dopasowania (wymagane {THRESHOLD}%).\nUwagi: {FEEDBACK}.\nZaczekam tutaj - przynieś proszę inną przynętę.");

        var nDismissed = AddNode<SentenceNode>("Sentence_Dismissed", new Rect(720, 380, 300, 170));
        nDismissed.SetCharacterName("{NPC_NAME}");
        nDismissed.SetSentenceText("Rozumiem, może innym razem. Do widzenia!");

        var nTriggerDismiss = AddNode<TriggerNode>("Trigger_DismissClient", new Rect(1080, 380, 260, 130));
        ConfigureSingleTrigger(nTriggerDismiss, QuestNpcController.TriggerDismissClient);

        nGreeting.ChildNodes = new List<Node> { nAnswers };
        nAnswers.ChildNodes = new List<Node> { nTriggerEval, nDismissed };
        nTriggerEval.ChildNodes = new List<Node> { nChoiceEval };
        nChoiceEval.positiveResultChildNode = nSuccess;
        nChoiceEval.negativeResultChildNode = nFailure;
        nChoiceEval.SaveNode();
        nSuccess.ChildNodes = new List<Node> { nTriggerComplete };
        nTriggerComplete.ChildNodes = new List<Node>();
        nFailure.ChildNodes = new List<Node>();
        nDismissed.ChildNodes = new List<Node> { nTriggerDismiss };
        nTriggerDismiss.ChildNodes = new List<Node>();

        EditorUtility.SetDirty(graph);
        foreach (var node in graph.nodesList)
        {
            EditorUtility.SetDirty(node);
        }

        return graph;
    }

    private static DialogNodeGraph BuildBazyliszekDialogGraph()
    {
        const string heardIntroCondition = "Quest_Bazyliszek_HeardIntro";

        if (AssetDatabase.LoadAssetAtPath<DialogNodeGraph>(BazyliszekGraphPath) != null)
        {
            AssetDatabase.DeleteAsset(BazyliszekGraphPath);
        }

        var graph = ScriptableObject.CreateInstance<DialogNodeGraph>();
        AssetDatabase.CreateAsset(graph, BazyliszekGraphPath);

        T AddNode<T>(string nodeName, Rect rect) where T : Node
        {
            var n = ScriptableObject.CreateInstance<T>();
            n.Initialise(rect, nodeName, graph);
            graph.nodesList.Add(n);
            AssetDatabase.AddObjectToAsset(n, graph);
            return n;
        }

        // Entry router: first visit plays full story intro; return visits go straight to hub
        var nEntryChoice = AddNode<ChoiceNode>("Choice_HeardIntro", new Rect(40, 260, 220, 130));
        ConfigureSingleChoice(nEntryChoice, heardIntroCondition, "1");

        // --- First Visit Intro ---
        var nIntro1 = AddNode<SentenceNode>("Sentence_Intro_Krawczyk", new Rect(320, 60, 300, 180));
        nIntro1.SetCharacterName("{NPC_NAME}");
        nIntro1.SetSentenceText("Panie krawczyku! Ratuj pan, na miłość boską!\nSąsiad rzucił urok na mój kurnik - mówię panu, czysta czarna magia!");

        var nIntroAns = AddNode<AnswerNode>("Answer_Intro_Reaction", new Rect(660, 60, 240, 160));
        nIntroAns.answers = new List<AnswerData>
        {
            new AnswerData { answer = "Jestem szewcem, nie krawczykiem. Co się stało?" },
            new AnswerData { answer = "Zostaw uroki sąsiada. Opowiedz, co widziałeś." }
        };
        nIntroAns.CalculateAmountOfAnswers();

        var nIntro2 = AddNode<SentenceNode>("Sentence_Intro_Egg", new Rect(940, 60, 300, 190));
        nIntro2.SetCharacterName("{NPC_NAME}");
        nIntro2.SetSentenceText("Szewc, krawczyk - jeden czort, byle pan pomógł!\nJedna z moich kur zniosła czarne jajo bez żółtka... i to w ciemnej, wilgotnej piwnicy!");

        var nIntro3 = AddNode<SentenceNode>("Sentence_Intro_Scream", new Rect(1280, 60, 300, 210));
        nIntro3.SetCharacterName("{NPC_NAME}");
        nIntro3.SetSentenceText("Wczoraj wieczorem coś tam jakby zapiało i zasyczało jednocześnie, po czym spojrzało na mnie tak przeraźliwie, żem aż skamieniał!\nNie czułem się tak przerażony nawet po spotkaniu teściowej!");

        var nSetHeardIntro = AddNode<SetNode>("Set_HeardIntro", new Rect(1620, 60, 220, 120));
        ConfigureSingleSet(nSetHeardIntro, heardIntroCondition, 1);

        // --- Return Visit Greeting ---
        var nReturnGreeting = AddNode<SentenceNode>("Sentence_Return", new Rect(320, 420, 300, 180));
        nReturnGreeting.SetCharacterName("{NPC_NAME}");
        nReturnGreeting.SetSentenceText("Panie szewcu... krawczyku! Masz już jakąś przynętę na to licho z piwnicy?\nJeśli chcesz, mogę powtórzyć, co widziałem.");

        // --- Main Hub Answers ---
        var nMainHub = AddNode<AnswerNode>("Answer_MainHub", new Rect(940, 360, 260, 250));
        nMainHub.answers = new List<AnswerData>
        {
            new AnswerData
            {
                answer = "Oddaj przynętę ({HELD_BAIT})",
                showOnCondition = true,
                conditionName = QuestNpcController.ConditionHasBait,
                conditionValue = 1,
                comparisonType = ComparisonType.Equal
            },
            new AnswerData
            {
                answer = "Dopytaj o poszlaki (zignoruj uroki sąsiada)"
            },
            new AnswerData
            {
                answer = "Odeślij gospodarza"
            },
            new AnswerData
            {
                answer = "Sprawdzę Bestiariusz [B] i wrócę (Anuluj)"
            }
        };
        nMainHub.CalculateAmountOfAnswers();

        // --- Deduction Sub-menu ---
        var nDeductionAnswers = AddNode<AnswerNode>("Answer_Deduction", new Rect(1280, 560, 260, 220));
        nDeductionAnswers.answers = new List<AnswerData>
        {
            new AnswerData { answer = "Gdzie dokładnie było to czarne jajo?" },
            new AnswerData { answer = "Jakie dźwięki wydawało to stworzenie?" },
            new AnswerData { answer = "Co się stało, gdy na ciebie spojrzało?" },
            new AnswerData { answer = "Wróć do decyzji" }
        };
        nDeductionAnswers.CalculateAmountOfAnswers();

        var nClueCellar = AddNode<SentenceNode>("Sentence_Clue_Cellar", new Rect(1620, 440, 300, 180));
        nClueCellar.SetCharacterName("{NPC_NAME}");
        nClueCellar.SetSentenceText("W samej głębi piwnicy pod kurnikiem - ciemno tam i wilgotno jak w studni.\nKura zniosła tam czarne jajo całkiem bez żółtka!");

        var nClueSound = AddNode<SentenceNode>("Sentence_Clue_Sound", new Rect(1620, 640, 300, 180));
        nClueSound.SetCharacterName("{NPC_NAME}");
        nClueSound.SetSentenceText("To było nieludzkie! Zapiało jak kogut i zasyczało jak gad w tej samej chwili!\nAż mnie ciarki przeszły!");

        var nClueGaze = AddNode<SentenceNode>("Sentence_Clue_Gaze", new Rect(1620, 840, 300, 190));
        nClueGaze.SetCharacterName("{NPC_NAME}");
        nClueGaze.SetSentenceText("Spojrzało tak przeraźliwie, żem dosłownie skamieniał - gorzej niż przy teściowej!\nA w piwnicy zniknęły myszy i dwa młode kurczaki.");

        // --- Bait Evaluation Branch ---
        var nTriggerEval = AddNode<TriggerNode>("Trigger_EvaluateBait", new Rect(1280, 260, 250, 130));
        ConfigureSingleTrigger(nTriggerEval, QuestNpcController.TriggerEvaluateBait);

        var nChoiceEval = AddNode<ChoiceNode>("Choice_EvalSuccess", new Rect(1580, 260, 220, 130));
        ConfigureSingleChoice(nChoiceEval, QuestNpcController.ConditionEvalSuccess, "1");

        var nSuccess = AddNode<SentenceNode>("Sentence_Success", new Rect(1860, 140, 300, 190));
        nSuccess.SetCharacterName("{NPC_NAME}");
        nSuccess.SetSentenceText("Bóg zapłać, panie krawczyku! Dopasowanie: {MATCH_PERCENT}%!\nTaka przynęta na pewno wywabi tę gadzinę z piwnicy. Kurnik uratowany - bywaj zdrów!");

        var nResetOnSuccess = AddNode<SetNode>("Set_ResetIntro_Success", new Rect(2200, 140, 220, 120));
        ConfigureSingleSet(nResetOnSuccess, heardIntroCondition, 0);

        var nTriggerComplete = AddNode<TriggerNode>("Trigger_CompleteQuest", new Rect(2460, 140, 250, 130));
        ConfigureSingleTrigger(nTriggerComplete, QuestNpcController.TriggerCompleteQuest);

        var nFailure = AddNode<SentenceNode>("Sentence_Failure", new Rect(1860, 340, 300, 200));
        nFailure.SetCharacterName("{NPC_NAME}");
        nFailure.SetSentenceText("Hmm... tylko {MATCH_PERCENT}% dopasowania (wymagane {THRESHOLD}%).\nUwagi: {FEEDBACK}.\nTo chyba nie na to licho... Sprawdź w Bestiariuszu [B], ja zaczekam!");

        // --- Dismiss Branch ---
        var nDismissed = AddNode<SentenceNode>("Sentence_Dismissed", new Rect(1280, 880, 300, 170));
        nDismissed.SetCharacterName("{NPC_NAME}");
        nDismissed.SetSentenceText("Trudno... to chyba teściową do tej piwnicy ześlę, może licho samo ucieknie. Bywaj!");

        var nResetOnDismiss = AddNode<SetNode>("Set_ResetIntro_Dismiss", new Rect(1620, 1060, 220, 120));
        ConfigureSingleSet(nResetOnDismiss, heardIntroCondition, 0);

        var nTriggerDismiss = AddNode<TriggerNode>("Trigger_DismissClient", new Rect(1880, 1060, 250, 130));
        ConfigureSingleTrigger(nTriggerDismiss, QuestNpcController.TriggerDismissClient);

        // Wire graph connections
        nEntryChoice.positiveResultChildNode = nReturnGreeting;
        nEntryChoice.negativeResultChildNode = nIntro1;
        nEntryChoice.SaveNode();

        nIntro1.ChildNodes = new List<Node> { nIntroAns };
        nIntroAns.ChildNodes = new List<Node> { nIntro2, nIntro2 };
        nIntro2.ChildNodes = new List<Node> { nIntro3 };
        nIntro3.ChildNodes = new List<Node> { nSetHeardIntro };
        nSetHeardIntro.ChildNodes = new List<Node> { nMainHub };

        nReturnGreeting.ChildNodes = new List<Node> { nMainHub };

        nMainHub.ChildNodes = new List<Node> { nTriggerEval, nDeductionAnswers, nDismissed };
        nDeductionAnswers.ChildNodes = new List<Node> { nClueCellar, nClueSound, nClueGaze, nMainHub };
        nClueCellar.ChildNodes = new List<Node> { nMainHub };
        nClueSound.ChildNodes = new List<Node> { nMainHub };
        nClueGaze.ChildNodes = new List<Node> { nMainHub };

        nTriggerEval.ChildNodes = new List<Node> { nChoiceEval };
        nChoiceEval.positiveResultChildNode = nSuccess;
        nChoiceEval.negativeResultChildNode = nFailure;
        nChoiceEval.SaveNode();

        nSuccess.ChildNodes = new List<Node> { nResetOnSuccess };
        nResetOnSuccess.ChildNodes = new List<Node> { nTriggerComplete };
        nTriggerComplete.ChildNodes = new List<Node>();
        nFailure.ChildNodes = new List<Node>();

        nDismissed.ChildNodes = new List<Node> { nResetOnDismiss };
        nResetOnDismiss.ChildNodes = new List<Node> { nTriggerDismiss };
        nTriggerDismiss.ChildNodes = new List<Node>();

        EditorUtility.SetDirty(graph);
        foreach (var node in graph.nodesList)
        {
            EditorUtility.SetDirty(node);
        }

        return graph;
    }

    private static void ConfigureSingleChoice(ChoiceNode node, string conditionName, string requiredValue)
    {
        var so = new SerializedObject(node);
        so.FindProperty("amountOfConditions").intValue = 1;
        so.ApplyModifiedPropertiesWithoutUndo();
        node.conditionNames[0] = conditionName;
        node.conditionValues[0] = requiredValue;
    }

    private static void ConfigureSingleSet(SetNode node, string conditionName, int value)
    {
        var so = new SerializedObject(node);
        so.FindProperty("amountOfParameters").intValue = 1;
        so.ApplyModifiedPropertiesWithoutUndo();
        node.conditionNames[0] = conditionName;
        node.conditionValues[0] = value;
    }

    private static void ConfigureSingleTrigger(TriggerNode node, string triggerName)
    {
        var so = new SerializedObject(node);
        so.FindProperty("amountOfParameters").intValue = 1;
        so.ApplyModifiedPropertiesWithoutUndo();
        node.toMainMission = true;
        node.triggerDates[0] = new TriggerData
        {
            triggerName = triggerName,
            triggerType = AddType.Set,
            triggerValue = 1
        };
    }

    private static void BuildQuestNpcPrefab(DialogNodeGraph templateGraph)
    {
        var stickmanPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(StickmanPrefabPath);
        if (stickmanPrefab == null) return;

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(stickmanPrefab);
        instance.name = "QuestClientNPC";

        if (instance.GetComponent<NpcWaypointMover>() == null)
            instance.AddComponent<NpcWaypointMover>();

        var questNpc = instance.GetComponent<QuestNpcController>();
        if (questNpc == null)
            questNpc = instance.AddComponent<QuestNpcController>();

        var diagInteractable = instance.GetComponent<DialogueInteractable>();
        var diagBehaviour = instance.GetComponent<DialogBehaviour>();

        if (diagInteractable != null)
        {
            var dso = new SerializedObject(diagInteractable);
            dso.FindProperty("dialogGraph").objectReferenceValue = templateGraph;
            dso.FindProperty("lookAtPlayerDuringDialogue").boolValue = true;
            dso.FindProperty("maxDialogueDistance").floatValue = 5.5f;
            dso.ApplyModifiedPropertiesWithoutUndo();
        }

        var qso = new SerializedObject(questNpc);
        qso.FindProperty("dialogBehaviour").objectReferenceValue = diagBehaviour;
        qso.FindProperty("dialogueInteractable").objectReferenceValue = diagInteractable;
        var bodyT = instance.transform.Find("VisualRoot/CylinderBody");
        if (bodyT != null)
            qso.FindProperty("bodyTintRenderer").objectReferenceValue = bodyT.GetComponent<Renderer>();
        qso.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(instance, QuestNpcPrefabPath);
        Object.DestroyImmediate(instance);
    }

    private static MonsterData ConfigureMonster(
        string path, string id, string displayName, string description, float threshold,
        SpeciesPointRequirement[] speciesReqs, PartCategoryRequirement[] catReqs,
        EBaitFilling[] effectiveFillings = null, EBaitFilling[] ineffectiveFillings = null, EBaitFilling[] badFillings = null,
        float fillingWeight = 4.5f)
    {
        var m = LoadOrCreateAsset<MonsterData>(path);
        var so = new SerializedObject(m);
        so.FindProperty("id").stringValue = id;
        so.FindProperty("monsterName").stringValue = displayName;
        so.FindProperty("description").stringValue = description;
        so.FindProperty("successThresholdPercent").floatValue = threshold;
        so.FindProperty("isUnlockedByDefault").boolValue = true;
        so.FindProperty("fillingWeight").floatValue = fillingWeight;

        WriteFillingArray(so.FindProperty("effectiveFillings"), effectiveFillings);
        WriteFillingArray(so.FindProperty("ineffectiveFillings"), ineffectiveFillings);
        WriteFillingArray(so.FindProperty("badFillings"), badFillings);

        var spProp = so.FindProperty("speciesRequirements");
        spProp.arraySize = speciesReqs.Length;
        for (int i = 0; i < speciesReqs.Length; i++)
        {
            var el = spProp.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("species").enumValueIndex = (int)speciesReqs[i].species;
            el.FindPropertyRelative("minPoints").intValue = speciesReqs[i].minPoints;
            el.FindPropertyRelative("maxPoints").intValue = speciesReqs[i].maxPoints;
            el.FindPropertyRelative("tolerance").floatValue = speciesReqs[i].tolerance;
            el.FindPropertyRelative("weight").floatValue = speciesReqs[i].weight;
        }

        var catProp = so.FindProperty("categoryRequirements");
        catProp.arraySize = catReqs.Length;
        for (int i = 0; i < catReqs.Length; i++)
        {
            var el = catProp.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("category").enumValueIndex = (int)catReqs[i].category;
            el.FindPropertyRelative("mustHave").boolValue = catReqs[i].mustHave;
            el.FindPropertyRelative("minCount").intValue = catReqs[i].minCount;
            el.FindPropertyRelative("weight").floatValue = catReqs[i].weight;
        }

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(m);
        return m;
    }

    private static void WriteFillingArray(SerializedProperty prop, EBaitFilling[] values)
    {
        if (prop == null) return;
        int count = values != null ? values.Length : 0;
        prop.arraySize = count;
        for (int i = 0; i < count; i++)
        {
            prop.GetArrayElementAtIndex(i).enumValueIndex = (int)values[i];
        }
    }

    private static BaitData ConfigureBait(
        string path,
        string id,
        string displayName,
        string desc,
        Color color,
        AnimalPartData[] parts,
        (EAnimalSpecies species, int points)[] bonusPoints = null,
        EBaitFilling filling = EBaitFilling.None)
    {
        var b = LoadOrCreateAsset<BaitData>(path);
        var so = new SerializedObject(b);
        so.FindProperty("baitId").stringValue = id;
        so.FindProperty("displayName").stringValue = displayName;
        so.FindProperty("shortDescription").stringValue = desc;
        so.FindProperty("accentColor").colorValue = color;
        so.FindProperty("filling").enumValueIndex = (int)filling;
        var pProp = so.FindProperty("parts");
        pProp.arraySize = parts.Length;
        for (int i = 0; i < parts.Length; i++)
            pProp.GetArrayElementAtIndex(i).objectReferenceValue = parts[i];

        var bonusArrayProp = so.FindProperty("bonusSpeciesPoints.m_array");
        if (bonusArrayProp != null)
        {
            int count = bonusPoints != null ? bonusPoints.Length : 0;
            bonusArrayProp.arraySize = count;
            for (int i = 0; i < count; i++)
            {
                var el = bonusArrayProp.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("key").enumValueIndex = (int)bonusPoints[i].species;
                el.FindPropertyRelative("value").intValue = bonusPoints[i].points;
            }
        }

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(b);
        return b;
    }

    private static QuestData ConfigureQuest(string path, string id, string clientName, MonsterData target, Color tint, DialogNodeGraph customGraphOverride = null)
    {
        var q = LoadOrCreateAsset<QuestData>(path);
        var so = new SerializedObject(q);
        so.FindProperty("questId").stringValue = id;
        so.FindProperty("clientDisplayName").stringValue = clientName;
        so.FindProperty("targetMonster").objectReferenceValue = target;
        so.FindProperty("overrideSuccessThreshold").boolValue = false;
        so.FindProperty("customSuccessThresholdPercent").floatValue = 70f;
        so.FindProperty("customDialogGraphOverride").objectReferenceValue = customGraphOverride;
        so.FindProperty("npcTintColor").colorValue = tint;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(q);
        return q;
    }

    private static Transform CreateWaypoint(Transform parent, string name, Vector3 pos, Quaternion rot)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(pos, rot);
        return go.transform;
    }

    private static GameObject CreateStyledCube(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat, bool keepCollider)
    {
        return CreateStyledPrimitive(parent, name, PrimitiveType.Cube, localPos, localScale, mat, keepCollider);
    }

    private static GameObject CreateStyledPrimitive(Transform parent, string name, PrimitiveType primitive, Vector3 localPos, Vector3 localScale, Material mat, bool keepCollider)
    {
        var go = GameObject.CreatePrimitive(primitive);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        if (!keepCollider)
        {
            var col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
        }
        var rend = go.GetComponent<Renderer>();
        if (rend != null && mat != null)
            rend.sharedMaterial = mat;
        return go;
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

    private static void DestroyRootIfExists(string rootName)
    {
        var scene = SceneManager.GetActiveScene();
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name == rootName)
            {
                Object.DestroyImmediate(root);
            }
        }
    }

    public static string CreatePolishFontAndOutlineAssets()
    {
        var sb = new StringBuilder();

        // 1. Build static Polish-enabled TMP_FontAsset from LiberationSans.ttf
        var sourceFont = AssetDatabase.LoadAssetAtPath<Font>(SourceTtfPath);
        if (sourceFont == null)
            return "ERROR: LiberationSans.ttf not found at " + SourceTtfPath;

        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(DefaultFontPath) != null)
        {
            AssetDatabase.DeleteAsset(DefaultFontPath);
        }

        var polishCharsSb = new StringBuilder();
        for (int c = 32; c <= 126; c++) polishCharsSb.Append((char)c);
        polishCharsSb.Append("ĄĆĘŁŃÓŚŹŻąćęłńóśźż");
        polishCharsSb.Append("¡¢£¤¥§¨©ª«¬®¯°±²³´µ¶·¸¹º»¼½¾¿×÷");
        polishCharsSb.Append("ÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÔÕÖØÙÚÛÜÝÞßàáâãäåæçèéêëìíîïðñòôõöøùúûüýþÿ");
        polishCharsSb.Append("–—‘’“”„•…€™≥≤□");
        string fullCharset = polishCharsSb.ToString();

        var plFont = TMP_FontAsset.CreateFontAsset(
            sourceFont,
            58,
            6,
            GlyphRenderMode.SDFAA,
            1024,
            1024,
            AtlasPopulationMode.Dynamic,
            true);

        if (plFont == null)
            return "ERROR: TMP_FontAsset.CreateFontAsset returned null.";

        plFont.name = "LiberationSans PL SDF";
        plFont.TryAddCharacters(fullCharset, out string missingChars);
        plFont.ReadFontAssetDefinition();

        // Bake atlas cleanly and lock to Static so runtime never mutates/dirties the asset
        plFont.atlasPopulationMode = AtlasPopulationMode.Static;
        plFont.isMultiAtlasTexturesEnabled = false;

        AssetDatabase.CreateAsset(plFont, DefaultFontPath);

        if (plFont.atlasTexture != null)
        {
            plFont.atlasTexture.name = "LiberationSans PL SDF Atlas";
            AssetDatabase.AddObjectToAsset(plFont.atlasTexture, plFont);
        }

        if (plFont.material != null)
        {
            plFont.material.name = "LiberationSans PL SDF Material";
            if (plFont.atlasTexture != null)
                plFont.material.mainTexture = plFont.atlasTexture;
            AssetDatabase.AddObjectToAsset(plFont.material, plFont);
        }

        EditorUtility.SetDirty(plFont);

        // 2. Wire LiberationSans PL SDF into TMP Settings & legacy LiberationSans SDF fallback
        var tmpSettings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpSettingsPath);
        if (tmpSettings != null)
        {
            var tsSo = new SerializedObject(tmpSettings);
            tsSo.FindProperty("m_defaultFontAsset").objectReferenceValue = plFont;
            var fbProp = tsSo.FindProperty("m_fallbackFontAssets");
            if (fbProp != null)
            {
                bool alreadyPresent = false;
                for (int i = 0; i < fbProp.arraySize; i++)
                {
                    if (fbProp.GetArrayElementAtIndex(i).objectReferenceValue == plFont)
                    {
                        alreadyPresent = true;
                        break;
                    }
                }
                if (!alreadyPresent)
                {
                    fbProp.InsertArrayElementAtIndex(0);
                    fbProp.GetArrayElementAtIndex(0).objectReferenceValue = plFont;
                }
            }
            tsSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(tmpSettings);
        }

        var legacyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(LegacyFontPath);
        if (legacyFont != null)
        {
            if (legacyFont.fallbackFontAssetTable == null)
                legacyFont.fallbackFontAssetTable = new List<TMP_FontAsset>();

            legacyFont.fallbackFontAssetTable.RemoveAll(f => f == null || f == plFont);
            legacyFont.fallbackFontAssetTable.Insert(0, plFont);
            EditorUtility.SetDirty(legacyFont);
        }

        // 3. Assign Polish font directly in WorldDialogueBubble.prefab & CharacterController.prefab
        int updatedBubbleTexts = UpdatePrefabFonts(WorldBubblePrefabPath, plFont);
        int updatedPlayerTexts = UpdatePrefabFonts(CharacterControllerPrefabPath, plFont);

        // 4. Create Outline Mask & Shell Materials
        EnsureFolder(OutlineMaterialsFolder);
        var maskShader = Shader.Find("ProjectSkubany/URP/OutlineMask");
        var shellShader = Shader.Find("ProjectSkubany/URP/OutlineShell");
        if (maskShader == null || shellShader == null)
            return "ERROR: Outline shaders not found! mask=" + (maskShader != null) + " shell=" + (shellShader != null);

        var maskMat = AssetDatabase.LoadAssetAtPath<Material>(OutlineMaskMatPath);
        if (maskMat == null)
        {
            maskMat = new Material(maskShader);
            AssetDatabase.CreateAsset(maskMat, OutlineMaskMatPath);
        }
        else
        {
            maskMat.shader = maskShader;
        }
        EditorUtility.SetDirty(maskMat);

        var shellMat = AssetDatabase.LoadAssetAtPath<Material>(OutlineShellMatPath);
        if (shellMat == null)
        {
            shellMat = new Material(shellShader);
            AssetDatabase.CreateAsset(shellMat, OutlineShellMatPath);
        }
        else
        {
            shellMat.shader = shellShader;
        }
        shellMat.SetColor("_OutlineColor", new Color(1.0f, 0.84f, 0.34f, 1.0f));
        shellMat.SetFloat("_OutlineWidth", 0.015f);
        shellMat.SetFloat("_PulseSpeed", 3.2f);
        shellMat.SetFloat("_PulseAmplitude", 0.10f);
        EditorUtility.SetDirty(shellMat);

        // Also wire PickableOutlineController directly into CharacterController.prefab so all scenes get it!
        using (var prefabScope = new PrefabUtility.EditPrefabContentsScope(CharacterControllerPrefabPath))
        {
            var root = prefabScope.prefabContentsRoot;
            var oc = root.GetComponent<PickableOutlineController>() ?? root.AddComponent<PickableOutlineController>();
            var ocSo = new SerializedObject(oc);
            ocSo.FindProperty("interactionController").objectReferenceValue = root.GetComponent<InteractionController>();
            ocSo.FindProperty("outlineMaskMaterial").objectReferenceValue = maskMat;
            ocSo.FindProperty("outlineShellMaterial").objectReferenceValue = shellMat;
            ocSo.ApplyModifiedPropertiesWithoutUndo();
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Reload and verify every single Polish diacritic exists directly in static atlas!
        var reloaded = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(DefaultFontPath);
        string verifyPolish = "ĄĆĘŁŃÓŚŹŻąćęłńóśźż–—";
        var missingVerify = new StringBuilder();
        foreach (char ch in verifyPolish)
        {
            if (reloaded == null || !reloaded.HasCharacter(ch, false, false))
                missingVerify.Append(ch);
        }

        sb.AppendLine($"PolishFont created: {DefaultFontPath}");
        sb.AppendLine($"Atlas: {reloaded?.atlasTexture?.width}x{reloaded?.atlasTexture?.height}, mode={reloaded?.atlasPopulationMode}, glyphs={reloaded?.glyphTable?.Count}");
        sb.AppendLine($"Missing during bake: '{missingChars}' | Missing on reload check (Polish): '{missingVerify}'");
        sb.AppendLine($"Updated TMP texts -> WorldDialogueBubble: {updatedBubbleTexts}, CharacterController: {updatedPlayerTexts}");
        sb.AppendLine($"Outline materials ready: {OutlineMaskMatPath}, {OutlineShellMatPath}");
        return sb.ToString();
    }

    private static int UpdatePrefabFonts(string prefabPath, TMP_FontAsset fontAsset)
    {
        if (string.IsNullOrEmpty(prefabPath) || fontAsset == null)
            return 0;

        int updated = 0;
        using (var scope = new PrefabUtility.EditPrefabContentsScope(prefabPath))
        {
            var texts = scope.prefabContentsRoot.GetComponentsInChildren<TMP_Text>(true);
            foreach (var t in texts)
            {
                t.font = fontAsset;
                EditorUtility.SetDirty(t);
                updated++;
            }
        }
        return updated;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string name = Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static T LoadOrCreateAsset<T>(string assetPath) where T : ScriptableObject
    {
        var existing = AssetDatabase.LoadAssetAtPath<T>(assetPath);
        if (existing != null) return existing;
        var instance = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(instance, assetPath);
        return instance;
    }
}
