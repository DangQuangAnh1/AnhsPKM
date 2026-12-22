using System;
using System.IO;
using System.IO.Compression;

namespace Vqsv.Importer.Nhap
{
    /// <summary>
    /// Đọc và ghi PNG bằng System.IO.Compression, không cần thư viện ngoài.
    /// Đọc: bit depth 8, không interlace, color type 0/2/3/4/6 (game gốc chỉ có 3 và 6).
    /// Kết quả giống getRGB của ImageIO: ARGB không nhân trước, palette lấy alpha từ tRNS.
    /// Không áp gAMA/iCCP, giống ImageIO.
    /// </summary>
    public static class Png
    {
        private static readonly byte[] ChuKy = { 137, 80, 78, 71, 13, 10, 26, 10 };

        public static Anh Doc(string duongDan) => Doc(File.ReadAllBytes(duongDan));

        public static Anh Doc(byte[] d)
        {
            for (int i = 0; i < 8; i++)
                if (d[i] != ChuKy[i]) throw new InvalidDataException("Không phải PNG");
            int p = 8, w = 0, h = 0, bd = 0, ct = 0, il = 0;
            uint[] palette = null;
            byte[] trns = null;
            var idat = new MemoryStream();
            while (p < d.Length)
            {
                int len = (d[p] << 24) | (d[p + 1] << 16) | (d[p + 2] << 8) | d[p + 3];
                string t = System.Text.Encoding.ASCII.GetString(d, p + 4, 4);
                int s = p + 8;
                if (t == "IHDR")
                {
                    w = Be32(d, s); h = Be32(d, s + 4); bd = d[s + 8]; ct = d[s + 9]; il = d[s + 12];
                }
                else if (t == "PLTE")
                {
                    palette = new uint[len / 3];
                    for (int i = 0; i < palette.Length; i++)
                        palette[i] = 0xFF000000u | ((uint)d[s + 3 * i] << 16) | ((uint)d[s + 3 * i + 1] << 8) | d[s + 3 * i + 2];
                }
                else if (t == "tRNS") { trns = new byte[len]; Array.Copy(d, s, trns, 0, len); }
                else if (t == "IDAT") idat.Write(d, s, len);
                else if (t == "IEND") break;
                p = s + len + 4;
            }
            if (bd != 8 || il != 0) throw new NotSupportedException("PNG bit depth " + bd + ", interlace " + il + " chưa hỗ trợ");
            int kenh;
            switch (ct)
            {
                case 0: kenh = 1; break;
                case 2: kenh = 3; break;
                case 3: kenh = 1; break;
                case 4: kenh = 2; break;
                case 6: kenh = 4; break;
                default: throw new NotSupportedException("PNG color type " + ct);
            }
            if (ct == 3 && trns != null)
                for (int i = 0; i < trns.Length && i < palette.Length; i++)
                    palette[i] = (palette[i] & 0x00FFFFFFu) | ((uint)trns[i] << 24);

            int stride = w * kenh;
            byte[] raw = new byte[(stride + 1) * h];
            idat.Position = 0;
            using (var z = new ZLibStream(idat, CompressionMode.Decompress))
            {
                int doc = 0;
                while (doc < raw.Length)
                {
                    int n = z.Read(raw, doc, raw.Length - doc);
                    if (n <= 0) throw new InvalidDataException("IDAT thiếu dữ liệu");
                    doc += n;
                }
            }
            byte[] px = BoLoc(raw, h, stride, kenh);
            var anh = new Anh(w, h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int o = y * stride + x * kenh;
                    uint c;
                    switch (ct)
                    {
                        case 3:
                            c = px[o] < palette.Length ? palette[px[o]] : 0xFF000000u;
                            break;
                        case 0:
                            c = 0xFF000000u | ((uint)px[o] * 0x010101u);
                            if (trns != null && trns.Length >= 2 && px[o] == trns[1]) c &= 0x00FFFFFFu;
                            break;
                        case 4:
                            c = ((uint)px[o + 1] << 24) | ((uint)px[o] * 0x010101u);
                            break;
                        case 2:
                            c = 0xFF000000u | ((uint)px[o] << 16) | ((uint)px[o + 1] << 8) | px[o + 2];
                            if (trns != null && trns.Length >= 6 && px[o] == trns[1] && px[o + 1] == trns[3] && px[o + 2] == trns[5]) c &= 0x00FFFFFFu;
                            break;
                        default:
                            c = ((uint)px[o + 3] << 24) | ((uint)px[o] << 16) | ((uint)px[o + 1] << 8) | px[o + 2];
                            break;
                    }
                    anh.Px[y * w + x] = c;
                }
            return anh;
        }

        private static byte[] BoLoc(byte[] raw, int h, int stride, int bpp)
        {
            byte[] o = new byte[stride * h];
            for (int y = 0; y < h; y++)
            {
                int f = raw[y * (stride + 1)];
                int src = y * (stride + 1) + 1, dst = y * stride, tren = dst - stride;
                for (int i = 0; i < stride; i++)
                {
                    int a = i >= bpp ? o[dst + i - bpp] : 0;
                    int b = y > 0 ? o[tren + i] : 0;
                    int c = (i >= bpp && y > 0) ? o[tren + i - bpp] : 0;
                    int v = raw[src + i];
                    switch (f)
                    {
                        case 0: break;
                        case 1: v += a; break;
                        case 2: v += b; break;
                        case 3: v += (a + b) >> 1; break;
                        case 4: v += Paeth(a, b, c); break;
                        default: throw new InvalidDataException("PNG filter " + f);
                    }
                    o[dst + i] = (byte)v;
                }
            }
            return o;
        }

        private static int Paeth(int a, int b, int c)
        {
            int p = a + b - c, pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
            if (pa <= pb && pa <= pc) return a;
            return pb <= pc ? b : c;
        }

        private static int Be32(byte[] d, int s) => (d[s] << 24) | (d[s + 1] << 16) | (d[s + 2] << 8) | d[s + 3];

        /// <summary>Ghi RGBA 8 bit. Cùng ảnh luôn ra cùng byte (lọc cố định Paeth, không ghi chunk thời gian).</summary>
        public static byte[] Ghi(Anh anh)
        {
            int w = anh.Rong, h = anh.Cao, stride = w * 4;
            byte[] px = new byte[stride * h];
            for (int i = 0; i < w * h; i++)
            {
                uint c = anh.Px[i];
                px[i * 4] = (byte)(c >> 16); px[i * 4 + 1] = (byte)(c >> 8); px[i * 4 + 2] = (byte)c; px[i * 4 + 3] = (byte)(c >> 24);
            }
            byte[] raw = new byte[(stride + 1) * h];
            for (int y = 0; y < h; y++)
            {
                raw[y * (stride + 1)] = 4;
                for (int i = 0; i < stride; i++)
                {
                    int a = i >= 4 ? px[y * stride + i - 4] : 0;
                    int b = y > 0 ? px[(y - 1) * stride + i] : 0;
                    int c = (i >= 4 && y > 0) ? px[(y - 1) * stride + i - 4] : 0;
                    raw[y * (stride + 1) + 1 + i] = (byte)(px[y * stride + i] - Paeth(a, b, c));
                }
            }
            var nen = new MemoryStream();
            using (var z = new ZLibStream(nen, CompressionLevel.SmallestSize, true)) z.Write(raw, 0, raw.Length);
            var o = new MemoryStream();
            o.Write(ChuKy, 0, 8);
            byte[] ihdr = new byte[13];
            Ghi32(ihdr, 0, w); Ghi32(ihdr, 4, h); ihdr[8] = 8; ihdr[9] = 6;
            Chunk(o, "IHDR", ihdr);
            Chunk(o, "IDAT", nen.ToArray());
            Chunk(o, "IEND", new byte[0]);
            return o.ToArray();
        }

        public static void Ghi(Anh anh, string duongDan)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(duongDan)));
            File.WriteAllBytes(duongDan, Ghi(anh));
        }

        private static void Ghi32(byte[] b, int o, int v)
        {
            b[o] = (byte)(v >> 24); b[o + 1] = (byte)(v >> 16); b[o + 2] = (byte)(v >> 8); b[o + 3] = (byte)v;
        }

        private static void Chunk(Stream o, string loai, byte[] data)
        {
            byte[] len = new byte[4];
            Ghi32(len, 0, data.Length);
            o.Write(len, 0, 4);
            byte[] t = System.Text.Encoding.ASCII.GetBytes(loai);
            o.Write(t, 0, 4);
            o.Write(data, 0, data.Length);
            uint crc = Crc(t, 0xFFFFFFFFu);
            crc = Crc(data, crc) ^ 0xFFFFFFFFu;
            byte[] cb = new byte[4];
            Ghi32(cb, 0, (int)crc);
            o.Write(cb, 0, 4);
        }

        private static uint[] _bangCrc;

        private static uint Crc(byte[] b, uint c)
        {
            if (_bangCrc == null)
            {
                var t = new uint[256];
                for (uint n = 0; n < 256; n++)
                {
                    uint v = n;
                    for (int k = 0; k < 8; k++) v = (v & 1) != 0 ? 0xEDB88320u ^ (v >> 1) : v >> 1;
                    t[n] = v;
                }
                _bangCrc = t;
            }
            foreach (byte x in b) c = _bangCrc[(c ^ x) & 0xFF] ^ (c >> 8);
            return c;
        }
    }
}
