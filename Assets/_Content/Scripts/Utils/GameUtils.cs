using Cysharp.Threading.Tasks;
using UnityEngine.Localization.Settings;

namespace _Content.Scripts.Utils
{
    public static class GameUtils
    {
        public static async UniTask<string> GetTerm(string table, string term) =>
            await LocalizationSettings.StringDatabase.GetLocalizedStringAsync(table, term);
    }
}