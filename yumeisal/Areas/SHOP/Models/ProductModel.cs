using KSIKernel_Core;
using KSIKernel_Core.Database;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace yumeisal.Areas.SHOP.Models
{
    public class ProductModel
    {
        DBController l_db = new DBController();
        Hashtable l_ht = new Hashtable(); //創建一個Hashtable

        public class OrderHeads
        {

            public int ORDER_ID { get; set; }
            public string ORDER_NO { get; set; }
            public DateTime ORDER_DATE { get; set; }
            public int SHOP_ID { get; set; }
            public string SHOP_NAME { get; set; }
            public int VENDOR_ID { get; set; }
            public string RECEIV_NAME { get; set; }
            public string RECEIV_EMAIL { get; set; }
            public string RECEIV_TEL { get; set; }
            public string PAYMENT_METHOD { get; set; }
            public string PAYMENT_METHOD_NM { get; set; }
            public string PAYMENT_USE { get; set; }
            public string PAYMENT_USE_NM { get; set; }
            public string SHIP_TYPE { get; set; }
            public DateTime SHIP_DATE { get; set; }
            public int DELIVERY_GROUP_ID { get; set; }
            public decimal TAMT { get; set; }
            public decimal FREIGHT { get; set; }
            public string STATUS { get; set; }
            public string MEMO { get; set; }

        }

        public class OrderDetails
        {
            public int ORDER_ID { get; set; }
            public int ORDER_DETAIL_ID { get; set; }
            public int PRODUCT_ID { get; set; }
            public string PRODUCT_NAME { get; set; }
            public decimal QTY { get; set; }
            public decimal PRICE { get; set; }
            public decimal AMT { get; set; }

        }

        public class Coupon
        {
            public int COUPON_D_ID { get; set; }
            public string COUPON_KIND { get; set; }
            public int COUPON_DISCOUNT { get; set; }

        }

        public class DELIVERY_GROUP
        {
            public string DELIVERY_DATE { get; set; }
            public string DELVERY_SHIP_DAY { get; set; }
        }

        public OrderHeads getSaleOrderHeads(string OrderID)
        {

            string sql = @"SELECT M.ORDER_ID, M.ORDER_NO, M.ORDER_DATE, M.SHOP_ID, S.SHOP_NAME, M.VENDOR_ID, M.RECEIV_NAME, M.RECEIV_EMAIL, M.RECEIV_TEL,
                        M.PAYMENT_METHOD, S1.CODE_TXT AS PAYMENT_METHOD_NM, M.PAYMENT_USE, S2.CODE_TXT AS PAYMENT_USE_NM, M.SHIP_TYPE, M.SHIP_DATE, M.DELIVERY_GROUP_ID, M.TAMT, M.FREIGHT, M.STATUS, M.MEMO
                        FROM GM_PUR_ORDER_HEAD M
                        LEFT JOIN GM_PUR_SHOP S ON S.SHOP_ID = M.SHOP_ID
                        LEFT JOIN SYSCOMMI S1 ON S1.COMM_NO = 'PAYMENT_METHOD' AND  M.PAYMENT_METHOD = S1.CODE_NO
                        LEFT JOIN SYSCOMMI S2 ON S2.COMM_NO = 'PAYMENT_USE' AND  M.PAYMENT_USE = S2.CODE_NO
                        WHERE ORDER_ID = @ORDER_ID";
            l_ht.Clear();
            l_ht.Add("@ORDER_ID", new StructureSQLParameter(OrderID, SqlDbType.NVarChar));
            var result = l_db.FillToList<OrderHeads>(sql, l_ht);
            return result.FirstOrDefault();
        }

        public List<OrderDetails> getSaleOrderDetails(string OrderID)
        {
            string sql = @"SELECT M.ORDER_ID, M.ORDER_DETAIL_ID, M.PRODUCT_ID, N.PRODUCT_NAME, M.QTY, M.PRICE, M.AMT 
                            FROM GM_PUR_ORDER_DETAIL M
                            LEFT JOIN GM_SAL_PRODUCT N ON N.PRODUCT_ID = M.PRODUCT_ID
                            WHERE ORDER_ID = @ORDER_ID";
            l_ht.Clear();
            l_ht.Add("@ORDER_ID", new StructureSQLParameter(OrderID, SqlDbType.NVarChar));
            var result = l_db.FillToList<OrderDetails>(sql, l_ht);
            return result;
        }

        public OrderHeads getSaleOrderHeadsFromOrderNo(string ORDER_NO)
        {

            string sql = @"SELECT DISTINCT M.ORDER_ID, M.ORDER_NO, M.ORDER_DATE, M.SHOP_ID, S.SHOP_NAME, M.VENDOR_ID, M.RECEIV_NAME, M.RECEIV_EMAIL, M.RECEIV_TEL,
                        M.PAYMENT_METHOD, S1.CODE_TXT AS PAYMENT_METHOD_NM, M.PAYMENT_USE, S2.CODE_TXT AS PAYMENT_USE_NM, M.SHIP_TYPE, M.SHIP_DATE, M.DELIVERY_GROUP_ID, M.TAMT, M.FREIGHT, M.STATUS, M.MEMO
                        FROM GM_PUR_ORDER_HEAD M
                        LEFT JOIN GM_PUR_SHOP S ON S.SHOP_ID = M.SHOP_ID
                        LEFT JOIN SYSCOMMI S1 ON S1.COMM_NO = 'PAYMENT_METHOD' AND  M.PAYMENT_METHOD = S1.CODE_NO
                        LEFT JOIN SYSCOMMI S2 ON S2.COMM_NO = 'PAYMENT_USE' AND  M.PAYMENT_USE = S2.CODE_NO
                        WHERE ORDER_NO = @ORDER_NO";
            l_ht.Clear();
            l_ht.Add("@ORDER_NO", new StructureSQLParameter(ORDER_NO, SqlDbType.NVarChar));
            var result = l_db.FillToList<OrderHeads>(sql, l_ht);
            return result.FirstOrDefault();
        }

        public string updPayStatus(string OrderID, string STATUS, string RTNCODE)
        {
            string sql = @" update GM_PUR_ORDER_HEAD set status = @STATUS, MYPAY_RTNCODE = @RTNCODE, UPD_NO='MYPAY', UPD_DATE=GETDATE() where ORDER_ID = @ORDER_ID ";
            l_ht.Clear();
            l_ht.Add("@ORDER_ID", new StructureSQLParameter(OrderID, SqlDbType.NVarChar));
            l_ht.Add("@STATUS", new StructureSQLParameter(STATUS, SqlDbType.NVarChar));
            l_ht.Add("@RTNCODE", new StructureSQLParameter(RTNCODE, SqlDbType.NVarChar));
            int cnt = l_db.DbExecuteNonQuery(sql, l_ht);
            if (cnt > 0)
            {

                return "true";
            }
            else
            {
                return "false";
            }
        }

        public Coupon getSaleCoupon(string OrderID)
        {
            string sql = @"SELECT COUPON_D_ID, COUPON_KIND, -COUPON_DISCOUNT AS COUPON_DISCOUNT FROM GM_SAL_COUPON_D WHERE ORDER_HEAD_ID=@ORDER_ID AND COUPON_KIND != '01'";
            l_ht.Clear();
            l_ht.Add("@ORDER_ID", new StructureSQLParameter(OrderID, SqlDbType.NVarChar));
            var result = l_db.FillToList<Coupon>(sql, l_ht);
            return result.FirstOrDefault();
        }

        public string getCouponDisc(string OrderID)
        {
            string sql = @"SELECT - isNull(COUPON_DISCOUNT, 0) AS COUPON_DISCOUNT FROM GM_SAL_COUPON_D WHERE ORDER_HEAD_ID=@ORDER_ID AND COUPON_KIND != '01'";
            l_ht.Clear();
            l_ht.Add("@ORDER_ID", new StructureSQLParameter(OrderID, SqlDbType.NVarChar));
            var result = l_db.DbExecuteScalar_Str(sql, l_ht);
            if(result == "")
            {
                result = "0";
            }
            return result;
        }

        public void updShipDate(string OrderID, string DELIVERY_GROUP_ID, string SHIP_DATE)
        {
            try
            {
                var firstDay = DateTime.Now.Date;
                var date = DateTime.Now.Date;
                var week = Convert.ToInt32(DateTime.Now.DayOfWeek);
                var hour = DateTime.Now.Hour;
                var cnt = 0;
                var i = 0;
                var cnt2 = 0;
                var weekCHT = "";
                MyLogger myUserlogger = new MyLogger(LoggerType.SYSTEM, "MyPayController");

                string sql = @"SELECT DELIVERY_DATE, DELVERY_SHIP_DAY FROM GM_BAS_DELIVERY_GROUP WHERE DELIVERY_GROUP_ID = @DELIVERY_GROUP_ID";
                l_ht.Add("@DELIVERY_GROUP_ID", new StructureSQLParameter(DELIVERY_GROUP_ID, SqlDbType.NVarChar));
                var l_dt = l_db.FillToList<DELIVERY_GROUP>(sql, l_ht);
                var weekD = l_dt[0].DELIVERY_DATE.Split(',');
                var delay_ship_day = Convert.ToInt32(l_dt[0].DELVERY_SHIP_DAY);
                var x = weekD.Contains(week.ToString());
                if (hour <= 8)
                {
                    firstDay = firstDay.AddDays(-1);
                }

                while (cnt < 10)
                {
                    firstDay = firstDay.AddDays(1);
                    week = Convert.ToInt32(firstDay.DayOfWeek);
                    //如果是工作日+1
                    x = weekD.Contains(week.ToString());
                    cnt++;

                    if (cnt >= delay_ship_day && weekD.Contains(week.ToString()))
                    {
                        break;
                    }
                    if (i > 10)
                    {
                        break;
                    }

                    i++;
                }
                if (firstDay <= Convert.ToDateTime(SHIP_DATE))
                {
                    myUserlogger.WriteLog(LogType.Info, "[GM_PUR_ORDER_HEAD][ORDER_ID]:"+ OrderID + "[SHIP_DATE]:" + SHIP_DATE);
                    return;
                }
                else
                {
                    sql = @"UPDATE GM_PUR_ORDER_HEAD SET SHIP_DATE = @SHIP_DATE WHERE ORDER_ID = @ORDER_ID";
                    l_ht.Clear();
                    l_ht.Add("@ORDER_ID", new StructureSQLParameter(OrderID, SqlDbType.NVarChar));
                    l_ht.Add("@SHIP_DATE", new StructureSQLParameter(firstDay.ToString("yyyy/MM/dd"), SqlDbType.NVarChar));
                    l_db.DbExecuteNonQuery(sql, l_ht);

                    myUserlogger.WriteLog(LogType.Info, "[GM_PUR_ORDER_HEAD][ORDER_ID]:" + OrderID + "[SHIP_DATE]:" + firstDay.ToString("yyyy/MM/dd"));
                }
                
            }
            catch(Exception ex)
            {
                MyLogger myUserlogger = new MyLogger(LoggerType.SYSTEM, "MyPayController");
                myUserlogger.WriteLog(LogType.Warn, "[Error]" + ex.ToString());
            }
            
        }
    }
}
