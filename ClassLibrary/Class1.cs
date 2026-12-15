namespace WSUniversalLib
{
    public class Calculation
    {
        /// <summary>
        /// Рассчитывает целое количество условных единиц товара, необходимых для закупки,
        /// с учетом скидки, коэффициента категории и страхового запаса (потерь при логистике).
        /// </summary>
        /// <param name="categoryId">Идентификатор категории товара (допустимые значения: 1, 2, 3).</param>
        /// <param name="supplierId">Идентификатор поставщика (допустимые значения: 1, 2).</param>
        /// <param name="count">Количество необходимого товара для заказа (должно быть больше 0).</param>
        /// <param name="price">Базовая цена за единицу товара (должна быть больше 0).</param>
        /// <param name="discount">Размер действующей скидки в процентах (от 0 до 100 не включительно).</param>
        /// <returns>
        /// Итоговое целое количество условных единиц закупки, округленное в большую сторону,
        /// или <c>-1</c>, если переданы некорректные параметры либо несуществующие идентификаторы.
        /// </returns>
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            // Проверка корректности количества, цены и скидки
            if (count <= 0 || price <= 0 || discount < 0 || discount >= 100)
            {
                return -1;
            }
            double categoryCoefficient;
            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 1.15;
                    break;
                case 2:
                    categoryCoefficient = 1.4;
                    break;
                case 3:
                    categoryCoefficient = 2.05;
                    break;
                default:
                    return -1;
            }
            double lossPercentage;
            switch (supplierId)
            {
                case 1:
                    lossPercentage = 0.003;
                    break;
                case 2:
                    lossPercentage = 0.0012;
                    break;
                default:
                    return -1;
            }
            double priceWithDiscount = price * (1.0 - (discount / 100.0));
            double baseVolume = count * priceWithDiscount * categoryCoefficient;
            double totalWithSafety = baseVolume / (1.0 - lossPercentage);
            return (int)Math.Ceiling(totalWithSafety);
        }
    }
}
