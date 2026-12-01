using Instruments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Toys;

namespace УП02.Helpers
{
    public class OrderCard
    {
        public Orders Entity { get; set; }
        public string Composition { get; set; }
        public string StatusName { get; set; }
        public string PickupAddress {  get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }

        public static string FormatComposition(IEnumerable<OrderItems> items,
            Dictionary<int, string> articlesByProductId)
        {
            return string.Join(", ", items.Select(item =>
                Lookup(articlesByProductId, item.ProductId) + ", " + item.Quantity));
        }

        // Безопасный поиск в словаре: вместо исключения возвращает прочерк
        public static string Lookup(Dictionary<int, string> dictionary, int key)
        {
            return dictionary.TryGetValue(key, out string value) ? value : "—";
        }
    }
}
