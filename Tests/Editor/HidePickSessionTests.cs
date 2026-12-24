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
        public void WithoutHiddenPartsThereIsNothingToShow()
        {
            Assert.IsFalse(new HidePickSession { avatar = avatar }.AnyHidden);
            Assert.IsFalse(new HidePickSession().AnyHidden);
        }
    }
}
