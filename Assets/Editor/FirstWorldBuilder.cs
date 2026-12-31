#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityAiSim.Agent;
using UnityAiSim.User;
using UnityAiSim.World;

namespace UnityAiSim.Editor
{
    public static class FirstWorldBuilder
    {
        [MenuItem("World/Build First World")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var systems = new GameObject("World Systems");
            systems.AddComponent<WorldClock>();

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Ground";
            floor.transform.localScale = new Vector3(5f, 1f, 5f);
            SetMaterial(floor, new Color(0.28f, 0.31f, 0.28f));

            MakeProp("Wooden Crate", PrimitiveType.Cube, new Vector3(0f, 0.55f, 3f), new Vector3(1f, 1.1f, 1f), 2f, new Color(0.48f, 0.29f, 0.14f));
            MakeProp("Blue Ball", PrimitiveType.Sphere, new Vector3(2f, 0.5f, 2f), Vector3.one, 1f, new Color(0.2f, 0.48f, 0.8f));
            MakeProp("Small Block", PrimitiveType.Cube, new Vector3(-2f, 0.35f, 1f), Vector3.one * 0.7f, 0.7f, new Color(0.72f, 0.62f, 0.22f));
            MakeProp("Tall Cylinder", PrimitiveType.Cylinder, new Vector3(1f, 1f, 5f), Vector3.one, 1.5f, new Color(0.55f, 0.55f, 0.58f));

            var agentRoot = new GameObject("AI Agent — Stick Figure");
            agentRoot.transform.position = new Vector3(0f, 0f, -2f);
            BuildStickFigure(agentRoot.transform);
            var agentCollider = agentRoot.AddComponent<CapsuleCollider>();
            agentCollider.center = new Vector3(0f, 0.9f, 0f);
            agentCollider.height = 1.8f;
            agentCollider.radius = 0.28f;
            var agentBody = agentRoot.AddComponent<Rigidbody>();
            agentBody.mass = 70f;
            agentBody.constraints = RigidbodyConstraints.FreezeRotation;
            agentBody.interpolation = RigidbodyInterpolation.Interpolate;
            agentRoot.AddComponent<AgentPerception>();
            var agent = agentRoot.AddComponent<SimulatedAgent>();
            var agentEntity = agentRoot.AddComponent<WorldEntity>();
            agentEntity.Configure("agent-001", "AI Agent", "agent");
            var agentCamera = new GameObject("Agent Point Of View").AddComponent<Camera>();
            agentCamera.transform.SetParent(agentRoot.transform);
            agentCamera.transform.localPosition = new Vector3(0f, 1.55f, 0.08f);
            agentCamera.enabled = false;
            agent.SetPointOfView(agentCamera);

            var userCameraObject = new GameObject("User Free Camera");
            userCameraObject.transform.position = new Vector3(0f, 1.7f, -7f);
            var userCamera = userCameraObject.AddComponent<Camera>();
            userCamera.tag = "MainCamera";
            userCameraObject.AddComponent<AudioListener>();
            userCameraObject.AddComponent<MobileTouchControls>();
            userCameraObject.AddComponent<WorldCameraController>();

            var lightObject = new GameObject("Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -28f, 0f);

            Directory.CreateDirectory("Assets/World");
            AssetDatabase.Refresh();
            EditorSceneManager.SaveScene(scene, "Assets/World/FirstWorld.unity");
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("First World", "Created Assets/World/FirstWorld.unity. Press Play. On Android use the on-screen controls; on desktop use keyboard and mouse.", "OK");
        }

        private static void BuildStickFigure(Transform root)
        {
            MakeBodyPart(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.72f, 0f), new Vector3(0.28f, 0.28f, 0.28f));
            MakeBodyPart(root, PrimitiveType.Capsule, "Torso", new Vector3(0f, 1.15f, 0f), new Vector3(0.28f, 0.62f, 0.18f));
            MakeLimb(root, "Left Arm", new Vector3(-0.34f, 1.32f, 0f), new Vector3(-0.62f, 0.98f, 0f));
            MakeLimb(root, "Right Arm", new Vector3(0.34f, 1.32f, 0f), new Vector3(0.62f, 0.98f, 0f));
            MakeLimb(root, "Left Leg", new Vector3(-0.13f, 0.78f, 0f), new Vector3(-0.16f, 0.12f, 0f));
            MakeLimb(root, "Right Leg", new Vector3(0.13f, 0.78f, 0f), new Vector3(0.16f, 0.12f, 0f));
        }

        private static void MakeLimb(Transform parent, string label, Vector3 start, Vector3 end)
        {
            Vector3 delta = end - start;
            var part = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            part.name = label;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = (start + end) * 0.5f;
            part.transform.localRotation = Quaternion.FromToRotation(Vector3.up, delta.normalized);
            part.transform.localScale = new Vector3(0.075f, delta.magnitude * 0.5f, 0.075f);
            Object.DestroyImmediate(part.GetComponent<Collider>());
            SetMaterial(part, new Color(0.18f, 0.2f, 0.22f));
        }

        private static void MakeBodyPart(Transform parent, PrimitiveType type, string label, Vector3 position, Vector3 scale)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = label;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            SetMaterial(part, new Color(0.18f, 0.2f, 0.22f));
        }

        private static void MakeProp(string label, PrimitiveType type, Vector3 position, Vector3 scale, float mass, Color color)
        {
            var item = GameObject.CreatePrimitive(type);
            item.name = label;
            item.transform.position = position;
            item.transform.localScale = scale;
            var body = item.AddComponent<Rigidbody>();
            body.mass = mass;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            var entity = item.AddComponent<WorldEntity>();
            entity.Configure(label.ToLower().Replace(" ", "-"), label, "physical-object");
            SetMaterial(item, color);
        }

        private static void SetMaterial(GameObject target, Color color)
        {
            var renderer = target.GetComponent<Renderer>();
            if (renderer == null) return;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                var material = new Material(shader);
                material.color = color;
                renderer.sharedMaterial = material;
            }
        }
    }
}
#endif
