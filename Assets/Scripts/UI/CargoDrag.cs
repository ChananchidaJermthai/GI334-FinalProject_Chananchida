using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class CargoDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private Image image;
    public Image Image { get { return image; } set { image = value; } }

    [SerializeField]
    private Cargo cargo;
    public Cargo Cargo { get { return cargo; } set { cargo = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    [SerializeField]
    private TMP_Text cargoText;

    [SerializeField]
    private NavalUnit ship;
    public NavalUnit Ship { get { return ship; } set { ship = value; } }

    [SerializeField]
    private Cargo loadedStack;
    private bool dragging;

    [SerializeField]
    private UIManager uiMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (dragging || loadedStack == null || !ship.CargoList.Contains(loadedStack))
            return;

        dragging = true;
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
        uiMgr.ToggleStockDragRaycast(false);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragging && Mouse.current != null)
            transform.position = Mouse.current.position.value;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging)
            return;

        dragging = false;
        transform.SetParent(iconParent);
        image.raycastTarget = true;
        transform.position = iconParent.position;
        uiMgr.ToggleStockDragRaycast(true);
    }

    public void CargoDragInit(NavalUnit ship, Sprite sprite, int id)
    {
        this.ship = ship;
        image.sprite = sprite;
        loadedStack = ship.CargoList[id];
        cargo = new Cargo(loadedStack.ProductID, loadedStack.Quantity);
        cargoText.text = cargo.Quantity.ToString();
    }

    public bool TryUnload(out int quantity)
    {
        quantity = 0;
        if (!dragging || loadedStack.Quantity <= 0 || !ship.CargoList.Remove(loadedStack))
            return false;

        quantity = loadedStack.Quantity;
        dragging = false;
        return true;
    }
}
