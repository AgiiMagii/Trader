using System.ComponentModel;

namespace Trader.Business.Products
{
    public enum Freshness
    {
        Expired,
        Normal,
        Fresh,
        Rotten
    }

    public enum ProductType
    {
        [Description("/UI/Assets/Images/SwissCheese.png")]
        Cheese,
        [Description("/UI/Assets/Images/FishSteak.png")]
        Fish,
        [Description("/UI/Assets/Images/SalmonSteak.png")]
        Salmon,
        [Description("/UI/Assets/Images/OliveOil.png")]
        Oil,
        [Description("/UI/Assets/Images/Croissant.png")]
        Croissant,
        [Description("/UI/Assets/Images/Soda.png")]
        Soda,
        [Description("/UI/Assets/Images/Carrots.png")]
        Carrots,
        [Description("/UI/Assets/Images/Oranges.png")]
        Oranges,
        [Description("/UI/Assets/Images/Lemons.png")]
        Lemons,
        [Description("/UI/Assets/Images/Avocado.png")]
        Avocado,
        [Description("/UI/Assets/Images/Watermelons.png")]
        Watermelon,
        [Description("/UI/Assets/Images/Jam.png")]
        Jam,
        [Description("/UI/Assets/Images/MilkBottle.png")]
        Milk,
        [Description("/UI/Assets/Images/Eggs.png")]
        Eggs,
        [Description("/UI/Assets/Images/Blueberries.png")]
        Blueberries,
        [Description("/UI/Assets/Images/CoffeeBeans.png")]
        Coffee,
        [Description("/UI/Assets/Images/Rice.png")]
        Rice,
        [Description("/UI/Assets/Images/Pineapple.png")]
        Pineapple,
        [Description("/UI/Assets/Images/Onions.png")]
        Onions,
        [Description("/UI/Assets/Images/Honey.png")]
        Honey,
        [Description("/UI/Assets/Images/Cabbage.png")]
        Cabbage,
        [Description("/UI/Assets/Images/Sausage.png")]
        Sausage,
        [Description("/UI/Assets/Images/Steak.png")]
        Steak,
        [Description("/UI/Assets/Images/Nuts.png")]
        Nuts
    }

    public enum ProductPriceCategory
    {
        Low,
        Medium,
        High,
        VeryHigh
    }
}
