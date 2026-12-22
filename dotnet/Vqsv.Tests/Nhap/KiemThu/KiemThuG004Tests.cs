using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Vqsv.Core.Data;
using Vqsv.Importer.Nhap;

namespace Vqsv.Tests.Nhap.KiemThu
{
    /// <summary>
    /// Kiểm độc lập G0-04 (người kiểm tra). So mọi map_0..101 và mọi spr_N_all(r) đọc bằng Vqsv.Importer
    /// với class gốc vqsv.render.GameMap / SpriteMetadata.
    /// Golden: g004-oracle-tatca.txt, sinh bằng build/oracle/KiemG004TatCa.java (Arrays.deepHashCode của từng mảng gốc).
    /// g004-oracle-dump.json: toàn bộ map_0, spr_0, tileset mod 1 sinh bằng build/oracle/KiemG004Dump.java.
    /// </summary>
    public class KiemThuG004Tests
    {
        private static string _goc, _repo;

        private static string Modules()
        {
            if (_goc != null) return _goc;
            string goc = System.Environment.GetEnvironmentVariable("VQSV_GOC") ?? "E:/VQSV/VQSV-Liet-Hoa-Rebuild";
            string m = Path.Combine(goc, "app", "modules");
            if (!Directory.Exists(m)) Assert.Ignore("Không có game gốc ở " + m);
            _goc = m;
            return m;
        }

        private static string Repo()
        {
            if (_repo != null) return _repo;
            string d = TestContext.CurrentContext.TestDirectory;
            while (d != null && !File.Exists(Path.Combine(d, "Vqsv.sln"))) d = Path.GetDirectoryName(d);
            Assert.That(d, Is.Not.Null);
            _repo = d;
            return d;
        }

        private static string Golden(string ten) => Path.Combine(Repo(), "dotnet", "Vqsv.Tests", "Nhap", "KiemThu", ten);

        // java.util.Arrays.hashCode(short[]) / deepHashCode(short[][]), null = 0
        private static int H(int[] a)
        {
            if (a == null) return 0;
            int h = 1;
            unchecked { foreach (int v in a) h = 31 * h + (short)v; }
            return h;
        }

        private static int H(IEnumerable<int[]> a)
        {
            if (a == null) return 0;
            int h = 1;
            unchecked { foreach (int[] r in a) h = 31 * h + H(r); }
            return h;
        }

        private static string HN(int[][] a) => a == null ? "null" : H(a).ToString();

        /// <summary>Lưới gốc là layers[x][y], Content là luoi[y][x]: đổi về [x][y] trước khi băm.</summary>
        private static int[][] ChuyenVi(int[][] luoi, int w, int h)
        {
            var o = new int[w][];
            for (int x = 0; x < w; x++) { o[x] = new int[h]; for (int y = 0; y < h; y++) o[x][y] = luoi[y][x]; }
            return o;
        }

        private static Dictionary<string, string> DongGolden(string loai)
        {
            var d = new Dictionary<string, string>();
            foreach (string l in File.ReadAllLines(Golden("g004-oracle-tatca.txt")))
            {
                if (!l.StartsWith(loai + " ")) continue;
                string[] p = l.Split(' ');
                d[p[1]] = l;
            }
            return d;
        }

        [Test]
        public void MoiMap_GiongClassGoc()
        {
            string mod = Modules();
            var g = DongGolden("map");
            Assert.That(g.Count, Is.EqualTo(102));
            var lech = new List<string>();
            foreach (var kv in g)
            {
                int id = int.Parse(kv.Key);
                var bc = new BaoCao("kiem");
                BanDoData m = BanDoNhap.DocMap(File.ReadAllBytes(Path.Combine(mod, "map", "original", "map_" + id + ".mid")), id, bc);
                var parts = new List<string> { "map", id.ToString(), m.modId.ToString(), m.rongO.ToString(), m.caoO.ToString(), m.kichThuocO.ToString(), m.lop.Length.ToString() };
                foreach (var l in m.lop)
                {
                    int hh = l.luoi != null ? H(ChuyenVi(l.luoi, m.rongO, m.caoO)) : H(l.vat);
                    // layerRecordCount gốc: lớp đặc đếm ô khác -1, lớp thưa là số mục
                    int n = l.luoi != null ? l.luoi.Sum(r => r.Count(v => v != -1)) : l.vat.Length;
                    parts.Add(l.kieu + ":" + n + ":" + hh);
                }
                string ta = string.Join(" ", parts);
                if (ta != kv.Value) lech.Add("gốc: " + kv.Value + "\n  ta: " + ta);
                if (bc.Loi.Count > 0) lech.Add("map_" + id + " báo lỗi: " + string.Join("; ", bc.Loi));
            }
            Assert.That(lech, Is.Empty, string.Join("\n", lech.Take(10)));
        }

        [Test]
        public void MoiSprite_GiongClassGoc()
        {
            string mod = Modules();
            var g = DongGolden("spr");
            Assert.That(g.Count, Is.GreaterThan(300));
            var lech = new List<string>();
            foreach (var kv in g)
            {
                int id = int.Parse(kv.Key);
                var bc = new BaoCao("kiem");
                SpriteDuLieu s = SpriteNhap.DocSprite(File.ReadAllBytes(Path.Combine(mod, "spr", "original", "spr_" + id + "_all(r)")), id, id, new int[0], bc);
                string ta = string.Join(" ", new[] {
                    "spr", id.ToString(), s.frames.Length.ToString(), s.cells.Length.ToString(), s.anim.Length.ToString(),
                    H(s.frames.SelectMany(f => f).ToArray()).ToString(),
                    H(s.cells.Select(c => c.SelectMany(x => x).ToArray())).ToString(),
                    // gốc: BinaryTables.readPackedShortRows trả null khi 0 hàng, animationCount() coi null là 0.
                    // Importer chuẩn hóa thành mảng rỗng: tương đương, băm như null.
                    (s.anim.Length == 0 ? 0 : H(s.anim.Select(a => a.SelectMany(x => x).ToArray()))).ToString(),
                    HN(s.collision), HN(s.hit) });
                if (ta != kv.Value) lech.Add("gốc: " + kv.Value + "\n  ta: " + ta);
            }
            Assert.That(lech, Is.Empty, lech.Count + " sprite lệch:\n" + string.Join("\n", lech.Take(10)));
        }

        [Test]
        public void Map0Spr0Mod1_ToanBoGiongDumpGoc()
        {
            string mod = Modules();
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Golden("g004-oracle-dump.json")));
            var r = doc.RootElement;
            int[] Mang(System.Text.Json.JsonElement e) => e.EnumerateArray().Select(v => v.GetInt32()).ToArray();
            int[][] Mang2(System.Text.Json.JsonElement e) => e.ValueKind == System.Text.Json.JsonValueKind.Null ? null : e.EnumerateArray().Select(Mang).ToArray();

            var m = BanDoNhap.DocMap(File.ReadAllBytes(Path.Combine(mod, "map", "original", "map_0.mid")), 0, new BaoCao("kiem"));
            var lops = r.GetProperty("layers").EnumerateArray().ToArray();
            Assert.That(m.lop.Length, Is.EqualTo(lops.Length));
            for (int i = 0; i < lops.Length; i++)
            {
                int[][] data = Mang2(lops[i].GetProperty("data"));
                if (m.lop[i].luoi != null) Assert.That(ChuyenVi(m.lop[i].luoi, m.rongO, m.caoO), Is.EqualTo(data), "lớp " + i);
                else Assert.That(m.lop[i].vat, Is.EqualTo(data), "lớp " + i);
            }

            var s = SpriteNhap.DocSprite(File.ReadAllBytes(Path.Combine(mod, "spr", "original", "spr_0_all(r)")), 0, 0, new[] { 100 }, new BaoCao("kiem"));
            Assert.That(s.frames.SelectMany(f => f), Is.EqualTo(Mang(r.GetProperty("frames"))));
            Assert.That(s.cells.Select(c => c.SelectMany(x => x).ToArray()), Is.EqualTo(Mang2(r.GetProperty("cells"))));
            Assert.That(s.anim.Select(a => a.SelectMany(x => x).ToArray()), Is.EqualTo(Mang2(r.GetProperty("anims"))));
            Assert.That(s.collision, Is.EqualTo(Mang2(r.GetProperty("coll"))));
            Assert.That(s.hit, Is.Null);

            int[][] mi = BanDoNhap.DocModInfo(File.ReadAllBytes(Path.Combine(mod, "mod", "original", "modInfo.mid")));
            var ts = BanDoNhap.DocTileSet(File.ReadAllBytes(Path.Combine(mod, "mod", "original", "mod_1.mid")), 1, mi[1]);
            Assert.That(ts.anhId, Is.EqualTo(Mang(r.GetProperty("imgs"))));
            Assert.That(ts.rect, Is.EqualTo(Mang2(r.GetProperty("rects"))));
        }

        [Test]
        public void MapCut_BaoLoiRo_KhongTreo()
        {
            byte[] goc = File.ReadAllBytes(Path.Combine(Modules(), "map", "original", "map_0.mid"));
            foreach (int dai in new[] { 0, 1, 5, 9, 100, goc.Length / 2 })
            {
                byte[] cut = goc.Take(dai).ToArray();
                Assert.That(() => BanDoNhap.DocMap(cut, 0, new BaoCao("kiem")), Throws.Exception, "cắt còn " + dai + " byte");
            }
        }

        [Test]
        public void SpriteCut_BaoLoiRo_KhongTreo()
        {
            byte[] goc = File.ReadAllBytes(Path.Combine(Modules(), "spr", "original", "spr_0_all(r)"));
            foreach (int dai in new[] { 0, 1, 3, 50, goc.Length / 2 })
            {
                byte[] cut = goc.Take(dai).ToArray();
                Assert.That(() => SpriteNhap.DocSprite(cut, 0, 0, new[] { 100 }, new BaoCao("kiem")), Throws.Exception, "cắt còn " + dai + " byte");
            }
        }
    }
}
