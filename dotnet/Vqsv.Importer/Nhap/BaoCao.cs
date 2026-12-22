using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Vqsv.Importer.Nhap
{
    /// <summary>
    /// Ghi lỗi và ghi chú lúc nhập vào build/nhap-lieu-bao-cao.md. Mỗi lệnh giữ một mục "## lệnh" riêng,
    /// lệnh chạy lại thì thay mục của mình, các mục khác giữ nguyên. Không ghi thời gian.
    /// </summary>
    public sealed class BaoCao
    {
        public readonly string Lenh;
        public readonly List<string> Loi = new List<string>();
        public readonly List<string> GhiChu = new List<string>();
        public int SoMuc;

        public BaoCao(string lenh) { Lenh = lenh; }

        public void ThemLoi(string s) => Loi.Add(s);
        public void ThemGhiChu(string s) => GhiChu.Add(s);

        public string Muc()
        {
            var sb = new StringBuilder();
            sb.Append("## ").Append(Lenh).Append("\n\n");
            sb.Append("- Số mục nhập được: ").Append(SoMuc).Append('\n');
            sb.Append("- Số lỗi: ").Append(Loi.Count).Append('\n');
            foreach (string l in Loi) sb.Append("  - LỖI: ").Append(l).Append('\n');
            foreach (string g in GhiChu) sb.Append("- ").Append(g).Append('\n');
            return sb.ToString();
        }

        public void Ghi(string duongDan)
        {
            var muc = new SortedDictionary<string, string>(System.StringComparer.Ordinal);
            if (File.Exists(duongDan))
            {
                string cu = File.ReadAllText(duongDan).Replace("\r\n", "\n");
                foreach (string phan in cu.Split(new[] { "\n## " }, System.StringSplitOptions.None).Skip(1))
                {
                    string ten = phan.Split('\n')[0].Trim();
                    muc[ten] = "## " + phan.TrimEnd('\n') + "\n";
                }
            }
            muc[Lenh] = Muc();
            var sb = new StringBuilder("# Báo cáo nhập liệu\n\nDo Vqsv.Importer ghi. Mỗi lệnh một mục, chạy lại lệnh thì mục đó được ghi lại.\n");
            foreach (var kv in muc) sb.Append('\n').Append(kv.Value);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(duongDan)));
            File.WriteAllText(duongDan, sb.ToString(), new UTF8Encoding(false));
        }
    }
}
