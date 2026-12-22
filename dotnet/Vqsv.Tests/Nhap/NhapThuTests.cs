using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Vqsv.Core.Data;
using Vqsv.Importer.Nhap;

namespace Vqsv.Tests.Nhap
{
    /// <summary>
    /// G0-04: đọc byte map_0 và spr_0 từ file gốc. Giá trị mong đợi lấy từ oracle
    /// tools/oracle/SpriteMapProbe.java (class gốc) và docs/game-goc/dinh-dang-*.md.
    /// File gốc không nằm trong repo: không có $VQSV_GOC thì test bị bỏ qua.
    /// </summary>
    public class NhapThuTests
    {
        private static DuongDan _dd;

        private static DuongDan Dd()
        {
            if (_dd != null) return _dd;
            string goc = System.Environment.GetEnvironmentVariable("VQSV_GOC") ?? "E:/VQSV/VQSV-Liet-Hoa-Rebuild";
            string modules = Path.Combine(goc, "app", "modules");
            if (!Directory.Exists(modules)) Assert.Ignore("Không có game gốc ở " + modules);
            string d = TestContext.CurrentContext.TestDirectory;
            while (d != null && !File.Exists(Path.Combine(d, "Vqsv.sln"))) d = Path.GetDirectoryName(d);
            Assert.That(d, Is.Not.Null, "không tìm thấy repo");
            _dd = new DuongDan(modules, d);
            return _dd;
        }

        private static BanDoData Map0(BaoCao bc = null)
        {
            return BanDoNhap.DocMap(File.ReadAllBytes(Dd().MapGoc(0)), 0, bc ?? new BaoCao("test"));
        }

        private static TileSetData Mod1()
        {
            int[][] mi = BanDoNhap.DocModInfo(File.ReadAllBytes(Dd().ModInfoGoc));
            return BanDoNhap.DocTileSet(File.ReadAllBytes(Dd().ModGoc(1)), 1, mi[1]);
        }

        private static SpriteDuLieu Spr0(BaoCao bc = null)
        {
            return SpriteNhap.DocSprite(File.ReadAllBytes(Dd().SprGoc(0)), 0, 0, new[] { 100 }, bc ?? new BaoCao("test"));
        }

        /// <summary>terrainAtWorld của gốc: biên và ngoài map là 1, còn lại là lớp 0 tại (px/16, py/16).</summary>
        private static int DiaHinh(BanDoData m, int px, int py)
        {
            int w = m.rongO * m.kichThuocO, h = m.caoO * m.kichThuocO;
            if (px > 0 && px < w && py > 0 && py < h) return m.lop[0].luoi[py / m.kichThuocO][px / m.kichThuocO];
            return 1;
        }

        [Test]
        public void Map0_DauVaLop()
        {
            var bc = new BaoCao("test");
            var m = Map0(bc);
            Assert.That(new[] { m.modId, m.rongO, m.caoO, m.kichThuocO, m.lop.Length }, Is.EqualTo(new[] { 1, 23, 23, 16, 5 }));
            Assert.That(m.lop.Select(l => l.kieu), Is.EqualTo(new[] { 0, 1, 2, 4, 3 }));
            Assert.That(m.lop.Select(l => l.soBanGhi), Is.EqualTo(new[] { 529, 529, 134, 0, 0 }));
            Assert.That(bc.Loi, Is.Empty);
        }

        [Test]
        public void Map0_DiaHinh()
        {
            var m = Map0();
            var dem = new SortedDictionary<int, int>();
            foreach (int[] hang in m.lop[0].luoi) foreach (int v in hang) dem[v] = dem.TryGetValue(v, out int c) ? c + 1 : 1;
            Assert.That(dem, Is.EqualTo(new SortedDictionary<int, int> { { 0, 218 }, { 1, 104 }, { 2, 207 } }));
            // ca kiểm tra trong docs/game-goc/dinh-dang-ban-do.md, chạy bằng class gốc
            var ca = new[] { (0, 0, 1), (1, 1, 1), (8, 8, 1), (40, 40, 1), (100, 100, 2), (184, 200, 1), (367, 367, 1), (368, 10, 1), (200, 300, 0) };
            foreach (var (x, y, mong) in ca) Assert.That(DiaHinh(m, x, y), Is.EqualTo(mong), "terrain(" + x + "," + y + ")");
        }

        [Test]
        public void Map0_LopNenVaVat()
        {
            var m = Map0();
            Assert.That(m.lop[1].luoi[0][0], Is.EqualTo(53));
            Assert.That(m.lop[1].luoi[0][1], Is.EqualTo(54));
            var co = new int[8];
            foreach (int[] hang in m.lop[1].luoi) foreach (int v in hang) co[(v & 0x7000) >> 12]++;
            Assert.That(co, Is.EqualTo(new[] { 347, 27, 12, 21, 65, 15, 13, 29 }));
            Assert.That(m.lop[2].vat.Take(4), Is.EqualTo(new[] { new[] { 35, 5, 0, 0 }, new[] { 36, 6, 0, 0 }, new[] { 5, 10, 0, 0 }, new[] { 6, 11, 0, 4 } }));
            Assert.That(m.lop[3].vat, Is.Empty);
            Assert.That(m.lop[4].vat, Is.Empty);
        }

        [Test]
        public void ModInfoVaTileSet()
        {
            int[][] mi = BanDoNhap.DocModInfo(File.ReadAllBytes(Dd().ModInfoGoc));
            Assert.That(mi.Length, Is.EqualTo(7));
            Assert.That(mi[1], Is.EqualTo(new[] { 0, 3, 4, 12, 13, 5, 214, 10093, 209 }));
            var ts = Mod1();
            Assert.That(ts.rect.Length, Is.EqualTo(167));
            Assert.That(ts.rect[53], Is.EqualTo(new[] { 2, 0, 0, 16, 16 }));
            Assert.That(ts.rect[35], Is.EqualTo(new[] { 1, 224, 16, 16, 16 }));
            Assert.That(ts.rect[5], Is.EqualTo(new[] { 1, 0, 0, 16, 16 }));
        }

        [Test]
        public void BangSprite()
        {
            int[][] b = SpriteNhap.DocBangSprite(File.ReadAllBytes(Dd().BangSpriteGoc));
            Assert.That(b.Length, Is.EqualTo(345));
            Assert.That(b[0], Is.EqualTo(new[] { 0, 100 }));
            Assert.That(b[1], Is.EqualTo(new[] { 1, 101, 100 }));
            Assert.That(b[18], Is.EqualTo(new[] { -1, -1 }));
            Assert.That(b[257], Is.EqualTo(new[] { 257, 800, 801, 802, 803 }));
        }

        [Test]
        public void Spr0_SoLuongVaGiaTri()
        {
            var bc = new BaoCao("test");
            var s = Spr0(bc);
            Assert.That(bc.Loi, Is.Empty);
            Assert.That(s.frames.Length, Is.EqualTo(48));
            Assert.That(s.cells.Length, Is.EqualTo(36));
            Assert.That(s.anim.Length, Is.EqualTo(13));
            Assert.That(s.frames[0], Is.EqualTo(new[] { 0, 0, 0, 27, 25 }));
            Assert.That(s.frames[28], Is.EqualTo(new[] { 0, 87, 15, 6, 8 }));
            Assert.That(s.cells[0].SelectMany(x => x), Is.EqualTo(new[] { 0, -13, -36, 0, 28, -6, -8, 0, 16, -11, -11, 0, 28, 0, -8, 4, 44, -5, -20, 0 }));
            Assert.That(s.anim[0].SelectMany(x => x), Is.EqualTo(new[] { 2, 0, 2, 1 }));
            Assert.That(s.anim[3].SelectMany(x => x), Is.EqualTo(new[] { 2, 6, 2, 0, 2, 7, 2, 0 }));
            Assert.That(s.anim[12].SelectMany(x => x), Is.EqualTo(new[] { 1, 0, 1, 33, 1, 34, 1, 35 }));
            Assert.That(s.collision[0], Is.EqualTo(new[] { -8, -8, 16, 16 }));
            Assert.That(s.hit, Is.Null);
        }

        [Test]
        public void Spr0_Anim3_GiongOracle()
        {
            // oracle: setState(3), 10 lần tick, ghi cursor:cell trước mỗi tick
            Assert.That(string.Join(" ", SpriteNhap.ChayAnim(Spr0(), 3, 10)), Is.EqualTo("0:6 0:6 1:0 1:0 2:7 2:7 3:0 3:0 0:6 0:6"));
        }

        [Test]
        public void Map0_VeGiongGolden()
        {
            var m = Map0();
            var ts = Mod1();
            var anh = ts.anhId.Select(i => Png.Doc(Dd().ImgGoc(i))).ToArray();
            Anh ve = BanDoNhap.VeGolden(m, ts, anh, 1, 3);
            Anh g = Png.Doc(Path.Combine(Dd().Golden, "map_0_layers123.png"));
            Assert.That(new[] { ve.Rong, ve.Cao }, Is.EqualTo(new[] { g.Rong, g.Cao }));
            Assert.That(LenhThu.DemLech(g, ve, out string dau), Is.EqualTo(0), dau);
        }

        [Test]
        public void Spr0_VeGiongGolden()
        {
            Anh ve = SpriteNhap.VeMoiCell(Spr0(), new[] { Png.Doc(Dd().ImgGoc(100)) });
            Anh g = Png.Doc(Path.Combine(Dd().Golden, "spr_index0_cells.png"));
            Assert.That(new[] { ve.Rong, ve.Cao }, Is.EqualTo(new[] { g.Rong, g.Cao }));
            Assert.That(LenhThu.DemLech(g, ve, out string dau), Is.EqualTo(0), dau);
        }

        [Test]
        public void Json_OnDinhVaDocLaiDuoc()
        {
            var m = Map0();
            string a = JsonGhi.ThanhChuoi(m), b = JsonGhi.ThanhChuoi(Map0());
            Assert.That(a, Is.EqualTo(b));
            var lai = System.Text.Json.JsonSerializer.Deserialize<BanDoData>(a, JsonGhi.TuyChonDoc);
            Assert.That(JsonGhi.ThanhChuoi(lai), Is.EqualTo(a));
            var s = Spr0();
            string sa = JsonGhi.ThanhChuoi(s);
            var slai = System.Text.Json.JsonSerializer.Deserialize<SpriteDuLieu>(sa, JsonGhi.TuyChonDoc);
            Assert.That(JsonGhi.ThanhChuoi(slai), Is.EqualTo(sa));
        }
    }

    /// <summary>Phần không cần file gốc: PNG và phép MIDP.</summary>
    public class AnhTests
    {
        [Test]
        public void Png_GhiRoiDocLai()
        {
            var a = new Anh(5, 3);
            for (int i = 0; i < a.Px.Length; i++) a.Px[i] = (uint)(i * 0x01234567) | (i % 3 == 0 ? 0u : 0x80000000u);
            byte[] p1 = Png.Ghi(a), p2 = Png.Ghi(a);
            Assert.That(p1, Is.EqualTo(p2));
            Assert.That(Png.Doc(p1).Px, Is.EqualTo(a.Px));
        }

        [Test]
        public void Midp_BangPhep()
        {
            // ảnh 2x3: giá trị = 10*y + x + 1
            var a = new Anh(2, 3);
            for (int y = 0; y < 3; y++) for (int x = 0; x < 2; x++) a[x, y] = (uint)(10 * y + x + 1);
            // điểm (1,0) (giá trị 2) đi đâu, theo bảng mapPoint ở dinh-dang-sprite.md mục 3
            var mong = new Dictionary<int, (int, int)> {
                { 0, (1, 0) }, { 1, (1, 2) }, { 2, (0, 0) }, { 3, (0, 2) },
                { 4, (0, 1) }, { 5, (2, 1) }, { 6, (0, 0) }, { 7, (2, 0) } };
            foreach (var kv in mong)
            {
                Anh t = a.CatVaBienDoi(0, 0, 2, 3, kv.Key);
                bool doi = kv.Key >= 4;
                Assert.That(new[] { t.Rong, t.Cao }, Is.EqualTo(doi ? new[] { 3, 2 } : new[] { 2, 3 }), "kích thước t=" + kv.Key);
                Assert.That(t[kv.Value.Item1, kv.Value.Item2], Is.EqualTo(2u), "t=" + kv.Key);
            }
        }

        [Test]
        public void SrcOver_LenNenTrong_VaDuc()
        {
            Assert.That(Anh.TronSrcOver(0x00FFFFFFu, 0x12345678u), Is.EqualTo(0x12345678u));
            Assert.That(Anh.TronSrcOver(0xFF102030u, 0x80FFFFFFu), Is.EqualTo(0xFF102030u));
        }
    }
}
