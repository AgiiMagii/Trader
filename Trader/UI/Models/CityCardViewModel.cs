using System.Text.RegularExpressions;
using Trader.Engine.Models;

namespace Trader.UI.Models
{
    public class CityCardViewModel : ObservableObject
    {
        private readonly CityInfo info;

        public CityCardViewModel(CityInfo info)
        {
            this.info = info;
        }

        public string Name => info.Name;
        public string DisplayName => Regex.Replace(info.Name, "(?<=[a-z])(?=[A-Z])", " ");
        public string ImagePath => $"/UI/Assets/Images/{info.Name}.png";
        public bool CanTravel => info.IsUnlocked && !info.IsCurrent;
        public bool IsUnlocked => info.IsUnlocked;
        public double ImageOpacity => info.IsUnlocked ? 1.0 : 0.35;        public System.Collections.Generic.IReadOnlyList<string> WantImages => info.WantImages;
        public bool HasWants => info.IsUnlocked && info.WantImages.Count > 0;

        public string InfoText
        {
            get
            {
                if (!info.IsUnlocked)
                    return $"Locked: {info.UnlockBalance:F0}\u20AC";
                if (info.IsCurrent)
                    return "You are here";
                return $"Trip: {info.TravelCost:F2}\u20AC";
            }
        }
    }
}
