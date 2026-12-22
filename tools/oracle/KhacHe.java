// Bộ đối chiếu mẫu: in bảng khắc hệ của game gốc ra JSON, đọc thẳng từ class gốc.
// Chạy: bash tools/goc.sh oracle tools/oracle/KhacHe.java
// Nguồn: vqsv.pet.data.PetCombatElement, vqsv.battle.model.BattleUnit.beats (private, gọi qua reflection).
import java.lang.reflect.Method;

public class KhacHe {
  public static void main(String[] a) throws Exception {
    Object[] he = vqsv.pet.data.PetCombatElement.values();
    Method beats = vqsv.battle.model.BattleUnit.class.getDeclaredMethod("beats", int.class, int.class);
    beats.setAccessible(true);
    StringBuilder sb = new StringBuilder("{\"he\":[");
    for (int i = 0; i < he.length; i++) {
      var f = he[i].getClass();
      sb.append(i == 0 ? "" : ",").append("{\"id\":").append(f.getField("runtimeId").get(he[i]))
        .append(",\"key\":\"").append(f.getField("stableKey").get(he[i])).append("\"}");
    }
    sb.append("],\"khac\":[");
    boolean dau = true;
    for (int i = 0; i < he.length; i++)
      for (int j = 0; j < he.length; j++)
        if ((boolean) beats.invoke(null, i, j)) { sb.append(dau ? "" : ",").append("[").append(i).append(",").append(j).append("]"); dau = false; }
    System.out.println(sb.append("]}"));
  }
}
