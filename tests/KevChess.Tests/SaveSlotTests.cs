using System.Collections.Generic;
using KevChess.Core;
using NUnit.Framework;

namespace KevChess.Tests
{
    public class SaveSlotTests
    {
        sealed class MemStore : IKeyValueStore
        {
            public readonly Dictionary<string, string> D = new Dictionary<string, string>();
            public bool Has(string k) => D.ContainsKey(k);
            public string Get(string k) => D[k];
            public void Set(string k, string v) => D[k] = v;
            public void Delete(string k) => D.Remove(k);
            public void Flush() { }
        }

        [Test] public void WriteThenRead()
        {
            var s = new SaveSlot(new MemStore(), "k");
            s.Write("{\"a\":1}");
            Assert.That(s.Read(), Is.EqualTo("{\"a\":1}"));
        }

        [Test] public void EmptySlotReadsNull() => Assert.That(new SaveSlot(new MemStore(), "k").Read(), Is.Null);

        [Test] public void CorruptedPrimaryFallsBackToBackup()
        {
            var m = new MemStore(); var s = new SaveSlot(m, "k");
            s.Write("one"); s.Write("two");
            m.D["k.v2"] = m.D["k.v2"].Replace("two", "twx");
            Assert.That(s.Read(), Is.EqualTo("one"));
        }

        [Test] public void TruncatedPrimaryIsRejected()
        {
            var m = new MemStore(); var s = new SaveSlot(m, "k");
            s.Write("hello");
            m.D["k.v2"] = m.D["k.v2"].Substring(0, 8);
            Assert.That(s.Read(), Is.Null);
        }

        [Test] public void CorruptedPrimaryNeverOverwritesGoodBackup()
        {
            var m = new MemStore(); var s = new SaveSlot(m, "k");
            s.Write("one"); s.Write("two");
            m.D["k.v2"] = "garbage";
            s.Write("three");
            Assert.That(m.D["k.v2.bak"], Does.EndWith("one"));
            Assert.That(s.Read(), Is.EqualTo("three"));
        }

        [Test] public void LegacyV1IsReadThenReplacedByWrite()
        {
            var m = new MemStore(); m.D["k.v1"] = "{\"old\":true}";
            var s = new SaveSlot(m, "k");
            Assert.That(s.Read(), Is.EqualTo("{\"old\":true}"));
            s.Write("new");
            Assert.That(m.D.ContainsKey("k.v1"), Is.False);
            Assert.That(s.Read(), Is.EqualTo("new"));
        }

        [Test] public void RejectedPayloadFallsThroughToBackup()
        {
            var m = new MemStore(); var s = new SaveSlot(m, "k");
            s.Write("good"); s.Write("bad");
            Assert.That(s.Read(p => p == "good"), Is.EqualTo("good"));
        }

        [Test] public void ClearRemovesEverything()
        {
            var m = new MemStore(); var s = new SaveSlot(m, "k");
            s.Write("a"); s.Write("b"); s.Clear();
            Assert.That(s.Exists, Is.False);
            Assert.That(m.D, Is.Empty);
        }

        [Test] public void PayloadMayContainSeparator()
        {
            var s = new SaveSlot(new MemStore(), "k");
            s.Write("a|b|c");
            Assert.That(s.Read(), Is.EqualTo("a|b|c"));
        }

        [Test] public void LegendsAndClassicLegacyKeysAreRead()
        {
            var m = new MemStore();
            m.D["kevchess.legends.v1"] = "L"; m.D["kevchess.save.v1"] = "C";
            Assert.That(new SaveSlot(m, "kevchess.legends").Read(), Is.EqualTo("L"));
            Assert.That(new SaveSlot(m, "kevchess.save").Read(), Is.EqualTo("C"));
        }

        [Test] public void Fnv1aKnownVector() => Assert.That(SaveSlot.Fnv1a("a"), Is.EqualTo(0xe40c292cu));
    }
}
