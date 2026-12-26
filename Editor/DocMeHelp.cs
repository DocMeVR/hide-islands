using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DocMe.HideIslands
{
    /// <summary>"How to fix" links: a warning that has a fix in the docme.dev eye installer guides gets a button that
    /// opens it, in the window's language. The addresses never go away once released, so this list only grows.</summary>
    public static class DocMeHelp
    {
        const string Site = "https://docme.dev";

        static readonly HashSet<string> Keys = new HashSet<string>
        {
            "eyes.noBones", "eyes.foundOnlyLeft", "eyes.foundOnlyRight", "eyes.noSurface", "look.material.missing",
            "done.modelChanged", "done.meshMissing", "reapply.failed", "report.nothing", "reapply.dropped",
            "pick.unreadable", "pick.noMesh", "hide.tooBig", "hide.protected", "hide.unreadable",
            "reapply.hide.dropped", "reapply.hide.old",
            "eyes.pick.face", "look.matchIris.eyeballs", "look.socket.none", "look.tooBig", "look.reactToBlink.none",
            "apply.oneEye", "apply.noBlink", "apply.originalsVisible",
        };

        public static IEnumerable<string> All => Keys;

        public struct Notice
        {
            public string key, text;
        }

        public static string Url(string key) => Url(key, DocMeLanguage.Current);

        /// <summary>The fix page for a message key, or null when the message has none. A ".one" form uses the address of
        /// its plural.</summary>
        public static string Url(string key, string language)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (key.EndsWith(".one")) key = key.Substring(0, key.Length - 4);
            if (!Keys.Contains(key)) return null;
            string prefix = language != null && language.StartsWith("ja") ? "/ja" : "";
            return Site + prefix + "/guides/eye-installer/help/" + key.ToLowerInvariant().Replace('.', '-') + "/";
        }

        // Rebuilds and picks report in plain text, so the message keys travel here and the window takes them afterwards.
        static readonly List<Notice> noted = new List<Notice>();

        /// <summary>Records a warning for the window to show, and returns its text unchanged.</summary>
        public static string Note(string key, string text)
        {
            noted.Add(new Notice { key = key, text = text });
            return text;
        }

        public static List<Notice> TakeNoted()
        {
            var list = new List<Notice>(noted);
            noted.Clear();
            return list;
        }

        public static void Button(string key)
        {
            var url = Url(key);
            if (url == null) return;
            if (GUILayout.Button(new GUIContent(L.Text("help.button"), L.Tip("help.button.tip")), EditorStyles.miniButton, GUILayout.ExpandWidth(false)))
                Application.OpenURL(url);
        }

        /// <summary>A message line with its How to fix button on the right.</summary>
        public static void Line(string text, GUIStyle style, string key)
        {
            if (Url(key) == null) { GUILayout.Label(text, style); return; }
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label(text, style, GUILayout.ExpandWidth(true));
                Button(key);
            }
        }

        /// <summary>A help box with its How to fix button under it, on the right.</summary>
        public static void Box(string text, MessageType type, string key)
        {
            EditorGUILayout.HelpBox(text, type);
            if (Url(key) == null) return;
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                Button(key);
            }
        }
    }
}
