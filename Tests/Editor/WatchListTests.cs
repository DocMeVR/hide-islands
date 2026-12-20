using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DocMe.HideIslands.Tests
{
    public class WatchListTests
    {
        const string Folder = SourceModel.GenRoot + "/ZzWatchListTest";
        const string UserFolder = "Assets/ZzWatchListTestUser";
        const string SceneFile = "Temp/DocMeWatchListTest/Closed.unity";
        bool rootExisted;
        string watchBefore, sessionBefore;

        [SetUp]
        public void SetUp()
        {
            watchBefore = File.Exists(GeneratedMeshes.WatchFile) ? File.ReadAllText(GeneratedMeshes.WatchFile) : null;
            sessionBefore = SessionState.GetString(GeneratedMeshes.SessionKey, "");
            rootExisted = AssetDatabase.IsValidFolder(SourceModel.GenRoot);
            if (!rootExisted) AssetDatabase.CreateFolder("Assets", Path.GetFileName(SourceModel.GenRoot));
            foreach (var f in new[] { Folder, UserFolder }) if (AssetDatabase.IsValidFolder(f)) AssetDatabase.DeleteAsset(f);
            AssetDatabase.CreateFolder(SourceModel.GenRoot, Path.GetFileName(Folder));
            AssetDatabase.CreateFolder("Assets", Path.GetFileName(UserFolder));
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.DeleteAsset(UserFolder);
            if (!rootExisted) AssetDatabase.DeleteAsset(SourceModel.GenRoot);
            if (Directory.Exists(Path.GetDirectoryName(SceneFile))) Directory.Delete(Path.GetDirectoryName(SceneFile), true);
            if (watchBefore != null) File.WriteAllText(GeneratedMeshes.WatchFile, watchBefore);
            else if (File.Exists(GeneratedMeshes.WatchFile)) File.Delete(GeneratedMeshes.WatchFile);
            SessionState.SetString(GeneratedMeshes.SessionKey, sessionBefore);
        }

        static string Make(string folder, string name)
        {
            string path = folder + "/" + name + ".asset";
            AssetDatabase.CreateAsset(new Mesh { name = name }, path);
            return AssetDatabase.AssetPathToGUID(path);
        }

        [Test]
        public void OnlyUnusedGeneratedMeshesFromEarlierSessionsAreDeleted()
        {
            string inClosedScene = Make(Folder, "InClosedScene");
            string unused = Make(Folder, "Unused");
            string thisSession = Make(Folder, "ThisSession");
            string userMesh = Make(UserFolder, "UserMesh");

            Directory.CreateDirectory(Path.GetDirectoryName(SceneFile));
            File.WriteAllText(SceneFile, "%YAML 1.1\n--- !u!137 &1\nSkinnedMeshRenderer:\n  m_Mesh: {fileID: 4300000, guid: " + inClosedScene + ", type: 2}\n");
            SessionState.SetString(GeneratedMeshes.SessionKey, thisSession);
            var guids = new[] { inClosedScene, unused, thisSession, userMesh };
            Directory.CreateDirectory(Path.GetDirectoryName(GeneratedMeshes.WatchFile));
            File.WriteAllLines(GeneratedMeshes.WatchFile, guids);

            int deleted = GeneratedMeshes.CleanUpWatched(guids, new[] { SceneFile }, new GameObject[0], out _);

            Assert.AreEqual(1, deleted);
            Assert.IsFalse(File.Exists(AssetDatabase.GUIDToAssetPath(unused)) && AssetDatabase.GUIDToAssetPath(unused).Length > 0, "nothing uses it");
            Assert.IsTrue(File.Exists(AssetDatabase.GUIDToAssetPath(inClosedScene)), "a closed scene still uses it");
            Assert.IsTrue(File.Exists(AssetDatabase.GUIDToAssetPath(thisSession)), "Undo may still need it");
            Assert.IsTrue(File.Exists(AssetDatabase.GUIDToAssetPath(userMesh)), "never touch meshes outside the generated folder");
            CollectionAssert.AreEquivalent(new[] { thisSession }, GeneratedMeshes.ReadWatch(), "checked meshes leave the list");
        }

        [Test]
        public void SavingAndRetiringPutsTheMeshOnTheList()
        {
            SessionState.SetString(GeneratedMeshes.SessionKey, "");
            var mesh = new Mesh { name = "ZzWatchListSaved" };
            string path = GeneratedMeshes.SaveNew(mesh);
            try
            {
                string guid = AssetDatabase.AssetPathToGUID(path);
                Assert.Contains(guid, new List<string>(GeneratedMeshes.ReadWatch()));
                Assert.IsTrue(GeneratedMeshes.SessionGuids().Contains(guid));

                string userGuid = Make(UserFolder, "UserMesh");
                GeneratedMeshes.Retire(AssetDatabase.LoadAssetAtPath<Mesh>(UserFolder + "/UserMesh.asset"));
                Assert.IsFalse(GeneratedMeshes.ReadWatch().Contains(userGuid), "meshes outside the generated folder are never listed");
            }
            finally { AssetDatabase.DeleteAsset(path); }
        }
    }
}
