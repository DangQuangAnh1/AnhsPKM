using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Vqsv.Importer.Nhap
{
    /// <summary>
    /// Ghi JSON ổn định cho các class trong Vqsv.Core.Data: field theo thứ tự khai báo,
    /// mảng số nằm trên một dòng, xuống dòng LF, không ghi thời gian. Cùng đối tượng luôn ra cùng byte.
    /// </summary>
    public static class JsonGhi
    {
        private static readonly JsonSerializerOptions TuyChonChuoi = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static readonly JsonSerializerOptions TuyChonDoc = new JsonSerializerOptions { IncludeFields = true };

        public static string ThanhChuoi(object o)
        {
            var sb = new StringBuilder();
            Ghi(sb, o, 0);
            sb.Append('\n');
            return sb.ToString();
        }

        public static void GhiFile(object o, string duongDan)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(duongDan)));
            File.WriteAllText(duongDan, ThanhChuoi(o), new UTF8Encoding(false));
        }

        public static T Doc<T>(string duongDan) => JsonSerializer.Deserialize<T>(File.ReadAllText(duongDan), TuyChonDoc);

        private static void Ghi(StringBuilder sb, object o, int muc)
        {
            switch (o)
            {
                case null: sb.Append("null"); return;
                case string s: sb.Append(JsonSerializer.Serialize(s, TuyChonChuoi)); return;
                case int i: sb.Append(i.ToString(System.Globalization.CultureInfo.InvariantCulture)); return;
                case bool b: sb.Append(b ? "true" : "false"); return;
                case int[] a:
                    sb.Append('[').Append(string.Join(",", a.Select(x => x.ToString(System.Globalization.CultureInfo.InvariantCulture)))).Append(']');
                    return;
                case IList list:
                    if (list.Count == 0) { sb.Append("[]"); return; }
                    sb.Append("[\n");
                    for (int k = 0; k < list.Count; k++)
                    {
                        Thut(sb, muc + 1);
                        Ghi(sb, list[k], muc + 1);
                        sb.Append(k + 1 < list.Count ? ",\n" : "\n");
                    }
                    Thut(sb, muc);
                    sb.Append(']');
                    return;
            }
            var fields = o.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance).OrderBy(f => f.MetadataToken).ToArray();
            sb.Append("{\n");
            for (int k = 0; k < fields.Length; k++)
            {
                Thut(sb, muc + 1);
                sb.Append(JsonSerializer.Serialize(fields[k].Name)).Append(": ");
                Ghi(sb, fields[k].GetValue(o), muc + 1);
                sb.Append(k + 1 < fields.Length ? ",\n" : "\n");
            }
            Thut(sb, muc);
            sb.Append('}');
        }

        private static void Thut(StringBuilder sb, int muc) => sb.Append(' ', muc * 2);
    }
}
