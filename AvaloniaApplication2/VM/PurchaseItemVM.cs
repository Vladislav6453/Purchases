using AvaloniaApplication2.Models;
using AvaloniaApplication2.Utils.Utils;

namespace AvaloniaApplication2.Utils;

public class PurchaseItemVM : BaseVM
{
    public readonly PurchaseItem _purchaseItem;

    public int Id
    {
        get => _purchaseItem.Id;
        set
        {
            _purchaseItem.Id = value;
            OnPropertyChanged();
        }
    }

    public string ItemName
    {
        get => _purchaseItem.ItemName;
        set
        {
            if (value == _purchaseItem.ItemName) return;
            _purchaseItem.ItemName = value;
            OnPropertyChanged();
        }
    }
    
    public int UnitPrice
    {
        get => _purchaseItem.UnitPrice;
        set
        {
            if (value == _purchaseItem.UnitPrice) return;
            _purchaseItem.UnitPrice = value;
            OnPropertyChanged();
        }
    }
    
    public int Quantity
    {
        get => _purchaseItem.Quantity;
        set
        {
            if (value == _purchaseItem.Quantity) return;
            _purchaseItem.Quantity = value;
            OnPropertyChanged();
        }
    }
    
    public int DiscountPercent
    {
        get => _purchaseItem.DiscountPercent;
        set
        {
            if (value == _purchaseItem.DiscountPercent) return;
            _purchaseItem.DiscountPercent = value;
            OnPropertyChanged();
        }
    }
    
    public PurchaseItemVM(PurchaseItem purchaseItem)
    {
        _purchaseItem = purchaseItem;
    }
}