using EFT.InventoryLogic;
using System;

namespace RecoilReworkClient.Helpers;

public static class AttributeHelper
{
    public static ItemAttributeClass GetItemAttribute(Item item, EItemAttributeId attributeId)
    {
        var attributes = item.Attributes;
        for (int i = 0; i < attributes.Count; i++)
        {
            var attribute = attributes[i];
            if ((EItemAttributeId)attribute.Id == attributeId)
            {
                return attribute;
            }
        }

        return null;
    }
    
    public static bool UpdateItemAttribute(
        Item item,
        EItemAttributeId attributeId,
        Action<ItemAttributeClass> update)
    {
        ItemAttributeClass attribute = GetItemAttribute(item, attributeId);
        if (attribute == null) return false;
        
        update(attribute);
        return true;
    }
    
    public static bool UpdateItemAttribute<T>(
        Item item,
        EItemAttributeId attributeId,
        Action<T> update) where T : ItemAttributeClass
    {
        ItemAttributeClass attribute = GetItemAttribute(item, attributeId);
        if (attribute is not T typedAttrbute) return false;
        
        update(typedAttrbute);
        return true;
    }
}
