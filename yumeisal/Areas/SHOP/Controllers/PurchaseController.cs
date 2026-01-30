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
using yumeisal.Areas.SHOP.Models;

namespace yumeisal.Areas.SHOP.Controllers
{
	[Area(nameof(SHOP))]
	public class PurchaseController : Controller
	{
		public IActionResult CartPurchase()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			//購物車
			ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;
			ViewBag.SHOP_KIND = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_KIND;
			ViewBag.SHOP_TYPE = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_TYPE;

			if (ViewBag.SHOP_KIND == "02" && ViewBag.SHOP_TYPE == "01")
			{
				return RedirectToAction("MulitCartPurchase", "Purchase");
			}

			return View();
		}
		public IActionResult MulitCartPurchase()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			//購物車
			ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;

			return View();
		}
		public IActionResult Checkout()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			ViewBag.SHOP_KIND = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_KIND;
			ViewBag.SHOP_TYPE = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_TYPE;
			//結帳
			ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;
			var parma = HttpContext.Request.Query;
			ViewBag.PayResponse = parma["code"].ToString() ?? "";
			return View();
		}

		public IActionResult MulitCheckout()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			//結帳
			ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;

			return View();
		}

		public IActionResult ProductPurchase()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			//商品採購
			ViewBag.SHOP_KIND = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_KIND;
			ViewBag.SHOP_TYPE = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_TYPE;
			ViewBag.SHOP_ID = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID;
			ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;

			if (ViewBag.SHOP_KIND == "02" && ViewBag.SHOP_TYPE == "01")
			{
				return RedirectToAction("MulitProductPurchase", "Purchase");
			}

			return View();
		}

		public IActionResult MulitProductPurchase()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			//商品採購
			ViewBag.SHOP_KIND = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_KIND;
			ViewBag.SHOP_TYPE = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_TYPE;
			ViewBag.SHOP_ID = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID;
			ViewBag.PRICE_DISPLAY = UserInfo_fronted.getUserInfo(HttpContext.Session).PRICE_DISPLAY;
			return View();
		}
		public IActionResult couponList()
		{
			if(UserInfo_fronted.PassNo(HttpContext.Session) == "")
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			
			return View();
		}
	}

	public class apiPurchaseController : ControllerBase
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

			if (l_name == "GetProduct".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"select B.PRODUCT_ID,B.PRODUCT_NO,B.PRODUCT_NAME,ISNULL(B.PRODUCT_IMG,'')PRODUCT_IMG,B.SHIP_TYPE,B.UNIT,B.UNITPRICE,B.SPEC
,A1.PRICE,A1.QUANTITY,S.code_txt SHIP_TYPE_NA,0 QTY,ISNULL(B1.FLAG,'0')FAV_ID,ISNULL(C.PRICE_DISPLAY,'0')PRICE_DISPLAY
,B.PRODUCT_NO+B.PRODUCT_NAME+S.code_txt as PRODUCT_SEARCH,C.SHOP_ID,ISNULL(A1.IS_SPEC,'N')IS_SPEC,A.PRODUCT_GROUP_ID
from GM_SAL_PRODUCT_GROUP A
JOIN GM_SAL_PRODUCT_GROUP_DETAIL A1 ON A.PRODUCT_GROUP_ID = A1.PRODUCT_GROUP_ID
JOIN GM_SAL_PRODUCT B ON A1.PRODUCT_ID = B.PRODUCT_ID
LEFT JOIN GM_PUR_SHOP C ON C.PRODUCT_GROUP_ID = A.PRODUCT_GROUP_ID
LEFT JOIN GM_PUR_FAV_PRODUCT B1 ON B1.SHOP_ID = C.SHOP_ID AND B1.PRODUCT_ID = B.PRODUCT_ID
LEFT JOIN SYSPASMI C1 ON C.SHOP_ID = C1.SHOP_ID
LEFT JOIN SYSCOMMI S ON S.comm_no = 'SHIPMENT_FEE_TYPE' AND S.code_no = B.SHIP_TYPE
WHERE 1=1
AND C1.pass_no = @PASS_NO
AND A1.IS_ON = 'Y'
AND ISNULL(B.DEL_CD,'0') != '1'
AND ISNULL(B.IS_ON,'1') = '1'
AND (A1.ON_SALE_DATE_B <= GETDATE() OR ISNULL(A1.ON_SALE_DATE_B,'') = '')
AND (A1.ON_SALE_DATE_E >= GETDATE() OR ISNULL(A1.ON_SALE_DATE_E,'') = '')
ORDER BY ISNULL(B1.FLAG,'0') DESC";

				l_SQL_D1 = @"select B.PRODUCT_ID,B.PRODUCT_NO,B.PRODUCT_NAME,ISNULL(B.PRODUCT_IMG,'')PRODUCT_IMG,B.SHIP_TYPE,B.UNIT,B.UNITPRICE,B.SPEC
,A1.PRICE,A1.QUANTITY,S.code_txt SHIP_TYPE_NA,0 QTY,ISNULL(B1.FLAG,'0')FAV_ID
,B.PRODUCT_NO+B.PRODUCT_NAME+S.code_txt + ISNULL(T.PRODUCT_TYPE_NAME,'') + isnull((SELECT cast(PRODUCT_TYPE_NAME AS NVARCHAR ) + '' 
    from GM_SAL_PRODUCT_TYPE t0
	left join GM_SAL_PRODUCT_TYPE_DETAIL t1 on t0.PRODUCT_TYPE_ID = t1.PRODUCT_TYPE_ID
	where t1.PRODUCT_ID=B.PRODUCT_ID
	FOR XML PATH('')),'') as PRODUCT_SEARCH
,C.SHOP_ID,ISNULL(A1.IS_SPEC,'N')IS_SPEC,A.PRODUCT_GROUP_ID
,ISNULL((SELECT SUM(BA.QTY)QTY
FROM GM_PUR_ORDER_DETAIL BA
JOIN GM_PUR_ORDER_HEAD BA1 ON BA.ORDER_ID = BA1.ORDER_ID
JOIN GM_PUR_SHOP BB ON BB.SHOP_ID=BA1.SHOP_ID
JOIN GM_SAL_PRODUCT_GROUP_DETAIL BC ON BC.PRODUCT_GROUP_ID = BB.PRODUCT_GROUP_ID AND BC.PRODUCT_ID = BA.PRODUCT_ID
WHERE 1=1
AND BA.PRODUCT_ID = A1.PRODUCT_ID),0)SALQTY,ISNULL(A1.ULIMIT_QTY,0)ULIMIT_QTY,ISNULL(A1.DLIMIT_QTY,0)DLIMIT_QTY
,ISNULL((SELECT SUM(BA.QTY)QTY
FROM GM_PUR_ORDER_DETAIL BA
JOIN GM_PUR_ORDER_HEAD BA1 ON BA.ORDER_ID = BA1.ORDER_ID
JOIN GM_PUR_SHOP BB ON BB.SHOP_ID=BA1.SHOP_ID
JOIN GM_SAL_PRODUCT_GROUP_DETAIL BC ON BC.PRODUCT_GROUP_ID = BB.PRODUCT_GROUP_ID AND BC.PRODUCT_ID = BA.PRODUCT_ID
WHERE 1=1
AND BA.PRODUCT_ID = A1.PRODUCT_ID
AND BA1.SHOP_ID = C.SHOP_ID
AND CONVERT(nvarchar,BA1.ORDER_DATE,111) = CONVERT(nvarchar,GETDATE(),111)),0)SHOPQTY
from GM_SAL_PRODUCT_GROUP A
JOIN GM_SAL_PRODUCT_GROUP_DETAIL A1 ON A.PRODUCT_GROUP_ID = A1.PRODUCT_GROUP_ID
JOIN GM_SAL_PRODUCT B ON A1.PRODUCT_ID = B.PRODUCT_ID
LEFT JOIN GM_SAL_PRODUCT_TYPE T ON B.PRODUCT_TYPE = T.PRODUCT_TYPE_ID
LEFT JOIN GM_PUR_SHOP C ON C.PRODUCT_GROUP_ID = A.PRODUCT_GROUP_ID
LEFT JOIN GM_PUR_FAV_PRODUCT B1 ON B1.SHOP_ID = C.SHOP_ID AND B1.PRODUCT_ID = B.PRODUCT_ID
LEFT JOIN SYSCOMMI S ON S.comm_no = 'SHIPMENT_FEE_TYPE' AND S.code_no = B.SHIP_TYPE
WHERE 1=1  
AND C.SHOP_ID = @SHOP_ID
AND ISNULL(A.DEL_CD,0) <> 1
AND ISNULL(B.DEL_CD,'0') != '1'
AND ISNULL(B.IS_ON,'1') = '1'
AND (A1.IS_ON = 'Y' or A1.IS_ON = '1')
AND (A1.ON_SALE_DATE_B <= GETDATE() OR ISNULL(A1.ON_SALE_DATE_B,'') = '')
AND (A1.ON_SALE_DATE_E >= GETDATE() OR ISNULL(A1.ON_SALE_DATE_E,'') = '')
ORDER BY ISNULL(B1.FLAG,'0') DESC,ISNULL(A1.SORT,9999) ";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht); 

				string l_SQL_D2 = @"SELECT T.PRODUCT_TYPE_NAME,B.PRODUCT_ID,B.PRODUCT_NAME,T.PRODUCT_TYPE_ID
FROM GM_SAL_PRODUCT_TYPE T
JOIN GM_SAL_PRODUCT_TYPE_DETAIL TD ON T.PRODUCT_TYPE_ID = TD.PRODUCT_TYPE_ID
JOIN GM_SAL_PRODUCT B ON TD.PRODUCT_ID = B.PRODUCT_ID
JOIN GM_SAL_PRODUCT_GROUP_DETAIL A1 ON A1.PRODUCT_ID = B.PRODUCT_ID
JOIN GM_SAL_PRODUCT_GROUP A ON A1.PRODUCT_GROUP_ID = A1.PRODUCT_GROUP_ID
JOIN GM_PUR_SHOP C ON C.PRODUCT_GROUP_ID = A.PRODUCT_GROUP_ID
WHERE 1=1 
AND T.TYPE_ID =1
AND C.SHOP_ID = @SHOP_ID 
AND (A1.IS_ON = 'Y' or A1.IS_ON = '1')
AND T.STATUS = 1
AND (A1.ON_SALE_DATE_B <= GETDATE() OR ISNULL(A1.ON_SALE_DATE_B,'') = '')
AND (A1.ON_SALE_DATE_E >= GETDATE() OR ISNULL(A1.ON_SALE_DATE_E,'') = '')
GROUP BY T.PRODUCT_TYPE_NAME,B.PRODUCT_ID,B.PRODUCT_NAME,T.PRODUCT_TYPE_ID";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));

				DataTable dt2 = l_dbc.FillDataTable(l_SQL_D2, l_ht);

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);
				dictResult.Add("dt2", dt2);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetFEE".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT A.DELIVERY_TYPE_ID,A.DELIVERY_KIND,A.DELIVERY_KIND_NAME,A.DELIVERY_FEE_SELF,A.DELIVERY_FEE_OTHER
,A.FREE_DELIVERY_FEE_SELF,A.FREE_DELIVERY_FEE_OTHER,A.DELIVERY_DATE_OTHER,A.DELIVERY_DATE_SELF_A
,A.DELIVERY_DATE_SELF_B,A.DELIVERY_DATE_SELF_C,A.THELASTTIME_ORDER_SELF,A.THELASTTIME_ORDER_OTHER,A.SHOP_ID
FROM GM_BAS_DELIVERY_TYPE A
JOIN GM_PUR_SHOP C ON C.DELIVERY_TYPE_ID = A.DELIVERY_TYPE_ID
JOIN SYSPASMI C1 ON C.SHOP_ID = C1.SHOP_ID
WHERE 1=1
AND C1.pass_no = @PASS_NO";
				l_SQL_D1 = @"SELECT A.DELIVERY_GROUP_ID,A.DELIVERY_GROUP_NAME,A.DELIVERY_DATE
,A1.DELIVERY_KIND,A1.DELIVERY_KIND_NAME,A1.DELIVERY_FEE,A1.FREE_DELIVERY_FEE
FROM GM_BAS_DELIVERY_GROUP A
JOIN GM_BAS_DELIVERY_GROUP_DETAIL A1 ON A.DELIVERY_GROUP_ID = A1.DELIVERY_GROUP_ID
JOIN GM_PUR_SHOP C ON C.DELIVERY_TYPE_ID = A.DELIVERY_GROUP_ID
JOIN SYSPASMI C1 ON C.SHOP_ID = C1.SHOP_ID
WHERE 1=1
AND C1.pass_no = @PASS_NO";

				l_SQL_D1 = @"SELECT A.DELIVERY_GROUP_ID,A.DELIVERY_GROUP_NAME,A.DELIVERY_DATE
,A1.DELIVERY_KIND,A1.DELIVERY_KIND_NAME,A1.DELIVERY_FEE,A1.FREE_DELIVERY_FEE
,ISNULL(A.DELVERY_SHIP_DAY,'0')DELVERY_SHIP_DAY
FROM GM_BAS_DELIVERY_GROUP A
JOIN GM_BAS_DELIVERY_GROUP_DETAIL A1 ON A.DELIVERY_GROUP_ID = A1.DELIVERY_GROUP_ID
JOIN GM_PUR_SHOP C ON C.DELIVERY_TYPE_ID = A.DELIVERY_GROUP_ID
WHERE 1=1
AND C.SHOP_ID = @SHOP_ID";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				if (dt1.Rows.Count == 0)
				{
					l_SQL_D1 = @"SELECT A.DELIVERY_GROUP_ID,A.DELIVERY_GROUP_NAME,A.DELIVERY_DATE
,A1.DELIVERY_KIND,A1.DELIVERY_KIND_NAME,A1.DELIVERY_FEE,A1.FREE_DELIVERY_FEE
,ISNULL(A.DELVERY_SHIP_DAY,'0')DELVERY_SHIP_DAY
FROM GM_BAS_DELIVERY_GROUP A
JOIN GM_BAS_DELIVERY_GROUP_DETAIL A1 ON A.DELIVERY_GROUP_ID = A1.DELIVERY_GROUP_ID
WHERE 1=1
AND A.IS_PRESET ='1'
AND ISNULL(A.DEL_CD,'0') = '0'
AND A.IS_ON = '1'";

					l_ht.Clear();
					l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));

					dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);
				}

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetFEE2".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT A.DELIVERY_GROUP_ID,A.DELIVERY_GROUP_NAME,A.DELIVERY_DATE
,A1.DELIVERY_KIND,A1.DELIVERY_KIND_NAME,A1.DELIVERY_FEE,A1.FREE_DELIVERY_FEE
,ISNULL(A.DELVERY_SHIP_DAY,'0')DELVERY_SHIP_DAY
FROM GM_BAS_DELIVERY_GROUP A
JOIN GM_BAS_DELIVERY_GROUP_DETAIL A1 ON A.DELIVERY_GROUP_ID = A1.DELIVERY_GROUP_ID
WHERE 1=1
AND A.DELIVERY_GROUP_ID = @DELIVERY_TYPE_ID";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));
				l_ht.Add("@DELIVERY_TYPE_ID", new StructureSQLParameter(l_oldRow["DELIVERY_TYPE_ID"], SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				if (dt1.Rows.Count == 0)
				{
					l_SQL_D1 = @"SELECT A.DELIVERY_GROUP_ID,A.DELIVERY_GROUP_NAME,A.DELIVERY_DATE
,A1.DELIVERY_KIND,A1.DELIVERY_KIND_NAME,A1.DELIVERY_FEE,A1.FREE_DELIVERY_FEE
,ISNULL(A.DELVERY_SHIP_DAY,'0')DELVERY_SHIP_DAY
FROM GM_BAS_DELIVERY_GROUP A
JOIN GM_BAS_DELIVERY_GROUP_DETAIL A1 ON A.DELIVERY_GROUP_ID = A1.DELIVERY_GROUP_ID
WHERE 1=1
AND A.IS_PRESET ='1'
AND ISNULL(A.DEL_CD,'0') = '0'
AND A.IS_ON = '1'";

					l_ht.Clear();
					l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));

					dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);
				}

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetSHOPList".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT convert(nvarchar,A.SHOP_ID)[KEY] , A.SHOP_NAME + case ISNULL(A.SHOP_BRANCH,'') when '' then '' else '(' + A.SHOP_BRANCH + ')' END as [DESC]
FROM GM_PUR_SHOP A
JOIN SYSPASMI C1 ON A.SHOP_ID = C1.SHOP_ID OR A.FARTHER_ID = C1.SHOP_ID
LEFT JOIN SYSCOMMI S1 ON S1.COMM_NO = 'PAYMENT_METHOD' AND S1.CODE_NO = A.PAYMENT_METHOD
LEFT JOIN GM_BAS_DELIVERY_GROUP D ON D.DELIVERY_GROUP_ID = A.DELIVERY_TYPE_ID
WHERE 1=1 AND ISNULL(A.STATUS,'1') <> '0'
AND C1.pass_no = @PASS_NO
order by A.FARTHER_ID ASC";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetSHOP".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT A.SHOP_ID,A.SHOP_NO,A.SHOP_NAME,ISNULL(A.SHOP_BNAME,'')SHOP_BNAME,A.SHOP_SNAME,A.SHOP_TYPE,A.SHOP_KIND
,A.IS_ON_CORP,A.CORP_NO_URL,A.CORP_NO_TYPE,A.SHOP_CORP_NO,A.TAX_ID,A.BANK_ACCOUNT
,ISNULL(A.SHOP_BUYER_NA,A.SHOP_NAME) AS SHOP_BUYER_NA ,A.SHOP_PRINCIPAL,A.SHOP_PRINCIPAL_TEL,A.SHOP_PRINCIPAL_URL,A.SHOP_CONTACT
,A.SHOP_CONTACT_TEL,A.SHOP_TEL,A.SHOP_CITY,A.SHOP_COUNTRY,A.SHOP_ADDR
,A.SHIP_CITY,A.SHIP_COUNTRY,A.SHIP_ADDR,A.SHOP_MAIL,A.SHOP_MEMO,A.SHOP_IMG
,A.INTRODUCTION,A.PRODUCT_GROUP_ID,A.DELIVERY_TYPE_ID,A.DELIVERY_TYPE_ID2,'' MEMO,S1.CODE_TXT PAYMENT_METHOD_NA,A.PAYMENT_METHOD
,D.DELIVERY_GROUP_NAME,D2.DELIVERY_GROUP_NAME DELIVERY_GROUP_NAME2,A.BTY_CUSTOMER_ID,A.BTY_CONSIGNEE_ID
FROM GM_PUR_SHOP A
JOIN SYSPASMI C1 ON A.SHOP_ID = C1.SHOP_ID
LEFT JOIN SYSCOMMI S1 ON S1.COMM_NO = 'PAYMENT_METHOD' AND S1.CODE_NO = A.PAYMENT_METHOD
LEFT JOIN GM_BAS_DELIVERY_GROUP D ON D.DELIVERY_GROUP_ID = A.DELIVERY_TYPE_ID
LEFT JOIN GM_BAS_DELIVERY_GROUP D2 ON D2.DELIVERY_GROUP_ID = A.DELIVERY_TYPE_ID2
WHERE 1=1
AND A.SHOP_ID = @SHOP_ID
--AND C1.pass_no = @PASS_NO";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "getADDR".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT A.CITY_ID [KEY]
									,A.CITY_NAME [DESC]
									,A.SORT
									FROM GM_SYS_CITY A
									ORDER BY A.SORT";

				l_ht.Clear();

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				//明細SQL
				String l_SQL_D2 = @"SELECT A.CITY_ID,A.COUNTRY_ID [KEY]
									,A.COUNTRY_NAME [DESC],A.ZIP
									FROM GM_SYS_COUNTRY A
									ORDER BY A.ZIP";

				l_ht.Clear();

				DataTable dt2 = l_dbc.FillDataTable(l_SQL_D2, l_ht);

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);
				dictResult.Add("dt2", dt2);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			if (l_name == "InsFAV".ToUpper())
			{
				String l_SQL_D1 = @"SELECT A.FAV_ID,A.FLAG
									FROM GM_PUR_FAV_PRODUCT A
WHERE 1=1
AND A.PRODUCT_ID = @PRODUCT_ID
AND A.SHOP_ID = @SHOP_ID";

				l_ht.Clear();
				l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(l_oldRow["PRODUCT_ID"], SqlDbType.NVarChar));
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				if (dt1.Rows.Count > 0)
				{
					string _strSql = @"UPDATE GM_PUR_FAV_PRODUCT
SET FLAG = @FLAG
,UPD_DATE = GETDATE()
,UPD_NO = @UPD_NO
WHERE 1=1
and PRODUCT_ID = @PRODUCT_ID
and SHOP_ID = @SHOP_ID";

					l_ht.Clear();
					l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(l_oldRow["PRODUCT_ID"], SqlDbType.Int));
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.Int));
					l_ht.Add("@FLAG", new StructureSQLParameter(l_oldRow["FLAG"], SqlDbType.Decimal));

					l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(_strSql, l_ht);
				}
				else
				{
					string _strSql = @"INSERT INTO GM_PUR_FAV_PRODUCT
(SHOP_ID,PRODUCT_ID,FLAG
,CRT_DATE,CRT_NO)
VALUES
(@SHOP_ID,@PRODUCT_ID,@FLAG
,GETDATE(),@CRT_NO)";
					l_ht.Clear();
					l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(l_oldRow["PRODUCT_ID"], SqlDbType.Int));
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.Int));
					l_ht.Add("@FLAG", new StructureSQLParameter(l_oldRow["FLAG"], SqlDbType.Decimal));

					l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(_strSql, l_ht);

				}


			}
			if (l_name == "InsORDER".ToUpper())
			{
				SqlConnection conn = new SqlConnection();
				conn.ConnectionString = l_dbc.ConnStr;
				SqlCommand Sql_cmd = conn.CreateCommand();
				conn.Open();
				SqlTransaction trans;
				trans = conn.BeginTransaction();
				Sql_cmd.Connection = conn;
				Sql_cmd.Transaction = trans;
				try
				{
					var ORDER_NO = SeqNumService.getSeqNum("SP_SYS_SEQ", "ksi", "ORDER", "GM_PUR_ORDER_HEAD", "ORDER_NO").FirstOrDefault().Value;
					var SHOP_ID = l_oldRow["SHOP_ID"];
					var SHIP_DATE = l_oldRow["SHIP_DATE"];
					var BUYER_COPR_NO = l_oldRow["BUYER_COPR_NO"] == null ? "" : l_oldRow["BUYER_COPR_NO"].ToString();
					var BUYER_NAME = l_oldRow["BUYER_NAME"] == null ? "" : l_oldRow["BUYER_NAME"].ToString();
					var RECEIV_NAME = l_oldRow["RECEIV_NAME"];
					var RECEIV_TEL = l_oldRow["RECEIV_TEL"];
					//var SHIP_ID = l_oldRow["SHIP_ID"];
                    var RECEIV_CITY = l_oldRow["RECEIV_CITY"]; //配送
                    var RECEIV_COUNTRY = l_oldRow["RECEIV_COUNTRY"];//配送
                    var RECEIV_ADDR = l_oldRow["RECEIV_ADDR"];//配送
                    var PAYMENT_METHOD = l_oldRow["PAYMENT_METHOD"];
                    var PAYMENT_USE = l_oldRow["PAYMENT_USE"];
					var DELIVERY_GROUP_ID = l_oldRow["DELIVERY_GROUP_ID"];
					var MEMO = l_oldRow["MEMO"];
					var TNAMT = l_oldRow["TNAMT"];
					var FREIGHT = l_oldRow["FREIGHT"];
					var TAMT = l_oldRow["TAMT"];
					var BTY_CUSTOMER_ID = l_oldRow["BTY_CUSTOMER_ID"] == null ? "" : l_oldRow["BTY_CUSTOMER_ID"].ToString();
					var BTY_CONSIGNEE_ID = l_oldRow["BTY_CONSIGNEE_ID"] == null ? "" : l_oldRow["BTY_CONSIGNEE_ID"].ToString();
					var FREE_ID = l_oldRow["FREE_ID"];
					var COUPON_D_ID = l_oldRow["COUPON_D_ID"];
					var ORDER_DATE = DateTime.Now.ToString("yyyy/MM/dd");
					var STATUS = "00";
					String _SQL = @"INSERT INTO GM_PUR_ORDER_HEAD
								(ORDER_NO,ORDER_DATE,SHOP_ID,BUYER_COPR_NO,BUYER_NAME,RECEIV_NAME,RECEIV_TEL
								,RECEIV_CITY,RECEIV_COUNTRY,RECEIV_ADDR,SHIP_DATE
								,TNAMT,TAMT,FREIGHT,MEMO,DELIVERY_GROUP_ID,PAYMENT_METHOD, PAYMENT_USE, STATUS,BTY_CUSTOMER_ID,BTY_CONSIGNEE_ID
								,CRT_DATE,CRT_NO)
								VALUES
								(@ORDER_NO,@ORDER_DATE,@SHOP_ID,@BUYER_COPR_NO,@BUYER_NAME,@RECEIV_NAME,@RECEIV_TEL
								,@RECEIV_CITY,@RECEIV_COUNTRY,@RECEIV_ADDR,@SHIP_DATE
								,@TNAMT,@TAMT,@FREIGHT
								,@MEMO,@DELIVERY_GROUP_ID,@PAYMENT_METHOD, @PAYMENT_USE,@STATUS,@BTY_CUSTOMER_ID,@BTY_CONSIGNEE_ID,GETDATE(),@CRT_NO)
								SELECT CONVERT(INT, SCOPE_IDENTITY());";

					Sql_cmd.CommandText = _SQL;
					Sql_cmd.Parameters.Clear();
					Sql_cmd.Parameters.Add("@ORDER_NO", SqlDbType.NVarChar).Value = ORDER_NO;
					Sql_cmd.Parameters.Add("@SHOP_ID", SqlDbType.NVarChar).Value = SHOP_ID;
					Sql_cmd.Parameters.Add("@SHIP_DATE", SqlDbType.NVarChar).Value = SHIP_DATE;
					Sql_cmd.Parameters.Add("@BUYER_COPR_NO", SqlDbType.NVarChar).Value = BUYER_COPR_NO;
					Sql_cmd.Parameters.Add("@BUYER_NAME", SqlDbType.NVarChar).Value = BUYER_NAME;
					Sql_cmd.Parameters.Add("@RECEIV_NAME", SqlDbType.NVarChar).Value = RECEIV_NAME;
					Sql_cmd.Parameters.Add("@RECEIV_TEL", SqlDbType.NVarChar).Value = RECEIV_TEL;
                    Sql_cmd.Parameters.Add("@RECEIV_CITY", SqlDbType.NVarChar).Value = RECEIV_CITY;
                    Sql_cmd.Parameters.Add("@RECEIV_COUNTRY", SqlDbType.NVarChar).Value = RECEIV_COUNTRY;
                    Sql_cmd.Parameters.Add("@RECEIV_ADDR", SqlDbType.NVarChar).Value = RECEIV_ADDR;
                    Sql_cmd.Parameters.Add("@MEMO", SqlDbType.NVarChar).Value = MEMO;
					Sql_cmd.Parameters.Add("@PAYMENT_METHOD", SqlDbType.NVarChar).Value = PAYMENT_METHOD;
					Sql_cmd.Parameters.Add("@PAYMENT_USE", SqlDbType.NVarChar).Value = PAYMENT_USE;
					if(PAYMENT_METHOD.ToString() == "10")
                    {
						if (PAYMENT_USE.ToString() != "00")
                        {
							//多元支付待確認
							STATUS = "04";
                        }
					}
					Sql_cmd.Parameters.Add("@STATUS", SqlDbType.NVarChar).Value = STATUS;
					Sql_cmd.Parameters.Add("@DELIVERY_GROUP_ID", SqlDbType.NVarChar).Value = DELIVERY_GROUP_ID;
                    //Sql_cmd.Parameters.Add("@TNAMT", SqlDbType.NVarChar).Value = Convert.ToInt32(TNAMT);
                    //Sql_cmd.Parameters.Add("@FREIGHT", SqlDbType.NVarChar).Value = FREIGHT;
                    //Sql_cmd.Parameters.Add("@TAMT", SqlDbType.NVarChar).Value = Convert.ToInt32(TAMT);

                    // ---請修改為 (支援小數)---
                    Sql_cmd.Parameters.Add("@TNAMT", SqlDbType.Decimal).Value = TNAMT; // 拿掉 Convert.ToInt32，型別改 Decimal
                    Sql_cmd.Parameters.Add("@FREIGHT", SqlDbType.Decimal).Value = FREIGHT; // 改 Decimal 
                    Sql_cmd.Parameters.Add("@TAMT", SqlDbType.Decimal).Value = TAMT;   // 拿掉 Convert.ToInt32，型別改 Decimal
                    Sql_cmd.Parameters.Add("@ORDER_DATE", SqlDbType.NVarChar).Value = ORDER_DATE;
					Sql_cmd.Parameters.Add("@CRT_NO", SqlDbType.NVarChar).Value = UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO;
					Sql_cmd.Parameters.Add("@BTY_CUSTOMER_ID", SqlDbType.NVarChar).Value = BTY_CUSTOMER_ID;
					Sql_cmd.Parameters.Add("@BTY_CONSIGNEE_ID", SqlDbType.NVarChar).Value = BTY_CONSIGNEE_ID;


					int pkid = (Int32)Sql_cmd.ExecuteScalar();
					string IS_SPEC = "0";
					string ORDERDETAIL = l_oldRow["ORDER_DETAIL"].ToString();
					List<PRODUCT_LIST> order_detail = JsonConvert.DeserializeObject<List<PRODUCT_LIST>>(ORDERDETAIL);
					foreach (var item in order_detail)
					{
						if (item.IS_SPEC == "1" || item.IS_SPEC == "Y")
						{
							IS_SPEC = "1";
						}


						string _strSql = @"insert into GM_PUR_ORDER_DETAIL (ORDER_ID, PRODUCT_ID, QTY, PRICE, NAMT, TAX, AMT, CRT_DATE, CRT_NO)values
(@ORDER_ID, @PRODUCT_ID, @QTY, @PRICE, @NAMT, @TAX, @AMT,  GETDATE(), @CRT_NO)";

						l_ht.Clear();
						l_ht.Add("@ORDER_ID", new StructureSQLParameter(pkid, SqlDbType.Int));
						l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(item.PRODUCT_ID, SqlDbType.Int));
						l_ht.Add("@QTY", new StructureSQLParameter(item.QTY, SqlDbType.Decimal));
						//l_ht.Add("@PRICE", new StructureSQLParameter(item.PRICE, SqlDbType.Int));
						l_ht.Add("@NAMT", new StructureSQLParameter(null, SqlDbType.Int));
						l_ht.Add("@TAX", new StructureSQLParameter(null, SqlDbType.Int));
						//l_ht.Add("@AMT", new StructureSQLParameter(Convert.ToInt32(item.PRICE * item.QTY), SqlDbType.Int));

						l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));


                        // 修改後 (小數) --------------
                        l_ht.Add("@PRICE", new StructureSQLParameter(item.PRICE, SqlDbType.Decimal)); // 改成 Decimal
                        l_ht.Add("@AMT", new StructureSQLParameter(item.PRICE * item.QTY, SqlDbType.Decimal)); // 改成 Decimal 且拿掉 Convert.ToInt32
                        l_dbc.DbExecuteNonQuery(_strSql, l_ht, conn, trans);
						#region 庫存處理
						string _updqtySql = @"UPDATE GM_SAL_PRODUCT_GROUP_DETAIL
											SET QUANTITY = QUANTITY-CONVERT(decimal,@QTY)
											WHERE 1=1
											and PRODUCT_GROUP_ID = @PRODUCT_GROUP_ID
											and PRODUCT_ID = @PRODUCT_ID";

						l_ht.Clear();
						l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(item.PRODUCT_ID, SqlDbType.NVarChar));
						l_ht.Add("@PRODUCT_GROUP_ID", new StructureSQLParameter(item.PRODUCT_GROUP_ID, SqlDbType.NVarChar));

						l_ht.Add("@QTY", new StructureSQLParameter(item.QTY, SqlDbType.Decimal));

						l_dbc.DbExecuteNonQuery(_updqtySql, l_ht, conn, trans);

						//string _updProduct_qtySql = @"UPDATE GM_SAL_PRODUCT
						//					SET QUANTITY = QUANTITY-CONVERT(decimal,@QTY)
						//					WHERE 1=1
						//					and PRODUCT_ID = @PRODUCT_ID";

						//l_ht.Clear();
						//l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(item.PRODUCT_ID, SqlDbType.NVarChar));
						//l_ht.Add("@QTY", new StructureSQLParameter(item.QTY, SqlDbType.Decimal));

						//l_dbc.DbExecuteNonQuery(_updProduct_qtySql, l_ht, conn, trans);
						#endregion
					}

					#region 回寫折價卷
					if(FREE_ID.ToString() != "0")
                    {
						string sql = @"UPDATE GM_SAL_COUPON_D SET ORDER_HEAD_ID = @ORDER_ID WHERE COUPON_D_ID = @COUPON_D_ID";
						l_ht.Clear();
						l_ht.Add("@ORDER_ID", new StructureSQLParameter(pkid, SqlDbType.Int));
						l_ht.Add("@COUPON_D_ID", new StructureSQLParameter(FREE_ID, SqlDbType.NVarChar));
                        l_dbc.DbExecuteNonQuery(sql, l_ht, conn, trans);
                    }
					if(COUPON_D_ID.ToString() != "0")
                    {
						string sql = @"UPDATE GM_SAL_COUPON_D SET ORDER_HEAD_ID = @ORDER_ID WHERE COUPON_D_ID = @COUPON_D_ID";
						l_ht.Clear();
						l_ht.Add("@ORDER_ID", new StructureSQLParameter(pkid, SqlDbType.Int));
						l_ht.Add("@COUPON_D_ID", new StructureSQLParameter(COUPON_D_ID, SqlDbType.NVarChar));
                        l_dbc.DbExecuteNonQuery(sql, l_ht, conn, trans);
                    }
					
                    #endregion


                    trans.Commit();
					trans.Dispose();
					if(PAYMENT_METHOD.ToString() == "10")
                    {
						if(PAYMENT_USE.ToString() != "00")
                        {
							dictResult.Add("Result", "true");
							dictResult.Add("Order_id", pkid.ToString());
							return new OkObjectResult(dictResult);
						}
                    }

					#region linenotify處理
					try
					{
						string SHOP_NAME = "";

						String l_SQL_D1 = @"SELECT A.SHOP_ID,A.SHOP_NO,(ISNULL(A.SHOP_BNAME,A.SHOP_NAME) )SHOP_NAME,A.FARTHER_ID
											,ISNULL((select top 1 PASS_NO from SYSPASMI B where A.SHOP_ID = B.SHOP_ID),'')PASS_NO
											FROM GM_PUR_SHOP A
											WHERE 1=1
											AND A.SHOP_ID = @SHOP_ID";

						l_ht.Clear();
						l_ht.Add("@SHOP_ID", new StructureSQLParameter(SHOP_ID, SqlDbType.NVarChar));

						DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

						if (dt1.Rows.Count > 0)
						{
							DataRow pRow = dt1.Rows[0];
							SHOP_NAME = pRow["SHOP_NAME"].ToString();

							if (IS_SPEC == "1")
							{
								var news_msg = Utility.InsNews("訂單編號:" + ORDER_NO + "訂購特殊商品", "訂購店家:" + SHOP_NAME +
			" \n訂單狀態:下單成功" +
			" \n訂單進度:待處理" +
			" \n訂單編號:" + ORDER_NO +
			" \n訂單日:" + ORDER_DATE +
			" \n預計出貨日:" + SHIP_DATE +
			" \n收到一筆" + SHOP_NAME + "訂購商品的訂單。" +
			" \n備註:" + MEMO);
							}
                            else
                            {
								var news_msg = Utility.InsNews("訂單編號:" + ORDER_NO , "訂購店家:" + SHOP_NAME +
						" \n訂單狀態:下單成功" +
			" \n訂單進度:待處理" +
			" \n訂單編號:" + ORDER_NO +
			" \n訂單日:" + ORDER_DATE +
			" \n預計出貨日:" + SHIP_DATE +
			" \n收到一筆" + SHOP_NAME + "訂購商品的訂單。"+
			" \n備註:" + MEMO);
							}

							string PUSH_MSG_V = "訂購店家:" + SHOP_NAME +
								" \n訂單狀態:下單成功" +
						" \n訂單進度:待處理" +
					" \n訂單編號:" + ORDER_NO +
					" \n訂單日:" + ORDER_DATE +
					" \n預計出貨日:" + SHIP_DATE +
					" \n收到一筆" + SHOP_NAME + "訂購商品的訂單。";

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

							for (var i = 0; i < dt1.Rows.Count; i++)
							{
								//var line_msg = LineNotifyHelper.SendMessageAsync(dt1.Rows[i]["PASS_NO"].ToString(), PUSH_MSG_V);

							}
						}


					}
					catch (Exception e)
					{
					}
					#endregion

					dictResult.Add("Result", "true");
					dictResult.Add("Order_id", pkid.ToString());
				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
					trans.Rollback();
					trans.Dispose();
				}
			}

            if (l_name == "ORDER_CHK".ToUpper())
            {
                string ORDERDETAIL = l_oldRow["ORDER_DETAIL"].ToString();
                List<PRODUCT_LIST> order_detail = JsonConvert.DeserializeObject<List<PRODUCT_LIST>>(ORDERDETAIL);
                foreach (var item in order_detail)
                {
                    #region 判段庫存量是否充足
                    string CHECK_QTY = @"SELECT D.PRODUCT_NAME,M.QUANTITY FROM GM_SAL_PRODUCT_GROUP_DETAIL M
											LEFT JOIN GM_SAL_PRODUCT D ON  M.PRODUCT_ID=D.PRODUCT_ID
											WHERE 1=1
											and M.PRODUCT_GROUP_ID = @PRODUCT_GROUP_ID
											and M.PRODUCT_ID = @PRODUCT_ID ";
                    l_ht.Clear();
                    l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(item.PRODUCT_ID, SqlDbType.NVarChar));
                    l_ht.Add("@PRODUCT_GROUP_ID", new StructureSQLParameter(item.PRODUCT_GROUP_ID, SqlDbType.NVarChar));

                    l_ht.Add("@QTY", new StructureSQLParameter(item.QTY, SqlDbType.Decimal));

                    DataTable dt_1 = l_dbc.FillDataTable(CHECK_QTY, l_ht);
                    if (dt_1.Rows.Count > 0 && (Convert.ToInt32(Convert.ToDecimal(dt_1.Rows[0]["QUANTITY"].ToString())) - Convert.ToInt32(item.QTY)) < 0)

                    {
                        item.QTY = 0;
                        dictResult.Add("editr", order_detail);
                        dictResult.Add("ResultQ", "FAL_QTY");
                        //dictResult.Add("Result", "FAL_QTY");
                        dictResult.Add("Msg", "晚了一步！該商品庫存不足：" + dt_1.Rows[0]["PRODUCT_NAME"].ToString() + "剩餘" + (Convert.ToInt32(Convert.ToDecimal(dt_1.Rows[0]["QUANTITY"].ToString()))).ToString() + "個，請重新選擇數量!");

                        return new OkObjectResult(dictResult);
                    }
                    #endregion
                }
            }

            if (l_name == "InsMULITORDER".ToUpper())
			{
				SqlConnection conn = new SqlConnection();
				conn.ConnectionString = l_dbc.ConnStr;
				SqlCommand Sql_cmd = conn.CreateCommand();

				String l_SQL_D1 = @"SELECT A.*
FROM GM_PUR_SHOP A
JOIN SYSPASMI C1 ON A.SHOP_ID = C1.SHOP_ID OR A.FARTHER_ID = C1.SHOP_ID
LEFT JOIN SYSCOMMI S1 ON S1.COMM_NO = 'PAYMENT_METHOD' AND S1.CODE_NO = A.PAYMENT_METHOD
LEFT JOIN GM_BAS_DELIVERY_GROUP D ON D.DELIVERY_GROUP_ID = A.DELIVERY_TYPE_ID
WHERE 1=1 AND ISNULL(A.STATUS,'1') <> '0'
AND C1.pass_no = @PASS_NO
order by FARTHER_ID ASC";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				conn.Open();
				SqlTransaction trans;
				trans = conn.BeginTransaction();
				Sql_cmd.Connection = conn;
				Sql_cmd.Transaction = trans;


				try
				{
					string IS_SPEC = "0";
					string ORDERDETAIL = l_oldRow["ORDER_DETAIL"].ToString();
					List<SHOP_LIST> order_detail = JsonConvert.DeserializeObject<List<SHOP_LIST>>(ORDERDETAIL);
                    string PAYMENTUSEID = l_oldRow["PAYMENTUSEID"].ToString();

                    //              int tnamt = 0;
                    //              int tamt = 0;
                    //              foreach(var money in order_detail)
                    //              {
                    //tnamt += Convert.ToInt32(money.TNAMT);
                    //tamt += Convert.ToInt32(money.TAMT);
                    //              }
                    //int count = 0;
                    foreach (var item in order_detail)
					{
						var ORDER_NO = SeqNumService.getSeqNum("SP_SYS_SEQ", "ksi", "ORDER", "GM_PUR_ORDER_HEAD", "ORDER_NO").FirstOrDefault().Value;
						var SHOP_ID = item.SHOP_ID;

						if (dt1.Rows.Count > 0)
						{
							DataRow[] rows = dt1.Select("SHOP_ID = '" + SHOP_ID + "'");
							if (rows.Length > 0)
							{
								var SHIP_DATE = item.SHIP_DATE;

								var BUYER_COPR_NO = rows[0]["SHOP_CORP_NO"] == null ? "" : rows[0]["SHOP_CORP_NO"].ToString();
								var BUYER_NAME = rows[0]["SHOP_BUYER_NA"] == null ? "" : rows[0]["SHOP_BUYER_NA"].ToString();
								var RECEIV_NAME = rows[0]["SHOP_CONTACT"];
								var RECEIV_TEL = rows[0]["SHOP_CONTACT_TEL"];
								//var SHIP_ID = rows[0]["SHIP_ID"];
								var RECEIV_CITY = rows[0]["SHIP_CITY"]; //配送
								var RECEIV_COUNTRY = rows[0]["SHIP_COUNTRY"];//配送
								var RECEIV_ADDR = rows[0]["SHIP_ADDR"];//配送
								var PAYMENT_METHOD = rows[0]["PAYMENT_METHOD"];
								var DELIVERY_GROUP_ID = rows[0]["DELIVERY_TYPE_ID"];
								var MEMO = rows[0]["MEMO"];
								var TNAMT = item.TNAMT;
								var FREIGHT = item.FREIGHT;
								var TAMT = item.TAMT;
								var BTY_CUSTOMER_ID = rows[0]["BTY_CUSTOMER_ID"] == null ? "" : rows[0]["BTY_CUSTOMER_ID"].ToString();
								var BTY_CONSIGNEE_ID = rows[0]["BTY_CONSIGNEE_ID"] == null ? "" : rows[0]["BTY_CONSIGNEE_ID"].ToString();

								var ORDER_DATE = DateTime.Now.ToString("yyyy/MM/dd");

								String _SQL = @"INSERT INTO GM_PUR_ORDER_HEAD
								(ORDER_NO,ORDER_DATE,SHOP_ID,BUYER_COPR_NO,BUYER_NAME,RECEIV_NAME,RECEIV_TEL
								,RECEIV_CITY,RECEIV_COUNTRY,RECEIV_ADDR,SHIP_DATE
								,TNAMT,TAMT,FREIGHT,MEMO,DELIVERY_GROUP_ID,PAYMENT_METHOD,PAYMENT_USE,STATUS,BTY_CUSTOMER_ID,BTY_CONSIGNEE_ID
								,CRT_DATE,CRT_NO)
								VALUES
								(@ORDER_NO,@ORDER_DATE,@SHOP_ID,@BUYER_COPR_NO,@BUYER_NAME,@RECEIV_NAME,@RECEIV_TEL
								,@RECEIV_CITY,@RECEIV_COUNTRY,@RECEIV_ADDR,@SHIP_DATE
								,@TNAMT,@TAMT,@FREIGHT
								,@MEMO,@DELIVERY_GROUP_ID,@PAYMENT_METHOD,@PAYMENT_USE,'00',@BTY_CUSTOMER_ID,@BTY_CONSIGNEE_ID,GETDATE(),@CRT_NO)
								SELECT CONVERT(INT, SCOPE_IDENTITY());";

								Sql_cmd.CommandText = _SQL;
								Sql_cmd.Parameters.Clear();
								Sql_cmd.Parameters.Add("@ORDER_NO", SqlDbType.NVarChar).Value = ORDER_NO;
								Sql_cmd.Parameters.Add("@SHOP_ID", SqlDbType.NVarChar).Value = SHOP_ID;
								Sql_cmd.Parameters.Add("@SHIP_DATE", SqlDbType.NVarChar).Value = SHIP_DATE;
								Sql_cmd.Parameters.Add("@BUYER_COPR_NO", SqlDbType.NVarChar).Value = BUYER_COPR_NO;
								Sql_cmd.Parameters.Add("@BUYER_NAME", SqlDbType.NVarChar).Value = BUYER_NAME;
								Sql_cmd.Parameters.Add("@RECEIV_NAME", SqlDbType.NVarChar).Value = RECEIV_NAME;
								Sql_cmd.Parameters.Add("@RECEIV_TEL", SqlDbType.NVarChar).Value = RECEIV_TEL;
								Sql_cmd.Parameters.Add("@RECEIV_CITY", SqlDbType.NVarChar).Value = RECEIV_CITY;
								Sql_cmd.Parameters.Add("@RECEIV_COUNTRY", SqlDbType.NVarChar).Value = RECEIV_COUNTRY;
								Sql_cmd.Parameters.Add("@RECEIV_ADDR", SqlDbType.NVarChar).Value = RECEIV_ADDR;
								Sql_cmd.Parameters.Add("@MEMO", SqlDbType.NVarChar).Value = MEMO;
								Sql_cmd.Parameters.Add("@PAYMENT_METHOD", SqlDbType.NVarChar).Value = PAYMENT_METHOD;
								Sql_cmd.Parameters.Add("@PAYMENT_USE", SqlDbType.NVarChar).Value = PAYMENTUSEID;
								Sql_cmd.Parameters.Add("@DELIVERY_GROUP_ID", SqlDbType.NVarChar).Value = DELIVERY_GROUP_ID;
                                //Sql_cmd.Parameters.Add("@TNAMT", SqlDbType.NVarChar).Value = TNAMT;
                                //Sql_cmd.Parameters.Add("@FREIGHT", SqlDbType.NVarChar).Value = FREIGHT;
                                //Sql_cmd.Parameters.Add("@TAMT", SqlDbType.NVarChar).Value = TAMT;

                                // ---請修改為---
                                Sql_cmd.Parameters.Add("@TNAMT", SqlDbType.Decimal).Value = TNAMT; // 改成 Decimal
                                Sql_cmd.Parameters.Add("@FREIGHT", SqlDbType.Decimal).Value = FREIGHT; // 改成 Decimal
                                Sql_cmd.Parameters.Add("@TAMT", SqlDbType.Decimal).Value = TAMT; // 改成 Decimal
                                Sql_cmd.Parameters.Add("@ORDER_DATE", SqlDbType.NVarChar).Value = ORDER_DATE;
								Sql_cmd.Parameters.Add("@CRT_NO", SqlDbType.NVarChar).Value = UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO;
								Sql_cmd.Parameters.Add("@BTY_CUSTOMER_ID", SqlDbType.NVarChar).Value = BTY_CUSTOMER_ID;
								Sql_cmd.Parameters.Add("@BTY_CONSIGNEE_ID", SqlDbType.NVarChar).Value = BTY_CONSIGNEE_ID;

								int pkid = (Int32)Sql_cmd.ExecuteScalar();

								foreach (var item2 in item.PRODUCT_LIST)
								{
									if (item2.IS_SPEC == "1" || item2.IS_SPEC == "Y")
									{
										IS_SPEC = "1";
									}


									string _strSql = @"insert into GM_PUR_ORDER_DETAIL (ORDER_ID, PRODUCT_ID, QTY, PRICE, NAMT, TAX, AMT, CRT_DATE, CRT_NO)values
(@ORDER_ID, @PRODUCT_ID, @QTY, @PRICE, @NAMT, @TAX, @AMT,  GETDATE(), @CRT_NO)";

									l_ht.Clear();
									l_ht.Add("@ORDER_ID", new StructureSQLParameter(pkid, SqlDbType.Int));
									l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(item2.PRODUCT_ID, SqlDbType.Int));
									l_ht.Add("@QTY", new StructureSQLParameter(item2.QTY, SqlDbType.Decimal));
									//l_ht.Add("@PRICE", new StructureSQLParameter(item2.PRICE, SqlDbType.Int));
									l_ht.Add("@NAMT", new StructureSQLParameter(null, SqlDbType.Int));
									l_ht.Add("@TAX", new StructureSQLParameter(null, SqlDbType.Int));
									//l_ht.Add("@AMT", new StructureSQLParameter((item2.PRICE * item2.QTY), SqlDbType.Int));

									l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

                                    // 修改後 (小數) --------------
                                    l_ht.Add("@PRICE", new StructureSQLParameter(item2.PRICE, SqlDbType.Decimal)); // 改成 Decimal
                                    l_ht.Add("@AMT", new StructureSQLParameter((item2.PRICE * item2.QTY), SqlDbType.Decimal)); // 改成 Decimal

                                    l_dbc.DbExecuteNonQuery(_strSql, l_ht, conn, trans);
									#region 庫存處理
									string _updqtySql = @"UPDATE GM_SAL_PRODUCT_GROUP_DETAIL
											SET QUANTITY = QUANTITY-CONVERT(decimal,@QTY)
											WHERE 1=1
											and PRODUCT_GROUP_ID = @PRODUCT_GROUP_ID
											and PRODUCT_ID = @PRODUCT_ID";

									l_ht.Clear();
									l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(item2.PRODUCT_ID, SqlDbType.NVarChar));
									l_ht.Add("@PRODUCT_GROUP_ID", new StructureSQLParameter(item2.PRODUCT_GROUP_ID, SqlDbType.NVarChar));

									l_ht.Add("@QTY", new StructureSQLParameter(item2.QTY, SqlDbType.Decimal));

									l_dbc.DbExecuteNonQuery(_updqtySql, l_ht, conn, trans);

									#endregion
								}
							}
						}
						//count++;
					}

					trans.Commit();
					trans.Dispose();
					dictResult.Add("Result", "true");
				}
				catch (Exception e)
				{

                    string _strSql = @"INSERT INTO GM_ORDER_LOG
(DATE,PROGRAM,MESSAGE,USER_ID)
VALUES
(GETDATE(),@PROGRAM,@MESSAGE,@USER_ID)";

                    l_ht.Clear();
                    l_ht.Add("@PROGRAM", new StructureSQLParameter("錯誤訊息", SqlDbType.NVarChar));
                    l_ht.Add("@MESSAGE", new StructureSQLParameter(e.Message + "--" + e.InnerException + "--" + e.StackTrace, SqlDbType.NVarChar));

                    l_ht.Add("@USER_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

                    l_dbc.DbExecuteNonQuery(_strSql, l_ht);
                    dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
					trans.Rollback();
					trans.Dispose();
				}

			}

			if (l_name == "GetProductType".ToUpper())
            {
				//明細SQL
				String l_SQL_D1 = @"  SELECT A.PRODUCT_TYPE_ID , A.PRODUCT_TYPE_NAME 
 FROM GM_SAL_PRODUCT_TYPE A
 JOIN GM_SAL_PRODUCT B ON A.PRODUCT_TYPE_ID = B.PRODUCT_TYPE
 JOIN GM_SAL_PRODUCT_GROUP_DETAIL C ON C.PRODUCT_ID = B.PRODUCT_ID
 JOIN GM_SAL_PRODUCT_GROUP_DETAIL C1 ON C.PRODUCT_GROUP_ID = C1.PRODUCT_GROUP_ID
 JOIN GM_PUR_SHOP C2 ON C1.PRODUCT_GROUP_ID = C2.PRODUCT_GROUP_ID
 WHERE A.TYPE_ID =1
 AND A.STATUS =1
 AND C2.SHOP_ID = @SHOP_ID
 GROUP BY A.PRODUCT_TYPE_ID , A.PRODUCT_TYPE_NAME, A.SORT
 ORDER BY A.SORT ";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);
				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if(l_name == "GetSHIP".ToUpper())
            {
				String l_SQL_D1 = @"SELECT CONSIGNEE_ID as [KEY], CONSIGNEE_NAME + '(' + SHIP_CITY + SHIP_COUNTRY + SHIP_ADDR + ')' as [DESC] 
,BTY_CUSTOMER_ID,BTY_CONSIGNEE_ID
FROM GM_PUR_SHOP_CONSIGNEE WHERE SHOP_ID = @SHOP_ID   ORDER BY CONSIGNEE_ID";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "OrderLog".ToUpper())
			{
				try
				{
					string _strSql = @"INSERT INTO GM_ORDER_LOG
(DATE,PROGRAM,MESSAGE,USER_ID)
VALUES
(GETDATE(),@PROGRAM,@MESSAGE,@USER_ID)";

					l_ht.Clear();
					l_ht.Add("@PROGRAM", new StructureSQLParameter(l_oldRow["PROGRAM"], SqlDbType.NVarChar));
					l_ht.Add("@MESSAGE", new StructureSQLParameter(l_oldRow["MESSAGE"], SqlDbType.NVarChar));

					l_ht.Add("@USER_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(_strSql, l_ht);
				}
				catch (Exception ex)
				{
				}

			}

			#region 取得貨到付款方式
			if (l_name == "GetPayComm".ToUpper())
            {
				Dictionary<string, object> l_dic = new Dictionary<string, object>();
				string sql = @"SELECT CODE_NO, CODE_TXT FROM SYSCOMMI WHERE COMM_NO = 'PAYMENT_USE' ORDER BY PARA_NUM1  ";

				l_ht.Clear();
				var result = l_dbc.FillDataTable(sql, l_ht);

				l_dic.Add("Result", "true");
				l_dic.Add("dt1", result);
				return new OkObjectResult(JsonConvert.SerializeObject(l_dic));
			}
			#endregion

			#region 取得折價卷
			if (l_name == "GetCoupon".ToUpper())
			{
				Dictionary<string, object> l_dic = new Dictionary<string, object>();
				string sql = @" SELECT M.*, M1.COUPON_NAME, CONVERT(nvarchar,M.COUPON_EDATE,111) AS COUPON_EDATE2,S1.CODE_TXT AS COUPON_KIND_NM, S2.CODE_TXT AS COUPON_TYPE_NM FROM GM_SAL_COUPON_D M
								LEFT JOIN SYSCOMMI S1 ON S1.COMM_NO = 'COUPON_KIND' AND S1.CODE_NO = M.COUPON_KIND
								LEFT JOIN SYSCOMMI S2 ON S2.COMM_NO = 'COUPON_TYPE' AND S2.CODE_NO = M.COUPON_TYPE
								LEFT JOIN GM_SAL_COUPON M1 ON M.COUPON_ID = M1.COUPON_ID
								WHERE M.SHOP_ID = @SHOP_ID AND M.STATUS != '90' AND M.ORDER_HEAD_ID IS NULL AND M.COUPON_BDATE < GETDATE() AND M.COUPON_EDATE > GETDATE() 
								ORDER BY COUPON_EDATE2 ASC";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));
				var result = l_dbc.FillDataTable(sql, l_ht);

				l_dic.Add("Result", "true");
				l_dic.Add("dt1", result);
				return new OkObjectResult(JsonConvert.SerializeObject(l_dic));
			}
            #endregion

            #region 判斷店家是否為多元支付，是的話給予多元支付選項
			if(l_name == "selectPaymentUse".ToUpper())
            {
				Dictionary<string, object> l_dic = new Dictionary<string, object>();
				string sql = @"	  SELECT SHOP.PAYMENT_METHOD FROM GM_PUR_SHOP SHOP
								  JOIN SYSPASMI S ON S.SHOP_ID = SHOP.SHOP_ID
								  WHERE S.pass_no = @PASS_NO ";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

				var PAYMENT_METHOD = l_dbc.DbExecuteScalar_Str(sql, l_ht);

				l_dic.Add("Result", "true");
				l_dic.Add("PAYMENT_METHOD", PAYMENT_METHOD);
				return new OkObjectResult(JsonConvert.SerializeObject(l_dic));
			}
            #endregion
            return new OkObjectResult(dictResult);
		}

		public class SHOP_LIST
		{
			public string SHOP_ID { get; set; }
			public string SHIP_DATE { get; set; }
            // --- 改為 decimal? ---
            public decimal? TNAMT { get; set; }  // 原本是 int?
            public decimal? FREIGHT { get; set; } // 原本是 int?
            public decimal? TAMT { get; set; }    // 原本是 int?

            public List<PRODUCT_LIST> PRODUCT_LIST { get; set; }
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
			public string PRODUCT_GROUP_ID { get; set; }
			public string IS_SPEC { get; set; }
		}
	}

	#region apiPaymentController 付款完成狀態
	public class apiPaymentController : ControllerBase
	{
		MyLogger myUserlogger = new MyLogger(LoggerType.USER, "apiPaymentController");

		[HttpPost]
		public IActionResult QuOther([FromBody]DeltaQuOther dqo)
		{
			DBController dbc = new DBController();
			Hashtable ht = new Hashtable();


			Dictionary<string, object> dict = dqo.oldRow;
			Dictionary<string, object> dictResult = dqo.oldRow;

			if (dqo.name == "Payment")
			{
				string OrderID = dict["ORDER_ID"].ToString();
				var param = HttpContext.Request.QueryString;

				ProductModel Model = new ProductModel();
				string result = Model.updPayStatus(OrderID, "02", "");
				dictResult.Add("Result", result);
			}

			return new OkObjectResult(dictResult);
		}
	}
	#endregion
}
