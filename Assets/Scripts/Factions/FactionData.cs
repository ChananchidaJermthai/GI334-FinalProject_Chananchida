using UnityEngine;

[CreateAssetMenu(fileName = "FactionData", menuName = "Scriptable Objects/FactionData")]
public class FactionData : ScriptableObject
{
    public Nation nation;
    public bool isEuropean;
    public Sprite flagIcon;
    public Sprite shieldIcon;
    public Sprite unitIcon;
    public Sprite townIcon;
    public bool isTropicalNatives;
    public Sprite leaderSprite;
    public string leaderName;
    [TextArea] public string leaderSummary;
    public int startingGoldBonus;
    public int openingMoveBonus;
    public LandUnitType expeditionUnit = LandUnitType.VeteranSoldiers;

    public string preferredTerrainLabel;
    public int[] preferredTerrain;
    public int[] tradeGoods;
    public int[] specialistJobs;
    public string rivalNation;
    public string stance;
}
