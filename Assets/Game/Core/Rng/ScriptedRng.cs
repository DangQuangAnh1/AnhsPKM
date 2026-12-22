using System;

namespace Vqsv.Core
{
    /// <summary>Lỗi khi chuỗi số kịch bản không khớp lần gọi: hết số, sai nhãn, số ngoài bound.</summary>
    public sealed class RngScriptException : InvalidOperationException
    {
        public RngScriptException(string thongBao) : base(thongBao) { }
    }

    /// <summary>
    /// Trả lần lượt các số cho trước (giá trị "return" trong randomTrace của bản gốc).
    /// Có thể kèm nhãn mong đợi cho từng số; nhãn null thì không kiểm. Dùng để chạy file golden.
    /// </summary>
    public sealed class ScriptedRng : RngBase
    {
        readonly int[] _so;
        readonly string[] _nhan;
        int _viTri;

        public ScriptedRng(int[] so) : this(so, null) { }

        public ScriptedRng(int[] so, string[] nhanMongDoi)
        {
            if (so == null) throw new ArgumentNullException(nameof(so));
            if (nhanMongDoi != null && nhanMongDoi.Length != so.Length)
                throw new ArgumentException("số nhãn (" + nhanMongDoi.Length + ") khác số giá trị (" + so.Length + ")", nameof(nhanMongDoi));
            _so = (int[])so.Clone();
            _nhan = nhanMongDoi == null ? null : (string[])nhanMongDoi.Clone();
        }

        /// <summary>Đã dùng bao nhiêu số.</summary>
        public int DaDung { get { return _viTri; } }

        /// <summary>Còn lại bao nhiêu số chưa dùng. Test golden nên kiểm bằng 0 khi xong.</summary>
        public int ConLai { get { return _so.Length - _viTri; } }

        protected override int LayGiaTri(string nhan, int bound)
        {
            if (_viTri >= _so.Length)
                throw new RngScriptException("hết số kịch bản ở lần gọi thứ " + (_viTri + 1) + " (nhãn '" + nhan + "', bound " + bound + ")");
            if (_nhan != null && _nhan[_viTri] != null && _nhan[_viTri] != nhan)
                throw new RngScriptException("sai nhãn ở lần gọi thứ " + (_viTri + 1) + ": mong '" + _nhan[_viTri] + "', nhận '" + nhan + "'");
            int v = _so[_viTri];
            if (v < 0 || v >= bound)
                throw new RngScriptException("số " + v + " ngoài [0, " + bound + ") ở lần gọi thứ " + (_viTri + 1) + " (nhãn '" + nhan + "')");
            _viTri++;
            return v;
        }

        protected override uint LayRaw()
        {
            throw new RngScriptException("ScriptedRng không sinh số thô");
        }
    }
}
