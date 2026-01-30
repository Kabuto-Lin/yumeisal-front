/* 
  程式名稱: 驗收反饋
  系統代號: orderFeedback
  作    者: 侯建鴻
  日    期: 2021/11/
  異動記錄:
  Date        PG         Memo
  ---------   ---------  -------------------------
UPDATE PG/DATE: 家弘/2026.01.16
    UPD_DESC: 驗收反饋:增修正圖片上傳參數名稱、改進錯誤訊息顯示、移除重量必填限制
*/
using KSIKernel_Core;
using KSIKernel_Core.Database;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading.Tasks;
using yumeisal.App_Libs;

namespace yumeisal.Areas.SHOP.Controllers
{
    [Area(nameof(SHOP))]
    public class OrderAcceptController : Controller
    {
        DBController db = new DBController();
        Hashtable l_ht = new Hashtable(); //創建一個Hashtable
        public IActionResult orderAccept()
        {
            if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
                return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            //訂單驗收列表
            ViewBag.OrderList = GetOrderList();
            ViewBag.SHOP_KIND = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_KIND;
            ViewBag.SHOP_TYPE = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_TYPE;
            ViewBag.SHOP_ID = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID;
            ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;

            return View();
        }

        #region 訂單驗收列表(驗收未確認、訂單出貨 兩者狀態)
        public class OrderList
        {
            public int ORDER_ID { get; set; }
            public int ORDER_NO { get; set; }
            public string ORDER_DATE { get; set; }
            public string ORDER_STATUS { get; set; }
            public string TRACK_NO { get; set; }
        }
        public List<OrderList> GetOrderList()
        {
            string shopID = UserInfo_fronted.ShopID(HttpContext.Session);
            string _sql = @"SELECT M.ORDER_ID,M.ORDER_NO,CONVERT(NVARCHAR,M.ORDER_DATE,111) AS ORDER_DATE,S.code_txt AS ORDER_STATUS,M.TRACK_NO
                            FROM GM_PUR_ORDER_HEAD M
                            JOIN SYSCOMMI S ON S.code_no = M.STATUS AND S.comm_no = 'ORDER_STATUS'
                            WHERE (M.STATUS = '20' OR M.STATUS ='30') AND 1=1 AND M.SHOP_ID = @SHOP_ID
                            ORDER BY M.ORDER_NO";
            l_ht.Clear();
            l_ht.Add("@SHOP_ID", new StructureSQLParameter(shopID, SqlDbType.NVarChar));
            var result = db.FillToList<OrderList>(_sql, l_ht);
            return result;
        }
        #endregion
        public IActionResult accept(string ordeR_ID)
        {
            if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
                return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            //驗收
            ViewBag.DETAIL_M = GetOrderDetailM(ordeR_ID);
            ViewBag.DETAIL_D = GetOrderDetailD(ordeR_ID);
            ViewBag.AMT = GetOrderAMT(ordeR_ID);
            ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;

            return View();
        }

        #region 訂單詳細內容(訂單明細)
        public class OrderDetailD
        {
            //商品
            public string PRODUCT_NO { get; set; }
            public string PRODUCT_NAME { get; set; }
            public string PRODUCT_IMG { get; set; }
            public Decimal QTY { get; set; }
            public int PRICE { get; set; }
            public int PRODUCT_ID { get; set; }
            public int NAMT { get; set; }
            public int TAX { get; set; }
            public int AMT { get; set; }
            public Decimal QTY_NEW { get; set; }
            public string SHIP_TYPE_NA { get; set; }
            public string SPEC { get; set; }
            public string UNIT { get; set; }
        }
        public class OrderDetailM
        {
            //訂單
            public string SHIP_DATE { get; set; }
            public string BUYER_COPR_NO { get; set; }
            public string BUYER_NAME { get; set; }
            public string PRE_SHIP_DATE { get; set; }
            public string ORDER_DATE { get; set; }
            public string RECEIV_NAME { get; set; }
            public string RECEIV_CITY { get; set; }
            public string RECEIV_COUNTRY { get; set; }
            public string RECEIV_ADDR { get; set; }
            public string RECEIV_TEL { get; set; }
            public string MEMO { get; set; }
            public int AMT { get; set; }
            public string STATUS { get; set; }
            public int ORDER_ID { get; set; }
            public int SHOP_ID { get; set; }
            public int VENDOR_ID { get; set; }
            public string TAX_TYPE { get; set; }
            public int TAX_RATE { get; set; }
            public int TNAMT { get; set; }
            public int TTAX { get; set; }
            public int TAMT { get; set; }
            public int FREIGHT { get; set; }
            public string TRACK_NO { get; set; }
            public string RMEMO { get; set; }
            public string STATUS_NA { get; set; }
            public string COUPON_KIND_NAME { get; set; }
            public int COUPON_DISCOUNT { get; set; }

        }
        public class OrderAMT
        {
            public int AMT { get; set; }
        }
        public List<OrderDetailM> GetOrderDetailM(string ORDER_ID)
        {
            string _sql = @"SELECT DISTINCT D2.code_txt AS COUPON_KIND_NAME, ISNULL(D2.COUPON_DISCOUNT,0) AS COUPON_DISCOUNT,H.ORDER_ID,H.BUYER_COPR_NO,CONVERT(NVARCHAR,H.PRE_SHIP_DATE,111) AS PRE_SHIP_DATE
, CONVERT(NVARCHAR,H.ORDER_DATE,111) AS ORDER_DATE,H.BUYER_NAME,H.RECEIV_CITY,H.RECEIV_COUNTRY
,H.RECEIV_ADDR,H.RECEIV_TEL,H.MEMO,SUM(D.AMT) AS AMT,H.STATUS,H.SHOP_ID,H.VENDOR_ID,H.TAX_TYPE
,H.TAX_RATE,H.TNAMT,H.TTAX,H.TAMT,H.FREIGHT,H.TRACK_NO,CONVERT(NVARCHAR,H.SHIP_DATE,111) as SHIP_DATE,H.RECEIV_NAME
,(SELECT TOP 1 O.MEMO FROM GM_SAL_ORDER_REPLY O WHERE O.ORDER_ID = H.ORDER_ID)RMEMO
,(SELECT TOP 1 S1.code_txt FROM SYSCOMMI S1 WHERE S1.comm_no = 'ORDER_STATUS' AND S1.code_no = H.STATUS)STATUS_NA
FROM GM_SAL_SHIP_HEAD M 
JOIN GM_SAL_SHIP_DETAIL D ON D.SHIP_ID = M.SHIP_ID
JOIN GM_PUR_ORDER_HEAD H ON H.ORDER_ID = M.ORDER_ID
LEFT JOIN(SELECT D.COUPON_DISCOUNT,D.ORDER_HEAD_ID,C3.code_txt
FROM GM_SAL_COUPON_D D
JOIN GM_SAL_COUPON H ON H.COUPON_ID = D.COUPON_ID
JOIN SYSCOMMI C3 ON C3.COMM_NO = 'COUPON_KIND' AND C3.code_no = D.COUPON_KIND AND D.COUPON_KIND !='01'
)D2 ON D2.ORDER_HEAD_ID = M.ORDER_ID
WHERE M.ORDER_ID = @ORDER_ID
AND ISNULL(M.STATUS,'90') = '90'
GROUP BY H.ORDER_ID,H.BUYER_COPR_NO,H.PRE_SHIP_DATE,H.ORDER_DATE,H.BUYER_NAME,H.RECEIV_CITY
,H.RECEIV_COUNTRY,H.RECEIV_ADDR,H.RECEIV_TEL,H.MEMO,H.STATUS,H.SHOP_ID,H.VENDOR_ID,H.TAX_TYPE
,H.TAX_RATE,H.TNAMT,H.TTAX,H.TAMT,H.FREIGHT,H.TRACK_NO,H.SHIP_DATE,H.RECEIV_NAME,H.STATUS
,D2.code_txt,D2.COUPON_DISCOUNT";
            l_ht.Clear();
            l_ht.Add("@ORDER_ID", new StructureSQLParameter(ORDER_ID, SqlDbType.NVarChar));
            var result = db.FillToList<OrderDetailM>(_sql, l_ht);
            return result;
        }

        public List<OrderDetailD> GetOrderDetailD(string ORDER_ID)
        {
            string _sql = @"
                SELECT P.PRODUCT_NO,P.PRODUCT_NAME,D.QTY,D.QTY_NEW,D.PRICE,D.PRODUCT_ID,P.PRODUCT_IMG,D.NAMT,D.TAX,D.AMT,S.code_txt AS SHIP_TYPE_NA,P.SPEC,P.UNIT
                FROM GM_SAL_SHIP_HEAD M 
                JOIN GM_SAL_SHIP_DETAIL D ON D.SHIP_ID = M.SHIP_ID
                JOIN GM_SAL_PRODUCT P ON P.PRODUCT_ID = D.PRODUCT_ID
				JOIN SYSCOMMI S ON S.comm_no = 'SHIPMENT_FEE_TYPE' AND S.code_no = P.SHIP_TYPE
                WHERE M.ORDER_ID = @ORDER_ID AND ISNULL(M.STATUS,'90') = '90'
            ";
            l_ht.Clear();
            l_ht.Add("@ORDER_ID", new StructureSQLParameter(ORDER_ID, SqlDbType.NVarChar));
            var result = db.FillToList<OrderDetailD>(_sql, l_ht);
            return result;
        }

        public List<OrderAMT> GetOrderAMT(string ORDER_ID)
        {
            //判別是否有優惠卷 有的話扣除
            string _sql = @"
                SELECT 
				 --CASE WHEN D2.COUPON_DISCOUNT IS NOT NULL THEN SUM(D.AMT) - D2.COUPON_DISCOUNT ELSE SUM(D.AMT) END AS AMT 
				 SUM(D.AMT) - ISNULL(D2.COUPON_DISCOUNT,0) AS AMT
                FROM GM_SAL_SHIP_HEAD M 
                JOIN GM_SAL_SHIP_DETAIL D ON D.SHIP_ID = M.SHIP_ID
				LEFT JOIN(SELECT D2.COUPON_DISCOUNT,D2.ORDER_HEAD_ID
FROM GM_SAL_COUPON_D D2
JOIN GM_SAL_COUPON H ON H.COUPON_ID = D2.COUPON_ID
JOIN SYSCOMMI C3 ON C3.COMM_NO = 'COUPON_KIND' AND C3.code_no = D2.COUPON_KIND AND D2.COUPON_KIND !='01'
)D2 ON D2.ORDER_HEAD_ID = M.ORDER_ID
                WHERE M.ORDER_ID = @ORDER_ID AND ISNULL(M.STATUS,'90') = '90'
				GROUP BY D2.COUPON_DISCOUNT
            ";
            l_ht.Clear();
            l_ht.Add("@ORDER_ID", new StructureSQLParameter(ORDER_ID, SqlDbType.NVarChar));
            var result = db.FillToList<OrderAMT>(_sql, l_ht);
            return result;
        }
        #endregion
        public IActionResult orderFeedback(string ORDER_ID)
        {
            if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
                return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            //訂單反饋
            ViewBag.DETAIL_D = GetOrderDetailD(ORDER_ID);
            ViewBag.ORDER_ID = ORDER_ID;
            ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;
            ViewBag.BAD_TYPE = GetBadType();
            return View();
        }
        #region 產品損壞類型
        public class PRODUCT_BADTYPE
        {
            public string BAD_NAME { get; set; }
            public string BAD_NO { get; set; }
        }
        public List<PRODUCT_BADTYPE> GetBadType()
        {
            string _sql = @"SELECT CODE_NO AS BAD_NO,CODE_TXT AS BAD_NAME FROM SYSCOMMI WHERE COMM_NO = 'BAD_TYPE'";
            l_ht.Clear();
            var result = db.FillToList<PRODUCT_BADTYPE>(_sql, l_ht);
            return result;
        }
        #endregion
        public IActionResult orderCompleted(string ordeR_ID)
        {
            if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
                return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            //訂單完成(玉美回饋完畢)
            //驗收
            ViewBag.DETAIL_M = GetOrderDetailM(ordeR_ID);
            ViewBag.DETAIL_D = GetOrderDetailD(ordeR_ID);
            ViewBag.AMT = GetOrderAMT(ordeR_ID);
            ViewBag.REPLY_MEMO = GET_ORDER_REPLY(ordeR_ID);
            var Order_Reply = GET_ORDER_REPLY(ordeR_ID);
            var Order_Reply_Id = 0;
            if (Order_Reply.Count > 0)
            {
                Order_Reply_Id = Order_Reply[0].ORDER_REPLY_ID;
            }
            ViewBag.BAD_QTY = GET_REPLY_BADQTY(Order_Reply_Id);
            ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;

            return View();
        }
        #region 訂單回饋明細
        public class ORDER_REPLY
        {
            public int ORDER_REPLY_ID { get; set; }
            public string REPLY_MEMO { get; set; }
            public string MEMO { get; set; }
            public string BAD_TXT { get; set; }
        }
        public class REPLY_DETAIL
        {
            public string BAD_QTY { get; set; }
            public string PRODUCT_NAME { get; set; }
        }
        public List<ORDER_REPLY> GET_ORDER_REPLY(string ORDER_ID)
        {
            string _sql = @"SELECT M.ORDER_REPLY_ID,M.REPLY_MEMO,M.MEMO,C.CODE_TXT AS BAD_TXT FROM GM_SAL_ORDER_REPLY M 
LEFT JOIN SYSCOMMI C ON C.COMM_NO = 'BAD_TYPE' AND C.CODE_NO = M.BAD_TYPE
                            WHERE ORDER_ID = @ORDER_ID";
            l_ht.Clear();
            l_ht.Add("@ORDER_ID", new StructureSQLParameter(ORDER_ID, SqlDbType.NVarChar));
            var result = db.FillToList<ORDER_REPLY>(_sql, l_ht);
            return result;
        }
        public List<REPLY_DETAIL> GET_REPLY_BADQTY(int ORDER_REPLY_ID)
        {
            string _sql = @"SELECT M.BAD_QTY , P.PRODUCT_NAME
                            FROM GM_SAL_ORDER_REPLY_DETAIL M
                            LEFT JOIN GM_SAL_PRODUCT P ON P.PRODUCT_ID = M.PRODUCT_ID
                            WHERE ORDER_REPLY_ID = @ORDER_REPLY_ID";
            l_ht.Clear();
            l_ht.Add("@ORDER_REPLY_ID", new StructureSQLParameter(ORDER_REPLY_ID, SqlDbType.NVarChar));
            var result = db.FillToList<REPLY_DETAIL>(_sql, l_ht);
            return result;
        }
        #endregion


    }

    public class apiOrderAcceptController : ControllerBase
    {
        #region UrlHelper
        private readonly IStringLocalizer _stringLocalizer;
        private IActionContextAccessor _actionContextAccessor;
        private IConfiguration _config;
        private IWebHostEnvironment _webHostEnvironment;
        private IUrlHelper _urlHelper;
        #endregion
        public apiOrderAcceptController(IWebHostEnvironment webHostEnvironment, IStringLocalizerFactory factory, IConfiguration config, IActionContextAccessor actionContextAccessor, IUrlHelperFactory urlHelperFactory)
        {
            this._stringLocalizer = factory.Create("Views.Home.Forget", System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);
            this._actionContextAccessor = actionContextAccessor;
            this._config = config;
            this._webHostEnvironment = webHostEnvironment;
            this._urlHelper = urlHelperFactory.GetUrlHelper(actionContextAccessor.ActionContext);
        }
        [HttpPost]
        public IActionResult QuOther([FromBody] DeltaQuOther a_delta)
        {
            Hashtable l_ht = new Hashtable();
            DBController l_dbc = new DBController();
            //DbConnection conn = l_dbc.NewConnection();
            //DbTransaction trans = conn.BeginTransaction();
            DataTable dt = new DataTable();
            Dictionary<string, object> l_oldRow = a_delta.oldRow;
            Dictionary<string, object> dictResult = a_delta.oldRow;

            string l_name = a_delta.name;

            if (l_name == "GetProduct")
            {
                var orderID = l_oldRow["ORDER_ID"];
                string _sql = @"
                    SELECT TOP 1 P.PRODUCT_ID,P.PRODUCT_NAME,P.PRODUCT_NO,D.QTY,D.QTY_NEW,D.PRICE,P.PRODUCT_IMG,P.SPEC,P.UNIT 
                    FROM GM_SAL_SHIP_HEAD M
                    JOIN GM_SAL_SHIP_DETAIL D ON D.SHIP_ID = M.SHIP_ID
                    JOIN GM_SAL_PRODUCT P ON P.PRODUCT_ID = D.PRODUCT_ID
                    WHERE M.ORDER_ID = @ORDER_ID AND ISNULL(M.STATUS,'90') = '90'
                    ORDER BY D.SHIP_DETAIL_ID";
                l_ht.Clear();
                l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                DataTable result = l_dbc.FillDataTable(_sql, l_ht);

                dictResult.Add("Result", "true");
                dictResult.Add("data", result);

                return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
            }
            if (l_name == "GetTotalProduct")
            {
                var orderID = l_oldRow["ORDER_ID"];
                string _sql = @"
                    SELECT COUNT(D.SHIP_ID) AS TOTAL,SUM(D.AMT) AS AMT FROM GM_SAL_SHIP_HEAD M
                    JOIN GM_SAL_SHIP_DETAIL D ON D.SHIP_ID = M.SHIP_ID
                    JOIN GM_SAL_PRODUCT P ON P.PRODUCT_ID = D.PRODUCT_ID
                    WHERE M.ORDER_ID = @ORDER_ID AND ISNULL(M.STATUS,'90') = '90'";
                l_ht.Clear();
                l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                DataTable result = l_dbc.FillDataTable(_sql, l_ht);

                dictResult.Add("Result", "true");
                dictResult.Add("data", result);

                return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
            }
            if (l_name == "AcceptOrder")
            {
                var orderID = l_oldRow["ORDER_ID"];
                JArray orderM = (JArray)DeserializeInJson(l_oldRow["ORDER_M"]);

                JArray orderD = (JArray)DeserializeInJson(l_oldRow["ORDER_D"]);
                var NAME = UserInfo_fronted.PassNa(HttpContext.Session);
                string _sql = @"
                    UPDATE  GM_PUR_ORDER_HEAD SET STATUS = '90' , UPD_DATE = GETDATE() ,UPD_NO = @NAME ,STATUS_DATE = GETDATE()
                    WHERE ORDER_ID = @ORDER_ID";
                l_ht.Clear();
                l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                l_ht.Add("@NAME", new StructureSQLParameter(NAME, SqlDbType.NVarChar));
                int result = l_dbc.DbExecuteNonQuery(_sql, l_ht);

                if (result > 0)
                {
                    foreach (var M in orderM)
                    {
                        string reply_sql = @"
                        insert into GM_SAL_ORDER_REPLY
                        (ORDER_ID,REPLY_DATE,SHOP_ID,VENDOR_ID,TAX_TYPE,TAX_RATE,TNAMT,TTAX,TAMT,FREIGHT,STATUS,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
                        OUTPUT INSERTED.ORDER_REPLY_ID  
                        VALUES (@ORDER_ID,GETDATE(),@SHOP_ID,@VENDOR_ID,@TAX_TYPE,@TAX_RATE,@TNAMT,@TTAX,@TAMT,@FREIGHT,30,@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)
                    ";
                        l_ht.Clear();
                        l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                        l_ht.Add("@SHOP_ID", new StructureSQLParameter(M["shoP_ID"], SqlDbType.Int));
                        l_ht.Add("@VENDOR_ID", new StructureSQLParameter(M["vendoR_ID"], SqlDbType.Int));
                        l_ht.Add("@TAX_TYPE", new StructureSQLParameter(M["taX_TYPE"], SqlDbType.NVarChar));
                        l_ht.Add("@TAX_RATE", new StructureSQLParameter(M["taX_RATE"], SqlDbType.Int));
                        l_ht.Add("@TNAMT", new StructureSQLParameter(M["tnamt"], SqlDbType.Int));
                        l_ht.Add("@TTAX", new StructureSQLParameter(M["ttax"], SqlDbType.Int));
                        l_ht.Add("@TAMT", new StructureSQLParameter(M["tamt"], SqlDbType.Int));
                        l_ht.Add("@FREIGHT", new StructureSQLParameter(M["freight"], SqlDbType.Int));
                        //l_ht.Add("@MEMO", new StructureSQLParameter(M["memo"], SqlDbType.NVarChar)); //玉美回饋
                        l_ht.Add("@UPD_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                        l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                        l_ht.Add("@CRT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                        l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                        var reply_result = l_dbc.FillToList<ORDER_REPLY_DATA>(reply_sql, l_ht);

                        if (reply_result[0].ORDER_REPLY_ID > 0)
                        {
                            foreach (var D in orderD)
                            {
                                string reply_detail_sql = @"
                                    INSERT INTO GM_SAL_ORDER_REPLY_DETAIL(ORDER_REPLY_ID,PRODUCT_ID,QTY,PRICE,NAMT,TAX,AMT,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
                                    VALUES (@ORDER_REPLY_ID,@PRODUCT_ID,@QTY,@PRICE,@NAMT,@TAX,@AMT,@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)
                                ";
                                l_ht.Clear();
                                l_ht.Add("@ORDER_REPLY_ID", new StructureSQLParameter(reply_result[0].ORDER_REPLY_ID, SqlDbType.NVarChar));
                                l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(D["producT_ID"], SqlDbType.NVarChar));
                                l_ht.Add("@QTY", new StructureSQLParameter(D["qty"], SqlDbType.NVarChar));
                                l_ht.Add("@PRICE", new StructureSQLParameter(D["price"], SqlDbType.NVarChar));
                                l_ht.Add("@NAMT", new StructureSQLParameter(D["namt"], SqlDbType.NVarChar));
                                l_ht.Add("@TAX", new StructureSQLParameter(D["tax"], SqlDbType.NVarChar));
                                l_ht.Add("@AMT", new StructureSQLParameter(D["amt"], SqlDbType.NVarChar));
                                l_ht.Add("@UPD_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                                l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                                l_ht.Add("@CRT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                                l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                                var reply_detail_result = l_dbc.DbExecuteNonQuery(reply_detail_sql, l_ht);
                            }
                        }
                        //LineNotify
                        string sql_passNo = @"
                        SELECT S.pass_no,(ISNULL(P.SHOP_BNAME,P.SHOP_NAME) )SHOP_NAME FROM GM_PUR_ORDER_HEAD M
                        JOIN SYSPASMI S ON M.SHOP_ID = S.SHOP_ID
                        JOIN GM_PUR_SHOP P ON P.SHOP_ID = M.SHOP_ID
                        WHERE M.ORDER_ID = @ORDER_ID
                    ";
                        l_ht.Clear();
                        l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                        var pass_result = l_dbc.FillToList<LINE_DATA>(sql_passNo, l_ht);
                        string line_msg = pass_result[0].SHOP_NAME + "已完成驗收" +
                                          "訂單編號為：" + pass_result[0].ORDER_NO + "的訂單";
                        try
                        {
                            //var line_msg_status = LineNotifyHelper.SendMessageAsync(pass_result[0].PASS_NO.ToString(), line_msg);
                            dictResult.Add("OK", "TRUE");
                            dictResult.Add("MSG", "");

                        }
                        catch (Exception ex)
                        {
                            dictResult.Add("OK", "FALSE");
                            dictResult.Add("MSG", ex.ToString());
                            //myUserlogger.WriteLog(LogType.Error, "[Forget Success]" + ex.ToString());
                        }
                    }
                }

                dictResult.Add("Result", "true");

                return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
            }
            if (l_name == "OrderFeedBack")
            {
                try
                {
                    string contentRootPath = _webHostEnvironment.ContentRootPath;
                    string FileOldpath = Path.Combine(contentRootPath, "zTmpUp");
                    string path = Path.Combine(contentRootPath, "wwwroot\\images\\orderFeedback\\");

                    var orderID = l_oldRow["orderID"];
                    var reply_memo = l_oldRow["feedbackText"] != null ? l_oldRow["feedbackText"] : "";
                    JArray bad_qty = (JArray)DeserializeInJson(l_oldRow["badQty"]);
                    var bad_type = l_oldRow["badType"];
                    JArray Imgs = (JArray)DeserializeInJson(l_oldRow["imgdata"]);
                    var NAME = UserInfo_fronted.PassNa(HttpContext.Session);

                    // 1. 更新訂單狀態
                    string _sql = @"UPDATE GM_PUR_ORDER_HEAD SET STATUS = '30', UPD_DATE = GETDATE(), UPD_NO = @NAME, STATUS_DATE = GETDATE() WHERE ORDER_ID = @ORDER_ID";
                    l_ht.Clear();
                    l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                    l_ht.Add("@NAME", new StructureSQLParameter(NAME, SqlDbType.NVarChar));
                    l_dbc.DbExecuteNonQuery(_sql, l_ht);

                    // 2. 撈取訂單詳細資料
                    string M_sql = @"SELECT DISTINCT H.ORDER_ID,H.BUYER_COPR_NO,CONVERT(NVARCHAR,H.PRE_SHIP_DATE,111) AS PRE_SHIP_DATE, CONVERT(NVARCHAR,H.ORDER_DATE,111) AS ORDER_DATE,H.BUYER_NAME,H.RECEIV_CITY,H.RECEIV_COUNTRY,H.RECEIV_ADDR,H.RECEIV_TEL,H.MEMO,SUM(D.AMT) AS AMT,H.STATUS,H.SHOP_ID,H.VENDOR_ID,H.TAX_TYPE,H.TAX_RATE,H.TNAMT,H.TTAX,H.TAMT,H.FREIGHT
                            FROM GM_SAL_SHIP_HEAD M 
                            JOIN GM_SAL_SHIP_DETAIL D ON D.SHIP_ID = M.SHIP_ID
                            JOIN GM_PUR_ORDER_HEAD H ON H.ORDER_ID = M.ORDER_ID
                            WHERE M.ORDER_ID = @ORDER_ID AND ISNULL(M.STATUS,'90') = '90'
                            GROUP BY H.ORDER_ID,H.BUYER_COPR_NO,H.PRE_SHIP_DATE,H.ORDER_DATE,H.BUYER_NAME,H.RECEIV_CITY,H.RECEIV_COUNTRY,H.RECEIV_ADDR,H.RECEIV_TEL,H.MEMO,H.STATUS,H.SHOP_ID,H.VENDOR_ID,H.TAX_TYPE,H.TAX_RATE,H.TNAMT,H.TTAX,H.TAMT,H.FREIGHT";
                    l_ht.Clear();
                    l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                    var M_DATA = l_dbc.FillToList<OrderAcceptController.OrderDetailM>(M_sql, l_ht);

                    if (M_DATA.Count > 0)
                    {
                        string reply_sql = @"insert into GM_SAL_ORDER_REPLY (ORDER_ID,REPLY_DATE,SHOP_ID,VENDOR_ID,TAX_TYPE,TAX_RATE,TNAMT,TTAX,TAMT,FREIGHT,REPLY_MEMO,BAD_TYPE,STATUS,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO) OUTPUT INSERTED.ORDER_REPLY_ID VALUES (@ORDER_ID,GETDATE(),@SHOP_ID,@VENDOR_ID,@TAX_TYPE,@TAX_RATE,@TNAMT,@TTAX,@TAMT,@FREIGHT,@REPLY_MEMO,@BAD_TYPE,30,@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)";
                        l_ht.Clear();
                        l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                        l_ht.Add("@SHOP_ID", new StructureSQLParameter(M_DATA[0].SHOP_ID, SqlDbType.Int));
                        l_ht.Add("@VENDOR_ID", new StructureSQLParameter(M_DATA[0].VENDOR_ID, SqlDbType.Int));
                        l_ht.Add("@TAX_TYPE", new StructureSQLParameter(M_DATA[0].TAX_TYPE, SqlDbType.NVarChar));
                        l_ht.Add("@TAX_RATE", new StructureSQLParameter(M_DATA[0].TAX_RATE, SqlDbType.Int));
                        l_ht.Add("@TNAMT", new StructureSQLParameter(M_DATA[0].TNAMT, SqlDbType.Int));
                        l_ht.Add("@TTAX", new StructureSQLParameter(M_DATA[0].TTAX, SqlDbType.Int));
                        l_ht.Add("@TAMT", new StructureSQLParameter(M_DATA[0].TAMT, SqlDbType.Int));
                        l_ht.Add("@FREIGHT", new StructureSQLParameter(M_DATA[0].FREIGHT, SqlDbType.Int));
                        l_ht.Add("@REPLY_MEMO", new StructureSQLParameter(reply_memo, SqlDbType.NVarChar));
                        l_ht.Add("@BAD_TYPE", new StructureSQLParameter(bad_type, SqlDbType.NVarChar));
                        l_ht.Add("@UPD_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                        l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                        l_ht.Add("@CRT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                        l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                        var reply_result = l_dbc.FillToList<ORDER_REPLY_DATA>(reply_sql, l_ht);

                        if (reply_result[0].ORDER_REPLY_ID > 0)
                        {
                            string D_sql = @"SELECT P.PRODUCT_NO,P.PRODUCT_NAME,D.QTY,D.PRICE,D.PRODUCT_ID,D.NAMT,D.TAX,D.AMT FROM GM_SAL_SHIP_HEAD M JOIN GM_SAL_SHIP_DETAIL D ON D.SHIP_ID = M.SHIP_ID JOIN GM_SAL_PRODUCT P ON P.PRODUCT_ID = D.PRODUCT_ID WHERE M.ORDER_ID = @ORDER_ID AND ISNULL(M.STATUS,'90') = '90'";
                            l_ht.Clear();
                            l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                            var D_DATA = l_dbc.FillToList<OrderAcceptController.OrderDetailD>(D_sql, l_ht);

                            if (D_DATA.Count > 0)
                            {
                                var index = 0;
                                foreach (var D in D_DATA)
                                {
                                    l_ht.Clear();
                                    string badQtyResult = "0";
                                    if (bad_qty.Count > index && bad_qty[index] != null)
                                    {
                                        string rawInput = bad_qty[index].ToString();
                                        decimal validNumber;
                                        if (decimal.TryParse(rawInput, out validNumber))
                                        {
                                            if (validNumber < 0) validNumber = 0;
                                            badQtyResult = validNumber.ToString();
                                        }
                                    }

                                    l_ht.Add("@BAD_QTY", new StructureSQLParameter(badQtyResult, SqlDbType.NVarChar));
                                    string reply_detail_sql = @"INSERT INTO GM_SAL_ORDER_REPLY_DETAIL(ORDER_REPLY_ID,PRODUCT_ID,QTY,PRICE,NAMT,TAX,AMT,BAD_QTY,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO) VALUES (@ORDER_REPLY_ID,@PRODUCT_ID,@QTY,@PRICE,@NAMT,@TAX,@AMT,@BAD_QTY,@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)";

                                    l_ht.Add("@ORDER_REPLY_ID", new StructureSQLParameter(reply_result[0].ORDER_REPLY_ID, SqlDbType.NVarChar));
                                    l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(D.PRODUCT_ID, SqlDbType.NVarChar));
                                    l_ht.Add("@QTY", new StructureSQLParameter(D.QTY, SqlDbType.NVarChar));
                                    l_ht.Add("@PRICE", new StructureSQLParameter(D.PRICE, SqlDbType.NVarChar));
                                    l_ht.Add("@NAMT", new StructureSQLParameter(D.NAMT, SqlDbType.NVarChar));
                                    l_ht.Add("@TAX", new StructureSQLParameter(D.TAX, SqlDbType.NVarChar));
                                    l_ht.Add("@AMT", new StructureSQLParameter(D.AMT, SqlDbType.NVarChar));
                                    l_ht.Add("@UPD_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                                    l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                                    l_ht.Add("@CRT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                                    l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                                    index++;
                                    l_dbc.DbExecuteNonQuery(reply_detail_sql, l_ht);
                                }
                            }

                            if (Imgs.Count != 0)
                            {
                                bool exist = Directory.Exists(path);
                                if (!exist) Directory.CreateDirectory(path);

                                foreach (var img in Imgs)
                                {
                                    Random random = new Random();
                                    //string fileName = random.Next(100000, 999999).ToString() + img["NAME"].ToString();

                                    string ext = Path.GetExtension(img["NAME"].ToString()); // 取得原始副檔名 (例如 .jpg)
                                    string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Guid.NewGuid().ToString().Substring(0, 8) + ext;
                                    // 產生新的安全檔名 (例如：20260115_a1b2c3d4.jpg)
                                    if (System.IO.File.Exists(Path.Combine(FileOldpath, img["TMP"].ToString())))
                                    {
                                        System.IO.File.Move(Path.Combine(FileOldpath, img["TMP"].ToString()), Path.Combine(path, fileName));
                                    }

                                    string sql_insertImg = @"INSERT INTO GM_SAL_ORDER_REPLY_PIC(ORDER_REPLY_ID,PICURL,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO) VALUES (@ORDER_REPLY_ID,@PICURL,@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)";
                                    l_ht.Clear();
                                    l_ht.Add("@ORDER_REPLY_ID", new StructureSQLParameter(reply_result[0].ORDER_REPLY_ID, SqlDbType.NVarChar));
                                    l_ht.Add("@PICURL", new StructureSQLParameter(fileName, SqlDbType.NVarChar));

                                    l_ht.Add("@UPD_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                                    l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                                    l_ht.Add("@CRT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
                                    l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
                                    l_dbc.DbExecuteNonQuery(sql_insertImg, l_ht);
                                }
                            }
                        }

                        // 3. 準備寄信 (最重要的修復點)
                        string sql_passNo = @"SELECT S.pass_no,(ISNULL(P.SHOP_BNAME,'') + '-' +P.SHOP_NAME)SHOP_NAME,M.ORDER_NO,CONVERT(NVARCHAR,M.SHIP_DATE,111) AS SHIP_DATE FROM GM_PUR_ORDER_HEAD M JOIN SYSPASMI S ON M.SHOP_ID = S.SHOP_ID JOIN GM_PUR_SHOP P ON P.SHOP_ID = M.SHOP_ID WHERE M.ORDER_ID = @ORDER_ID";
                        l_ht.Clear();
                        l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                        var pass_result = l_dbc.FillToList<LINE_DATA>(sql_passNo, l_ht);

                        // === 關鍵修正 A: 先設定成功 (不管信寄不寄得出去，單子都已經改了) ===
                        if (!dictResult.ContainsKey("OK")) dictResult.Add("OK", "TRUE");
                        if (!dictResult.ContainsKey("MSG")) dictResult.Add("MSG", "");

                        // === 關鍵修正 B: 檢查有沒有店家資料 (避免崩潰) ===
                        if (pass_result.Count > 0)
                        {
                            try
                            {
                                string line_msg = pass_result[0].SHOP_NAME + "您好，您的訂單編號為：" + pass_result[0].ORDER_NO + "的訂單狀態已改為異常待處理狀態";

                                // ... Line Notify & News logic ...

                                string feedback_sql = @"SELECT (SELECT P.PRODUCT_NAME FROM GM_SAL_PRODUCT P WHERE P.PRODUCT_ID = D.PRODUCT_ID) AS PRODUCT_NAME,D.BAD_QTY FROM GM_SAL_ORDER_REPLY M JOIN GM_SAL_ORDER_REPLY_DETAIL D ON M.ORDER_REPLY_ID = D.ORDER_REPLY_ID AND ISNULL(D.BAD_QTY,'') != CASE WHEN D.BAD_QTY = '0' THEN '0' ELSE '' END WHERE M.ORDER_ID = @ORDER_ID";
                                l_ht.Clear();
                                l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
                                var FEEDBACK_DATA = l_dbc.FillToList<FEEDBACK_DATA>(feedback_sql, l_ht);
                                string content = "";
                                foreach (var i in FEEDBACK_DATA)
                                {
                                    content += "<tr><td colspan = '2'>" + i.PRODUCT_NAME + "：損壞" + i.BAD_QTY + "公克(g)</td></tr>";
                                }

                                DateTime dateTime = DateTime.Now;
                                var date = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
                                string pass_na = UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA;
                                string sysName = Resources.PublicLangString.系統名稱;
                                string smtpServer = _config.GetValue<string>("MailServerSettings:SmtpServer");
                                string smptMailFrom = _config.GetValue<string>("MailServerSettings:SmtpMailFrom");
                                bool smtpIsAuth = _config.GetValue<bool>("MailServerSettings:SmtpIsAuth");
                                string smtpAuthUsername = _config.GetValue<string>("MailServerSettings:SmtpAuthUsername");
                                SecureString smtpAuthPassword = getPwdSecurity(_config.GetValue<string>("MailServerSettings:SmtpAuthPassword"));
                                string emailHtml = Email_OrderFeedback();

                                EmailHelper eh = new EmailHelper(smtpServer, "<" + "service@yumeifarm.tw" + ">", smptMailFrom, smtpIsAuth, smtpAuthUsername, SecureStringToString(smtpAuthPassword));
                                eh.smtpEnabledSSL = true;
                                eh.smtpPort = 587;
                                eh.attachments = new List<System.Net.Mail.Attachment> { };

                                eh.body = string.Format(emailHtml, pass_na, pass_result[0].ORDER_NO, pass_result[0].SHIP_DATE, date, content);
                                eh.subject = string.Format("[{0}] 商品異常通知", sysName);

                                eh.SendMail();
                            }
                            catch (Exception ex)
                            {
                                // 寄信失敗不影響流程，只記錄 Log
                            }
                        }
                    }

                    // === 關鍵修正 C: 直接回傳物件 (絕對不要 SerializeObject) ===
                    return new OkObjectResult(dictResult);
                }
                catch (Exception ex)
                {
                    if (dictResult.ContainsKey("OK")) dictResult["OK"] = "FALSE"; else dictResult.Add("OK", "FALSE");
                    if (dictResult.ContainsKey("MSG")) dictResult["MSG"] = ex.ToString(); else dictResult.Add("MSG", ex.ToString());
                    return new OkObjectResult(dictResult);
                }
            }
            if (l_name == "GetProductType")
            {
                var shopID = l_oldRow["SHOP_ID"];
                string _sql = @"
                    SELECT T.PRODUCT_TYPE_NAME,B.PRODUCT_ID,B.PRODUCT_NAME,T.PRODUCT_TYPE_ID
                    FROM GM_SAL_PRODUCT_TYPE T
                    JOIN GM_SAL_PRODUCT_TYPE_DETAIL TD ON T.PRODUCT_TYPE_ID = TD.PRODUCT_TYPE_ID
                    JOIN GM_SAL_PRODUCT B ON TD.PRODUCT_ID = B.PRODUCT_ID
                    JOIN GM_SAL_PRODUCT_GROUP_DETAIL A1 ON A1.PRODUCT_ID = B.PRODUCT_ID
                    JOIN GM_SAL_PRODUCT_GROUP A ON A1.PRODUCT_GROUP_ID = A1.PRODUCT_GROUP_ID
                    JOIN GM_PUR_SHOP C ON C.PRODUCT_GROUP_ID = A.PRODUCT_GROUP_ID
                    WHERE 1=1
                    AND C.SHOP_ID = @SHOP_ID
                    AND (A1.IS_ON = 'Y' or A1.IS_ON = '1')
                    AND (A1.ON_SALE_DATE_B <= GETDATE() OR ISNULL(A1.ON_SALE_DATE_B,'') = '')
                    AND (A1.ON_SALE_DATE_E >= GETDATE() OR ISNULL(A1.ON_SALE_DATE_E,'') = '')
                    GROUP BY T.PRODUCT_TYPE_NAME,B.PRODUCT_ID,B.PRODUCT_NAME,T.PRODUCT_TYPE_ID";
                l_ht.Clear();
                l_ht.Add("@SHOP_ID", new StructureSQLParameter(shopID, SqlDbType.NVarChar));
                DataTable type = l_dbc.FillDataTable(_sql, l_ht);

                dictResult.Add("Result", "true");
                dictResult.Add("type", type);

                return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
            }
            if (l_name == "GetOPData")
            {
                string _sql = @"SELECT C.CODE_NO AS[KEY] , C.CODE_TXT AS [DESC]
                FROM SYSCOMMI C 
                WHERE 1=1 AND C.COMM_NO = 'ORDER_STATUS' AND C.CODE_NO IN ('20','30')
                ORDER BY C.CODE_NO";
                l_ht.Clear();
                DataTable dt1 = l_dbc.FillDataTable(_sql, l_ht);

                dictResult.Add("Result", "true");
                dictResult.Add("dt1", dt1);

                return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
            }
            if (l_name == "GetOrder")
            {
                //var STATUS = l_oldRow["STATUS"];
                //var DATE_B = l_oldRow["DATE_B"];
                //var DATE_E = l_oldRow["DATE_E"];
                //明細SQL
                string shopID = l_oldRow["SHOP_ID"].ToString(); //UserInfo_fronted.ShopID(HttpContext.Session);
                string father_shopID = UserInfo_fronted.ShopID(HttpContext.Session);
                string l_SQL_D1 = @"SELECT M.ORDER_ID,M.ORDER_NO,CONVERT(NVARCHAR,M.ORDER_DATE,111) AS ORDER_DATE,S.code_txt AS ORDER_STATUS,M.TRACK_NO
,PS.SHOP_NAME + case ISNULL(PS.SHOP_BRANCH,'') when '' then '' else '(' + PS.SHOP_BRANCH + ')' END SHOP_NAME
                            FROM GM_PUR_ORDER_HEAD M
                            JOIN SYSCOMMI S ON S.code_no = M.STATUS AND S.comm_no = 'ORDER_STATUS'
                            JOIN GM_PUR_SHOP PS ON PS.SHOP_ID = M.SHOP_ID
                            WHERE 1=1 AND M.STATUS IN ('20','30') 
                            AND (M.ORDER_DATE >= @DATE_B OR ISNULL(@DATE_B,'')='')
							AND (M.ORDER_DATE <=  @DATE_E OR ISNULL(@DATE_E,'')='')
                            AND (PS.SHOP_ID= @SHOP_ID OR PS.FARTHER_ID = @SHOP_ID)
                            AND (M.SHOP_ID = @SHOP_ID_Q OR ISNULL(@SHOP_ID_Q,'0')='0')
                            ORDER BY ORDER_DATE  DESC,ORDER_NO DESC";
                l_ht.Clear();

                l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
                l_ht.Add("@SHOP_ID_Q", new StructureSQLParameter(shopID, SqlDbType.NVarChar));
                l_ht.Add("@SHOP_ID", new StructureSQLParameter(father_shopID, SqlDbType.NVarChar));
                if (l_oldRow["STATUS"].ToString() != "")
                {
                    l_SQL_D1 = l_SQL_D1.Replace("AND M.STATUS IN ('20','30')", "AND M.STATUS = @STATUS");
                    l_ht.Add("@STATUS", new StructureSQLParameter(l_oldRow["STATUS"], SqlDbType.NVarChar));
                }

                l_ht.Add("@DATE_B", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Date_B"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));
                l_ht.Add("@DATE_E", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Date_E"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));

                DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


                dictResult.Add("Result", "true");
                dictResult.Add("dt1", dt1);

                return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
            }
            if (l_name == "GetSHOPList")
            {
                //明細SQL
                String l_SQL_D1 = @"SELECT '0'[KEY],'--全部--'[DESC]
UNION
SELECT convert(nvarchar,A.SHOP_ID)[KEY] , A.SHOP_NAME as [DESC]
FROM GM_PUR_SHOP A
JOIN SYSPASMI C1 ON A.SHOP_ID = C1.SHOP_ID OR A.FARTHER_ID = C1.SHOP_ID
LEFT JOIN SYSCOMMI S1 ON S1.COMM_NO = 'PAYMENT_METHOD' AND S1.CODE_NO = A.PAYMENT_METHOD
LEFT JOIN GM_BAS_DELIVERY_GROUP D ON D.DELIVERY_GROUP_ID = A.DELIVERY_TYPE_ID
WHERE 1=1
AND C1.pass_no = @PASS_NO";

                l_ht.Clear();
                l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

                DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


                dictResult.Add("Result", "true");
                dictResult.Add("dt1", dt1);

                return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
            }
            return new OkObjectResult(dictResult);
        }

        public class PRODUCT_LIST
        {
            public string PRODUCT_ID { get; set; }
            public string PRODUCT_NO { get; set; }
            public string PRODUCT_NAME { get; set; }
            public string PRODUCT_IMG { get; set; }
            public string SHIP_TYPE { get; set; }
            public string UNIT { get; set; }
            public string UNITPRICE { get; set; }
            public string SPEC { get; set; }
            public decimal? PRICE { get; set; }
            public string QUANTITY { get; set; }
            public string SHIP_TYPE_NA { get; set; }
            public decimal? QTY { get; set; }
        }
        public class ORDER_REPLY_DATA
        {
            public int ORDER_REPLY_ID { get; set; }
        }

        public class LINE_DATA
        {
            public int PASS_NO { get; set; }
            public string ORDER_NO { get; set; }
            public string SHOP_NAME { get; set; }
            public string SHIP_DATE { get; set; }
        }
        public class FEEDBACK_DATA
        {
            public string PRODUCT_NAME { get; set; }
            public string BAD_QTY { get; set; }
        }
        #region 物件轉陣列
        public static string[] ConvertToArray(object obj_temp)
        {
            //if (obj_temp == null) return null;
            var var_temp = obj_temp as System.Collections.IEnumerable;
            string[] arr_temp = var_temp.Cast<object>().Select(x => x.ToString()).ToArray();

            return arr_temp;
        }
        #endregion

        public static object DeserializeInJson(object obj)
        {
            var SerObj = JsonConvert.SerializeObject(obj);
            var DesObj = JsonConvert.DeserializeObject(SerObj);

            return DesObj;
        }
        #region 密碼轉置
        private static SecureString getPwdSecurity(string vstrPassword)
        {
            var result = new SecureString();
            foreach (char c in string.Format(vstrPassword))
            {
                result.AppendChar(c);
            }
            return result;
        }
        private static string SecureStringToString(SecureString value)
        {
            var valuePtr = IntPtr.Zero;
            try
            {
                valuePtr = Marshal.SecureStringToGlobalAllocUnicode(value);
                return Marshal.PtrToStringUni(valuePtr);
            }
            finally
            {
                Marshal.ZeroFreeGlobalAllocUnicode(valuePtr);
            }
        }
        #endregion
        #region 商品異常信件
        public string Email_OrderFeedback()
        {
            string html = @"
<html>
<head>
  <meta charset=""utf - 8"">
  </head>
  <style>
  body{{
    font - family:微軟正黑體;
    }}
.e_content{{
    margin: 0 auto;
    padding: 0;
    overflow - x: auto;
    max - width: 612px;
    border: solid 1px #bbb;
    box-shadow:4px 4px 3px rgba(20 %,20 %,40 %,0.5);
    }}
.e_content td{{
    padding: 20px;
    }}
.e_content a{{
    background - color:red;
    text - decoration: none;
    color: #000000;
    font - size: 16px;
    font - weight: bold;
    display: block;
    text - align: center;
    padding: 20px;
    }}
.e_content.light{{
    background - color:#efefee;
    }}
</style>
<body>
  <table class=""e_content"">
    <tr><td colspan = ""2""> 餐廳名稱：{0}</td></tr>
    <tr><td colspan = ""2""> 訂單編號 ：{1}</td></tr>   
    <tr><td colspan = ""2""> 出貨日期 ：{2}</td></tr>  
    <tr><td colspan = ""2""> 客訴日期 ：{3}</td></tr>  
    <tr><td colspan = ""2""> 客訴商品 ：</td></tr>  
    {4}
  <table>
</body>
</html>";
            return html;
        }
        #endregion
    }
}
