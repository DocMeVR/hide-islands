using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DocMe.HideIslands.Tests
{
    public class HidePickSessionTests
    {
        GameObject avatar;
        Mesh original, hiddenMesh;

        [SetUp]
        public void SetUp()
        {
            avatar = EditorUtility.CreateGameObjectWithHideFlags("Avatar", HideFlags.HideAndDontSave, typeof(SkinnedMeshRenderer));
            original = new Mesh { name = "Body", hideFlags = HideFlags.HideAndDontSave };
            hiddenMesh = new Mesh { name = "Body_DocMeHidden", hideFlags = HideFlags.HideAndDontSave };
        }

        [TearDown]
        public void TearDown()
        {
            Undo.ClearUndo(avatar);
            Object.DestroyImmediate(avatar);
            Object.DestroyImmediate(original);
            Object.DestroyImmediate(hiddenMesh);
        }

        [Test]
        public void ShowAllWorksForPartsAnOlderVersionHid()
        {
            var body = avatar.GetComponent<SkinnedMeshRenderer>();
            body.sharedMesh = hiddenMesh;
            avatar.AddComponent<DocMeIslandHide>().entries.Add(
                new DocMeIslandHide.Entry { renderer = body, originalMesh = original, modifiedMesh = hiddenMesh });
            var hides = new HidePickSession { avatar = avatar };
            Assert.AreEqual(0, hides.Count, "the older version saved no picks");
            Assert.IsTrue(hides.AnyHidden);

            hides.Clear();

            Assert.AreSame(original, body.sharedMesh);
            Assert.IsFalse(hides.AnyHidden);
        }

        [Test]
        public void ShowAllLeavesNoShapeSwitchedOn()
        {
            var body = avatar.GetComponent<SkinnedMeshRenderer>();
            foreach (var m in new[] { original, hiddenMesh }) m.vertices = new[] { Vector3.zero, Vector3.up, Vector3.right };
            hiddenMesh.AddBlendShapeFrame("DocMe_HideIslands", 100f, new Vector3[3], null, null);
            body.sharedMesh = hiddenMesh;
            body.SetBlendShapeWeight(0, 100f);
            avatar.AddComponent<DocMeIslandHide>().entries.Add(new DocMeIslandHide.Entry
                { renderer = body, originalMesh = original, modifiedMesh = hiddenMesh, blendShapeName = "DocMe_HideIslands" });

            new HidePickSession { avatar = avatar }.Clear();
            original.AddBlendShapeFrame("Added to the model later", 100f, new Vector3[3], null, null);

            Assert.AreSame(original, body.sharedMesh);
            Assert.AreEqual(0f, body.GetBlendShapeWeight(0));
        }

        [Test]
        public void TheListFollowsUndoAndRedo()
        {
            var body = avatar.GetComponent<SkinnedMeshRenderer>();
            original.vertices = new[] { Vector3.zero, Vector3.up * 0.01f, Vector3.right * 0.01f };
            original.triangles = new[] { 0, 1, 2 };
            body.sharedMesh = original;
            void Hide(long at)
            {
                var marker = avatar.AddComponent<DocMeIslandHide>();
                marker.appliedAt = at;
                marker.picks.Add(new DocMePick { renderer = body, avatarLocalPoint = Vector3.zero });
            }
            Hide(1);
            var hides = new HidePickSession { avatar = avatar };
            hides.Sync();
            Assert.AreEqual(1, hides.Picks.Count);

            Object.DestroyImmediate(avatar.GetComponent<DocMeIslandHide>());   // as Undo does
            hides.Sync();
            Assert.AreEqual(0, hides.Picks.Count);

            Hide(1);
            hides.Sync();
            Assert.AreEqual(1, hides.Picks.Count);
        }

        [Test]
        public void ASwitchedOffAvatarKeepsItsHeadBone()
        {
            using (var rig = new HumanRig())
            {
                Assert.AreSame(rig.head, HideIslandsCore.Head(rig.root));
                rig.root.SetActive(false);
                Assert.AreSame(rig.head, HideIslandsCore.Head(rig.root));
            }
            Assert.IsNull(HideIslandsCore.Head(avatar));
        }

        [Test]
        public void WithoutHiddenPartsThereIsNothingToShow()
        {
            Assert.IsFalse(new HidePickSession { avatar = avatar }.AnyHidden);
            Assert.IsFalse(new HidePickSession().AnyHidden);
        }
    }
}
