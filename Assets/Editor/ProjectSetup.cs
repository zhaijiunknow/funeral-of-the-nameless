#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// 工程首次用 Unity 打开时自动完成初始化：
/// 1. 创建 URP Asset + Universal Renderer 并赋给 Graphics 设置
/// 2. 切换为 Linear 色彩空间
/// 3. 生成 Assets/Scenes/SampleScene.unity（相机 + 平行光）并加入 Build Settings
/// 全部完成后此脚本可手动删除，不影响工程。
/// </summary>
[InitializeOnLoad]
public static class ProjectSetup
{
    const string SettingsDir = "Assets/Settings";
    const string RendererPath = SettingsDir + "/UniversalRenderer.asset";
    const string PipelinePath = SettingsDir + "/URPAsset.asset";
    const string ScenesDir = "Assets/Scenes";
    const string ScenePath = ScenesDir + "/SampleScene.unity";

    static ProjectSetup()
    {
        EditorApplication.delayCall += Run;
    }

    static void Run()
    {
        EnsureFolder("Assets", "Settings");
        EnsureFolder("Assets", "Scenes");

        SetupPipeline();
        SetupColorSpace();
        SetupScene();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ProjectSetup] 工程初始化完成：URP 已配置，SampleScene 已创建。");
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }

    static void SetupPipeline()
    {
        if (GraphicsSettings.defaultRenderPipeline != null)
            return;

        UniversalRenderPipelineAsset pipeline =
            AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);

        if (pipeline == null)
        {
            var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(rendererData, RendererPath);

            pipeline = UniversalRenderPipelineAsset.Create(rendererData);
            AssetDatabase.CreateAsset(pipeline, PipelinePath);
        }

        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;
        EditorUtility.SetDirty(GraphicsSettings.GetGraphicsSettings());
    }

    static void SetupColorSpace()
    {
        if (PlayerSettings.colorSpace != ColorSpace.Linear)
            PlayerSettings.colorSpace = ColorSpace.Linear;
    }

    static void SetupScene()
    {
        if (File.Exists(ScenePath))
            return;

        var scene = EditorSceneManager.NewScene(
            NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, ScenePath);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
    }
}
#endif