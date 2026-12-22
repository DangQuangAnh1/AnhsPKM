namespace Vqsv.Security
{
    /// <summary>
    /// Mã hóa save. Trên Android dùng bản thật qua Keystore (Kotlin, khóa không rời Keystore).
    /// Bản để test bằng dotnet nằm trong dotnet/Vqsv.Tests/TestOnly. Xem skill vqsv-security.
    /// </summary>
    public interface ISaveCipher
    {
        /// <summary>Trả về nonce, bản mã và tag ghép lại.</summary>
        byte[] Seal(byte[] plaintext, byte[] aad);

        /// <summary>Ném SaveCorruptException nếu dữ liệu hoặc AAD bị sửa.</summary>
        byte[] Open(byte[] sealedData, byte[] aad);
    }

    public sealed class SaveCorruptException : System.Exception
    {
        public SaveCorruptException(string message) : base(message) { }
    }
}
