using ECommons.UIHelpers.AddonMasterImplementations;
using FFXIVClientStructs.FFXIV.Component.GUI;
using System.Collections.Generic;
using Callback = ECommons.Automation.Callback;

namespace ICE.Utilities;

public unsafe class ShopExchangeItem : AddonMasterBase<AtkUnitBase>
{
    public ShopExchangeItem(nint addon) : base(addon) { }

    public ShopExchangeItem(void* addon) : base(addon) { }

    public uint NumEntries => Addon->AtkValues[3].UInt;

#if API13
    // 7.3 layout, mapped from a Taiwan client dump of the Phaenna booklet exchange
    // (docs/TW_API13_CHANGES.md): every list starts two entries before upstream's 7.5 index.
    private const int ItemIdBase = 1064, CategoryIconBase = 210, QuantityBase = 698, IndexBase = 1308,
        RequiredAmountBase = 2773, TradeItemBase = 3139;
#else
    private const int ItemIdBase = 1066, CategoryIconBase = 212, QuantityBase = 700, IndexBase = 1310,
        RequiredAmountBase = 2775, TradeItemBase = 3141;
#endif
    public class ShopItemInfo(ShopExchangeItem master)
    {
        public uint ItemId;
        public uint CategoryId;
        public uint Quantity;
        public uint Index;
        public List<ExchangableItems> ExchangeItems;
        public void Select(int amount = 1)
        {
#if API13
            // Fire only when the callback index points back at this item's row.
            if (Index >= master.NumEntries || master.Addon->AtkValues[ItemIdBase + (int)Index].UInt != ItemId)
            {
                global::ICE.Utilities.Cosmic_Helper.IceLogging.Error($"Exchange row check failed for item {ItemId} (index {Index}); nothing bought.", "[ShopExchangeItem]");
                return;
            }
#endif
            Callback.Fire(master.Base, true, 0, Index, amount);
        }
    }

    public class ExchangableItems
    {
        public uint ItemId;
        public uint RequiredAmount;
    }

    public ShopItemInfo[] ItemInfo
    {
        get
        {
            var ret = new List<ShopItemInfo>();
#if API13
            // Never read past the values the window actually holds.
            if (TradeItemBase + NumEntries * 3 > Addon->AtkValuesCount)
            {
                global::ICE.Utilities.Cosmic_Helper.IceLogging.Error($"ShopExchangeItem holds {Addon->AtkValuesCount} values, fewer than {NumEntries} rows need.", "[ShopExchangeItem]");
                return [];
            }
#endif
            for (int i = 0; i < NumEntries; i++)
            {
                var itemId = Addon->AtkValues[ItemIdBase + (i * 1)].UInt;

                var categoryIconId = Addon->AtkValues[CategoryIconBase + (i * 1)].UInt;
                var quantity = Addon->AtkValues[QuantityBase + (i * 1)].UInt;
                var index = Addon->AtkValues[IndexBase + (i * 1)].UInt;

                List<ExchangableItems> reqItems = new();
                for (int x = 0; x < 3; x++)
                {
                    int location = (i * 3) + x;

                    var tradeItemId = Addon->AtkValues[TradeItemBase + location].UInt;
                    if (tradeItemId != 0)
                    {
                        var requiredAmount = Addon->AtkValues[RequiredAmountBase + location].UInt;
                        reqItems.Add(new() { ItemId = tradeItemId, RequiredAmount = requiredAmount });
                    }
                }
                var newEntry = new ShopItemInfo(this)
                {
                    ItemId = itemId,
                    CategoryId = categoryIconId,
                    Quantity = quantity,
                    Index = index,
                    ExchangeItems = [.. reqItems]
                };
                ret.Add(newEntry);
            }
            return [.. ret];
        }
    }

    public override string AddonDescription { get; } = "Item Exchange Window";
}
