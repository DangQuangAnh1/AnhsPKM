using System;

namespace Vqsv.Importer.Nhap
{
    /// <summary>
    /// Ảnh ARGB không nhân trước (như BufferedImage.TYPE_INT_ARGB), dùng để vẽ xem trước giống hệt Java2D.
    /// </summary>
    public sealed class Anh
    {
        public readonly int Rong;
        public readonly int Cao;
        public readonly uint[] Px;

        public Anh(int rong, int cao)
        {
            Rong = rong; Cao = cao; Px = new uint[rong * cao];
        }

        public uint this[int x, int y]
        {
            get => Px[y * Rong + x];
            set => Px[y * Rong + x] = value;
        }

        /// <summary>Cắt (x,y,w,h) rồi áp phép MIDP t, trả ảnh mới (h×w nếu phép đổi trục).</summary>
        // gốc: vqsv.render.MidpTransform.transform (getSubimage rồi setRGB từng điểm)
        public Anh CatVaBienDoi(int sx, int sy, int w, int h, int t)
        {
            bool doiTruc = t == 4 || t == 5 || t == 6 || t == 7;
            var o = new Anh(doiTruc ? h : w, doiTruc ? w : h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int dx, dy;
                    // gốc: vqsv.render.MidpTransform.mapPoint
                    switch (t)
                    {
                        case 0: dx = x; dy = y; break;
                        case 1: dx = x; dy = h - 1 - y; break;
                        case 2: dx = w - 1 - x; dy = y; break;
                        case 3: dx = w - 1 - x; dy = h - 1 - y; break;
                        case 4: dx = y; dy = x; break;
                        case 5: dx = h - 1 - y; dy = x; break;
                        case 6: dx = y; dy = w - 1 - x; break;
                        case 7: dx = h - 1 - y; dy = w - 1 - x; break;
                        default: throw new ArgumentException("Phép MIDP không hỗ trợ: " + t);
                    }
                    o[dx, dy] = this[sx + x, sy + y];
                }
            return o;
        }

        /// <summary>
        /// Vẽ src lên ảnh này tại (x,y) với AlphaComposite.SrcOver, cắt theo biên ảnh đích.
        /// Công thức giống vòng lặp IntArgbToIntArgbSrcOverMaskBlit của JDK (bảng mul8/div8 của AlphaMath.c),
        /// để điểm bán trong suốt ra đúng từng giá trị.
        /// </summary>
        public void VeSrcOver(Anh src, int x, int y)
        {
            for (int sy = 0; sy < src.Cao; sy++)
            {
                int dy = y + sy;
                if (dy < 0 || dy >= Cao) continue;
                for (int sx = 0; sx < src.Rong; sx++)
                {
                    int dx = x + sx;
                    if (dx < 0 || dx >= Rong) continue;
                    int i = dy * Rong + dx;
                    Px[i] = TronSrcOver(src.Px[sy * src.Rong + sx], Px[i]);
                }
            }
        }

        /// <summary>Chép src vào tại (x,y), ghi đè cả alpha (AlphaComposite.Src).</summary>
        public void VeSrc(Anh src, int x, int y)
        {
            for (int sy = 0; sy < src.Cao; sy++)
            {
                int dy = y + sy;
                if (dy < 0 || dy >= Cao) continue;
                for (int sx = 0; sx < src.Rong; sx++)
                {
                    int dx = x + sx;
                    if (dx < 0 || dx >= Rong) continue;
                    Px[dy * Rong + dx] = src.Px[sy * src.Rong + sx];
                }
            }
        }

        public static uint TronSrcOver(uint s, uint d)
        {
            uint resA = s >> 24;
            if (resA == 0) return d;
            if (resA == 255) return s;
            uint resR = Mul8[resA, (s >> 16) & 0xFF];
            uint resG = Mul8[resA, (s >> 8) & 0xFF];
            uint resB = Mul8[resA, s & 0xFF];
            uint dstF = 255 - resA;
            uint dstA = Mul8[dstF, d >> 24];
            resA += dstA;
            resR += Mul8[dstA, (d >> 16) & 0xFF];
            resG += Mul8[dstA, (d >> 8) & 0xFF];
            resB += Mul8[dstA, d & 0xFF];
            if (resA > 0 && resA < 255)
            {
                resR = Div8[resA, resR];
                resG = Div8[resA, resG];
                resB = Div8[resA, resB];
            }
            return (resA << 24) | (resR << 16) | (resG << 8) | resB;
        }

        private static readonly byte[,] Mul8 = TaoMul8();
        private static readonly byte[,] Div8 = TaoDiv8();

        // Theo initAlphaTables (JDK java2d/loops/AlphaMath.c)
        private static byte[,] TaoMul8()
        {
            var t = new byte[256, 256];
            for (uint i = 1; i < 256; i++)
            {
                uint inc = (i << 16) + (i << 8) + i;
                uint val = inc + (1u << 23);
                for (uint j = 1; j < 256; j++)
                {
                    t[i, j] = (byte)(val >> 24);
                    val += inc;
                }
            }
            return t;
        }

        private static byte[,] TaoDiv8()
        {
            var t = new byte[256, 256];
            for (uint i = 1; i < 256; i++)
            {
                uint inc = ((0xFFu << 24) + i / 2) / i;
                uint val = 1u << 23;
                uint j = 0;
                for (; j < i; j++)
                {
                    t[i, j] = (byte)(val >> 24);
                    val += inc;
                }
                for (; j < 256; j++) t[i, j] = 255;
            }
            return t;
        }
    }
}
