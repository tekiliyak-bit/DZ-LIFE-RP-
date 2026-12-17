using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class DZLifeSceneBuilder
{
    [MenuItem("DZ LIFE RP/Create Starter City Scene")]
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.62f, 0.66f, 0.72f);
        GameObject light = new GameObject("Sun");
        Light sun = light.AddComponent<Light>();
        sun.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);

        CreateCube("Ground", new Vector3(0, -0.5f, 0), new Vector3(160, 1, 160), new Color(0.28f, 0.42f, 0.28f));
        CreateCube("Main Road", new Vector3(0, 0.02f, 0), new Vector3(12, 0.08f, 150), new Color(0.12f, 0.12f, 0.13f));
        CreateCube("Cross Road", new Vector3(0, 0.03f, 0), new Vector3(150, 0.08f, 12), new Color(0.12f, 0.12f, 0.13f));

        for (int i = -3; i <= 3; i++)
        {
            if (i == 0) continue;
            CreateCube("City Block " + i, new Vector3(i * 18, 3, 22), new Vector3(10, 6 + (Mathf.Abs(i) % 3) * 3, 12), new Color(0.72f, 0.68f, 0.58f));
            CreateCube("City Block Back " + i, new Vector3(i * 18, 4, -25), new Vector3(12, 8, 14), new Color(0.62f, 0.66f, 0.72f));
        }

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player - Prototype";
        player.transform.position = new Vector3(0, 1.1f, -8);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f; cc.radius = 0.45f; cc.center = new Vector3(0, 0, 0);
        player.AddComponent<BasicPlayerController>();

        GameObject cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        Camera camera = cam.AddComponent<Camera>();
        camera.fieldOfView = 65;
        cam.AddComponent<AudioListener>();
        FollowCamera follow = cam.AddComponent<FollowCamera>();
        follow.target = player.transform;
        cam.transform.position = player.transform.position + new Vector3(0, 5, -7);

        GameObject spawn = new GameObject("PlayerSpawn");
        spawn.transform.position = player.transform.position;
        EditorSceneManager.SaveScene(scene, "Assets/DZLifePrototype.unity");
        Selection.activeGameObject = player;
        Debug.Log("DZ LIFE RP starter scene created at Assets/DZLifePrototype.unity. Press Play; use WASD or arrow keys.");
    }

    static GameObject CreateCube(string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name; go.transform.position = pos; go.transform.localScale = scale;
        Renderer r = go.GetComponent<Renderer>();
        r.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        r.sharedMaterial.color = color;
        return go;
    }
}
