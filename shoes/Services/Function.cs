using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace shoes.Services
{
    internal class Function
    {
        /// <summary>
        /// Возращает самый популярный продукт по заказам
        /// </summary>
        /// <returns></returns>
        public static Product BestProduct()
        {
            return Core.FootwearEntities.OrderLine
                .GroupBy(ol => ol.Product)
                .OrderByDescending(g => g.Sum(ol => ol.Count))
                .Select(g => g.Key)
                .FirstOrDefault();
        }
    }
}
