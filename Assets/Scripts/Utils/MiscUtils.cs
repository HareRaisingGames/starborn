using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public static class MiscUtils
{
#if NET_4_6
    public static dynamic Random(params dynamic[] items)
    {
        System.Random random = new System.Random();
        float r = (float)random.NextDouble();

        if (items.Length <= 0) return null;
        float prob = 1f / items.Length;
        int i = 0;
        foreach(dynamic item in items)
        {
            float min = i * prob;
            i++;
            float max = i * prob;

            if (r > min && r <= max)
                return item;

        }
        return null;
    }
#endif

    public static void CameraFunction(Action<Camera> camFunction)
    {
        List<Camera> cameras = FindObjectsOfTypeInAllScenes<Camera>(true);
        foreach (Camera camera in cameras)
            camFunction?.Invoke(camera);

    }

    public static List<T> FindObjectsOfTypeInAllScenes<T>(bool includeInactive = true) where T : Component
    {
        List<T> results = new List<T>();
        // Iterate through all loaded scenes in the SceneManager
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            // Get all root game objects for the current scene
            GameObject[] rootObjects = scene.GetRootGameObjects();

            // Iterate through root objects and get all components of type T in children
            foreach (GameObject rootObject in rootObjects)
            {
                // Use GetComponentsInChildren to find components including inactive ones
                results.AddRange(rootObject.GetComponentsInChildren<T>(includeInactive));
            }
        }
        return results;
    }

    public static Bounds GetWorldBoundsFromScreen()
    {
        // Get bottom-left and top-right corners in screen pixels
        Vector3 screenMin = new Vector3(0, 0, Camera.main.transform.position.z * -1);
        Vector3 screenMax = new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z * -1);

        // Convert to world space
        Vector3 worldMin = Camera.main.ScreenToWorldPoint(screenMin);
        Vector3 worldMax = Camera.main.ScreenToWorldPoint(screenMax);

        // Build and return the world bounds
        Bounds bounds = new Bounds();
        bounds.SetMinMax(worldMin, worldMax);
        return bounds;
    }

    public static bool CompareMaterials(Renderer a, Renderer b)
    {
        string nameA = a.sharedMaterial.name.Replace(" (Instance)", "");
        string nameB = b.sharedMaterial.name.Replace(" (Instance)", "");
        return nameA == nameB;
    }

    public static bool CompareMaterials(Renderer a, Material b)
    {
        string nameA = a.sharedMaterial.name.Replace(" (Instance)", "");
        string nameB = b.name.Replace(" (Instance)", "");
        return nameA == nameB;
    }

    public static bool CompareMaterials(Material a, Renderer b)
    {
        string nameA = a.name.Replace(" (Instance)", "");
        string nameB = b.sharedMaterial.name.Replace(" (Instance)", "");
        return nameA == nameB;
    }

    public static bool CompareMaterials(Material a, Material b)
    {
        string nameA = a.name.Replace(" (Instance)", "");
        string nameB = b.name.Replace(" (Instance)", "");
        return nameA == nameB;
    }
}
