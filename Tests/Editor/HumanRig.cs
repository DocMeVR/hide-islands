using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DocMe.HideIslands.Tests
{
    /// <summary>A humanoid skeleton in a preview scene. Its eye bones are named so that only the humanoid rig knows
    /// them.</summary>
    public sealed class HumanRig : System.IDisposable
    {
        public readonly GameObject root;
        public readonly Transform head, leftEye, rightEye;
        readonly Scene scene;
        readonly Avatar rig;

        public HumanRig()
        {
            scene = EditorSceneManager.NewPreviewScene();
            root = new GameObject("HumanRig");
            SceneManager.MoveGameObjectToScene(root, scene);

            var human = new List<HumanBone>();
            Transform Bone(string name, Transform parent, Vector3 at, string humanName = null)
            {
                var t = new GameObject(name).transform;
                t.SetParent(parent, false);
                t.position = at;
                human.Add(new HumanBone { boneName = name, humanName = humanName ?? name, limit = new HumanLimit { useDefaultValues = true } });
                return t;
            }

            var hips = Bone("Hips", root.transform, new Vector3(0f, 1f, 0f));
            var spine = Bone("Spine", hips, new Vector3(0f, 1.2f, 0f));
            head = Bone("Head", spine, new Vector3(0f, 1.55f, 0f));
            leftEye = Bone("Glance_A", head, new Vector3(-0.03f, 1.6f, 0.05f), "LeftEye");
            rightEye = Bone("Glance_B", head, new Vector3(0.03f, 1.6f, 0.05f), "RightEye");
            foreach (var (side, x) in new[] { ("Left", -1f), ("Right", 1f) })
            {
                var arm = Bone(side + "UpperArm", spine, new Vector3(x * 0.15f, 1.4f, 0f));
                arm = Bone(side + "LowerArm", arm, new Vector3(x * 0.4f, 1.4f, 0f));
                Bone(side + "Hand", arm, new Vector3(x * 0.65f, 1.4f, 0f));
                var leg = Bone(side + "UpperLeg", hips, new Vector3(x * 0.1f, 0.95f, 0f));
                leg = Bone(side + "LowerLeg", leg, new Vector3(x * 0.1f, 0.5f, 0f));
                Bone(side + "Foot", leg, new Vector3(x * 0.1f, 0.08f, 0f));
            }

            rig = AvatarBuilder.BuildHumanAvatar(root, new HumanDescription
            {
                human = human.ToArray(),
                skeleton = root.GetComponentsInChildren<Transform>().Select(t => new SkeletonBone
                    { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale }).ToArray(),
                upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f, armStretch = 0.05f, legStretch = 0.05f,
            });
            root.AddComponent<Animator>().avatar = rig;
        }

        public void Dispose()
        {
            EditorSceneManager.ClosePreviewScene(scene);
            Object.DestroyImmediate(rig);
        }
    }
}
