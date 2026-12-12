using UnityEngine;
using UnityEngine.EventSystems;

public class CargoSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private NavalUnit ship;

    [SerializeField]
    private int holdId;

    [SerializeField]
    private CargoDrag cargoDrag;
    public CargoDrag CargoDrag { get { return cargoDrag; } set { cargoDrag = value; } }

    [SerializeField]
    private UIManager uiMgr;

    [SerializeField]
    private GameManager gameMgr;

    [SerializeField]
    private EuropeManager EUMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
        gameMgr = GameManager.instance;
        EUMgr = EuropeManager.instance;
    }

    public void SlotInit(NavalUnit ship, int holdId)
    {
        this.ship = ship;
        this.holdId = holdId;
    }

    public void OnDrop(PointerEventData eventData)
    {
        var stockDrag = eventData.pointerDrag?.GetComponent<StockDrag>();
        if (ship == null || stockDrag == null || stockDrag.Cargo == null)
            return;

        int productId = stockDrag.Cargo.ProductID;
        int requested = stockDrag.AvailableQuantity;
        bool inEurope = uiMgr.InEurope;
        int askPrice = inEurope ? EUMgr.EuropeStocks[productId].AskPrice : 0;

        if (inEurope && askPrice > 0)
        {
            int affordable = Mathf.Max(0, gameMgr.PlayerFaction.Money / askPrice);
            requested = Mathf.Min(requested, affordable);
        }

        int loaded = ship.LoadCargo(holdId, productId, requested);
        if (loaded == 0)
            return;

        stockDrag.CompleteTransfer(loaded);
        if (inEurope)
        {
            gameMgr.PlayerFaction.Money -= loaded * askPrice;
            uiMgr.UpdateMoneyEuropeText();
            EUMgr.UpdateEuropePrice(productId);
            stockDrag.RefreshStockText();
        }

        uiMgr.UpdateCargoSlots(ship, inEurope ? uiMgr.CargoSlotsEurope : uiMgr.CargoSlots);
    }
}
