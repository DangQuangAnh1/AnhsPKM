using System.IO;

namespace Vqsv.Importer.Nhap
{
    /// <summary>Đường dẫn file gốc (chỉ đọc) và chỗ ghi trong repo.</summary>
    // gốc: vqsv.resource.AssetPaths (mapOriginal, modOriginal, sprOriginal, imgDecodedPng)
    public sealed class DuongDan
    {
        public readonly string Modules;
        public readonly string Repo;

        public DuongDan(string modules, string repo) { Modules = modules; Repo = repo; }

        public string MapGoc(int id) => Path.Combine(Modules, "map", "original", "map_" + id + ".mid");
        public string ModGoc(int id) => Path.Combine(Modules, "mod", "original", "mod_" + id + ".mid");
        public string ModInfoGoc => Path.Combine(Modules, "mod", "original", "modInfo.mid");
        public string SprGoc(int id) => Path.Combine(Modules, "spr", "original", "spr_" + id + "_all(r)");
        public string BangSpriteGoc => Path.Combine(Modules, "script", "original", "sprite.mid");
        public string ImgGoc(int id) => Path.Combine(Modules, "img", "decoded", "data__img__img_" + id + ".mid.png");

        public string Content => Path.Combine(Repo, "Assets", "Game", "Content");
        public string Build => Path.Combine(Repo, "build");
        public string XemTruoc => Path.Combine(Build, "xem-truoc");
        public string BaoCao => Path.Combine(Build, "nhap-lieu-bao-cao.md");
        public string Golden => Path.Combine(Repo, "docs", "game-goc", "golden");
    }
}
