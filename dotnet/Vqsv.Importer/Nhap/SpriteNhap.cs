using System;
using System.Collections.Generic;
using System.IO;
using Vqsv.Core.Data;

namespace Vqsv.Importer.Nhap
{
    /// <summary>Đọc script/original/sprite.mid và spr/original/spr_N_all(r), vẽ cell như vqsv.render.SpriteAnimator.drawCell.</summary>
    public static class SpriteNhap
    {
        public const int MsMoiTick = 66; // gốc: vqsv.core.GameConfig.ORIGINAL_TICK_MILLIS

        // gốc: vqsv.resource.BinaryTables.readShortRows (dùng cho vqsv.render.SpriteTable)
        public static int[][] DocBangSprite(byte[] d)
        {
            var r = new DocBe(d);
            int n = r.S16();
            if (n < 0) throw new InvalidDataException("Số hàng âm trong sprite.mid: " + n);
            var o = new int[n][];
            for (int i = 0; i < n; i++)
            {
                int len = r.S16();
                if (len < 0) throw new InvalidDataException("Độ dài hàng âm ở hàng " + i);
                o[i] = new int[len];
                for (int k = 0; k < len; k++) o[i][k] = r.S16();
            }
            return o;
        }

        private sealed class ConTro { public int Vt; }

        // gốc: vqsv.render.SpriteData.readShort
        private static int S16(byte[] d, ConTro c)
        {
            if (c.Vt + 2 > d.Length) throw new EndOfStreamException("Hết dữ liệu sprite tại byte " + c.Vt);
            int v = (short)((d[c.Vt] << 8) | d[c.Vt + 1]);
            c.Vt += 2;
            return v;
        }

        // gốc: vqsv.render.SpriteData.readFlat
        private static int[] DocFlat(byte[] d, ConTro c, out int rong)
        {
            int n = S16(d, c);
            rong = S16(d, c);
            if (n == 0) return null;
            var o = new int[n * rong];
            for (int i = 0; i < o.Length; i++) o[i] = S16(d, c);
            return o;
        }

        // gốc: vqsv.render.SpriteData.readMatrix
        private static int[][] DocMatrix(byte[] d, ConTro c, out int rong)
        {
            int n = S16(d, c);
            rong = S16(d, c);
            if (n == 0) return null;
            var o = new int[n][];
            for (int i = 0; i < n; i++)
            {
                int k = S16(d, c);
                o[i] = new int[k * rong];
                for (int j = 0; j < o[i].Length; j++) o[i][j] = S16(d, c);
            }
            return o;
        }

        private static int[][][] TachNhom(int[][] hang, int rong)
        {
            if (hang == null) return null;
            var o = new int[hang.Length][][];
            for (int i = 0; i < hang.Length; i++)
            {
                o[i] = new int[hang[i].Length / rong][];
                for (int k = 0; k < o[i].Length; k++)
                {
                    o[i][k] = new int[rong];
                    Array.Copy(hang[i], k * rong, o[i][k], 0, rong);
                }
            }
            return o;
        }

        // gốc: vqsv.render.SpriteData.masksByCell
        private static int[][] MaskTheoCell(int[] flat, int soCell, string ten, BaoCao bc)
        {
            if (flat == null) return null;
            var o = new int[soCell][];
            for (int i = 0; i + 4 < flat.Length; i += 5)
            {
                int c = flat[i];
                if (c < 0 || c >= soCell)
                {
                    bc.ThemLoi(ten + ": mask trỏ tới cell " + c + " không có (gốc bỏ qua)");
                    continue;
                }
                var cu = o[c] ?? new int[0];
                var moi = new int[cu.Length + 4];
                Array.Copy(cu, moi, cu.Length);
                Array.Copy(flat, i + 1, moi, cu.Length, 4);
                o[c] = moi;
            }
            return o;
        }

        // gốc: vqsv.render.SpriteData.load (khối frames, cells, anim, collision, hit)
        public static SpriteDuLieu DocSprite(byte[] d, int chiSo, int sprId, int[] anhId, BaoCao bc)
        {
            string ten = "spr_" + sprId + "_all(r)";
            var c = new ConTro();
            int[] frFlat = DocFlat(d, c, out int wF);
            int[][] cellHang = DocMatrix(d, c, out int wC);
            int[][] animHang = DocMatrix(d, c, out int wA);
            int[] colFlat = DocFlat(d, c, out int wCol);
            int[] hitFlat = DocFlat(d, c, out int wHit);
            if (c.Vt != d.Length) bc.ThemLoi(ten + ": còn " + (d.Length - c.Vt) + " byte chưa đọc");
            if (wF != 5 || wC != 4 || wA != 2 || (colFlat != null && wCol != 5) || (hitFlat != null && wHit != 5))
                throw new InvalidDataException(ten + ": độ rộng cột lạ " + wF + "," + wC + "," + wA + "," + wCol + "," + wHit);
            int soFrame = frFlat == null ? 0 : frFlat.Length / 5;
            var frames = new int[soFrame][];
            for (int i = 0; i < soFrame; i++) { frames[i] = new int[5]; Array.Copy(frFlat, i * 5, frames[i], 0, 5); }
            var cells = TachNhom(cellHang, 4) ?? new int[0][][];
            var s = new SpriteDuLieu
            {
                nguon = "spr/original/" + ten + " + script/original/sprite.mid hàng " + chiSo,
                chiSo = chiSo,
                sprId = sprId,
                anhId = anhId,
                anh = Array.ConvertAll(anhId, x => "img_" + x),
                msMoiTick = MsMoiTick,
                frames = frames,
                cells = cells,
                anim = TachNhom(animHang, 2) ?? new int[0][][],
                collision = MaskTheoCell(colFlat, cells.Length, ten, bc),
                hit = MaskTheoCell(hitFlat, cells.Length, ten, bc)
            };
            return s;
        }

        /// <summary>Kiểm tham chiếu: frameIdx, cellIdx, slot ảnh, mảnh nằm trong ảnh.</summary>
        public static void Kiem(SpriteDuLieu s, Anh[] anh, BaoCao bc)
        {
            string ten = "sprite " + s.chiSo;
            for (int i = 0; i < s.frames.Length; i++)
            {
                int[] f = s.frames[i];
                if (f[0] < 0 || f[0] >= anh.Length || anh[f[0]] == null) { bc.ThemLoi(ten + " mảnh " + i + ": slot ảnh " + f[0] + " không có"); continue; }
                if (f[3] > 0 && f[4] > 0 && (f[1] < 0 || f[2] < 0 || f[1] + f[3] > anh[f[0]].Rong || f[2] + f[4] > anh[f[0]].Cao))
                    bc.ThemLoi(ten + " mảnh " + i + ": " + string.Join(",", f) + " ra ngoài ảnh " + s.anh[f[0]]);
            }
            for (int c = 0; c < s.cells.Length; c++)
                foreach (int[] m in s.cells[c])
                    if (m[0] < 0 || m[0] >= s.frames.Length) bc.ThemLoi(ten + " cell " + c + ": mảnh " + m[0] + " không có");
            for (int a = 0; a < s.anim.Length; a++)
                foreach (int[] k in s.anim[a])
                    if (k[1] < 0 || k[1] >= s.cells.Length) bc.ThemLoi(ten + " anim " + a + ": cell " + k[1] + " không có");
        }

        // gốc: vqsv.render.SpriteAnimator.drawCell + drawRegion
        public static void VeCell(Anh dich, SpriteDuLieu s, Anh[] anh, int cell, int X, int Y, int flip)
        {
            if (cell < 0 || cell >= s.cells.Length) return;
            int[] bang = flip == 1 ? new[] { 2, 4, 1, 7, 0, 5, 3, 6 } : new[] { 0, 5, 3, 6, 2, 4, 1, 7 };
            foreach (int[] m in s.cells[cell])
            {
                int f = m[0];
                if (f < 0 || f >= s.frames.Length) continue;
                int[] fr = s.frames[f];
                int t = bang[m[3] & 7];
                int x, y = Y + m[2];
                if (flip == 1)
                {
                    int ww = m[3] % 2 == 1 ? fr[4] : fr[3]; // Java %: flag âm cho -1, giữ nguyên như gốc
                    x = X - m[1] - ww;
                }
                else x = X + m[1];
                if (fr[3] <= 0 || fr[4] <= 0) continue;
                Anh nguon = fr[0] >= 0 && fr[0] < anh.Length ? anh[fr[0]] : null;
                if (nguon == null) continue; // gốc ném IllegalStateException; đã báo ở Kiem
                if (fr[1] < 0 || fr[2] < 0 || fr[1] + fr[3] > nguon.Rong || fr[2] + fr[4] > nguon.Cao) continue;
                dich.VeSrcOver(nguon.CatVaBienDoi(fr[1], fr[2], fr[3], fr[4], t), x, y);
            }
        }

        /// <summary>Ảnh mọi cell giống SpriteMapGolden: hàng trên flip=0 gốc (32+64i, 56), hàng dưới flip=1 gốc (32+64i, 120).</summary>
        public static Anh VeMoiCell(SpriteDuLieu s, Anh[] anh)
        {
            int n = s.cells.Length;
            var o = new Anh(Math.Max(1, 64 * n), 128);
            for (int i = 0; i < n; i++)
            {
                VeCell(o, s, anh, i, 32 + 64 * i, 56, 0);
                VeCell(o, s, anh, i, 32 + 64 * i, 120, 1);
            }
            return o;
        }

        /// <summary>Chạy hoạt ảnh như SpriteAnimator.setState rồi tick (endBehavior -1, lặp). Trả chuỗi cursor:cell trước mỗi tick.</summary>
        // gốc: vqsv.render.SpriteAnimator.setState / tick / resetDelay
        public static List<string> ChayAnim(SpriteDuLieu s, int state, int soTick)
        {
            if (state < 0 || state >= s.anim.Length) state = 0;
            var a = s.anim[state];
            int cursor = 0, delay = Math.Max(0, a[0][0] - 1);
            var o = new List<string>();
            for (int i = 0; i < soTick; i++)
            {
                o.Add(cursor + ":" + a[cursor][1]);
                if (delay > 0) { delay--; continue; }
                cursor++;
                if (cursor >= a.Length) cursor = 0;
                delay = Math.Max(0, a[cursor][0] - 1);
            }
            return o;
        }
    }
}
