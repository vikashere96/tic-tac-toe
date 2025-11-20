using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public class DOTweenDefineSymbol
{
    static DOTweenDefineSymbol()
    {
        // Check if DOTween is available
        var assemblies = System.AppDomain.CurrentDomain.GetAssemblies();
        bool hasDOTween = false;
        
        foreach (var assembly in assemblies)
        {
            if (assembly.FullName.Contains("DOTween"))
            {
                hasDOTween = true;
                break;
            }
        }
        
        // Get current build target group
        var buildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
        var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
        
        if (hasDOTween && !defines.Contains("DOTWEEN_ENABLED"))
        {
            // Add DOTWEEN_ENABLED define
            defines += ";DOTWEEN_ENABLED";
            PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, defines);
            Debug.Log("DOTween detected! Added DOTWEEN_ENABLED scripting define symbol.");
        }
        else if (!hasDOTween && defines.Contains("DOTWEEN_ENABLED"))
        {
            // Remove DOTWEEN_ENABLED define
            defines = defines.Replace(";DOTWEEN_ENABLED", "").Replace("DOTWEEN_ENABLED;", "").Replace("DOTWEEN_ENABLED", "");
            PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, defines);
            Debug.Log("DOTween not found. Removed DOTWEEN_ENABLED scripting define symbol.");
        }
    }
}
