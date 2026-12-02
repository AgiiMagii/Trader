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
        [Description("/UI/Assets/Images/Cheese.png")]
        Cheese,
        [Description("/UI/Assets/Images/Fish.png")]
        Fish,
        [Description("/UI/Assets/Images/MapleSyrup.png")]
        MapleSyrup,
        [Description("/UI/Assets/Images/BreadPretzel.png")]
        BreadPretzel,
        [Description("/UI/Assets/Images/CocaCola.png")]
        CocaCola,
        [Description("/UI/Assets/Images/Pomegranate.png")]
        Pomegranate,
        [Description("/UI/Assets/Images/Orange.png")]
        Orange,
        [Description("/UI/Assets/Images/Cherry.png")]
        Cherry,
        [Description("/UI/Assets/Images/Lemon.png")]
        Lemon,
        [Description("/UI/Assets/Images/Passionfruit.png")]
        Passionfruit,
        [Description("/UI/Assets/Images/Watermelon.png")]
        Watermelon,
        [Description("/UI/Assets/Images/Strawberry.png")]
        Strawberry
    }

    public enum ProductPriceCategory
    {
        Low,
        Medium,
        High
    }
}
