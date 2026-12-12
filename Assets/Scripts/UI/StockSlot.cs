using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class StockSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private Town town;

    [SerializeField]
    private int productId;
    public int ProductId { get { return productId; } }

    [SerializeField]
    private int quantity;
    public int Quantity { get { return quantity; } set { quantity = value; } }
    public int AvailableQuantity => Mathf.Max(0, isEuropeStock
        ? EUMgr.EuropeStocks[productId].Quantity
        : town.Warehouse[productId]);

    private bool isEuropeStock;

    [SerializeField]
    private TMP_Text stockText;
    public TMP_Text StockText { get { return stockText; } set { stockText = value; } }

    [SerializeField]
    private Image image;
    public Image Image { get { return image; } }

    [SerializeField]
    private StockDrag stockDrag;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnDrop(PointerEventData eventData)
    {
        var cargoDrag = eventData.pointerDrag?.GetComponent<CargoDrag>();
        if (cargoDrag == null || cargoDrag.Cargo == null || cargoDrag.Cargo.ProductID != productId ||
            !cargoDrag.TryUnload(out int unloaded))
            return;

        int bidPrice = isEuropeStock ? EUMgr.EuropeStocks[productId].BidPrice : 0;
        UpdateQuantityStock(unloaded);
        if (isEuropeStock)
        {
            gameMgr.PlayerFaction.Money += unloaded * bidPrice;
            uiMgr.UpdateMoneyEuropeText();
            EUMgr.UpdateEuropePrice(productId);
            UpdateStockText();
        }

        uiMgr.UpdateCargoSlots(cargoDrag.Ship, isEuropeStock ? uiMgr.CargoSlotsEurope : uiMgr.CargoSlots);
        uiMgr.ToggleStockDragRaycast(true);
    }

    public void StockInit(int i, Town t, bool Europe)
    {
        //Debug.Log($"stock Init:{i}");

        isEuropeStock = Europe;
        town = t;
        productId = i;
        quantity = town.Warehouse[productId];
        
        image.sprite = gameMgr.ProductData[i].icons[0];

        if (Europe)
            stockText.text = 
                $"{EUMgr.EuropeStocks[i].BidPrice}/{EUMgr.EuropeStocks[i].AskPrice}";
        else
            stockText.text = quantity.ToString();

        if (stockDrag == null)
        {
            stockDrag = GenerateStockDrag(productId, this);
        }
    }

    public void UpdateStockText()
    {
        stockText.text = isEuropeStock
            ? $"{EUMgr.EuropeStocks[productId].BidPrice}/{EUMgr.EuropeStocks[productId].AskPrice}"
            : town.Warehouse[productId].ToString();
    }

    public void UpdateQuantityStock(int n)
    {
        if (isEuropeStock)
        {
            EUMgr.EuropeStocks[productId].Quantity += n;
            quantity = EUMgr.EuropeStocks[productId].Quantity;

            stockText.text =
                 $"{EUMgr.EuropeStocks[productId].BidPrice}/{EUMgr.EuropeStocks[productId].AskPrice}";

        }
        else
        {
            town.Warehouse[productId] += n;
            quantity = town.Warehouse[productId];
            stockText.text = quantity.ToString();
            uiMgr.RefreshDistilleryStatus();
        }
    }

    public StockDrag GenerateStockDrag(int id, StockSlot slot)
    {
        //Debug.Log($"Generate Cargo Init:{id}");

        GameObject stockDragObj =
            Instantiate(uiMgr.StockDragPrefab, slot.Image.transform.position, Quaternion.identity, slot.transform);

        StockDrag stockDrag = stockDragObj.GetComponent<StockDrag>();
        stockDrag.StockDragInit(slot);

        return stockDrag;
    }

    public void ToggleRayCastStockDrag(bool flag)
    {
        if (stockDrag != null)
            stockDrag.Image.raycastTarget = flag;
    }

    public void StockInitEurope(int i)
    {
        isEuropeStock = true;

        productId = i;
        image.sprite = gameMgr.ProductData[i].icons[0];

        quantity = EUMgr.EuropeStocks[productId].Quantity;
        stockText.text = $"{EUMgr.EuropeStocks[productId].BidPrice}/{EUMgr.EuropeStocks[productId].AskPrice}";

        if (stockDrag == null)
        {
            stockDrag = GenerateStockDrag(productId, this);
        }
    }
}
