using KSIKernel_Core;
using KSIKernel_Core.CryptoHelper;
using KSIKernel_Core.Database;
using yumeisal.App_Libs;
using yumeisal.Extensions;
using yumeisal.Resources.Views.Home;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Http.Results;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;
using yumeisal.Services;

namespace yumeisal.Areas.SHOP.Controllers
{
	[Area(nameof(SHOP))]
	public class OrderListController : Controller
	{
		public IActionResult orderList()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//訂單列表
				ViewBag.SHOP_KIND = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_KIND;
				ViewBag.SHOP_TYPE = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_TYPE;
				ViewBag.SHOP_ID = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID;
				ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;
				return View();
			}
		}

		public IActionResult OrderPrint()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			}
            else
            {
				//訂單列表
				ViewBag.SHOP_KIND = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_KIND;
				ViewBag.SHOP_TYPE = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_TYPE;
				ViewBag.SHOP_ID = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID;
				ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;
				return View();
			}
		}

		public IActionResult orderSearch()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			}
            else
            {
				//查看訂單
				ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;
				return View();
			}
		}
		public IActionResult orderLoading(string ORDER_ID)
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			}
            else
            {
				//訂單處理中(玉美修改數量)
				ViewBag.ORDER_ID = ORDER_ID;
				ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;
				return View();
			}
		}
	}

	public class apiOrderListController : ControllerBase
	{
		SeqNumService SeqNumService = new SeqNumService();
		[HttpPost]
		public IActionResult QuOther([FromBody] DeltaQuOther a_delta)
		{
			Hashtable l_ht = new Hashtable();
			DBController l_dbc = new DBController();
			DataTable dt = new DataTable();
			Dictionary<string, object> l_oldRow = a_delta.oldRow;
			Dictionary<string, object> dictResult = a_delta.oldRow;

			string l_name = a_delta.name.ToUpper();

			if (l_name == "GetOPData".ToUpper())
			{
				string _sql = @"SELECT C.CODE_NO AS[KEY] , 
				CASE WHEN C.code_no = '00' THEN '訂單成立' ELSE 
				CASE WHEN C.code_no = '02' THEN '訂單成立(付款完成)' ELSE 
				CASE WHEN C.code_no = '30' THEN '異常處理中' ELSE 
				CASE WHEN C.code_no = '10' THEN '訂單已確認' ELSE 
				C.CODE_TXT END END END END
				AS [DESC]
                FROM SYSCOMMI C 
                WHERE 1=1 AND C.COMM_NO = 'ORDER_STATUS'
                ORDER BY C.CODE_NO";
				l_ht.Clear();
				DataTable dt1 = l_dbc.FillDataTable(_sql, l_ht);

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetSHOPList".ToUpper())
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

			if (l_name == "GetOrder".ToUpper())
			{
                try
                {
					//明細SQL
					String l_SQL_D1 = @"SELECT DISTINCT A.ORDER_ID,A.ORDER_NO,convert(nvarchar,convert(DATE,A.ORDER_DATE))ORDER_DATE,A.SHIP_ID,A.SHOP_ID,A.VENDOR_ID,A.BUYER_COPR_NO,A.BUYER_NAME
,A.RECEIV_NAME,A.RECEIV_EMAIL,A.RECEIV_TEL,A.RECEIV_CITY,A.RECEIV_COUNTRY,A.RECEIV_ADDR,A.PAYMENT_METHOD, A.PAYMENT_USE
,A.SHIP_TYPE,A.SHIP_KIND,A.SHIP_NAME,A.SHIP_EMAIL,A.SHIP_TEL,A.SHIP_CITY,A.SHIP_COUNTRY,A.SHIP_ADDR
,convert(nvarchar,convert(DATE,A.SHIP_DATE))SHIP_DATE,A.TAX_TYPE,A.TAX_RATE,A.TNAMT,A.TTAX,ISNULL(SH.TAMT,A.TAMT)TAMT,A.TAMT OTAMT,A.FREIGHT,A.MEMO,A.ACCEPTANCE_MEMO
,A.STATUS,A.TRADE_NO,A.UPD_DATE,A.UPD_NO,A.CRT_DATE,A.CRT_NO,A.STATUS_DATE,A.CHECKED,A.PRE_SHIP_DATE
,S1.code_txt ORDER_STATUS_NA,SR.TAMT AS RTAMT,SR.FREIGHT RFREIGHT,S2.code_txt AS PAYMENT_METHOD_NA, S3.code_txt as PAYMENT_USE_NA,B1.DELIVERY_GROUP_NAME,A.TRACK_NO
,PS.SHOP_NAME + case ISNULL(PS.SHOP_BRANCH,'') when '' then '' else '(' + PS.SHOP_BRANCH + ')' END SHOP_NAME
, M.CARDNO, M.PRC, M1.RETMSG, M.EXPIRE_DATE
FROM　GM_PUR_ORDER_HEAD A
LEFT JOIN GM_SAL_SHIP_HEAD SH ON A.ORDER_ID = SH.ORDER_ID AND ISNULL(SH.STATUS,'90')='90'
LEFT JOIN GM_SAL_ORDER_REPLY SR ON SR.ORDER_ID = A.ORDER_ID
LEFT JOIN SYSCOMMI S1 ON S1.comm_no = 'ORDER_STATUS' AND S1.code_no = A.STATUS
LEFT JOIN SYSCOMMI S2 ON S2.comm_no = 'PAYMENT_METHOD' AND S2.code_no = A.PAYMENT_METHOD
LEFT JOIN SYSCOMMI S3 ON S3.comm_no = 'PAYMENT_USE' AND S3.code_no = A.PAYMENT_USE
LEFT JOIN GM_BAS_DELIVERY_GROUP B1 ON  A.DELIVERY_GROUP_ID = B1.DELIVERY_GROUP_ID
LEFT JOIN GM_PUR_SHOP PS ON PS.SHOP_ID = A.SHOP_ID 
LEFT JOIN (
SELECT M.ORDER_ID, M.PRC, O.PAYMENT_METHOD, O.PAYMENT_USE,
CASE WHEN GETDATE() < DATEADD(DAY, 2, ORDER_DATE) THEN ISNULL(M.CARDNO, '') ELSE '' END AS CARDNO,
CONVERT(NVARCHAR, CONVERT(DATE, DATEADD(DAY, 2, ORDER_DATE))) EXPIRE_DATE
FROM MKFMYPAYRTT M
JOIN GM_PUR_ORDER_HEAD O ON M.ORDER_ID = O.ORDER_NO
WHERE M.PRC IN ('270', '280') AND O.PAYMENT_USE IN ('4', '6')) M ON M.ORDER_ID = A.ORDER_NO
LEFT JOIN MKFMYPAYRTT M1 ON A.MYPAY_RTNCODE = M1.PRC
WHERE 1=1
AND (A.STATUS = @ORDER_STATUS OR ISNULL(@ORDER_STATUS,'')='')
AND (A.ORDER_DATE >= @ORDER_DATE_B OR ISNULL(@ORDER_DATE_B,'')='')
AND (A.ORDER_DATE <= @ORDER_DATE_E OR ISNULL(@ORDER_DATE_E,'')='')
AND (PS.SHOP_ID= @SHOP_ID OR PS.FARTHER_ID = @SHOP_ID)
AND (A.SHOP_ID = @SHOP_ID_Q OR ISNULL(@SHOP_ID_Q,'0')='0')
AND A.STATUS != '98'
ORDER BY ORDER_DATE  DESC,ORDER_NO DESC";

					l_ht.Clear();
					l_ht.Add("@SHOP_ID_Q", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));

					l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
					l_ht.Add("@ORDER_STATUS", new StructureSQLParameter(l_oldRow["Order_Status_Q"], SqlDbType.NVarChar));
					l_ht.Add("@ORDER_DATE_B", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_B"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));
					l_ht.Add("@ORDER_DATE_E", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_E"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));

					DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


					String l_SQL_D2 = @"SELECT A.ORDER_ID,A.ORDER_DETAIL_ID,A.PRODUCT_ID,A.QTY,A.PRICE
,A.NAMT,A.TAX,A.AMT,B.PRODUCT_NO,B.PRODUCT_NAME,ISNULL(B.PRODUCT_IMG,'')PRODUCT_IMG,B.SHIP_TYPE,B.UNIT,B.UNITPRICE,B.SPEC
,isnull(SD.QTY_NEW,A.QTY_NEW)QTY_NEW,isnull(SD.AMT,A.AMT) AMT_NEW
FROM GM_PUR_ORDER_DETAIL A
JOIN GM_PUR_ORDER_HEAD A1 ON A.ORDER_ID = A1.ORDER_ID AND A1.STATUS != '98'
JOIN GM_SAL_PRODUCT B ON B.PRODUCT_ID = A.PRODUCT_ID
LEFT JOIN GM_SAL_SHIP_HEAD SH ON SH.ORDER_ID = A.ORDER_ID AND SH.STATUS != '99'
LEFT JOIN GM_SAL_SHIP_DETAIL SD ON SD.ORDER_DETAIL_ID = A.ORDER_DETAIL_ID AND SD.SHIP_ID = SH.SHIP_ID
JOIN SYSPASMI C1 ON A1.SHOP_ID = C1.SHOP_ID
LEFT JOIN GM_PUR_SHOP PS ON PS.SHOP_ID = A1.SHOP_ID
WHERE 1=1
AND (A1.STATUS = @ORDER_STATUS OR ISNULL(@ORDER_STATUS,'')='')
AND (A1.ORDER_DATE >= @ORDER_DATE_B OR ISNULL(@ORDER_DATE_B,'')='')
AND (A1.ORDER_DATE <= @ORDER_DATE_E OR ISNULL(@ORDER_DATE_E,'')='')
AND (PS.SHOP_ID= @SHOP_ID OR PS.FARTHER_ID = @SHOP_ID)
ORDER BY A1.ORDER_DATE DESC,A.PRODUCT_ID";

					l_ht.Clear();
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
					l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
					l_ht.Add("@ORDER_STATUS", new StructureSQLParameter(l_oldRow["Order_Status_Q"], SqlDbType.NVarChar));
					l_ht.Add("@ORDER_DATE_B", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_B"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));
					l_ht.Add("@ORDER_DATE_E", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_E"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));

					DataTable dt2 = l_dbc.FillDataTable(l_SQL_D2, l_ht);

					dictResult.Add("Result", "true");
					dictResult.Add("dt1", dt1);
					dictResult.Add("dt2", dt2);

					return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
				}
                catch(Exception ex)
                {
					dictResult.Add("Result", "false");
					dictResult.Add("Message", ex.ToString());
					return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
				}
			}

			if (l_name == "GetOrderEntity".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT A.ORDER_ID,A.ORDER_NO,convert(nvarchar,convert(DATE,A.ORDER_DATE))ORDER_DATE,A.SHIP_ID,A.SHOP_ID,A.VENDOR_ID,A.BUYER_COPR_NO,A.BUYER_NAME
,A.RECEIV_NAME,A.RECEIV_EMAIL,A.RECEIV_TEL,A.RECEIV_CITY,A.RECEIV_COUNTRY,A.RECEIV_ADDR,A.PAYMENT_METHOD
,A.SHIP_TYPE,A.SHIP_KIND,A.SHIP_NAME,A.SHIP_EMAIL,A.SHIP_TEL,A.SHIP_CITY,A.SHIP_COUNTRY,A.SHIP_ADDR
,convert(nvarchar,convert(DATE,A.SHIP_DATE))SHIP_DATE,A.TAX_TYPE,A.TAX_RATE,A.TNAMT,A.TTAX,ISNULL(SH.TAMT,A.TAMT)TAMT,A.TAMT OTAMT,A.FREIGHT,A.MEMO,A.ACCEPTANCE_MEMO
,A.STATUS,A.TRADE_NO,A.UPD_DATE,A.UPD_NO,A.CRT_DATE,A.CRT_NO,A.STATUS_DATE,A.CHECKED,A.PRE_SHIP_DATE
,S1.code_txt ORDER_STATUS_NA,SR.TAMT AS RTAMT,SR.FREIGHT RFREIGHT,S2.code_txt AS PAYMENT_METHOD_NA,A.DELIVERY_GROUP_ID,B1.DELIVERY_GROUP_NAME,A.TRACK_NO
,PS.SHOP_NAME + case ISNULL(PS.SHOP_BRANCH,'') when '' then '' else '(' + PS.SHOP_BRANCH + ')' END SHOP_NAME,D.COUPON_DISCOUNT
FROM　GM_PUR_ORDER_HEAD A
LEFT JOIN GM_SAL_SHIP_HEAD SH ON A.ORDER_ID = SH.ORDER_ID AND ISNULL(SH.STATUS,'90')='90'
LEFT JOIN GM_SAL_ORDER_REPLY SR ON SR.ORDER_ID = A.ORDER_ID
LEFT JOIN SYSCOMMI S1 ON S1.comm_no = 'ORDER_STATUS' AND S1.code_no = A.STATUS
LEFT JOIN SYSCOMMI S2 ON S2.comm_no = 'PAYMENT_METHOD' AND S2.code_no = A.PAYMENT_METHOD
LEFT JOIN GM_BAS_DELIVERY_GROUP B1 ON  A.DELIVERY_GROUP_ID = B1.DELIVERY_GROUP_ID
JOIN SYSPASMI C1 ON A.SHOP_ID = C1.SHOP_ID
LEFT JOIN GM_PUR_SHOP PS ON PS.SHOP_ID = A.SHOP_ID
LEFT JOIN (
SELECT C3.code_txt,D.COUPON_DISCOUNT,D.ORDER_HEAD_ID,H.MEMO AS COUPON_MEMO
FROM GM_SAL_COUPON_D D 
JOIN GM_SAL_COUPON H ON H.COUPON_ID = D.COUPON_ID
JOIN SYSCOMMI C3 ON C3.COMM_NO = 'COUPON_KIND' AND C3.code_no = D.COUPON_KIND AND D.COUPON_KIND !='01')
D ON D.ORDER_HEAD_ID = A.ORDER_ID
WHERE 1=1
AND (A.ORDER_ID = @ORDER_ID)
AND (PS.SHOP_ID= @SHOP_ID OR PS.FARTHER_ID = @SHOP_ID)
ORDER BY ORDER_DATE DESC";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
				l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				//明細SQL
				String l_SQL_D2 = @"SELECT A.ORDER_ID,A.ORDER_DETAIL_ID,A.PRODUCT_ID,A.QTY,A.PRICE
,A.NAMT,A.TAX,A.AMT,B.PRODUCT_NO,B.PRODUCT_NAME,ISNULL(B.PRODUCT_IMG,'')PRODUCT_IMG,B.SHIP_TYPE,S.code_txt AS SHIP_TYPE_NA,B.SPEC,B.UNIT,B.UNITPRICE,B.SPEC
,isnull(SD.QTY_NEW,A.QTY_NEW)QTY_NEW,isnull(SD.AMT,A.AMT) AMT_NEW
,isnull((select top 1 D1.QUANTITY
from GM_SAL_PRODUCT_GROUP D
JOIN GM_SAL_PRODUCT_GROUP_DETAIL D1 ON D.PRODUCT_GROUP_ID = D1.PRODUCT_GROUP_ID
JOIN GM_SAL_PRODUCT DB ON D1.PRODUCT_ID = DB.PRODUCT_ID
LEFT JOIN GM_PUR_SHOP DC ON DC.PRODUCT_GROUP_ID = D1.PRODUCT_GROUP_ID
WHERE 1=1
AND DC.SHOP_ID = A1.SHOP_ID
AND D1.PRODUCT_ID = B.PRODUCT_ID),0)QUANTITY
FROM GM_PUR_ORDER_DETAIL A
JOIN GM_PUR_ORDER_HEAD A1 ON A.ORDER_ID = A1.ORDER_ID
JOIN GM_SAL_PRODUCT B ON B.PRODUCT_ID = A.PRODUCT_ID
LEFT JOIN GM_SAL_SHIP_HEAD SH ON SH.ORDER_ID = A.ORDER_ID AND SH.STATUS != '99'
LEFT JOIN GM_SAL_SHIP_DETAIL SD ON SD.ORDER_DETAIL_ID = A.ORDER_DETAIL_ID AND SD.SHIP_ID = SH.SHIP_ID
LEFT JOIN SYSPASMI C1 ON A1.SHOP_ID = C1.SHOP_ID
LEFT JOIN SYSCOMMI S ON S.comm_no = 'SHIPMENT_FEE_TYPE' AND S.code_no = B.SHIP_TYPE
WHERE 1=1
AND (A.ORDER_ID = @ORDER_ID)
ORDER BY A1.ORDER_DATE DESC,A.PRODUCT_ID";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
				l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.NVarChar));

				DataTable dt2 = l_dbc.FillDataTable(l_SQL_D2, l_ht);

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);
				dictResult.Add("dt2", dt2);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "OrderCencel".ToUpper())
			{
				try
				{
					string _strSql = @"UPDATE GM_PUR_ORDER_HEAD
SET STATUS = '99'
,UPD_DATE = GETDATE()
,UPD_NO = @UPD_NO
WHERE 1=1
and ORDER_ID = @ORDER_ID";

					l_ht.Clear();
					l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.Int));

					l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(_strSql, l_ht);
					

					#region 庫存處理
					string l_SQL_D2 = @"select A.*,B.PRODUCT_GROUP_ID
from GM_PUR_ORDER_DETAIL A
join GM_PUR_ORDER_HEAD A1 on A.ORDER_ID = A1.ORDER_ID
join GM_PUR_SHOP B on A1.SHOP_ID = B.SHOP_ID
where 1=1
and A.ORDER_ID = @ORDER_ID";
					l_ht.Clear();
					l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.Int));
					DataTable dt3 = l_dbc.FillDataTable(l_SQL_D2, l_ht);

					for (var i = 0; i < dt3.Rows.Count; i++)
					{
						string _updqtySql = @"UPDATE GM_SAL_PRODUCT_GROUP_DETAIL
											SET QUANTITY = QUANTITY+CONVERT(decimal,@QTY)
											WHERE 1=1
											and PRODUCT_GROUP_ID = @PRODUCT_GROUP_ID
											and PRODUCT_ID = @PRODUCT_ID";

						l_ht.Clear();
						l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(dt3.Rows[i]["PRODUCT_ID"], SqlDbType.NVarChar));
						l_ht.Add("@PRODUCT_GROUP_ID", new StructureSQLParameter(dt3.Rows[i]["PRODUCT_GROUP_ID"], SqlDbType.NVarChar));
						l_ht.Add("@QTY", new StructureSQLParameter(dt3.Rows[i]["QTY"], SqlDbType.Decimal));

						l_dbc.DbExecuteNonQuery(_updqtySql, l_ht);
					}


					//string _updProduct_qtySql = @"UPDATE GM_SAL_PRODUCT
					//					SET QUANTITY = QUANTITY-CONVERT(decimal,@QTY)
					//					WHERE 1=1
					//					and PRODUCT_ID = @PRODUCT_ID";

					//l_ht.Clear();
					//l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(item.PRODUCT_ID, SqlDbType.NVarChar));
					//l_ht.Add("@QTY", new StructureSQLParameter(item.QTY, SqlDbType.Decimal));

					//l_dbc.DbExecuteNonQuery(_updProduct_qtySql, l_ht, conn, trans);
					#endregion

					#region linenotify處理
					try
					{
						String l_SQL_D1 = @"SELECT A.SHOP_ID,A.SHOP_NO,A.SHOP_NAME,B.ORDER_ID,B.ORDER_NO,B.ORDER_DATE,B.SHIP_DATE
											,A.SHOP_NAME,B.MEMO
											FROM GM_PUR_ORDER_HEAD B
											JOIN GM_PUR_SHOP A ON A.SHOP_ID = B.SHOP_ID
											WHERE 1=1
											AND B.ORDER_ID = @ORDER_ID";

						l_ht.Clear();
						l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.NVarChar));

						DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

						if (dt1.Rows.Count > 0)
						{

							string PUSH_MSG_V = "訂購店家:" + dt1.Rows[0]["SHOP_NAME"].ToString() +
												" \n訂單狀態:訂單取消" +
												" \n訂單編號:" + dt1.Rows[0]["ORDER_NO"].ToString() +
												" \n取消一筆" + dt1.Rows[0]["SHOP_NAME"].ToString() + "訂購商品的訂單。";


                            var news_msg = Utility.InsNews("訂單編號:" + dt1.Rows[0]["ORDER_NO"].ToString() , "訂購店家:" + dt1.Rows[0]["SHOP_NAME"].ToString() +
            " \n訂單狀態:訂單取消" +
            " \n訂單編號:" + dt1.Rows[0]["ORDER_NO"].ToString() +
            " \n取消一筆" + dt1.Rows[0]["SHOP_NAME"].ToString() + "訂購商品的訂單。" );

                            string L_SQL_D2 = @"SELECT A.PASS_NO,A.PASS_NA,A.LINE_NOTIFY_TOKEN
												FROM SYSPASMI A
												WHERE 1=1
												AND  A.VENDOR_ID = '67'";

							l_ht.Clear();

							DataTable dt2 = l_dbc.FillDataTable(L_SQL_D2, l_ht);

							for (var i = 0; i < dt2.Rows.Count; i++)
							{
								//var line_msg = LineNotifyHelper.SendMessageAsync(dt2.Rows[i]["PASS_NO"].ToString(), PUSH_MSG_V);

							}

						}


					}
					catch (Exception e)
					{
					}
					#endregion

					dictResult.Add("Result", "true");

				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
				}


			}

			if (l_name == "OrderSave".ToUpper())
			{
				try
				{
					var ORDER_ID = l_oldRow["ORDER_ID"];
					var TNAMT = l_oldRow["TNAMT"];
					var FREIGHT = l_oldRow["FREIGHT"];
					var TAMT = l_oldRow["TAMT"];

					string ORDERDETAIL = l_oldRow["ORDER_DETAIL"].ToString();
					List<PRODUCT_LIST> order_detail = JsonConvert.DeserializeObject<List<PRODUCT_LIST>>(ORDERDETAIL);

					string _strSql = @"UPDATE GM_PUR_ORDER_HEAD
					SET TNAMT = @TNAMT,
FREIGHT = @FREIGHT,TAMT = @TAMT
					,UPD_DATE = GETDATE()
					,UPD_NO = @UPD_NO
					WHERE 1=1
					and ORDER_ID = @ORDER_ID";

					l_ht.Clear();
					l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.Int));
					l_ht.Add("@TNAMT", new StructureSQLParameter(l_oldRow["TNAMT"], SqlDbType.Int));
					l_ht.Add("@FREIGHT", new StructureSQLParameter(l_oldRow["FREIGHT"], SqlDbType.Int));
					l_ht.Add("@TAMT", new StructureSQLParameter(l_oldRow["TAMT"], SqlDbType.Int));

					l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(_strSql, l_ht);

					foreach (var item in order_detail)
					{
						string _strSql2 = @"UPDATE GM_PUR_ORDER_DETAIL
					SET QTY = @QTY,AMT = @AMT
					,UPD_DATE = GETDATE()
					,UPD_NO = @UPD_NO
					WHERE 1=1
					and ORDER_DETAIL_ID = @ORDER_DETAIL_ID";

						l_ht.Clear();
						l_ht.Add("@ORDER_DETAIL_ID", new StructureSQLParameter(item.ORDER_DETAIL_ID, SqlDbType.Int));
						l_ht.Add("@AMT", new StructureSQLParameter(item.PRICE * item.QTY, SqlDbType.Int));
						l_ht.Add("@QTY", new StructureSQLParameter(item.QTY, SqlDbType.Int));

						l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

						l_dbc.DbExecuteNonQuery(_strSql2, l_ht);
					}
					dictResult.Add("Result", "true");

					//					string _strSql = @"UPDATE GM_PUR_ORDER_HEAD
					//SET STATUS = '99'
					//,UPD_DATE = GETDATE()
					//,UPD_NO = @UPD_NO
					//WHERE 1=1
					//and ORDER_ID = @ORDER_ID";

					//					l_ht.Clear();
					//					l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.Int));

					//					l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					//					l_dbc.DbExecuteNonQuery(_strSql, l_ht);
					//					dictResult.Add("Result", "true");

					//#region linenotify處理
					//try
					//{
					//	String l_SQL_D1 = @"SELECT A.SHOP_ID,A.SHOP_NO,A.SHOP_NAME,B.ORDER_ID,B.ORDER_NO
					//						FROM GM_PUR_ORDER_HEAD B
					//						JOIN GM_PUR_SHOP A ON A.SHOP_ID = B.SHOP_ID
					//						WHERE 1=1
					//						AND B.ORDER_ID = @ORDER_ID";

					//	l_ht.Clear();
					//	l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.NVarChar));

					//	DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

					//	if (dt1.Rows.Count > 0)
					//	{

					//		string PUSH_MSG_V = "訂購店家:" + dt1.Rows[0]["SHOP_NAME"].ToString() +
					//							" \n訂單狀態:訂單取消" +
					//							" \n訂單編號:" + dt1.Rows[0]["ORDER_NO"].ToString() +
					//							" \n取消一筆" + dt1.Rows[0]["SHOP_NAME"].ToString() + "訂購商品的訂單。";

					//		string L_SQL_D2 = @"SELECT A.PASS_NO,A.PASS_NA,A.LINE_NOTIFY_TOKEN
					//							FROM SYSPASMI A
					//							WHERE 1=1
					//							AND  A.VENDOR_ID = '67'";

					//		l_ht.Clear();

					//		DataTable dt2 = l_dbc.FillDataTable(L_SQL_D2, l_ht);

					//		for (var i = 0; i < dt2.Rows.Count; i++)
					//		{
					//			//var line_msg = LineNotifyHelper.SendMessageAsync(dt2.Rows[i]["PASS_NO"].ToString(), PUSH_MSG_V);

					//		}

					//	}


					//}
					//catch (Exception e)
					//{
					//}
					//#endregion

				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
				}


			}

			if (l_name == "OrderCheck".ToUpper())
			{
				try
				{
					//Object 轉json 
					var datas_M = JsonConvert.SerializeObject(l_oldRow["data_M"]); //資料
					JArray datas_D = JArray.FromObject(l_oldRow["data_D"]); //資料

					var obj_M = JObject.Parse(datas_M);
					var SHIP_DATE_M = obj_M.Value<string>("SHIP_DATE");
					var TNAMT = obj_M.Value<string>("TNAMT");
					var FREIGHT = obj_M.Value<string>("FREIGHT");
					var TAMT = obj_M.Value<string>("TAMT");
					//新增出貨M檔，匯出SHIP_ID
					string sql_M = @"INSERT INTO GM_SAL_SHIP_HEAD(ORDER_ID,SHIP_DATE,TNAMT,TAMT,FREIGHT,STAUTS,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
                                     OUTPUT INSERTED.SHIP_ID  
                                     VALUES(@ORDER_ID,@SHIP_DATE,@TNAMT,@TAMT,@FREIGHT,'90',@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)";
					l_ht.Clear();
					l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.NVarChar));
					l_ht.Add("@SHIP_DATE", new StructureSQLParameter(SHIP_DATE_M, SqlDbType.NVarChar));
					l_ht.Add("@TNAMT", new StructureSQLParameter(TNAMT, SqlDbType.NVarChar));
					l_ht.Add("@FREIGHT", new StructureSQLParameter(FREIGHT, SqlDbType.NVarChar));
					l_ht.Add("@TAMT", new StructureSQLParameter(TAMT, SqlDbType.NVarChar));
					l_ht.Add("@UPD_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
					l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
					l_ht.Add("@CRT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
					l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
					var head_result = l_dbc.FillToList<SHIP_DATA>(sql_M, l_ht);

					//新增出貨明細
					foreach (JObject row in datas_D)
					{
						var ORDER_ID = row["ORDER_ID"];
						var ORDER_DETAIL_ID = row["ORDER_DETAIL_ID"];
						var PRODUCT_ID = row["PRODUCT_ID"];
						var QTY = row["QTY"];
						var QTY_NEW = row["QTY_NEW"];
						var PRICE = row["PRICE"];
						var NAMT = row["NAMT"];
						var TAX = row["TAX"];
						var AMT = row["AMT"];
						//bool QTY_CHANGE = (bool)row["QTY_CHANGE"];

						//string update_sql_order_detail = @"UPDATE GM_PUR_ORDER_DETAIL SET QTY_NEW =@QTY_NEW WHERE ORDER_DETAIL_ID =@ORDER_DETAIL_ID ";

						//l_ht.Clear();
						//l_ht.Add("@QTY_NEW", new StructureSQLParameter(QTY_NEW, SqlDbType.NVarChar));
						//l_ht.Add("@ORDER_DETAIL_ID", new StructureSQLParameter(ORDER_DETAIL_ID, SqlDbType.NVarChar));
						//int update_qty_new = l_dbc.DbExecuteNonQuery(update_sql_order_detail, l_ht);

						string sql_D = @"INSERT INTO GM_SAL_SHIP_DETAIL(SHIP_ID,ORDER_DETAIL_ID,PRODUCT_ID,QTY,QTY_NEW,PRICE,NAMT,TAX,AMT,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
                                     OUTPUT INSERTED.SHIP_DETAIL_ID 
                                     VALUES(@SHIP_ID,@ORDER_DETAIL_ID,@PRODUCT_ID,@QTY,@QTY_NEW,@PRICE,@NAMT,@TAX,@AMT,@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)";
						l_ht.Clear();
						l_ht.Add("@SHIP_ID", new StructureSQLParameter(head_result[0].SHIP_ID, SqlDbType.NVarChar));
						l_ht.Add("@ORDER_DETAIL_ID", new StructureSQLParameter(ORDER_DETAIL_ID, SqlDbType.NVarChar));
						l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(PRODUCT_ID, SqlDbType.NVarChar));
						l_ht.Add("@QTY", new StructureSQLParameter(QTY, SqlDbType.NVarChar));
						l_ht.Add("@QTY_NEW", new StructureSQLParameter(QTY_NEW, SqlDbType.NVarChar));
						l_ht.Add("@PRICE", new StructureSQLParameter(PRICE, SqlDbType.NVarChar));
						l_ht.Add("@NAMT", new StructureSQLParameter(NAMT, SqlDbType.NVarChar));
						l_ht.Add("@TAX", new StructureSQLParameter(TAX, SqlDbType.NVarChar));
						l_ht.Add("@AMT", new StructureSQLParameter(AMT, SqlDbType.NVarChar));
						l_ht.Add("@UPD_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
						l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
						l_ht.Add("@CRT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
						l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
						var detail_result = l_dbc.FillToList<SHIP_DATA>(sql_D, l_ht);

					}
					string _strSql = @"UPDATE GM_PUR_ORDER_HEAD
SET STATUS = '10'
,UPD_DATE = GETDATE()
,UPD_NO = @UPD_NO
,STATUS_DATE = GETDATE()
WHERE 1=1
and ORDER_ID = @ORDER_ID";

					l_ht.Clear();
					l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.Int));

					l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(_strSql, l_ht);
					dictResult.Add("Result", "true");

					#region linenotify處理
					try
					{
						String l_SQL_D1 = @"SELECT A.SHOP_ID,A.SHOP_NO,(ISNULL(A.SHOP_BNAME,'') + '-' +A.SHOP_NAME)SHOP_NAME,B.ORDER_ID,B.ORDER_NO
											FROM GM_PUR_ORDER_HEAD B
											JOIN GM_PUR_SHOP A ON A.SHOP_ID = B.SHOP_ID
											WHERE 1=1
											AND B.ORDER_ID = @ORDER_ID";

						l_ht.Clear();
						l_ht.Add("@ORDER_ID", new StructureSQLParameter(l_oldRow["ORDER_ID"], SqlDbType.NVarChar));

						DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

						if (dt1.Rows.Count > 0)
						{

							string PUSH_MSG_V = "訂購店家:" + dt1.Rows[0]["SHOP_NAME"].ToString() +
												" \n訂單狀態:訂單確認" +
												" \n訂單編號:" + dt1.Rows[0]["ORDER_NO"].ToString();

							string L_SQL_D2 = @"SELECT A.PASS_NO,A.PASS_NA,A.LINE_NOTIFY_TOKEN
												FROM SYSPASMI A
												WHERE 1=1
												AND  A.VENDOR_ID = '67'";

							l_ht.Clear();

							DataTable dt2 = l_dbc.FillDataTable(L_SQL_D2, l_ht);

							for (var i = 0; i < dt2.Rows.Count; i++)
							{
								//var line_msg = LineNotifyHelper.SendMessageAsync(dt2.Rows[i]["PASS_NO"].ToString(), PUSH_MSG_V);

							}

						}


					}
					catch (Exception e)
					{
					}
					#endregion

				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
				}


			}

			if (l_name == "GetFEE".ToUpper())
			{
				//明細SQL


				String l_SQL_D1 = @"SELECT A.DELIVERY_GROUP_ID,A.DELIVERY_GROUP_NAME,A.DELIVERY_DATE
,A1.DELIVERY_KIND,A1.DELIVERY_KIND_NAME,A1.DELIVERY_FEE,A1.FREE_DELIVERY_FEE
,ISNULL(A.DELVERY_SHIP_DAY,'0')DELVERY_SHIP_DAY
FROM GM_BAS_DELIVERY_GROUP A
JOIN GM_BAS_DELIVERY_GROUP_DETAIL A1 ON A.DELIVERY_GROUP_ID = A1.DELIVERY_GROUP_ID
JOIN GM_PUR_SHOP C ON C.DELIVERY_TYPE_ID = A.DELIVERY_GROUP_ID
WHERE 1=1
AND A.DELIVERY_GROUP_ID = @DELIVERY_GROUP_ID";

				l_ht.Clear();
				l_ht.Add("@DELIVERY_GROUP_ID", new StructureSQLParameter(l_oldRow["DELIVERY_GROUP_ID"], SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);



				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "AcceptOrder".ToUpper())
			{

				var orderID = l_oldRow["ORDER_ID"];
			
				JObject orderM = JObject.FromObject(l_oldRow["ORDER_M"]);
				JArray orderD = (JArray)DeserializeInJson(l_oldRow["ORDER_D"]);
				var NAME = UserInfo_fronted.PassNa(HttpContext.Session);
				var a = orderM["VENDOR_ID"].ToString() != "" ? orderM["VENDOR_ID"] : 0;
				string _sql = @"
                                UPDATE  GM_PUR_ORDER_HEAD SET STATUS = '90' , UPD_DATE = GETDATE() ,UPD_NO = @NAME ,STATUS_DATE = GETDATE()
                                WHERE ORDER_ID = @ORDER_ID";
				l_ht.Clear();
				l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
				l_ht.Add("@NAME", new StructureSQLParameter(NAME, SqlDbType.NVarChar));
				int result = l_dbc.DbExecuteNonQuery(_sql, l_ht);
				
				if (result > 0)
				{

					string reply_sql = @"
                        insert into GM_SAL_ORDER_REPLY
                        (ORDER_ID,REPLY_DATE,SHOP_ID,VENDOR_ID,TAX_TYPE,TAX_RATE,TNAMT,TTAX,TAMT,FREIGHT,STATUS,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
                        OUTPUT INSERTED.ORDER_REPLY_ID  
                        VALUES (@ORDER_ID,GETDATE(),@SHOP_ID,@VENDOR_ID,@TAX_TYPE,@TAX_RATE,@TNAMT,@TTAX,@TAMT,@FREIGHT,30,@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)
                    ";
					l_ht.Clear();
					l_ht.Add("@ORDER_ID", new StructureSQLParameter(orderID, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(orderM["SHOP_ID"].ToString()!="" ? orderM["SHOP_ID"] : 0, SqlDbType.Int));
					l_ht.Add("@VENDOR_ID", new StructureSQLParameter(orderM["VENDOR_ID"].ToString() != "" ? orderM["VENDOR_ID"] : 0, SqlDbType.Int));
					l_ht.Add("@TAX_TYPE", new StructureSQLParameter(orderM["TAX_TYPE"], SqlDbType.NVarChar));
					l_ht.Add("@TAX_RATE", new StructureSQLParameter(orderM["TAX_RATE"].ToString() != "" ? orderM["TAX_RATE"] : 0, SqlDbType.Int));
					l_ht.Add("@TNAMT", new StructureSQLParameter(orderM["TNAMT"].ToString() != "" ? orderM["TNAMT"] : 0, SqlDbType.Int));
					l_ht.Add("@TTAX", new StructureSQLParameter(orderM["TTAX"].ToString() != "" ? orderM["TTAX"] : 0, SqlDbType.Int));
					l_ht.Add("@TAMT", new StructureSQLParameter(orderM["TAMT"].ToString() != "" ? orderM["TAMT"] : 0, SqlDbType.Int));
					l_ht.Add("@FREIGHT", new StructureSQLParameter(orderM["FREIGHT"].ToString() != "" ? orderM["FREIGHT"] : 0, SqlDbType.Int));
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
							l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(D["PRODUCT_ID"], SqlDbType.NVarChar));
							l_ht.Add("@QTY", new StructureSQLParameter(D["QTY"], SqlDbType.NVarChar));
							l_ht.Add("@PRICE", new StructureSQLParameter(D["PRICE"], SqlDbType.NVarChar));
							l_ht.Add("@NAMT", new StructureSQLParameter(D["NAMT"], SqlDbType.NVarChar));
							l_ht.Add("@TAX", new StructureSQLParameter(D["TAX"], SqlDbType.NVarChar));
							l_ht.Add("@AMT", new StructureSQLParameter(D["AMT"], SqlDbType.NVarChar));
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

			return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
		}


		public static object DeserializeInJson(object obj)
		{
			var SerObj = JsonConvert.SerializeObject(obj);
			var DesObj = JsonConvert.DeserializeObject(SerObj);

			return DesObj;
		}
		public class PRODUCT_LIST
		{
			public int ORDER_DETAIL_ID { get; set; }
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
		public class SHIP_DATA
		{
			public int SHIP_ID { get; set; }
			public int SHIP_DETAIL_ID { get; set; }
			public string PRODUCT_NAME { get; set; }
			public string e_mail { get; set; }
			public int TNAMT { get; set; }
			public int TAMT { get; set; }
			public int FREIGHT { get; set; }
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
		}
	}
}
