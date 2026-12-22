using System;
using System.Collections.Generic;
using System.IO;
using Vqsv.Core.Data;

namespace Vqsv.Importer.Nhap
{
    /// <summary>Đọc map_N.mid, modInfo.mid, mod_K.mid và vẽ xem trước như vqsv.render.MapRenderer.</summary>
    public static class BanDoNhap
    {
        // gốc: vqsv.render.GameMap.load
        public static BanDoData DocMap(byte[] d, int id, BaoCao bc)
        {
            var r = new DocBe(d);
            int compact = r.S8();
            int modId = r.S8();
            int w = compact == 1 ? r.S8() : r.S16();
            int h = compact == 1 ? r.S8() : r.S16();
            int tile = r.S8();
            int soLop = r.S8();
            var map = new BanDoData
            {
                nguon = "map/original/map_" + id + ".mid",
                id = id,
                modId = modId,
                tileset = "mod_" + modId,
                rongO = w,
                caoO = h,
                kichThuocO = tile,
                lop = new LopBanDoData[soLop]
            };
            for (int k = 0; k < soLop; k++)
            {
                int chiSo = r.S8();
                int kieu = r.S8();
                int count = r.S16() & 0xFFFF;
                if (kieu < 0 || kieu > 4)
                    throw new InvalidDataException("Unsupported map layer type " + kieu + " (map_" + id + ", lớp " + chiSo + ")");
                var lop = new LopBanDoData { chiSo = chiSo, kieu = kieu, soBanGhi = count };
                bool dac = kieu == 0 || kieu == 1;
                if (dac)
                {
                    lop.luoi = new int[h][];
                    for (int y = 0; y < h; y++) { lop.luoi[y] = new int[w]; for (int x = 0; x < w; x++) lop.luoi[y][x] = -1; }
                }
                else lop.vat = new int[count][];
                for (int i = 0; i < count; i++)
                {
                    int a = compact == 1 ? r.S8() : r.S16();
                    int b = compact == 1 ? r.S8() : r.S16();
                    int raw = r.S16();
                    if (dac)
                    {
                        if (a < 0 || a >= w || b < 0 || b >= h)
                        {
                            bc.ThemLoi("map_" + id + " lớp " + chiSo + ": ô (" + a + "," + b + ") ngoài lưới " + w + "x" + h);
                            continue;
                        }
                        // kiểu 1 giữ nguyên raw (cả bit cờ), kiểu 0 chỉ lấy 12 bit thấp
                        lop.luoi[b][a] = kieu == 1 ? raw : (short)(raw & 0x0FFF);
                    }
                    else
                        lop.vat[i] = new[] { raw & 0x0FFF, a, b, (raw & 0x7000) >> 12 };
                }
                if (chiSo < 0 || chiSo >= soLop || map.lop[chiSo] != null)
                    throw new InvalidDataException("map_" + id + ": chỉ số lớp " + chiSo + " sai hoặc trùng");
                map.lop[chiSo] = lop;
            }
            if (r.ConLai != 0)
                bc.ThemGhiChu("map_" + id + ": thừa " + r.ConLai + " byte cuối file (GameMap không đọc), đúng như docs.");
            return map;
        }

        // gốc: vqsv.render.MapModInfo.load
        public static int[][] DocModInfo(byte[] d)
        {
            var r = new DocBe(d);
            int n = r.S8();
            var o = new int[n][];
            for (int i = 0; i < n; i++)
            {
                int c = r.S8();
                o[i] = new int[c];
                for (int k = 0; k < c; k++) o[i][k] = r.S16();
            }
            return o;
        }

        // gốc: vqsv.render.TileSet.load
        public static TileSetData DocTileSet(byte[] d, int modId, int[] anhId)
        {
            var r = new DocBe(d);
            int n = r.S16();
            var ts = new TileSetData
            {
                nguon = "mod/original/mod_" + modId + ".mid + mod/original/modInfo.mid",
                modId = modId,
                anhId = anhId,
                anh = Array.ConvertAll(anhId, x => "img_" + x),
                rect = new int[n][]
            };
            for (int i = 0; i < n; i++)
                ts.rect[i] = new[] { r.S8(), r.S16(), r.S16(), r.S16(), r.S16() };
            if (r.ConLai != 0) throw new InvalidDataException("mod_" + modId + ": thừa " + r.ConLai + " byte");
            return ts;
        }

        /// <summary>Kiểm tham chiếu: tile id trong tileset, slot ảnh có, rect nằm trong ảnh.</summary>
        public static void Kiem(BanDoData map, TileSetData ts, Anh[] anh, BaoCao bc)
        {
            for (int i = 0; i < ts.rect.Length; i++)
            {
                int[] q = ts.rect[i];
                if (q[0] < 0 || q[0] >= anh.Length || anh[q[0]] == null)
                    bc.ThemLoi(ts.TenMod() + " rect " + i + ": slot ảnh " + q[0] + " không có");
                else if (q[1] < 0 || q[2] < 0 || q[1] + q[3] > anh[q[0]].Rong || q[2] + q[4] > anh[q[0]].Cao)
                    bc.ThemLoi(ts.TenMod() + " rect " + i + ": " + string.Join(",", q) + " ra ngoài ảnh " + ts.anh[q[0]]);
            }
            var daBao = new HashSet<int>();
            foreach (var lop in map.lop)
            {
                if (lop == null || lop.chiSo == 0) continue; // lớp 0 là địa hình, không tra tileset
                IEnumerable<int> ids = lop.luoi != null ? LayIdLuoi(lop) : LayIdVat(lop);
                foreach (int t in ids)
                    if ((t < 0 || t >= ts.rect.Length) && daBao.Add(t))
                        bc.ThemLoi("map_" + map.id + " lớp " + lop.chiSo + ": tile " + t + " ngoài tileset mod_" + map.modId + " (" + ts.rect.Length + " rect)");
            }
        }

        private static string TenMod(this TileSetData ts) => "mod_" + ts.modId;

        private static IEnumerable<int> LayIdLuoi(LopBanDoData lop)
        {
            foreach (int[] hang in lop.luoi)
                foreach (int v in hang)
                    if (v != -1) yield return lop.kieu == 0 ? v : v & 0x0FFF;
        }

        private static IEnumerable<int> LayIdVat(LopBanDoData lop)
        {
            foreach (int[] v in lop.vat) yield return v[0];
        }

        private static readonly int[] TRANSFORM = { 0, 5, 3, 6, 2, 4, 1, 7 };

        /// <summary>
        /// Vẽ các lớp [tuLop..denLop] cả bản đồ, đúng như SpriteMapGolden: 4 khung camera 240x320 ở 4 góc,
        /// mỗi khung vẽ renderLayerFull lên nền trong suốt rồi chép đè (Src) vào ảnh lớn.
        /// </summary>
        public static Anh VeGolden(BanDoData map, TileSetData ts, Anh[] anh, int tuLop, int denLop)
        {
            int mw = map.rongO * map.kichThuocO, mh = map.caoO * map.kichThuocO;
            var full = new Anh(mw, mh);
            int[][] cams = { new[] { 0, 0 }, new[] { mw - 240, 0 }, new[] { 0, mh - 320 }, new[] { mw - 240, mh - 320 } };
            foreach (int[] c in cams)
            {
                // gốc: vqsv.render.MapRenderer.setCamera
                int camX = Math.Max(0, Math.Min(Math.Max(0, mw - 240), c[0]));
                int camY = Math.Max(0, Math.Min(Math.Max(0, mh - 320), c[1]));
                var v = new Anh(240, 320);
                for (int L = tuLop; L <= denLop; L++) VeLop(v, map, ts, anh, L, camX, camY);
                full.VeSrc(v, camX, camY);
            }
            return full;
        }

        // gốc: vqsv.render.MapRenderer.renderLayerFull / renderDenseLayer / renderSparseLayer
        public static void VeLop(Anh dich, BanDoData map, TileSetData ts, Anh[] anh, int chiSo, int camX, int camY)
        {
            if (chiSo < 0 || chiSo >= map.lop.Length) return;
            var lop = map.lop[chiSo];
            int tw = map.kichThuocO, th = map.kichThuocO;
            if (lop.kieu == 0 || lop.kieu == 1)
            {
                int x0 = Math.Max(0, camX / tw), y0 = Math.Max(0, camY / th);
                int x1 = Math.Min(map.rongO, (camX + 240) / tw + 2), y1 = Math.Min(map.caoO, (camY + 320) / th + 2);
                for (int cx = x0; cx < x1; cx++)
                    for (int cy = y0; cy < y1; cy++)
                    {
                        int v = lop.luoi[cy][cx];
                        if (v == -1) continue;
                        int id = lop.kieu == 0 ? v : v & 0x0FFF;
                        int flag = lop.kieu == 0 ? 0 : (v & 0x7000) >> 12;
                        VeO(dich, ts, anh, id, flag, cx * tw - camX, cy * th - camY);
                    }
            }
            else
            {
                foreach (int[] o in lop.vat)
                {
                    int[] q = ts.rect[o[0]];
                    int px = o[1] * tw, py = o[2] * th;
                    if (px + q[3] >= camX && py + q[4] >= camY && px <= camX + 240 && py <= camY + 320)
                        VeO(dich, ts, anh, o[0], o[3], px - camX, py - camY);
                }
            }
        }

        // gốc: vqsv.render.MapRenderer.drawTile
        private static void VeO(Anh dich, TileSetData ts, Anh[] anh, int id, int flag, int x, int y)
        {
            if (id < 0 || id >= ts.rect.Length) return; // đã báo ở Kiem
            int[] q = ts.rect[id];
            Anh nguon = anh[q[0]];
            if (nguon == null || q[1] < 0 || q[2] < 0 || q[1] + q[3] > nguon.Rong || q[2] + q[4] > nguon.Cao) return; // đã báo ở Kiem
            dich.VeSrcOver(nguon.CatVaBienDoi(q[1], q[2], q[3], q[4], TRANSFORM[flag]), x, y);
        }
    }
}
