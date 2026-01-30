using System.Collections.Generic;

namespace yumeisal.Areas.SHOP.Models
{
    public class OrderDataRequest
    {
        public string store_uid { get; set; }
        public string item { get; set; }
        public string cost { get; set; }
        public string user_id { get; set; }
        public string order_id { get; set; }
        public string ip { get; set; }
        public string pfn { get; set; }
        public string discount { get; set; }
        public string shipping_fee { get; set; }
        public string success_returl { get; set; }
        public string failure_returl { get; set; }
    }
    public class OrderDataRequestOFF
    {
        public string store_uid { get; set; }
        public string cost { get; set; }
        public string user_id { get; set; }
        public string order_id { get; set; }
        public string ip { get; set; }
        public string pfn { get; set; }
        public string data_json { get; set; }
        public List<ProductDataDTO> items { get; set; }
    }
}
