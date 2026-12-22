// Ảnh mẫu (golden) vẽ bằng class gốc, để so importer/renderer mới.
// Chạy: bash tools/goc.sh oracle build/oracle/SpriteMapGolden.java <thư mục ra>
import vqsv.core.GameConfig;
import vqsv.resource.AssetPaths;
import vqsv.render.*;
import java.awt.Graphics2D;
import java.awt.image.BufferedImage;
import java.io.File;
import javax.imageio.ImageIO;

public class SpriteMapGolden {
  public static void main(String[] a) throws Exception {
    File out = new File(a[0]); out.mkdirs();
    AssetPaths p = AssetPaths.fromWorkingTree(GameConfig.defaultConfig());
    GameMap m = GameMap.load(p, 0);
    MapRenderer r = new MapRenderer(m, TileSet.load(p, MapModInfo.load(p), m.modId()));
    // Vẽ toàn bản đồ bằng cách dịch camera từng khung 240x320
    BufferedImage full = new BufferedImage(m.widthPixels(), m.heightPixels(), BufferedImage.TYPE_INT_ARGB);
    Graphics2D g = full.createGraphics();
    g.setComposite(java.awt.AlphaComposite.Src); // vùng chồng giữa các khung camera: ghi đè, không cộng alpha
    int[][] cams = {{0,0},{m.widthPixels()-240,0},{0,m.heightPixels()-320},{m.widthPixels()-240,m.heightPixels()-320}};
    for (int[] c : cams) {
      r.setCamera(c[0], c[1]);
      BufferedImage v = new BufferedImage(240, 320, BufferedImage.TYPE_INT_ARGB);
      Graphics2D vg = v.createGraphics();
      for (int L = 1; L <= 3; L++) r.renderLayerFull(vg, L);
      vg.dispose();
      g.drawImage(v, r.cameraX(), r.cameraY(), null);
    }
    g.dispose();
    ImageIO.write(full, "png", new File(out, "map_0_layers123.png"));
    // Sprite index 0 (nhân vật chính): mọi cell, hàng trên flip=0, hàng dưới flip=1. Gốc vẽ tại (32+64*i, 56) / (32+64*i, 120)
    SpriteAnimator an = SpriteAnimator.load(p, 0, false);
    int n = 36;
    BufferedImage sp = new BufferedImage(64 * n, 128, BufferedImage.TYPE_INT_ARGB);
    Graphics2D sg = sp.createGraphics();
    for (int i = 0; i < n; i++) { an.drawCell(sg, i, 32 + 64 * i, 56, 0); an.drawCell(sg, i, 32 + 64 * i, 120, 1); }
    sg.dispose();
    ImageIO.write(sp, "png", new File(out, "spr_index0_cells.png"));
    System.out.println("ok " + out.getAbsolutePath());
  }
}
