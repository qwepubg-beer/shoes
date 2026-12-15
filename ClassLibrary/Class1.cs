namespace ClassLibrary
{
    public class ProcurementService
    {
        /// <summary>
        /// Рассчитывает необходимое целое количество упаковок (условных единиц) для закупки.
        /// </summary>
        /// <param name="requiredCount">Требуемое количество единиц товара по заказу (Count).</param>
        /// <param name="currentRemains">Текущий остаток товара на складе (Product.Remains).</param>
        /// <param name="unitsPerPackage">Количество штук в одной упаковке (зависит от единицы измерения / категории).</param>
        /// <param name="safetyStockPercent">Процент страхового запаса на потери/брак (например, 5 для 5%).</param>
        /// <param name="supplierMinOrderPackages">Минимальная партия закупки у поставщика (в упаковках, по умолчанию 1).</param>
        /// <returns>Целое количество упаковок к закупке.</returns>
        public int CalculatePurchasePackages(
            int requiredCount,
            int currentRemains,
            int unitsPerPackage = 1,
            double safetyStockPercent = 0.0,
            int supplierMinOrderPackages = 1)
        {
            if (requiredCount <= 0)
                return 0;
            if (unitsPerPackage <= 0)
                throw new ArgumentException("Количество товара в упаковке должно быть больше нуля.", nameof(unitsPerPackage));
            if (safetyStockPercent < 0)
                throw new ArgumentException("Страховой запас не может быть отрицательным.", nameof(safetyStockPercent));
            int deficit = requiredCount - Math.Max(0, currentRemains);
            if (deficit <= 0)
                return 0;
            double totalWithSafety = deficit * (1.0 + (safetyStockPercent / 100.0));
            int packagesNeeded = (int)Math.Ceiling(totalWithSafety / unitsPerPackage);
            return Math.Max(packagesNeeded, supplierMinOrderPackages);
        }
        /// <summary>
        /// Рассчитывает итоговую стоимость закупки партии с учетом скидки товара.
        /// </summary>
        /// <param name="packagesCount">Количество закупаемых упаковок.</param>
        /// <param name="unitsPerPackage">Количество единиц в одной упаковке.</param>
        /// <param name="unitPrice">Цена за единицу товара (Product.Price).</param>
        /// <param name="discountPercent">Скидка в процентах (Product.Discount).</param>
        /// <returns>Итоговая стоимость закупки.</returns>
        public double CalculatePurchaseCost(
            int packagesCount,
            int unitsPerPackage,
            double unitPrice,
            int discountPercent = 0)
        {
            if (packagesCount <= 0 || unitsPerPackage <= 0 || unitPrice <= 0)
                return 0.0;
            int validDiscount = Math.Max(0, Math.Min(100, discountPercent));

            double totalUnits = packagesCount * unitsPerPackage;
            double discountMultiplier = 1.0 - (validDiscount / 100.0);

            return Math.Round(totalUnits * unitPrice * discountMultiplier, 2);
        }
    }
}
