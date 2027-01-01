using EFT.InventoryLogic;
using SPTushonka.Reflection.Il2Cpp;
using System;

namespace RecoilReworkClient.Helpers;

public static class AttributeHelper
{
    public static ItemAttribute GetItemAttribute(Item item, EItemAttributeId attributeId)
    {
        var attributes = item.Attributes;
        for (int i = 0; i < attributes.Count; i++)
        {
            var attribute = attributes[i];
            if (attribute.Id.TryUnbox(out EItemAttributeId id) && id == attributeId)
            {
                return attribute;
            }
        }

        return null;
    }
    
    public static bool UpdateItemAttribute(
        Item item,
        EItemAttributeId attributeId,
        Action<ItemAttribute> update)
    {
        ItemAttribute attribute = GetItemAttribute(item, attributeId);
        if (attribute == null) return false;
        
        update(attribute);
        return true;
    }
    
    public static bool UpdateItemAttribute<T>(
        Item item,
        EItemAttributeId attributeId,
        Action<T> update) where T : ItemAttribute
    {
        ItemAttribute attribute = GetItemAttribute(item, attributeId);
        if (attribute is not T typedAttrbute) return false;
        
        update(typedAttrbute);
        return true;
    }
}
