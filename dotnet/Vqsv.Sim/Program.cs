using System;

namespace Vqsv.Sim
{
    // Khung. Agent lap-trinh-loi làm bản chơi thử dạng chữ và chế độ --mo-phong.
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("VQSV Liệt Hỏa, bản chơi thử dạng chữ. Lõi: " + Vqsv.Core.CoreInfo.PhienBan);
            Console.WriteLine("Chưa có nội dung. PM sẽ làm ở giai đoạn 2.");
            return 0;
        }
    }
}
