using RecoilReworkServer.Models;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Utils;

namespace RecoilReworkServer.Routes
{
    [Injectable(TypePriority = OnLoadOrder.Routers + 1)]
    public class RecoilReworkRouter(
        JsonUtil jsonUtil)
    : StaticRouter(
        jsonUtil,
        [
            new RouteAction<EmptyRequestData>(
                "/recoilrework/caliberdata",
                async (url, info, sessionId, output, cancellationToken) =>
                {
                    Dictionary<string, CaliberData> data = Globals.GlobalData.CaliberData;
                    string json = jsonUtil?.Serialize(data) ?? "{}";
                    return await ValueTask.FromResult(json);
                }
            ),
            new RouteAction<EmptyRequestData>(
                "/recoilrework/weapondata",
                async (url, info, sessionId, output, cancellationToken) =>
                {
                    Dictionary<string, RecoilModifierData> data = Globals.GlobalData.WeaponData;
                    string json = jsonUtil?.Serialize(data) ?? "{}";
                    return await ValueTask.FromResult(json);
                }
            )
        ]);
}
