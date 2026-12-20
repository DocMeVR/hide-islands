using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DocMe.HideIslands
{
    /// <summary>All-or-nothing changes to an avatar. The work runs as one undo step; when it returns false or throws,
    /// the scene goes back to how it was and the meshes it wrote are deleted (nothing can use them then).</summary>
    public static class SafeEdit
    {
        sealed class Attempt
        {
            public readonly List<string> created = new List<string>();
            public readonly HashSet<GameObject> recorded = new HashSet<GameObject>();
        }

        static readonly Stack<Attempt> attempts = new Stack<Attempt>();

        internal static void Created(string path)
        {
            if (attempts.Count > 0) attempts.Peek().created.Add(path);
        }

        /// <summary>Records the whole avatar before a change. Unity takes a record's after state at the next undo
        /// operation, so a mesh swapped after adding a component or creating an object was lost on Redo. Run records
        /// each avatar once more at the end for that, and every record gets its own group (Run joins them again).</summary>
        public static void Record(GameObject avatar, string undoName)
        {
            Undo.IncrementCurrentGroup();
            Undo.RegisterFullObjectHierarchyUndo(avatar, undoName);
            if (attempts.Count > 0) attempts.Peek().recorded.Add(avatar);
        }

        public static bool Run(string undoName, System.Func<bool> work, out System.Exception error)
        {
            error = null;
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(undoName);

            var attempt = new Attempt();
            attempts.Push(attempt);
            bool ok = false;
            try { ok = work(); }
            catch (System.Exception e) { error = e; }
            finally { attempts.Pop(); }

            if (ok)
            {
                foreach (var avatar in attempt.recorded)
                    if (avatar != null) { Undo.IncrementCurrentGroup(); Undo.RegisterFullObjectHierarchyUndo(avatar, undoName); }
                Undo.CollapseUndoOperations(group);
                if (attempts.Count > 0)
                {
                    attempts.Peek().created.AddRange(attempt.created);
                    attempts.Peek().recorded.UnionWith(attempt.recorded);
                }
                return true;
            }

            Undo.RevertAllDownToGroup(group);
            foreach (var path in attempt.created)
                if (SourceModel.IsGenerated(path)) AssetDatabase.DeleteAsset(path);
            return false;
        }
    }
}
