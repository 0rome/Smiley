using UnityEditor;

public static class DomainReloadShortcut
{
    // % = Ctrl, # = Shift, & = Alt. Здесь: Ctrl + Shift + R
    [MenuItem("Tools/Reload Domain %#r")]
    private static void ReloadDomainNow()
    {
        EditorUtility.RequestScriptReload();
    }
}
