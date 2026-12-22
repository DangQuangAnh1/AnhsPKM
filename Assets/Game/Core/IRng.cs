namespace Vqsv.Core
{
    /// <summary>Nguồn ngẫu nhiên có hạt giống. Mọi chỗ cần ngẫu nhiên trong Core đều đi qua đây.</summary>
    public interface IRng
    {
        /// <summary>Số nguyên trong khoảng [min, max).</summary>
        int Next(int min, int max);
    }

    /// <summary>Giờ hiện tại, để Core không gọi DateTime.Now.</summary>
    public interface IClock
    {
        long UnixMillis { get; }
    }
}
