using System;
using System.IO;
using Vqsv.Core.Data;

namespace Vqsv.Importer.Nhap
{
    /// <summary>Lệnh thử G0-04: nhập 1 bản đồ, 1 sprite, vẽ xem trước và so với ảnh golden do class gốc vẽ.</summary>
    public static class LenhThu
    {
        public static int ThuMap(DuongDan dd, string ten)
        {
            int id = int.Parse(ten.StartsWith("map_") ? ten.Substring(4) : ten);
            var bc = new BaoCao("thu-map map_" + id);
            try
            {
                BanDoData map = BanDoNhap.DocMap(File.ReadAllBytes(dd.MapGoc(id)), id, bc);
                int[][] modInfo = BanDoNhap.DocModInfo(File.ReadAllBytes(dd.ModInfoGoc));
                if (map.modId < 0 || map.modId >= modInfo.Length) throw new InvalidDataException("modInfo không có mod " + map.modId);
                TileSetData ts = BanDoNhap.DocTileSet(File.ReadAllBytes(dd.ModGoc(map.modId)), map.modId, modInfo[map.modId]);
                Anh[] anh = NapAnh(dd, ts.anhId, bc);
                BanDoNhap.Kiem(map, ts, anh, bc);

                JsonGhi.GhiFile(map, Path.Combine(dd.Content, "maps", "map_" + id + ".json"));
                JsonGhi.GhiFile(ts, Path.Combine(dd.Content, "tileset", "mod_" + map.modId + ".json"));
                bc.SoMuc = 2 + ChepAnh(dd, ts.anhId);

                Anh xem = BanDoNhap.VeGolden(map, ts, anh, 1, 3);
                string ra = Path.Combine(dd.XemTruoc, "map_" + id + ".png");
                Png.Ghi(xem, ra);
                Console.WriteLine("map_" + id + ": " + map.rongO + "x" + map.caoO + " ô, mod " + map.modId + ", lớp " + string.Join("/", Array.ConvertAll(map.lop, l => l.soBanGhi)));
                SoGolden(Path.Combine(dd.Golden, "map_" + id + "_layers123.png"), xem, bc);
            }
            catch (Exception e)
            {
                bc.ThemLoi("map_" + id + ": " + e.Message);
            }
            return KetThuc(dd, bc);
        }

        public static int ThuSprite(DuongDan dd, int chiSo)
        {
            var bc = new BaoCao("thu-sprite " + chiSo);
            try
            {
                int[][] bang = SpriteNhap.DocBangSprite(File.ReadAllBytes(dd.BangSpriteGoc));
                if (chiSo < 0 || chiSo >= bang.Length) throw new InvalidDataException("sprite.mid không có hàng " + chiSo);
                int[] hang = bang[chiSo];
                if (hang.Length < 2 || hang[0] < 0)
                    throw new NotSupportedException("hàng " + chiSo + " = [" + string.Join(",", hang) + "]: cần bảng dự phòng SpriteAnimator.fallbackImageMappings, chưa làm");
                int sprId = hang[0];
                int[] anhId = new int[hang.Length - 1];
                Array.Copy(hang, 1, anhId, 0, anhId.Length);
                SpriteDuLieu s = SpriteNhap.DocSprite(File.ReadAllBytes(dd.SprGoc(sprId)), chiSo, sprId, anhId, bc);
                Anh[] anh = NapAnh(dd, anhId, bc);
                SpriteNhap.Kiem(s, anh, bc);

                JsonGhi.GhiFile(s, Path.Combine(dd.Content, "sprites", "spr_" + chiSo + ".json"));
                bc.SoMuc = 1 + ChepAnh(dd, anhId);

                Anh xem = SpriteNhap.VeMoiCell(s, anh);
                Png.Ghi(xem, Path.Combine(dd.XemTruoc, "spr_" + chiSo + "_cells.png"));
                Console.WriteLine("sprite " + chiSo + " (spr_" + sprId + "): " + s.frames.Length + " frames, " + s.cells.Length + " cells, " + s.anim.Length + " anims");
                SoGolden(Path.Combine(dd.Golden, "spr_index" + chiSo + "_cells.png"), xem, bc);
            }
            catch (Exception e)
            {
                bc.ThemLoi("sprite " + chiSo + ": " + e.Message);
            }
            return KetThuc(dd, bc);
        }

        private static Anh[] NapAnh(DuongDan dd, int[] ids, BaoCao bc)
        {
            var o = new Anh[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                string p = dd.ImgGoc(ids[i]);
                if (!File.Exists(p)) { bc.ThemLoi("thiếu ảnh img_" + ids[i] + " (" + Path.GetFileName(p) + ")"); continue; }
                o[i] = Png.Doc(p);
            }
            return o;
        }

        /// <summary>Chép nguyên byte PNG gốc vào Content/anh/img_N.png (giữ palette, tRNS). Trả số ảnh đã chép.</summary>
        private static int ChepAnh(DuongDan dd, int[] ids)
        {
            string thuMuc = Path.Combine(dd.Content, "anh");
            Directory.CreateDirectory(thuMuc);
            int n = 0;
            foreach (int id in ids)
            {
                string p = dd.ImgGoc(id);
                if (!File.Exists(p)) continue;
                File.Copy(p, Path.Combine(thuMuc, "img_" + id + ".png"), true);
                n++;
            }
            return n;
        }

        private static void SoGolden(string golden, Anh xem, BaoCao bc)
        {
            if (!File.Exists(golden)) { bc.ThemGhiChu("không có golden " + Path.GetFileName(golden) + ", bỏ qua so ảnh"); return; }
            Anh g = Png.Doc(golden);
            if (g.Rong != xem.Rong || g.Cao != xem.Cao)
            {
                bc.ThemLoi("kích thước khác golden: " + xem.Rong + "x" + xem.Cao + " so với " + g.Rong + "x" + g.Cao);
                Console.WriteLine("so golden: KHÁC KÍCH THƯỚC");
                return;
            }
            int lech = DemLech(g, xem, out string dau);
            string kq = "so golden " + Path.GetFileName(golden) + ": " + lech + "/" + g.Px.Length + " pixel lệch" + (lech > 0 ? ", đầu tiên " + dau : "");
            Console.WriteLine(kq);
            if (lech > 0) bc.ThemLoi(kq); else bc.ThemGhiChu(kq);
        }

        public static int DemLech(Anh a, Anh b, out string dau)
        {
            int n = 0;
            dau = null;
            for (int i = 0; i < a.Px.Length; i++)
                if (a.Px[i] != b.Px[i])
                {
                    if (n == 0) dau = "(" + (i % a.Rong) + "," + (i / a.Rong) + ") golden " + a.Px[i].ToString("X8") + " ra " + b.Px[i].ToString("X8");
                    n++;
                }
            return n;
        }

        private static int KetThuc(DuongDan dd, BaoCao bc)
        {
            bc.Ghi(dd.BaoCao);
            Console.WriteLine(bc.Lenh + ": " + bc.SoMuc + " mục, " + bc.Loi.Count + " lỗi. Báo cáo: build/nhap-lieu-bao-cao.md");
            foreach (string l in bc.Loi) Console.WriteLine("  LỖI: " + l);
            return bc.Loi.Count == 0 ? 0 : 1;
        }
    }
}
