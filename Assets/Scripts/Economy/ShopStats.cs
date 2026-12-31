using UnityEngine;

public static class ShopStats
{
    public static int Plants;

    // 0.05 per plant; 10 plants lifts the floor from 0.5 to 1.0
    //public static float PatienceFloorBonus => Mathf.Min(Plants * 0.05f, 0.5f);

    // test version
    public static float PatienceFloorBonus => Mathf.Min(Plants * 0.25f, 1.0f);

    public static void Reset() => Plants = 0;
}
