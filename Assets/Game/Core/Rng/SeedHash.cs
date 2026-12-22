namespace Vqsv.Core
{
    /// <summary>
    /// Trộn hạt giống bằng splitmix64. Dùng cho seedLuot = Hash(seedTran, soLuot).
    /// Hash(seed, n) bằng đầu ra thứ n+1 của splitmix64 khởi từ seed.
    /// </summary>
    public static class SeedHash
    {
        const ulong Gamma = 0x9E3779B97F4A7C15UL;

        public static ulong Hash(ulong seed, long n)
        {
            unchecked
            {
                ulong z = seed + ((ulong)n + 1UL) * Gamma;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }
    }
}
