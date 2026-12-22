namespace Vqsv.Core.Data
{
    /// <summary>
    /// Một bản đồ đã nhập từ map/original/map_N.mid. Đọc bởi Vqsv.Importer, dùng bởi Core và Presentation.
    /// </summary>
    // gốc: vqsv.render.GameMap.load
    public sealed class BanDoData
    {
        /// <summary>File gốc, ví dụ "map/original/map_0.mid".</summary>
        public string nguon;
        public int id;
        /// <summary>Tileset mod_K, tham chiếu tới Content/tileset/mod_K.json.</summary>
        public int modId;
        public string tileset;
        public int rongO;
        public int caoO;
        /// <summary>Cỡ ô (px), rộng bằng cao.</summary>
        public int kichThuocO;
        /// <summary>Chỉ số lớp 0..n-1. Lớp 0 địa hình, 1 nền, 2 dưới nhân vật, 3 trên nhân vật.</summary>
        public LopBanDoData[] lop;
    }

    /// <summary>
    /// Một lớp của bản đồ. Kiểu 0/1 là lưới đặc (luoi), kiểu 2/3/4 là danh sách thưa (vat).
    /// </summary>
    public sealed class LopBanDoData
    {
        public int chiSo;
        /// <summary>layerType gốc: 0 lưới (raw &amp; 0x0FFF), 1 lưới giữ bit cờ, 2/3/4 danh sách.</summary>
        public int kieu;
        /// <summary>Số bản ghi trong file gốc.</summary>
        public int soBanGhi;
        /// <summary>Lưới đặc theo hàng: luoi[y][x], -1 là ô trống. Null với lớp thưa.</summary>
        public int[][] luoi;
        /// <summary>Danh sách thưa: mỗi mục [tile, x (ô), y (ô), flag]. Null với lớp đặc.</summary>
        public int[][] vat;
    }

    /// <summary>Tileset mod_K: danh sách hình cắt trên tối đa 9 ảnh.</summary>
    // gốc: vqsv.render.TileSet.load, vqsv.render.MapModInfo.load
    public sealed class TileSetData
    {
        public string nguon;
        public int modId;
        /// <summary>Ảnh của từng slot, tên file trong Content/anh, ví dụ "img_4".</summary>
        public string[] anh;
        /// <summary>id ảnh gốc của từng slot (modInfo).</summary>
        public int[] anhId;
        /// <summary>Mỗi rect [slot, x, y, w, h].</summary>
        public int[][] rect;
    }
}
