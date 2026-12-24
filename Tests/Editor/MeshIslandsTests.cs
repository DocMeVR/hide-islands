using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace DocMe.HideIslands.Tests
{
    public class MeshIslandsTests
    {
        readonly List<Object> made = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in made) if (o != null) Object.DestroyImmediate(o);
            made.Clear();
        }

        Mesh Make(Vector3[] points, int[] triangles)
        {
            var mesh = new Mesh { hideFlags = HideFlags.HideAndDontSave, indexFormat = IndexFormat.UInt32, vertices = points, triangles = triangles };
            made.Add(mesh);
            return mesh;
        }

        // Avatars hide parts by scaling a bone to zero: a whole tail then sits on one spot, and the editor froze for hours.
        [Test]
        public void ConnectedComponents_ManyVerticesOnOneSpot_IsFastAndOnePiece()
        {
            var points = new Vector3[30000];
            var mesh = Make(points, Enumerable.Range(0, points.Length).ToArray());
            var watch = Stopwatch.StartNew();

            MeshIslands.ConnectedComponents(mesh, points, out _, out var sizes);

            Assert.Less(watch.ElapsedMilliseconds, 2000);
            CollectionAssert.AreEqual(new[] { points.Length }, sizes);
        }

        // Three strips of loose triangles whose corners only meet on the same spots, and one triangle folded to a point.
        [Test]
        public void ConnectedComponents_JoinsVerticesOnTheSameSpot()
        {
            var points = new List<Vector3>();
            for (int strip = 0; strip < 3; strip++)
                for (int i = 0; i < 10; i++)
                {
                    points.Add(new Vector3(i * 0.01f, strip, 0f));
                    points.Add(new Vector3((i + 1) * 0.01f, strip, 0f));
                    points.Add(new Vector3(i * 0.01f, strip + 0.01f, 0f));
                }
            for (int i = 0; i < 3; i++) points.Add(new Vector3(0f, 9f, 0f));
            var world = points.ToArray();
            var mesh = Make(world, Enumerable.Range(0, world.Length).ToArray());

            MeshIslands.ConnectedComponents(mesh, world, out var piece, out var sizes);

            CollectionAssert.AreEqual(new[] { 30, 30, 30, 3 }, sizes);
            for (int i = 0; i < world.Length; i++) Assert.AreEqual(i / 30, piece[i], "vertex " + i);
        }
    }
}
