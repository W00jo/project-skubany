using UnityEditor;
using UnityEngine;

public static class ScriptableUndo
{
    public static T CreateScriptable<T>(Object parentObject) where T : ScriptableObject
    {
        T newScriptable = ScriptableObject.CreateInstance<T>();
        
        AssetDatabase.AddObjectToAsset(newScriptable, parentObject);
        
        EditorUtility.SetDirty(parentObject);
        
        Undo.RegisterCreatedObjectUndo(newScriptable, $"Created Object: {typeof(T).Name}");
        
        AssetDatabase.SaveAssets();
        
        return newScriptable;
    }

    public static void DeleteScriptable(Object scriptable)
    {
        if (scriptable == null)
            return;
        
        Undo.RegisterCompleteObjectUndo(scriptable, $"Deleted Object: {scriptable.GetType().Name}");
        Undo.DestroyObjectImmediate(scriptable);
        
        AssetDatabase.SaveAssets();
    }
}
