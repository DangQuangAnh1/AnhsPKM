namespace Vqsv.Core
{
    /// <summary>
    /// PCG32 (pcg32_srandom / pcg32_random của O'Neill). Chỉ dùng phép toán số nguyên không dấu,
    /// nên cùng hạt giống ra cùng dãy trên mọi nền tảng. Bộ sinh mặc định của bản làm lại.
    /// </summary>
    public sealed class Pcg32Rng : RngBase
    {
        const ulong NhanLcg = 6364136223846793005UL;
        public const ulong ChuoiMacDinh = 54UL;

        ulong _state;
        ulong _inc;

        /// <summary>Trạng thái hiện tại, để lưu và khôi phục.</summary>
        public ulong State { get { return _state; } }
        public ulong Inc { get { return _inc; } }

        public Pcg32Rng(ulong seed) : this(seed, ChuoiMacDinh) { }

        public Pcg32Rng(ulong seed, ulong chuoi)
        {
            _state = 0UL;
            _inc = (chuoi << 1) | 1UL;
            NextUInt();
            _state += seed;
            NextUInt();
        }

        Pcg32Rng() { }

        public static Pcg32Rng FromState(ulong state, ulong inc)
        {
            var r = new Pcg32Rng();
            r._state = state;
            r._inc = inc | 1UL;
            return r;
        }

        public uint NextUInt()
        {
            ulong cu = _state;
            _state = unchecked(cu * NhanLcg + _inc);
            uint xorshifted = (uint)(((cu >> 18) ^ cu) >> 27);
            int rot = (int)(cu >> 59);
            return (xorshifted >> rot) | (xorshifted << ((-rot) & 31));
        }

        protected override uint LayRaw()
        {
            return NextUInt();
        }
    }
}
