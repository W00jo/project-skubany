using System.Collections.Generic;
using UnityEngine;

public enum EBaitFilling
{
    None = 0,
    Sulfur = 1,
    Glass = 2,
    Tar = 3,
    Saltpeter = 4,
    Lime = 5,
    PoisonedMeat = 6,
    MetalStakes = 7
}

public readonly struct BaitFillingInfo
{
    public readonly EBaitFilling Filling;
    public readonly string PolishName;
    public readonly string Description;
    public readonly Color TorsoColor;
    public readonly float Smoothness;
    public readonly float Metallic;

    public BaitFillingInfo(
        EBaitFilling filling,
        string polishName,
        string description,
        Color torsoColor,
        float smoothness,
        float metallic)
    {
        Filling = filling;
        PolishName = polishName;
        Description = description;
        TorsoColor = torsoColor;
        Smoothness = smoothness;
        Metallic = metallic;
    }
}

public static class BaitFillingCatalog
{
    private static readonly BaitFillingInfo[] SelectableFillings =
    {
        new(
            EBaitFilling.Sulfur,
            "Siarka",
            "Żółty, łatwopalny proszek — klasyk na ogniowe bestie i smoki.",
            new Color(0.90f, 0.79f, 0.21f, 1f),
            0.22f,
            0.0f),
        new(
            EBaitFilling.Glass,
            "Szkło",
            "Ostre odłamki i lustrzany pył — odbija spojrzenie i rani od środka.",
            new Color(0.54f, 0.88f, 0.96f, 1f),
            0.88f,
            0.32f),
        new(
            EBaitFilling.Tar,
            "Smoła",
            "Gęsta, lepka, czarna maź — oblepia paszczę i łatwo zajmuje się ogniem.",
            new Color(0.11f, 0.10f, 0.13f, 1f),
            0.80f,
            0.06f),
        new(
            EBaitFilling.Saltpeter,
            "Saletra",
            "Biały, krystaliczny proszek — reaguje gwałtownie i wysusza od środka.",
            new Color(0.94f, 0.92f, 0.87f, 1f),
            0.32f,
            0.0f),
        new(
            EBaitFilling.Lime,
            "Wapno",
            "Żrące wapno palone — parzy w zetknięciu z wodą i wilgocią.",
            new Color(0.75f, 0.78f, 0.71f, 1f),
            0.12f,
            0.0f),
        new(
            EBaitFilling.PoisonedMeat,
            "Zatrute mięso",
            "Nafaszerowane jadem mięso — wabi zapachem, dobija trucizną.",
            new Color(0.47f, 0.17f, 0.24f, 1f),
            0.40f,
            0.0f),
        new(
            EBaitFilling.MetalStakes,
            "Metalowe pale",
            "Ciężkie żelazne pręty i kolce — przebijają łuski i twardy pancerz.",
            new Color(0.36f, 0.41f, 0.47f, 1f),
            0.66f,
            0.80f)
    };

    private static readonly BaitFillingInfo NoneInfo = new(
        EBaitFilling.None,
        "Brak",
        "Brak wybranego wypełnienia bazowego.",
        new Color(0.82f, 0.82f, 0.82f, 1f),
        0.35f,
        0.0f);

    private static readonly Dictionary<EBaitFilling, Material> CachedTorsoMaterials = new();

    public static IReadOnlyList<BaitFillingInfo> AllSelectable => SelectableFillings;

    public static BaitFillingInfo GetInfo(EBaitFilling filling)
    {
        for (int i = 0; i < SelectableFillings.Length; i++)
        {
            if (SelectableFillings[i].Filling == filling)
                return SelectableFillings[i];
        }

        return NoneInfo;
    }

    public static string GetPolishName(EBaitFilling filling)
    {
        return GetInfo(filling).PolishName;
    }

    public static void ApplyFillingVisualToRoot(AnimalPart rootPart, EBaitFilling filling)
    {
        if (rootPart == null)
            return;

        var renderers = CollectRootOnlyRenderers(rootPart);
        if (renderers.Count == 0)
            return;

        Material sourceMat = renderers[0].sharedMaterial;
        Material targetMat = GetOrCreateFillingMaterial(filling, sourceMat);
        if (targetMat == null)
            return;

        for (int i = 0; i < renderers.Count; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].sharedMaterial = targetMat;
            }
        }
    }

    private static List<Renderer> CollectRootOnlyRenderers(AnimalPart rootPart)
    {
        var result = new List<Renderer>();

        if (rootPart.MeshRenderers != null && rootPart.MeshRenderers.Count > 0)
        {
            for (int i = 0; i < rootPart.MeshRenderers.Count; i++)
            {
                if (rootPart.MeshRenderers[i] != null)
                    result.Add(rootPart.MeshRenderers[i]);
            }

            if (result.Count > 0)
                return result;
        }

        CollectRenderersSkippingChildParts(rootPart.transform, rootPart, result);
        return result;
    }

    private static void CollectRenderersSkippingChildParts(Transform current, AnimalPart rootPart, List<Renderer> output)
    {
        var part = current.GetComponent<AnimalPart>();
        if (part != null && part != rootPart)
            return;

        var rend = current.GetComponent<Renderer>();
        if (rend != null)
            output.Add(rend);

        for (int i = 0; i < current.childCount; i++)
        {
            CollectRenderersSkippingChildParts(current.GetChild(i), rootPart, output);
        }
    }

    private static Material GetOrCreateFillingMaterial(EBaitFilling filling, Material templateMaterial)
    {
        if (CachedTorsoMaterials.TryGetValue(filling, out Material cached) && cached != null)
            return cached;

        BaitFillingInfo info = GetInfo(filling);
        Material mat;

        if (templateMaterial != null)
        {
            mat = new Material(templateMaterial);
        }
        else
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
        }

        mat.name = $"TorsoFilling_{filling}";
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", info.TorsoColor);
        if (mat.HasProperty("_Color"))
            mat.SetColor("_Color", info.TorsoColor);
        if (mat.HasProperty("_Smoothness"))
            mat.SetFloat("_Smoothness", info.Smoothness);
        if (mat.HasProperty("_Glossiness"))
            mat.SetFloat("_Glossiness", info.Smoothness);
        if (mat.HasProperty("_Metallic"))
            mat.SetFloat("_Metallic", info.Metallic);

        CachedTorsoMaterials[filling] = mat;
        return mat;
    }
}
