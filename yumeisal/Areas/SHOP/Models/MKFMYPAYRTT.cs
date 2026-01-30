using System;

namespace yumeisal.Areas.SHOP.Models
{
    public class MKFMYPAYRTT
    {
        public string a_key { get; set; }
        public string prc { get; set; }
        public string cardno { get; set; }
        public string acode { get; set; }
        public string order_id { get; set; }
        public string user_id { get; set; }
        public string uid { get; set; }
        public decimal cost { get; set; }
        public string currency { get; set; }
        public decimal actual_cost { get; set; }
        public string actual_currency { get; set; }
        public decimal love_cost { get; set; }
        public string retmsg { get; set; }
        public string pfn { get; set; }
        public DateTime finishtime { get; set; }
        public string payment_name { get; set; }
        public int nois { get; set; }
        public int group_id { get; set; }
        public string echo_0 { get; set; }
        public string echo_1 { get; set; }
        public string echo_2 { get; set; }
        public string echo_3 { get; set; }
        public string echo_4 { get; set; }
        public string CRT_NO { get; set; }
        public DateTime CRT_DATE { get; set; }
        public DateTime UPD_DATE { get; set; }
        public string UPD_NO { get; set; }
    }

    public class PAYRTT
    {
        public string uid { get; set; }
        public string key { get; set; }
        public string prc { get; set; }
        public string finishtime { get; set; }
        public string cardno { get; set; }
        public string acode { get; set; }
        public string card_type { get; set; }
        public string order_id { get; set; }
        public string user_id { get; set; }
        public string cost { get; set; }
        public string currency { get; set; }
        public string actual_cost { get; set; }
        public string actual_currency { get; set; }
        public string love_cost { get; set; }
        public string retmsg { get; set; }
        public string pfn { get; set; }
        public string trans_type { get; set; }
        public string redeem { get; set; }
        public string installment { get; set; }
        public string payment_name { get; set; }
        public string nois { get; set; }
        public string group_id { get; set; }
        public string bank_id { get; set; }
        public string expired_date { get; set; }
        public string result_type { get; set; }
        public string result_content_type { get; set; }
        public string result_content { get; set; }
        public string echo_0 { get; set; }
        public string echo_1 { get; set; }
        public string echo_2 { get; set; }
        public string echo_3 { get; set; }
        public string echo_4 { get; set; }
    }
}
