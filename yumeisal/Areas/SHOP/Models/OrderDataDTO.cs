using System.Collections.Generic;

namespace yumeisal.Areas.SHOP.Models
{
    public class OrderDataDTO
    {
        public string StoreId { get; set; }
        public string Item { get; set; }
        public string Cost { get; set; }
        public string UserId { get; set; }
        public string OrderId { get; set; }
        public string PFN { get; set; }
        public string IP { get; set; }
        public string Discount { get; set; }
        public string Shippiing_fee { get; set; }
        public string SuccessReturl { get; set; }
        public string FailureReturl { get; set; }
        public string data_json { get; set; }

        public List<ProductDataDTO> ProductData { get; set; }
    }
}
