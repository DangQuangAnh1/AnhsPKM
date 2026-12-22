using System;
using NUnit.Framework;

namespace Vqsv.Core.Tests.KiemThu
{
    /// <summary>
    /// Kiểm độc lập G0-05. Giá trị mong đợi sinh bằng java.util.Random thật trên JDK 23
    /// (build/kiem-g005/RngVang.java), seed khác các seed trong RngTests.
    /// Bounded = (nextInt() >>> 1) % bound, đúng SourceCompatibleBattleRandom.next.
    /// </summary>
    public class G005KiemThuRngTests
    {
        static readonly int[] Bounds = { 1, 7, 100, int.MaxValue };

        [TestCase(0L, new[] { -1155484576, -723955400, 1033096058, -1690734402, -1557280266, 1327362106 })]
        [TestCase(123456789L, new[] { -1442945365, -1016548095, 1962592967, 1094656688, 1677212580, 930275108 })]
        [TestCase(long.MinValue, new[] { -1155484576, -723955400, 1033096058, -1690734402, -1557280266, 1327362106 })]
        [TestCase(long.MaxValue, new[] { 1155099827, 1887904451, 52699159, -1941176418, -1451336087, -1714570420 })]
        [TestCase(1734567890123L, new[] { -272340589, -1792627507, 341212817, -1042545256, 134899349, 995909713 })]
        public void JavaRandom_NextInt_KhopJdk(long seed, int[] mong)
        {
            var r = new JavaRandomRng(seed);
            for (int i = 0; i < mong.Length; i++)
                Assert.That(r.NextInt(), Is.EqualTo(mong[i]), "seed " + seed + " lần " + i);
        }

        [TestCase(0L, new[] { 0, 2, 29, 1302116447, 0, 0, 91, 251269761 })]
        [TestCase(123456789L, new[] { 0, 0, 83, 547328344, 0, 0, 33, 913732807 })]
        [TestCase(long.MaxValue, new[] { 0, 6, 79, 1176895439, 0, 4, 77, 857465478 })]
        [TestCase(1734567890123L, new[] { 0, 2, 8, 1626211020, 0, 0, 16, 771371090 })]
        public void JavaRandom_NextCoNhan_BienBound1VaMax_KhopJdk(long seed, int[] mong)
        {
            var r = new JavaRandomRng(seed) { GhiTrace = true };
            for (int i = 0; i < mong.Length; i++)
            {
                int b = Bounds[i % 4];
                Assert.That(r.Next("bien", b), Is.EqualTo(mong[i]), "seed " + seed + " lần " + i + " bound " + b);
            }
            Assert.That(r.Trace.Count, Is.EqualTo(mong.Length));
            Assert.That(r.Trace[3].Bound, Is.EqualTo(int.MaxValue));
            Assert.That(r.Trace[3].GiaTri, Is.EqualTo(mong[3]));
        }

        [Test]
        public void JavaRandom_FromState_TiepTucDungDay()
        {
            var a = new JavaRandomRng(123456789L);
            a.NextInt();
            var b = JavaRandomRng.FromState(a.State);
            Assert.That(b.NextInt(), Is.EqualTo(-1016548095));
        }

        [Test]
        public void Bound1_LuonTra0_MoiBoSinh()
        {
            IRng[] ds = { new Pcg32Rng(0UL), new Pcg32Rng(ulong.MaxValue), new JavaRandomRng(-1L) };
            foreach (var r in ds)
                for (int i = 0; i < 500; i++)
                    Assert.That(r.Next("b1", 1), Is.EqualTo(0));
        }

        [Test]
        public void BoundIntMax_KhongAm()
        {
            var r = new Pcg32Rng(ulong.MaxValue);
            for (int i = 0; i < 5000; i++)
                Assert.That(r.Next("max", int.MaxValue), Is.InRange(0, int.MaxValue - 1));
        }

        [Test]
        public void NextMinMax_KhoangToiDa()
        {
            var r = new Pcg32Rng(3UL);
            int v = r.Next(int.MinValue, -1);
            Assert.That(v, Is.InRange(int.MinValue, -2));
            Assert.Throws<ArgumentOutOfRangeException>(() => r.Next(int.MinValue, int.MaxValue));
            Assert.Throws<ArgumentOutOfRangeException>(() => r.Next(5, 4));
        }

        [Test]
        public void BoundSai_KhongTieuSoVaKhongGhiTrace()
        {
            var a = new Pcg32Rng(11UL) { GhiTrace = true };
            var b = new Pcg32Rng(11UL);
            Assert.Throws<ArgumentOutOfRangeException>(() => a.Next("x", 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => a.Next("x", int.MinValue));
            Assert.That(a.Trace.Count, Is.EqualTo(0));
            Assert.That(a.Next("x", 1000), Is.EqualTo(b.Next("x", 1000)));
        }

        [Test]
        public void Scripted_LoiKhongTieuSo()
        {
            var r = new ScriptedRng(new[] { 5, 6 }, new[] { "a", "b" });
            Assert.Throws<RngScriptException>(() => r.Next("sai", 10));
            Assert.That(r.DaDung, Is.EqualTo(0));
            Assert.Throws<RngScriptException>(() => r.Next("a", 5)); // 5 ngoài [0,5)
            Assert.That(r.Next("a", 6), Is.EqualTo(5));
            Assert.Throws<RngScriptException>(() => r.Next("b", 6));// 6 ngoài [0,6)
        }

        [Test]
        public void Scripted_SoAm_NemLoi()
        {
            var r = new ScriptedRng(new[] { -1 });
            var ex = Assert.Throws<RngScriptException>(() => r.Next("am", 10));
            StringAssert.Contains("am", ex.Message);
        }

        [Test]
        public void Scripted_MangRong_HetSoNgay()
        {
            var r = new ScriptedRng(new int[0]);
            Assert.Throws<RngScriptException>(() => r.Next("x", 1));
            Assert.Throws<ArgumentNullException>(() => new ScriptedRng(null));
        }

        [Test]
        public void Scripted_KhongBiAnhHuongKhiSuaMangGoc()
        {
            var so = new[] { 1 };
            var r = new ScriptedRng(so);
            so[0] = 99;
            Assert.That(r.Next("x", 10), Is.EqualTo(1));
        }

        [Test]
        public void SeedHash_GoldenSplitMix64_NhieuBuoc()
        {
            // Dãy splitmix64 chuẩn từ hạt 0: E220A8397B1DCDAF, 6E789E6AA1B965F4, 06C45D188009454F.
            Assert.That(SeedHash.Hash(0UL, 1), Is.EqualTo(0x6E789E6AA1B965F4UL));
            Assert.That(SeedHash.Hash(0UL, 2), Is.EqualTo(0x06C45D188009454FUL));
        }
    }
}
