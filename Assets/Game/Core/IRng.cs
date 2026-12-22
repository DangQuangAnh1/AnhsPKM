using System.Collections.Generic;

namespace Vqsv.Core
{
    /// <summary>
    /// Nguồn ngẫu nhiên có hạt giống. Mọi chỗ cần ngẫu nhiên trong Core đều đi qua đây.
    /// Phải gọi đúng thứ tự và đúng nhãn như bản gốc để chạy lại được file golden.
    /// </summary>
    // gốc: vqsv.battle.model.BattleRandom.next
    public interface IRng
    {
        /// <summary>Số trong [0, bound), ngữ nghĩa giống bản gốc: (nextInt() >>> 1) % bound. bound phải &gt; 0.</summary>
        int Next(string nhan, int bound);

        /// <summary>Số nguyên trong khoảng [min, max). Cài qua Next có nhãn (nhãn rỗng).</summary>
        int Next(int min, int max);

        /// <summary>Bật thì mỗi lần Next có nhãn được ghi vào Trace.</summary>
        bool GhiTrace { get; set; }

        /// <summary>Các lần gọi đã ghi (rỗng nếu chưa bật GhiTrace).</summary>
        IReadOnlyList<RngTraceEntry> Trace { get; }
    }

    /// <summary>Một lần lấy số: nhãn, bound, giá trị trả về. Tương ứng một dòng "RNG TRACE" của bản gốc.</summary>
    public readonly struct RngTraceEntry
    {
        public readonly string Nhan;
        public readonly int Bound;
        public readonly int GiaTri;

        public RngTraceEntry(string nhan, int bound, int giaTri)
        {
            Nhan = nhan;
            Bound = bound;
            GiaTri = giaTri;
        }

        public override string ToString()
        {
            return Nhan + " bound=" + Bound + " return=" + GiaTri;
        }
    }

    /// <summary>Giờ hiện tại, để Core không gọi DateTime.Now.</summary>
    public interface IClock
    {
        long UnixMillis { get; }
    }
}
