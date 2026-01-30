using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using yumeisal.App_Libs;
using yumeisal.Areas.SHOP.Models;

namespace yumeisal.Areas.SHOP.Service
{
    public class PayService
    {
        public static MyPayResult sendOrder(string OrderID, string ip, string host, HttpContext httpContext, string PEN)
        {
            OrderService order = new OrderService();

            List<ProductDataDTO> productItem = new List<ProductDataDTO>();

            ProductModel Model = new ProductModel();

            ProductModel.OrderHeads OrderHeads = new ProductModel.OrderHeads();
            OrderHeads = Model.getSaleOrderHeads(OrderID);

            List<ProductModel.OrderDetails> OrderList = new List<ProductModel.OrderDetails>();
            OrderList = Model.getSaleOrderDetails(OrderID);

            ProductModel.Coupon CouponList = new ProductModel.Coupon();
            CouponList = Model.getSaleCoupon(OrderID);

            var COUPON_DISCOUNT = Model.getCouponDisc(OrderID);

            decimal qty = 0;

            if (PEN == "")
            {
                PEN = "ALL";
            }

            foreach (var item in OrderList)
            {
                productItem.Add(new ProductDataDTO()
                {
                    id = item.PRODUCT_ID.ToString(),
                    name = item.PRODUCT_NAME,
                    // 改用 decimal 並使用 "0.##" 格式 (100.50->100.5, 100.00->100)
                    cost = Convert.ToDecimal(item.PRICE).ToString("0.##"),
                    amount = item.QTY.ToString(),
                    total = Convert.ToDecimal(item.AMT).ToString("0.##")
                });
                qty += item.QTY;
            }

            string MerchantTradeNo = OrderID + DateTime.Now.ToString("ddHHmmss");
            // 修正
            string TotalAmount = (Convert.ToDecimal(OrderHeads.TAMT) + Convert.ToDecimal(OrderHeads.FREIGHT)).ToString("0.##");


            var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
             var storeId = config.GetValue<string>("MyPaySettings:StoreId");
             var apiKey = config.GetValue<string>("MyPaySettings:apiKey");

            // 設定 OrderDataDTO 
            OrderDataDTO data = new OrderDataDTO()
            {
                //StoreId = "528751380010",  //測試暫時用
                //StoreId = "538720520001",  //正式用
                StoreId = storeId, //新測試
                Item = qty.ToString(),
                // [錯誤] 這裡做了四捨五入取整數，導致小數點訂單金額不符
                // Cost = Math.Round(Convert.ToDecimal(OrderHeads.TAMT), 0, MidpointRounding.AwayFromZero).ToString(),

                // [請改為] 直接轉 decimal 並格式化，保留小數點
                Cost = Convert.ToDecimal(OrderHeads.TAMT).ToString("0.##"),

                UserId = UserInfo_fronted.getUserInfo(httpContext.Session).PASS_NO,
                OrderId = OrderHeads.ORDER_NO,
                PFN = PEN,
                IP = httpContext.Features.Get<IHttpConnectionFeature>().RemoteIpAddress.ToString(),
                Discount = COUPON_DISCOUNT,

                //  確保運費也是同樣的格式
                // Shippiing_fee = OrderHeads.FREIGHT.ToString(),
                Shippiing_fee = Convert.ToDecimal(OrderHeads.FREIGHT).ToString("0.##"),

                SuccessReturl = host + "/SHOP/OrderList/orderList",
                FailureReturl = host + "/SHOP/Purchase/checkout/",
                ProductData = productItem,
            };

            //string apiKey = "EUoXHqyJxqVKnzIG9Bss0VZ70zxkCE6f"; //測試
            var resultJson = order.SendOrder(apiKey, data, httpContext);
            var result = JsonConvert.DeserializeObject<MyPayResult>(resultJson);

            return result;
        }
    }
}
