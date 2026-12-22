namespace Vqsv.Core.Data
{
    /// <summary>
    /// Sprite J2ME gốc đã nhập từ spr/original/spr_N_all(r) và hàng tương ứng của script/original/sprite.mid.
    /// </summary>
    // gốc: vqsv.render.SpriteData.load, vqsv.render.SpriteTable
    public sealed class SpriteDuLieu
    {
        public string nguon;
        /// <summary>Chỉ số sprite (hàng của sprite.mid), số truyền vào SpriteAnimator.load.</summary>
        public int chiSo;
        public int sprId;
        /// <summary>Ảnh của từng slot, tên file trong Content/anh, ví dụ "img_100".</summary>
        public string[] anh;
        public int[] anhId;
        /// <summary>1 tick = 66 ms (vqsv.core.GameConfig.ORIGINAL_TICK_MILLIS).</summary>
        public int msMoiTick;
        /// <summary>Mảnh: [imgSlot, x, y, w, h].</summary>
        public int[][] frames;
        /// <summary>Khung: cells[c] là danh sách mảnh [frameIdx, dx, dy, flag].</summary>
        public int[][][] cells;
        /// <summary>Hoạt ảnh: anim[s] là danh sách [durationTicks, cellIdx].</summary>
        public int[][][] anim;
        /// <summary>collision[c] = các hộp [x, y, w, h] nối liền (4 số một hộp), null nếu cell không có. Cả mảng null nếu sprite không có.</summary>
        public int[][] collision;
        public int[][] hit;
    }
}
