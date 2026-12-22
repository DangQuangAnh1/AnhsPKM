// Kiểm chứng định dạng sprite/map bằng class gốc. Chạy: bash tools/goc.sh oracle build/oracle/SpriteMapProbe.java
import vqsv.core.GameConfig;
import vqsv.resource.AssetPaths;
import vqsv.render.*;
import java.util.Arrays;

public class SpriteMapProbe {
  public static void main(String[] a) throws Exception {
    AssetPaths p = AssetPaths.fromWorkingTree(GameConfig.defaultConfig());
    SpriteMetadata s = SpriteMetadata.load(p, 0);
    System.out.println("spr0 frames=" + s.frameCount() + " cells=" + s.cellCount() + " anims=" + s.animationCount());
    System.out.println("spr0 frame0=" + Arrays.toString(Arrays.copyOfRange(s.frames(), 0, 5)));
    System.out.println("spr0 cell0=" + Arrays.toString(s.cells()[0]));
    System.out.println("spr0 anim3=" + Arrays.toString(s.animations()[3]));
    System.out.println("spr0 coll0=" + Arrays.toString(s.collisionBoxes()[0]) + " hit=" + (s.hitBoxes() == null ? "null" : "x"));
    SpriteTable t = SpriteTable.load(p);
    System.out.println("table size=" + t.size() + " row0 spr=" + t.sprId(0) + " imgs=" + Arrays.toString(t.imageIds(0)) + " row18 spr=" + t.sprId(18));
    SpriteAnimator an = SpriteAnimator.load(p, 0, false);
    an.setState(3);
    StringBuilder sb = new StringBuilder();
    for (int i = 0; i < 10; i++) { sb.append(an.cursor()).append(':').append(an.currentCellId()).append(' '); an.tick(); }
    System.out.println("spr0 state3 ticks(cursor:cell)=" + sb);
    System.out.println("spr0 cellBounds0=" + Arrays.toString(an.cellBounds(0)) + " animBounds0=" + Arrays.toString(an.animationBounds(0)));
    GameMap m = GameMap.load(p, 0);
    System.out.println("map0 mod=" + m.modId() + " w=" + m.widthTiles() + " h=" + m.heightTiles() + " tile=" + m.tileWidth() + " layers=" + m.layerCount());
    for (int i = 0; i < m.layerCount(); i++) System.out.println("  layer " + i + " type=" + m.layerType(i) + " records=" + m.layerRecordCount(i));
    int[][] pts = {{0,0},{1,1},{8,8},{40,40},{100,100},{184,200},{367,367},{368,10},{200,300}};
    for (int[] q : pts) System.out.println("  terrain(" + q[0] + "," + q[1] + ")=" + m.terrainAtWorld(q[0], q[1]));
    short[][] l1 = m.layer(1);
    System.out.println("  layer1[0][0]=" + l1[0][0] + " layer1[1][0]=" + l1[1][0]);
    short[][] l2 = m.layer(2);
    System.out.println("  layer2[0..3]=" + Arrays.toString(l2[0]) + Arrays.toString(l2[1]) + Arrays.toString(l2[2]) + Arrays.toString(l2[3]));
    MapModInfo mi = MapModInfo.load(p);
    System.out.println("modInfo count=" + mi.modCount() + " mod1=" + Arrays.toString(mi.imageIds(1)));
    TileSet ts = TileSet.load(p, mi, m.modId());
    System.out.println("tileset mod1 rects=" + ts.rectCount() + " rect53=" + Arrays.toString(ts.rect(53)) + " rect35=" + Arrays.toString(ts.rect(35)) + " rect5=" + Arrays.toString(ts.rect(5)));
  }
}
