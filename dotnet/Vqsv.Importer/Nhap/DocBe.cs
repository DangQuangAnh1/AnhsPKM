using System.IO;

namespace Vqsv.Importer.Nhap
{
    /// <summary>Đọc số big-endian có dấu, như vqsv.resource.BinaryReader (DataInputStream).</summary>
    public sealed class DocBe
    {
        private readonly byte[] _d;
        public int Vitri;

        public DocBe(byte[] d) { _d = d; }

        public int ConLai => _d.Length - Vitri;

        public int S8()
        {
            if (Vitri + 1 > _d.Length) throw new EndOfStreamException("Hết dữ liệu tại byte " + Vitri);
            return (sbyte)_d[Vitri++];
        }

        public int S16()
        {
            if (Vitri + 2 > _d.Length) throw new EndOfStreamException("Hết dữ liệu tại byte " + Vitri);
            int v = (short)((_d[Vitri] << 8) | _d[Vitri + 1]);
            Vitri += 2;
            return v;
        }
    }
}
