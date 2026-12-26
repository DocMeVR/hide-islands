using NUnit.Framework;
using UnityEngine;

namespace DocMe.HideIslands.Tests
{
    public class DocMeHelpTests
    {
        // Released addresses never go away: a key may be added here, never removed.
        static readonly string[] Released =
        {
            "eyes.noBones", "eyes.foundOnlyLeft", "eyes.foundOnlyRight", "eyes.noSurface", "look.material.missing",
            "done.modelChanged", "done.meshMissing", "reapply.failed", "report.nothing", "reapply.dropped",
            "pick.unreadable", "pick.noMesh", "hide.tooBig", "hide.protected", "hide.unreadable",
            "reapply.hide.dropped", "reapply.hide.old",
            "eyes.pick.face", "look.matchIris.eyeballs", "look.socket.none", "look.tooBig", "look.reactToBlink.none",
            "apply.oneEye", "apply.noBlink", "apply.originalsVisible",
        };

        [SetUp, TearDown]
        public void Clear() => DocMeHelp.TakeNoted();

        [Test]
        public void TheAddressFollowsTheKeyAndTheLanguage()
        {
            Assert.AreEqual("https://docme.dev/guides/eye-installer/help/reapply-hide-dropped/", DocMeHelp.Url("reapply.hide.dropped", "en-us"));
            Assert.AreEqual("https://docme.dev/ja/guides/eye-installer/help/reapply-hide-dropped/", DocMeHelp.Url("reapply.hide.dropped", "ja-jp"));
            Assert.AreEqual("https://docme.dev/guides/eye-installer/help/eyes-nobones/", DocMeHelp.Url("eyes.noBones", "de-de"), "other languages get the English page");
        }

        [Test]
        public void TheSingularUsesThePluralsAddress()
        {
            Assert.AreEqual(DocMeHelp.Url("reapply.dropped", "en-us"), DocMeHelp.Url("reapply.dropped.one", "en-us"));
            Assert.AreEqual(DocMeHelp.Url("reapply.hide.dropped", "ja-jp"), DocMeHelp.Url("reapply.hide.dropped.one", "ja-jp"));
        }

        [Test]
        public void AMessageWithoutAFixHasNoAddress()
        {
            Assert.IsNull(DocMeHelp.Url("pick.surface", "en-us"));
            Assert.IsNull(DocMeHelp.Url("reapply.old", "en-us"));
            Assert.IsNull(DocMeHelp.Url(null, "en-us"));
        }

        [Test]
        public void EveryReleasedAddressStays()
        {
            CollectionAssert.IsSubsetOf(Released, DocMeHelp.All);
            foreach (var key in Released) Assert.IsNotNull(DocMeHelp.Url(key, "en-us"), key);
        }

        [Test]
        public void ANotedWarningIsTakenOnce()
        {
            Assert.AreEqual("text", DocMeHelp.Note("hide.tooBig", "text"));
            var taken = DocMeHelp.TakeNoted();
            Assert.AreEqual(1, taken.Count);
            Assert.AreEqual("hide.tooBig", taken[0].key);
            CollectionAssert.IsEmpty(DocMeHelp.TakeNoted());
        }

        [Test]
        public void AMissedClickNotesItsReason()
        {
            Assert.IsFalse(MeshPickUtil.Raycast(null, new Ray(Vector3.zero, Vector3.forward), out _, out _, out _, out string reason));
            var taken = DocMeHelp.TakeNoted();
            Assert.AreEqual(1, taken.Count);
            Assert.AreEqual("pick.noAvatar", taken[0].key);
            Assert.AreEqual(reason, taken[0].text);
        }
    }
}
