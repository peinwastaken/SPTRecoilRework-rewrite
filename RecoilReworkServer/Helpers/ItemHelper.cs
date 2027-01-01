using RecoilReworkServer.Models;
using SPTarkov.Common.Extensions;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Utils;
using System.Reflection;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace RecoilReworkServer.Helpers
{
    [Injectable]
    public class ItemHelper(JsonUtil jsonUtil)
    {
        public void AddRecoilModifierData(TemplateItem itemClone, RecoilModifierData? recoilModifierData)
        {
            if (recoilModifierData is null) return;

            Dictionary<string, object?> props = recoilModifierData.GetAllPropertiesAsDictionary();

            foreach (KeyValuePair<string, object?> prop in props)
            {
                if (prop.Value != null)
                {
                    itemClone.AddToExtensionData(prop.Key, prop.Value);
                }
            }
        }
        
        // most item properties cant be null in 5.0, so a whole TemplateItemProperties would reset everything a config leaves out
        public void UpdateBaseItem(TemplateItem itemClone, JsonObject? overrideProperties)
        {
            if (overrideProperties is null || itemClone?.Properties is null) return;

            TemplateItemProperties? values = jsonUtil.Deserialize<TemplateItemProperties>(overrideProperties.ToJsonString());
            if (values is null) return;

            foreach (PropertyInfo prop in typeof(TemplateItemProperties).GetProperties())
            {
                string name = prop.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? prop.Name;
                if (!prop.CanWrite || !overrideProperties.ContainsKey(name)) continue;

                object? value = prop.GetValue(values);
                if (value is null) continue;

                prop.SetValue(itemClone.Properties, value);
            }
        }
    }
}
