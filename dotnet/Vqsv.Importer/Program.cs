using System;
using System.IO;

namespace Vqsv.Importer
{
    // Khung. Agent nhap-lieu thêm các lệnh theo skill vqsv-import.
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string goc = Environment.GetEnvironmentVariable("VQSV_GOC") ?? "E:/VQSV/VQSV-Liet-Hoa-Rebuild";
            string modules = Path.Combine(goc, "app", "modules");
            if (!Directory.Exists(modules))
            {
                Console.Error.WriteLine("Không thấy " + modules + ". Đặt biến VQSV_GOC.");
                return 2;
            }
            string lenh = args.Length > 0 ? args[0] : "giup";
            switch (lenh)
            {
                case "liet-ke":
                    foreach (string d in Directory.GetDirectories(modules))
                        Console.WriteLine(Path.GetFileName(d) + ": " + Directory.GetFiles(d, "*", SearchOption.AllDirectories).Length + " file");
                    return 0;
                default:
                    Console.WriteLine("Dùng: dotnet run --project dotnet/Vqsv.Importer -- liet-ke | tat-ca | <loai> | kiem");
                    return lenh == "giup" ? 0 : 1;
            }
        }
    }
}
