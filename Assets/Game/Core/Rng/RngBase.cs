using System;
using System.Collections.Generic;

namespace Vqsv.Core
{
    /// <summary>
    /// Phần chung của các IRng: kiểm bound, ghi trace, cài Next(min, max).
    /// Lớp con chỉ cần cài LayRaw: trả một số nguyên 32 bit (như Java nextInt()).
    /// </summary>
    public abstract class RngBase : IRng
    {
        readonly List<RngTraceEntry> _trace = new List<RngTraceEntry>();

        public bool GhiTrace { get; set; }

        public IReadOnlyList<RngTraceEntry> Trace { get { return _trace; } }

        // gốc: vqsv.battle.model.SourceCompatibleBattleRandom.next
        public int Next(string nhan, int bound)
        {
            if (bound <= 0)
                throw new ArgumentOutOfRangeException(nameof(bound), "bound phải > 0 (nhãn " + nhan + ", bound " + bound + ")");
            int v = LayGiaTri(nhan, bound);
            if (GhiTrace) _trace.Add(new RngTraceEntry(nhan, bound, v));
            return v;
        }

        public int Next(int min, int max)
        {
            if (max <= min)
                throw new ArgumentOutOfRangeException(nameof(max), "cần max > min (" + min + ", " + max + ")");
            long khoang = (long)max - min;
            if (khoang > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(max), "khoảng quá lớn");
            return min + Next(string.Empty, (int)khoang);
        }

        /// <summary>Mặc định: (raw >>> 1) % bound như bản gốc. ScriptedRng ghi đè.</summary>
        protected virtual int LayGiaTri(string nhan, int bound)
        {
            uint raw = LayRaw();
            return (int)((raw >> 1) % (uint)bound);
        }

        /// <summary>32 bit ngẫu nhiên tiếp theo (bit pattern của Java nextInt()).</summary>
        protected abstract uint LayRaw();
    }
}
