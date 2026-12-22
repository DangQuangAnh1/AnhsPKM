using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Vqsv.Core.Tests
{
    public class Pcg32RngTests
    {
        [Test]
        public void CungHatGiong_CungDay()
        {
            var a = new Pcg32Rng(123456789UL);
            var b = new Pcg32Rng(123456789UL);
            for (int i = 0; i < 1000; i++)
                Assert.That(a.Next("x", 1000), Is.EqualTo(b.Next("x", 1000)));
        }

        [Test]
        public void KhacHatGiong_KhacDay()
        {
            var a = new Pcg32Rng(1UL);
            var b = new Pcg32Rng(2UL);
            int giong = 0;
            for (int i = 0; i < 100; i++)
                if (a.NextUInt() == b.NextUInt()) giong++;
            Assert.That(giong, Is.LessThan(3));
        }

        [Test]
        public void GoldenPcg32_Seed42_Seq54()
        {
            // Giá trị chuẩn của pcg32-demo (pcg32_srandom(42, 54)), khóa thuật toán.
            var r = new Pcg32Rng(42UL, 54UL);
            uint[] mong = { 0xa15c02b7u, 0x7b47f409u, 0xba1d3330u, 0x83d2f293u, 0xbfa4784bu, 0xcbed606eu };
            foreach (var m in mong)
                Assert.That(r.NextUInt(), Is.EqualTo(m));
        }

        [Test]
        public void GoldenNextCoNhan_Seed42()
        {
            // (raw >>> 1) % bound, giống SourceCompatibleBattleRandom.
            var r = new Pcg32Rng(42UL);
            int[] mong = { (int)((0xa15c02b7u >> 1) % 100u), (int)((0x7b47f409u >> 1) % 100u), (int)((0xba1d3330u >> 1) % 100u) };
            Assert.That(r.Next("a", 100), Is.EqualTo(mong[0]));
            Assert.That(r.Next("b", 100), Is.EqualTo(mong[1]));
            Assert.That(r.Next("c", 100), Is.EqualTo(mong[2]));
        }

        [Test]
        public void PhamVi_0DenBound()
        {
            var r = new Pcg32Rng(7UL);
            foreach (int bound in new[] { 1, 2, 3, 7, 100, 1000, int.MaxValue })
                for (int i = 0; i < 2000; i++)
                {
                    int v = r.Next("p", bound);
                    Assert.That(v, Is.GreaterThanOrEqualTo(0).And.LessThan(bound));
                }
        }

        [Test]
        public void NextMinMax_TrongKhoang()
        {
            var r = new Pcg32Rng(9UL);
            for (int i = 0; i < 2000; i++)
            {
                int v = r.Next(-5, 5);
                Assert.That(v, Is.GreaterThanOrEqualTo(-5).And.LessThan(5));
            }
        }

        [Test]
        public void BoundKhongHopLe_NemLoi()
        {
            var r = new Pcg32Rng(1UL);
            Assert.Throws<ArgumentOutOfRangeException>(() => r.Next("x", 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => r.Next("x", -3));
            Assert.Throws<ArgumentOutOfRangeException>(() => r.Next(5, 5));
        }

        [Test]
        public void PhanBoXapXiDeu()
        {
            var r = new Pcg32Rng(2026UL);
            const int bound = 10, mau = 100000;
            var dem = new int[bound];
            for (int i = 0; i < mau; i++) dem[r.Next("phan-bo", bound)]++;
            double kyVong = mau / (double)bound;
            for (int o = 0; o < bound; o++)
                Assert.That(Math.Abs(dem[o] - kyVong) / kyVong, Is.LessThan(0.05), "ô " + o);
        }

        [Test]
        public void TrangThai_KhoiPhucDuoc()
        {
            var a = new Pcg32Rng(55UL);
            a.NextUInt(); a.NextUInt();
            var b = Pcg32Rng.FromState(a.State, a.Inc);
            for (int i = 0; i < 50; i++) Assert.That(b.NextUInt(), Is.EqualTo(a.NextUInt()));
        }

        [Test]
        public void Trace_GhiNhanVaGiaTri_KhiBat()
        {
            var r = new Pcg32Rng(42UL) { GhiTrace = true };
            int v1 = r.Next("damage.crit", 100);
            int v2 = r.Next("damage.jitter", 100);
            Assert.That(r.Trace.Count, Is.EqualTo(2));
            Assert.That(r.Trace[0].Nhan, Is.EqualTo("damage.crit"));
            Assert.That(r.Trace[0].Bound, Is.EqualTo(100));
            Assert.That(r.Trace[0].GiaTri, Is.EqualTo(v1));
            Assert.That(r.Trace[1].Nhan, Is.EqualTo("damage.jitter"));
            Assert.That(r.Trace[1].GiaTri, Is.EqualTo(v2));
        }

        [Test]
        public void Trace_KhongGhi_KhiTat()
        {
            var r = new Pcg32Rng(42UL);
            r.Next("a", 10);
            Assert.That(r.Trace.Count, Is.EqualTo(0));
        }
    }

    public class JavaRandomRngTests
    {
        [Test]
        public void GoldenJavaUtilRandom_Seed42()
        {
            // Lấy bằng java.util.Random(42).nextInt() trên JDK 23.
            var r = new JavaRandomRng(42L);
            int[] mong = { -1170105035, 234785527, -1360544799, 205897768, 1325939940 };
            foreach (var m in mong) Assert.That(r.NextInt(), Is.EqualTo(m));
        }

        [Test]
        public void GoldenNextCoNhan_GiongSourceCompatibleBattleRandom()
        {
            // (nextInt() >>> 1) % 100 với Random(42): 30, 63, 48, 84, 70.
            var r = new JavaRandomRng(42L);
            int[] mong = { 30, 63, 48, 84, 70 };
            foreach (var m in mong) Assert.That(r.Next("damage.crit", 100), Is.EqualTo(m));
        }

        [Test]
        public void GoldenHatGiongAm()
        {
            var r = new JavaRandomRng(-7L);
            Assert.That(r.NextInt(), Is.EqualTo(1155869324));
            Assert.That(r.NextInt(), Is.EqualTo(-423064701));
        }
    }

    public class SeedHashTests
    {
        [Test]
        public void TatDinh()
        {
            Assert.That(SeedHash.Hash(42UL, 3), Is.EqualTo(SeedHash.Hash(42UL, 3)));
        }

        [Test]
        public void KhacNhauChoNLienNhau()
        {
            var thay = new HashSet<ulong>();
            for (long n = 0; n < 10000; n++)
                Assert.That(thay.Add(SeedHash.Hash(42UL, n)), Is.True, "trùng ở n=" + n);
        }

        [Test]
        public void KhacNhauChoSeedLienNhau()
        {
            Assert.That(SeedHash.Hash(1UL, 0), Is.Not.EqualTo(SeedHash.Hash(2UL, 0)));
            Assert.That(SeedHash.Hash(0UL, 0), Is.Not.EqualTo(0UL));
        }

        [Test]
        public void TronTot_KhoangMotNuaSoBitDoi()
        {
            // n liền nhau: trung bình số bit khác nhau phải gần 32.
            long tong = 0;
            const int soCa = 2000;
            for (long n = 0; n < soCa; n++)
                tong += DemBit(SeedHash.Hash(99UL, n) ^ SeedHash.Hash(99UL, n + 1));
            double tb = tong / (double)soCa;
            Assert.That(tb, Is.InRange(30.0, 34.0));
        }

        [Test]
        public void GoldenSplitMix64()
        {
            // splitmix64 chuẩn: hạt 0 → 0xE220A8397B1DCDAF; Hash(seed, 0) = splitmix64 bước 1 từ seed.
            Assert.That(SeedHash.Hash(0UL, 0), Is.EqualTo(0xE220A8397B1DCDAFUL));
        }

        static int DemBit(ulong x)
        {
            int c = 0;
            while (x != 0) { x &= x - 1; c++; }
            return c;
        }
    }

    public class ScriptedRngTests
    {
        [Test]
        public void TraDungThuTu()
        {
            var r = new ScriptedRng(new[] { 5, 0, 99 });
            Assert.That(r.Next("a", 100), Is.EqualTo(5));
            Assert.That(r.Next("b", 100), Is.EqualTo(0));
            Assert.That(r.Next("c", 100), Is.EqualTo(99));
            Assert.That(r.ConLai, Is.EqualTo(0));
        }

        [Test]
        public void HetSo_NemLoiRoRang()
        {
            var r = new ScriptedRng(new[] { 1 });
            r.Next("a", 10);
            var ex = Assert.Throws<RngScriptException>(() => r.Next("damage.jitter", 100));
            StringAssert.Contains("damage.jitter", ex.Message);
        }

        [Test]
        public void SaiNhan_NemLoiRoRang()
        {
            var r = new ScriptedRng(new[] { 3, 4 }, new[] { "damage.crit", "damage.jitter" });
            Assert.That(r.Next("damage.crit", 100), Is.EqualTo(3));
            var ex = Assert.Throws<RngScriptException>(() => r.Next("damage.debuff", 100));
            StringAssert.Contains("damage.jitter", ex.Message);
            StringAssert.Contains("damage.debuff", ex.Message);
        }

        [Test]
        public void SoNgoaiBound_NemLoi()
        {
            var r = new ScriptedRng(new[] { 100 });
            Assert.Throws<RngScriptException>(() => r.Next("a", 100));
        }

        [Test]
        public void SoMangKhacSoNhan_NemLoiKhiTao()
        {
            Assert.Throws<ArgumentException>(() => new ScriptedRng(new[] { 1, 2 }, new[] { "a" }));
        }

        [Test]
        public void NhanNull_KhongKiemNhan()
        {
            var r = new ScriptedRng(new[] { 1, 2 }, new[] { null, "b" });
            Assert.That(r.Next("gi-cung-duoc", 10), Is.EqualTo(1));
            Assert.That(r.Next("b", 10), Is.EqualTo(2));
        }

        [Test]
        public void GhiTrace()
        {
            var r = new ScriptedRng(new[] { 7 }) { GhiTrace = true };
            r.Next("x", 10);
            Assert.That(r.Trace[0].Nhan, Is.EqualTo("x"));
            Assert.That(r.Trace[0].GiaTri, Is.EqualTo(7));
        }

        [Test]
        public void ChayQuaIRng()
        {
            IRng r = new ScriptedRng(new[] { 2 });
            Assert.That(r.Next("a", 3), Is.EqualTo(2));
        }
    }
}
