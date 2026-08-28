using Spectre.Console;
using SPTarkov.Common.Logger;
using SPTarkov.DI.Annotations;

namespace RecoilReworkServer.Helpers
{
    [Injectable(InjectionType.Singleton)]
    public class DebugLogger(SptLogger<DebugLogger> logger, ConfigHelper configHelper)
    {
        public void Log(string text, Color color, bool alwaysLog)
        {
            if (configHelper.EnableLogging || alwaysLog)
            {
                logger.LogWithColor($"[Recoil Rework] {text}", color);
            }
        }
        
        public void LogInfo(string text)
        {
            Log(text, Color.White, false);
        }
        
        public void LogWarning(string text)
        {
            Log(text, Color.Yellow, false);
        }

        public void LogError(string text)
        {
            Log(text, Color.Red, true);
        }

        public void LogSuccess(string text)
        {
            Log(text, Color.Green, false);
        }
    }
}
