using System;
using System.Security.Cryptography;
using Vqsv.Security;

namespace Vqsv.Tests.TestOnly
{
    /// <summary>Chỉ để test bằng dotnet. Không vào bản build: Unity có thể không hỗ trợ AesGcm.</summary>
    public sealed class DotnetAesGcmCipher : ISaveCipher
    {
        private readonly byte[] _key;
        public DotnetAesGcmCipher(byte[] key) { _key = key; }

        public byte[] Seal(byte[] plaintext, byte[] aad)
        {
            var nonce = RandomNumberGenerator.GetBytes(12);
            var ct = new byte[plaintext.Length];
            var tag = new byte[16];
            using (var gcm = new AesGcm(_key, 16)) gcm.Encrypt(nonce, plaintext, ct, tag, aad);
            var outp = new byte[12 + ct.Length + 16];
            Buffer.BlockCopy(nonce, 0, outp, 0, 12);
            Buffer.BlockCopy(ct, 0, outp, 12, ct.Length);
            Buffer.BlockCopy(tag, 0, outp, 12 + ct.Length, 16);
            return outp;
        }

        public byte[] Open(byte[] data, byte[] aad)
        {
            if (data.Length < 28) throw new SaveCorruptException("save quá ngắn");
            var nonce = data.AsSpan(0, 12);
            var ct = data.AsSpan(12, data.Length - 28);
            var tag = data.AsSpan(data.Length - 16, 16);
            var pt = new byte[ct.Length];
            try { using (var gcm = new AesGcm(_key, 16)) gcm.Decrypt(nonce, ct, tag, pt, aad); }
            catch (AuthenticationTagMismatchException) { throw new SaveCorruptException("save bị sửa hoặc sai khóa"); }
            return pt;
        }
    }
}
