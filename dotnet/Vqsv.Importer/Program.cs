using System;
using System.IO;
using Vqsv.Importer.Nhap;

namespace Vqsv.Importer
{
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
            var dd = new DuongDan(modules, TimRepo());
            switch (lenh)
            {
                case "liet-ke":
                    foreach (string d in Directory.GetDirectories(modules))
                        Console.WriteLine(Path.GetFileName(d) + ": " + Directory.GetFiles(d, "*", SearchOption.AllDirectories).Length + " file");
                    return 0;
                case "thu-map":
                    return LenhThu.ThuMap(dd, args.Length > 1 ? args[1] : "map_0");
                case "thu-sprite":
                    return LenhThu.ThuSprite(dd, args.Length > 1 ? int.Parse(args[1]) : 0);
                default:
                    Console.WriteLine("Dùng: dotnet run --project dotnet/Vqsv.Importer -- liet-ke | thu-map map_N | thu-sprite <chỉ số>");
                    return lenh == "giup" ? 0 : 1;
            }
        }

        /// <summary>Thư mục repo: đi ngược từ thư mục hiện tại tới chỗ có Vqsv.sln.</summary>
        private static string TimRepo()
        {
            string d = Directory.GetCurrentDirectory();
            while (d != null && !File.Exists(Path.Combine(d, "Vqsv.sln"))) d = Path.GetDirectoryName(d);
            if (d == null) throw new InvalidOperationException("Không tìm thấy Vqsv.sln, chạy lệnh trong repo.");
            return d;
        }
    }
}
