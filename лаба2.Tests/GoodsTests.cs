using System;
using System.Collections.Generic;
using System.Linq;
using Lab2.Part2;
using Xunit;

namespace Lab2.Tests.Part2
{
    // Тестовые объекты с заранее известными характеристиками.
    internal static class Samples
    {
        public static readonly DateOnly Today = new(2026, 11, 22);

        public static Manufacturer Maker() => new("Кондитерская «Север»", "Россия");

        public static Product Bread() =>
            new("Хлеб Бородинский", 65.90m, new Manufacturer("Хлебозавод № 1", "Россия"),
                400, new DateOnly(2026, 11, 20), 3);

        public static Confectionery Marshmallow() =>
            new("Зефир ванильный", 189m, new Manufacturer("Шармэль", "Россия"),
                250, new DateOnly(2026, 11, 1), 30, 326);

        public static Cake Napoleon(string filling = "заварной крем") =>
            new("Наполеон", 1450m, Maker(), 1200, new DateOnly(2026, 11, 21), 3, 330, 2, filling);

        public static Candy Squirrel() =>
            new("Белочка", 520m, new Manufacturer("Красный Октябрь", "Россия"),
                300, new DateOnly(2026, 6, 1), 180, 530, 24, true);

        public static Flowers Roses() =>
            new("Роза Фридом", 150m, new Manufacturer("Флора Кубани", "Россия"),
                "красный", 15, new DateOnly(2026, 11, 14), 7);

        public static Watch Amphibia() =>
            new("Амфибия 420059", 12990m, new Manufacturer("Восток", "Россия"), "механический", 24, true);

        public static Goods[] All() =>
            new Goods[] { Bread(), Marshmallow(), Napoleon(), Squirrel(), Roses(), Amphibia() };
    }

    // Тесты общих свойств товара и класса Manufacturer.
    public class GoodsCommonTests
    {
        [Fact]
        public void Constructor_SetsCommonProperties()
        {
            Product bread = Samples.Bread();

            Assert.Equal("Хлеб Бородинский", bread.Name);
            Assert.Equal(65.90m, bread.Price);
            Assert.Equal("Хлебозавод № 1", bread.Manufacturer.Name);
            Assert.Equal("Россия", bread.Manufacturer.Country);
        }

        [Fact]
        public void Name_IsTrimmed()
        {
            Product bread = Samples.Bread();

            bread.Name = "  Батон  ";

            Assert.Equal("Батон", bread.Name);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Name_Empty_ThrowsArgumentException(string value)
        {
            Product bread = Samples.Bread();

            Assert.Throws<ArgumentException>(() => { bread.Name = value; });
        }

        [Theory]
        [InlineData(-0.01)]
        [InlineData(10_000_000.01)]
        public void Price_OutOfRange_ThrowsArgumentOutOfRangeException(double value)
        {
            Product bread = Samples.Bread();

            Assert.Throws<ArgumentOutOfRangeException>(() => { bread.Price = (decimal)value; });
        }

        [Fact]
        public void Constructor_NullManufacturer_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => new Watch("Модель", 100m, null!, "кварцевый", 12, false));
        }

        [Fact]
        public void Manufacturer_EmptyCountry_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Manufacturer("Восток", " "));
        }

        [Fact]
        public void Manufacturer_ToString_ContainsNameAndCountry()
        {
            Assert.Equal("Восток (Россия)", new Manufacturer("Восток", "Россия").ToString());
        }

        [Fact]
        public void Goods_IsAbstract()
        {
            Assert.True(typeof(Goods).IsAbstract);
        }
    }

    // Тесты классов Product, Confectionery, Cake, Candy (ветка продуктов питания).
    public class FoodTests
    {
        [Fact]
        public void Product_ExpirationDate_IsProducedOnPlusShelfLife()
        {
            Assert.Equal(new DateOnly(2026, 11, 23), Samples.Bread().ExpirationDate);
        }

        [Fact]
        public void Product_IsExpired_ComparesWithExpirationDate()
        {
            // Хлеб годен до 23.11.2026.
            Product bread = Samples.Bread();

            Assert.False(bread.IsExpired(new DateOnly(2026, 11, 23)));
            Assert.True(bread.IsExpired(new DateOnly(2026, 11, 24)));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(Product.MaxWeightGrams + 1)]
        public void Product_Weight_OutOfRange_ThrowsArgumentOutOfRangeException(int value)
        {
            Product bread = Samples.Bread();

            Assert.Throws<ArgumentOutOfRangeException>(() => { bread.WeightGrams = value; });
        }

        [Fact]
        public void Cake_GetFinalPrice_IsPricePerKgTimesWeight()
        {
            // 1450 руб./кг * 1,2 кг = 1740 руб.
            Assert.Equal(1740m, Samples.Napoleon().GetFinalPrice());
        }

        [Fact]
        public void Cake_FinalPrice_ChangesWithWeight()
        {
            Cake cake = Samples.Napoleon();

            cake.WeightGrams = 500;

            Assert.Equal(725m, cake.GetFinalPrice());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(Cake.MaxTiers + 1)]
        public void Cake_Tiers_OutOfRange_ThrowsArgumentOutOfRangeException(int tiers)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Cake("Торт", 1000m, Samples.Maker(), 1000, Samples.Today, 3, 300, tiers, "крем"));
        }

        [Fact]
        public void Candy_FinalPrice_IsPricePerBox()
        {
            Assert.Equal(520m, Samples.Squirrel().GetFinalPrice());
        }

        [Fact]
        public void Candy_IsSealed_AndCakeIsNot()
        {
            Assert.True(typeof(Candy).IsSealed);
            Assert.False(typeof(Cake).IsSealed);
        }

        [Fact]
        public void Cake_And_Candy_AreConfectioneryAndProduct()
        {
            Assert.IsAssignableFrom<Confectionery>(Samples.Napoleon());
            Assert.IsAssignableFrom<Product>(Samples.Squirrel());
            Assert.IsAssignableFrom<IPerishable>(Samples.Squirrel());
        }
    }

    // Тесты классов Flowers и Watch.
    public class FlowersAndWatchTests
    {
        [Fact]
        public void Flowers_GetFinalPrice_IsPricePerStemTimesCount()
        {
            // 150 руб. * 15 шт. = 2250 руб.
            Assert.Equal(2250m, Samples.Roses().GetFinalPrice());
        }

        [Fact]
        public void Flowers_IsExpired_OnDemoDate()
        {
            // Розы срезаны 14.11 и свежие 7 суток, то есть до 21.11.
            Flowers roses = Samples.Roses();

            Assert.Equal(new DateOnly(2026, 11, 21), roses.ExpirationDate);
            Assert.True(roses.IsExpired(Samples.Today));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(Flowers.MaxStemCount + 1)]
        public void Flowers_StemCount_OutOfRange_ThrowsArgumentOutOfRangeException(int value)
        {
            Flowers roses = Samples.Roses();

            Assert.Throws<ArgumentOutOfRangeException>(() => { roses.StemCount = value; });
        }

        [Fact]
        public void Watch_IsNotPerishable()
        {
            Assert.False(Samples.Amphibia() is IPerishable);
        }

        [Fact]
        public void Watch_StorageConditions_DependOnWaterproof()
        {
            var plain = new Watch("Модель", 3000m, new Manufacturer("Заря", "Россия"), "кварцевый", 12, false);

            Assert.Contains("влаги", plain.GetStorageConditions());
            Assert.DoesNotContain("влаги", Samples.Amphibia().GetStorageConditions());
        }
    }

    // Тесты методов Object, переопределённых в торте:
    // Equals, GetHashCode и ToString.
    public class CakeObjectMethodsTests
    {
        [Fact]
        public void Equals_SameCharacteristics_IsTrue()
        {
            Cake first = Samples.Napoleon();
            Cake second = Samples.Napoleon();

            Assert.NotSame(first, second);
            Assert.True(first.Equals(second));
        }

        [Fact]
        public void Equals_DifferentFilling_IsFalse()
        {
            Assert.False(Samples.Napoleon().Equals(Samples.Napoleon("сливочный крем")));
        }

        [Fact]
        public void Equals_NullOrOtherType_IsFalse()
        {
            Cake cake = Samples.Napoleon();

            Assert.False(cake.Equals(null));
            Assert.False(cake.Equals(Samples.Squirrel()));
            Assert.False(cake.Equals("Наполеон"));
        }

        [Fact]
        public void GetHashCode_EqualCakes_HaveEqualHashCodes()
        {
            Assert.Equal(Samples.Napoleon().GetHashCode(), Samples.Napoleon().GetHashCode());
        }

        [Fact]
        public void HashSet_FindsCakeAfterMutableFieldsChange()
        {
            Cake cake = Samples.Napoleon();
            var set = new HashSet<Cake> { cake };

            cake.WeightGrams = 500;
            cake.Price = 999m;

            Assert.Contains(cake, set);
        }

        [Fact]
        public void ToString_ContainsTypeAndAllLevelsOfHierarchy()
        {
            string text = Samples.Napoleon().ToString();

            // Проверяем, что в строке есть данные всех четырёх уровней:
            // Goods, Product, Confectionery и Cake.
            Assert.StartsWith("Торт (Cake): «Наполеон»", text);
            Assert.Contains("масса 1200 г; годен до 24.11.2026", text);
            Assert.Contains("330 ккал/100 г", text);
            Assert.EndsWith("ярусов 2; начинка: заварной крем", text);
        }
    }

    // Тесты полиморфизма: массив ссылок базового типа на объекты разных классов.
    public class PolymorphismTests
    {
        [Fact]
        public void ToString_OfEachElement_StartsWithItsCategoryAndType()
        {
            string[] texts = Samples.All().Select(item => item.ToString()).ToArray();

            Assert.StartsWith("Продукт питания (Product):", texts[0]);
            Assert.StartsWith("Кондитерское изделие (Confectionery):", texts[1]);
            Assert.StartsWith("Торт (Cake):", texts[2]);
            Assert.StartsWith("Конфеты (Candy):", texts[3]);
            Assert.StartsWith("Цветы (Flowers):", texts[4]);
            Assert.StartsWith("Часы (Watch):", texts[5]);
        }

        [Fact]
        public void GetFinalPrice_CallsOverrideOfActualClass()
        {
            decimal[] prices = Samples.All().Select(item => item.GetFinalPrice()).ToArray();

            Assert.Equal(new[] { 65.90m, 189m, 1740m, 520m, 2250m, 12990m }, prices);
        }

        [Fact]
        public void GetStorageConditions_IsDifferentForEachClass()
        {
            int distinct = Samples.All().Select(item => item.GetStorageConditions()).Distinct().Count();

            Assert.Equal(6, distinct);
        }

        [Fact]
        public void PerishableFilter_FindsFiveItems_OneExpired()
        {
            IPerishable[] perishable = Samples.All().OfType<IPerishable>().ToArray();

            Assert.Equal(5, perishable.Length);
            Assert.Single(perishable, item => item.IsExpired(Samples.Today));
        }

        [Fact]
        public void BaseReference_ChangesAreVisibleThroughDerivedReference()
        {
            Goods item = Samples.Roses();

            item.Price = 100m;

            // 100 руб. * 15 шт.: виртуальный метод класса Flowers видит новую цену.
            Assert.Equal(1500m, item.GetFinalPrice());
            Assert.Equal(100m, ((Flowers)item).Price);
        }
    }
}
