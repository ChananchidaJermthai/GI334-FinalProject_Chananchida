using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class StockDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private StockSlot stockSlot;

    [SerializeField]
    private Image image;
    public Image Image { get { return image; } set { image = value; } }

    [SerializeField]
    private Cargo cargo;
    public Cargo Cargo { get { return cargo; } set { cargo = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    public int AvailableQuantity => cargo == null ? 0 : Mathf.Min(cargo.Quantity, stockSlot.AvailableQuantity);

    public void StockDragInit(StockSlot slot)
    {
        stockSlot = slot;
        image.sprite = slot.Image.sprite;
    }

    public void CompleteTransfer(int quantity)
    {
        stockSlot.UpdateQuantityStock(-quantity);
        cargo = null;
    }

    public void RefreshStockText()
    {
        stockSlot.UpdateStockText();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        int quantity = Mathf.Min(100, stockSlot.AvailableQuantity);
        if (quantity <= 0 || iconParent != null)
            return;

        cargo = new Cargo(stockSlot.ProductId, quantity);
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (iconParent != null && Mouse.current != null)
            transform.position = Mouse.current.position.value;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (iconParent != null)
        {
            transform.SetParent(iconParent);
            transform.position = stockSlot.Image.transform.position;
            image.raycastTarget = true;
        }

        iconParent = null;
        cargo = null;
    }
}
