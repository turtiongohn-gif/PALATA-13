#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Palata13SceneBuilder
{
    [MenuItem("Tools/PALATA 13/Create Scene 01 - Awakening")]
    public static void CreateAwakeningScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.ambientLight = new Color(0.12f, 0.13f, 0.15f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.12f, 0.14f, 0.16f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 8f;
        RenderSettings.fogEndDistance = 34f;

        CreateBlock("Corridor Floor", new Vector3(0, -0.15f, 8), new Vector3(5, 0.3f, 24), new Color(0.19f, 0.20f, 0.20f));
        CreateBlock("Left Wall", new Vector3(-2.7f, 1.6f, 8), new Vector3(0.3f, 3.2f, 24), new Color(0.27f, 0.28f, 0.27f));
        CreateBlock("Right Wall", new Vector3(2.7f, 1.6f, 8), new Vector3(0.3f, 3.2f, 24), new Color(0.25f, 0.26f, 0.25f));
        CreateBlock("Ceiling", new Vector3(0, 3.25f, 8), new Vector3(5.4f, 0.25f, 24), new Color(0.12f, 0.13f, 0.14f));
        CreateBlock("End Wall", new Vector3(0, 1.6f, 20), new Vector3(5.4f, 3.2f, 0.3f), new Color(0.22f, 0.23f, 0.23f));

        GameObject player = new GameObject("Player Start");
        player.transform.position = new Vector3(0, 1.0f, -2f);
        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.SetParent(player.transform, false);
        camera.transform.localPosition = new Vector3(0, 0.65f, 0);
        camera.fieldOfView = 72f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.035f, 0.04f, 0.045f);

        GameObject lightObject = new GameObject("Flickering Corridor Light");
        lightObject.transform.position = new Vector3(0, 2.8f, 5f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 9f;
        light.intensity = 1.1f;
        light.color = new Color(0.72f, 0.79f, 0.82f);

        GameObject janitor = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        janitor.name = "The Orderly - placeholder";
        janitor.transform.position = new Vector3(0.4f, 1.05f, 16f);
        janitor.transform.localScale = new Vector3(0.65f, 1.05f, 0.65f);
        janitor.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.09f, 0.10f, 0.11f));

        GameObject splash = new GameObject("ZOLOVMI Studio Splash");
        splash.AddComponent<StudioSplash>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Scene01_Awakening.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("PALATA 13: Scene 01 - Awakening created.");
    }

    private static void CreateBlock(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.position = position;
        block.transform.localScale = scale;
        block.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color);
    }

    private static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }
}
#endif
