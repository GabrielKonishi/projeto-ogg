using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class OggPilotProbe
{
    const string Folder = "Assets/__OggPipelinePilot";
    const string ScenePath = Folder + "/Probe.unity";
    const string SpritePath = "Assets/ProjectOGG/Art/Walk/00.png";

    public static void Batch()
    {
        var phase = Environment.GetEnvironmentVariable("OGG_PILOT_PHASE");
        if (phase == "all")
        {
            Debug.Log("OGG_PILOT " + Seed());
            Debug.Log("OGG_PILOT " + Edit());
            Debug.Log("OGG_PILOT " + Verify());
            return;
        }
        Debug.Log("OGG_PILOT " + (phase switch {
            "seed" => Seed(), "edit" => Edit(), "verify" => Verify(),
            _ => throw new ArgumentException("Unknown pilot phase")
        }));
    }

    public static string Seed()
    {
        var before = EditorSceneManager.OpenScene("Assets/ProjectOGG/Scenes/Boot.unity");
        int originalRootCount = before.rootCount;
        var sprite = AssetDatabase.LoadAllAssetsAtPath(SpritePath).OfType<Sprite>().FirstOrDefault();
        Require(originalRootCount > 0, "Boot scene has no roots");
        Require(sprite != null, "Probe sprite is unavailable: " + SpritePath);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets", "__OggPipelinePilot");
        var root = new GameObject("PilotRoot");
        var actor = new GameObject("Actor");
        actor.transform.SetParent(root.transform, false);
        actor.AddComponent<SpriteRenderer>().sprite = sprite;
        var lamp = new GameObject("Light");
        lamp.transform.SetParent(root.transform, false);
        var light = lamp.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Global;
        light.intensity = 0.6f;
        Require(EditorSceneManager.SaveScene(scene, ScenePath), "Save failed");
        return "seed PASS boot_roots=" + originalRootCount + " sprite_guid=" + AssetDatabase.AssetPathToGUID(SpritePath);
    }

    public static string Edit()
    {
        var root = OpenRoot(out var scene);
        var actor = root.transform.Find("Actor");
        actor.localPosition = new Vector3(2, 1, 0);
        actor.GetComponent<SpriteRenderer>().sortingOrder = 7;
        root.transform.Find("Light").GetComponent<Light2D>().intensity = 0.35f;
        EditorSceneManager.MarkSceneDirty(scene);
        Require(EditorSceneManager.SaveScene(scene), "Edit save failed");
        return "edit PASS position=(2,1,0) sort=7 light=0.35";
    }

    public static string Verify()
    {
        // Close the fixture first so this tests persistence even in a warm session.
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = OpenRoot(out var scene);
        Require(scene.rootCount == 1 && root.transform.childCount == 2, "Hierarchy mismatch");
        var actor = root.transform.Find("Actor");
        var renderer = actor.GetComponent<SpriteRenderer>();
        var light = root.transform.Find("Light").GetComponent<Light2D>();
        Require(actor.localPosition == new Vector3(2, 1, 0) && renderer.sortingOrder == 7, "Actor mismatch");
        Require(AssetDatabase.GetAssetPath(renderer.sprite) == SpritePath, "Asset reference mismatch");
        Require(light.lightType == Light2D.LightType.Global && Mathf.Approximately(light.intensity, 0.35f), "Light mismatch");
        return "verify PASS roots=1 children=2 position=(2,1,0) sort=7 light=0.35 sprite_guid=" + AssetDatabase.AssetPathToGUID(SpritePath);
    }

    static GameObject OpenRoot(out Scene scene)
    {
        scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        return scene.GetRootGameObjects().Single(obj => obj.name == "PilotRoot");
    }

    static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
