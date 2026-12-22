namespace Vqsv.Core
{
    /// <summary>
    /// Viết lại thuật toán LCG 48 bit của java.util.Random (đặc tả công khai trong Javadoc).
    /// Bản gốc dùng new Random(seed).nextInt() trong SourceCompatibleBattleRandom, nên với cùng seed
    /// bộ này ra đúng dãy số như bản gốc: dùng khi bộ đối chiếu cố định seed cho Random.
    /// </summary>
    // gốc: vqsv.battle.model.SourceCompatibleBattleRandom.next (nguồn java.util.Random)
    public sealed class JavaRandomRng : RngBase
    {
        const long NhanLcg = 0x5DEECE66DL;
        const long Cong = 0xBL;
        const long Mat = (1L << 48) - 1;

        long _seed;

        /// <summary>Trạng thái 48 bit hiện tại (đã trộn), để lưu và khôi phục.</summary>
        public long State { get { return _seed; } }

        public JavaRandomRng(long seed)
        {
            _seed = (seed ^ NhanLcg) & Mat;
        }

        JavaRandomRng() { }

        public static JavaRandomRng FromState(long state)
        {
            var r = new JavaRandomRng();
            r._seed = state & Mat;
            return r;
        }

        /// <summary>Giống Random.next(bits).</summary>
        int NextBits(int bits)
        {
            _seed = unchecked(_seed * NhanLcg + Cong) & Mat;
            return (int)((ulong)_seed >> (48 - bits));
        }

        /// <summary>Giống Random.nextInt().</summary>
        public int NextInt()
        {
            return NextBits(32);
        }

        protected override uint LayRaw()
        {
            return unchecked((uint)NextInt());
        }
    }
}
