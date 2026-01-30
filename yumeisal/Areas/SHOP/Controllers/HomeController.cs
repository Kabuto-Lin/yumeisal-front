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
	public class HomeController : Controller
	{
		MyLogger myUserlogger = new MyLogger(LoggerType.USER, "HomeController");
		DBController db = new DBController();
		Hashtable l_ht = new Hashtable();
		public IActionResult Index()
		{
			if (HttpContext.Session.GetObject<UserInfo_fronted>("FRONTED_USERINFO") == null)
				return Redirect("/Home/Index");

			var _SQL_audit = @"select top 1 a.SHOP_AUDIT
from GM_PUR_SHOP a
where 1=1
and a.SHOP_ID = @SHOP_ID";

			l_ht.Clear();
			l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
			var audit = db.DbExecuteScalar_Str(_SQL_audit, l_ht);

			if (audit.ToString() != "90")
			{
				return RedirectToAction("applyFinish", "Register", new { Area = "HOMEWEB" });
			}

			//首頁
			ViewBag.PASS_NO = UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA;


			return View();
		}

		public string getAudit()
		{
			var audit = @"select top 1 a.SHOP_AUDIT
from GM_PUR_SHOP a
where 1=1
and a.SHOP_ID = @SHOP_ID";

			l_ht.Clear();
			l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));

			return "90";
		}

		public ActionResult Logout()
		{
			//TODO: 改用ILogger
			myUserlogger.userId = UserInfo_fronted.PassNo(HttpContext.Session);
			myUserlogger.WriteLog(LogType.Info, "[Logout]");

			HttpContext.Session.Clear();
			//不要 reuse the session ID
			// To guarantee that a new session ID is used
			Response.Cookies.Delete("ASP.NET_SessionId");
			return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
		}
		public ActionResult NoiceList()
		{
			return View();
		}
		public ActionResult QA()
		{
			return View();
		}
		public ActionResult OperationProcess()
		{
			return View();
		}
		public ActionResult Operation()
		{
			string sql = @" SELECT CODE_NO, CODE_TXT, PARA_NUM2 AS NUM FROM SYSCOMMI WHERE COMM_NO = 'OPERATION_PROCESS' ";
			l_ht.Clear();
			var operation = db.FillDataTable(sql, l_ht);
			ViewBag.OPERATION = JsonConvert.SerializeObject(operation);
			return View();
		}

	}

	public class apiShopHomeController : ControllerBase
	{

		public class ORDER_REPLY_DATA
		{
			public int ORDER_REPLY_ID { get; set; }
		}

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

			if (l_name == "UpdOrder".ToUpper())
			{
				try
				{
					string DueTime_Sql = @"SELECT CODE_TXT AS DUE_TIME FROM SYSCOMMI WHERE COMM_NO = 'ORDER_DUE' AND CODE_NO = '00' ";
					l_ht.Clear();
					var DueTime = l_dbc.DbExecuteScalar_Str(DueTime_Sql, l_ht);

					string l_SQL_D1 = @"SELECT A.ORDER_ID,A.SHOP_ID
,A.ORDER_NO,ISNULL(B.FREIGHT,A.FREIGHT)FREIGHT,ISNULL(B.TAMT,A.TAMT)TAMT,ISNULL(B.TNAMT,A.TNAMT)TNAMT
FROM GM_PUR_ORDER_HEAD A
JOIN GM_SAL_SHIP_HEAD B ON A.ORDER_ID = B.ORDER_ID
where 1=1
and A.SHOP_ID = @SHOP_ID
and A.STATUS in ('20')
and (DATEDIFF(DAY, A.ORDER_DATE, GETDATE())> @DUE_TIME)";

					l_ht.Clear();
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
					l_ht.Add("@DUE_TIME", new StructureSQLParameter(DueTime, SqlDbType.NVarChar));
					DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


					if(dt1.Rows.Count > 0)
					{
						for(var i = 0; i < dt1.Rows.Count; i++)
						{
							string _sql = @"
                    UPDATE  GM_PUR_ORDER_HEAD SET STATUS = '90' , UPD_DATE = GETDATE() ,UPD_NO = @NAME 
                    WHERE ORDER_ID = @ORDER_ID";

							l_ht.Clear();
							l_ht.Add("@ORDER_ID", new StructureSQLParameter(dt1.Rows[i]["ORDER_ID"].ToString(), SqlDbType.NVarChar));
							l_ht.Add("@NAME", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
							int result = l_dbc.DbExecuteNonQuery(_sql, l_ht);
							#region 註解
							/*
							string reply_sql = @"
                        insert into GM_SAL_ORDER_REPLY
                        (ORDER_ID,REPLY_DATE,SHOP_ID,TNAMT,TAMT,FREIGHT,STATUS,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
                        OUTPUT INSERTED.ORDER_REPLY_ID  
                        VALUES (@ORDER_ID,GETDATE(),@SHOP_ID,@TNAMT,@TAMT,@FREIGHT,30,@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)";

							l_ht.Clear();
							l_ht.Add("@ORDER_ID", new StructureSQLParameter(dt1.Rows[i]["ORDER_ID"].ToString(), SqlDbType.NVarChar));
							l_ht.Add("@SHOP_ID", new StructureSQLParameter(dt1.Rows[i]["SHOP_ID"].ToString(), SqlDbType.Int));
							l_ht.Add("@TNAMT", new StructureSQLParameter(dt1.Rows[i]["TNAMT"].ToString(), SqlDbType.Int));
							l_ht.Add("@TAMT", new StructureSQLParameter(dt1.Rows[i]["TAMT"].ToString(), SqlDbType.Int));
							l_ht.Add("@FREIGHT", new StructureSQLParameter(dt1.Rows[i]["FREIGHT"].ToString(), SqlDbType.Int));
							l_ht.Add("@UPD_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
							l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
							l_ht.Add("@CRT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
							l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
							var reply_result = l_dbc.FillToList<ORDER_REPLY_DATA>(reply_sql, l_ht);

							string reply_d_dql = @"SELECT A.ORDER_ID,A.PRODUCT_ID,ISNULL(ISNULL(B1.QTY_NEW,B1.QTY),ISNULL(A.QTY_NEW,A.QTY))QTY
,ISNULL(B1.PRICE,A.PRICE)PRICE,ISNULL(B1.AMT,A.AMT)AMT
FROM GM_PUR_ORDER_DETAIL A
JOIN GM_SAL_SHIP_HEAD B ON A.ORDER_ID = B.ORDER_ID
JOIN GM_SAL_SHIP_DETAIL B1 ON B.SHIP_ID = B1.SHIP_ID AND B1.PRODUCT_ID = A.PRODUCT_ID
WHERE 1=1
AND A.ORDER_ID = @ORDER_ID";

							l_ht.Clear();
							l_ht.Add("@ORDER_ID", new StructureSQLParameter(dt1.Rows[i]["ORDER_ID"].ToString(), SqlDbType.NVarChar));

							DataTable dt2 = l_dbc.FillDataTable(reply_d_dql, l_ht);
							for (var i2 = 0; i2 < dt2.Rows.Count; i2++)
							{
								string reply_detail_sql = @"
                                    INSERT INTO GM_SAL_ORDER_REPLY_DETAIL(ORDER_REPLY_ID,PRODUCT_ID,QTY,PRICE,AMT,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
                                    VALUES (@ORDER_REPLY_ID,@PRODUCT_ID,@QTY,@PRICE,@AMT,@UPD_DATE,@UPD_NO,@CRT_DATE,@CRT_NO)
                                ";
								l_ht.Clear();
								l_ht.Add("@ORDER_REPLY_ID", new StructureSQLParameter(reply_result[0].ORDER_REPLY_ID, SqlDbType.NVarChar));
								l_ht.Add("@PRODUCT_ID", new StructureSQLParameter(dt2.Rows[i2]["PRODUCT_ID"].ToString(), SqlDbType.NVarChar));
								l_ht.Add("@QTY", new StructureSQLParameter(dt2.Rows[i2]["QTY"].ToString(), SqlDbType.NVarChar));
								l_ht.Add("@PRICE", new StructureSQLParameter(dt2.Rows[i2]["PRICE"].ToString(), SqlDbType.NVarChar));
								l_ht.Add("@AMT", new StructureSQLParameter(dt2.Rows[i2]["AMT"].ToString(), SqlDbType.NVarChar));
								l_ht.Add("@UPD_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
								l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
								l_ht.Add("@CRT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
								l_ht.Add("@CRT_NO", new StructureSQLParameter(UserInfo.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
								var reply_detail_result = l_dbc.DbExecuteNonQuery(reply_detail_sql, l_ht);
							}
							}*/
							#endregion
						}


					}
				}
				catch(Exception e)
				{
				}

				dictResult.Add("Result", "true");

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetNews".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT A.NEWS_ID,convert(nvarchar,convert(DATE,A.NEWS_DATE))NEWS_DATE,A.NEWS_KIND,A.NEWS_TITLE
,A.NEWS_CONTENT,A.NEWS_BDATE,A.NEWS_EDATE,A.NEWS_IMG,A.IS_ON
FROM GM_PLA_NEWS A
WHERE 1=1
AND A.IS_ON = '1'
AND NEWS_BDATE<=GETDATE()
AND NEWS_EDATE>=GETDATE()
ORDER BY NEWS_DATE DESC";

				l_ht.Clear();
				//l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_STATUS", new StructureSQLParameter(l_oldRow["Order_Status_Q"], SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_DATE_B", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_B"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_DATE_E", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_E"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetBanner".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT A.BANNER_ID,convert(nvarchar,convert(DATE,A.BANNER_DATE))BANNER_DATE,A.BANNER_NA,A.BANNER_CONTENT
,A.BANNER_BDATE,A.BANNER_EDATE,ISNULL(A.BANNER_IMG,'')BANNER_IMG,A.BANNER_URL
,A.IS_ON
FROM GM_PLA_BANNER A
WHERE 1=1
AND A.IS_ON = '1'
AND A.BANNER_BDATE<=GETDATE()
AND A.BANNER_EDATE>=GETDATE()
ORDER BY BANNER_DATE DESC";

				l_ht.Clear();
				//l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_STATUS", new StructureSQLParameter(l_oldRow["Order_Status_Q"], SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_DATE_B", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_B"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_DATE_E", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_E"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetNoice".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT * FROM(SELECT TOP (100) PERCENT H.ORDER_ID, H.ORDER_NO, CONVERT(VARCHAR,H.ORDER_DATE,111) AS ORDER_DATE, H.RECEIV_NAME, O.REPLY_KIND, O.REPLY_AGREE, H.CHECKED, H.SHOP_ID, H.STATUS, C2.CODE_TXT AS ORDER_STATUS, H.STATUS_DATE
,CASE H.STATUS WHEN '90' THEN '訂單完成'　WHEN '20' THEN '出貨日:' +  CONVERT(VARCHAR,SSH.SHIP_DATE,111)  ELSE ISNULL(MSG.MESSAGE_CONTENT,'') END AS MESSAGE_CONTENT
FROM GM_PUR_ORDER_HEAD H
LEFT JOIN SYSPASMI S ON S.SHOP_ID = H.SHOP_ID
LEFT JOIN SYSCOMMI C2 ON C2.COMM_NO = 'ORDER_STATUS'
--LEFT JOIN GM_SAL_VENDOR V ON V.VENDOR_ID = H.VENDOR_ID
LEFT JOIN GM_SAL_ORDER_REPLY O ON O.ORDER_ID = H.ORDER_ID
LEFT JOIN GM_BAS_MESSAGE MSG ON MSG.ORDER_NO = H.ORDER_NO
LEFT JOIN GM_SAL_SHIP_HEAD SSH ON SSH.ORDER_ID = H.ORDER_ID
WHERE 1=1 
AND S.PASS_NO =　@PASS_NO
AND C2.CODE_NO = H.STATUS
--AND H.STATUS_DATE >= CONVERT(varchar(100), GETDATE(), 111) 
AND( H.STATUS_DATE >= CONVERT(varchar(100), GETDATE(), 111) or ISNULL(H.CHECKED,'0') = '0')
--AND (H.STATUS = '10' OR H.STATUS = '20'  OR H.STATUS = '40' OR H.STATUS = '90' OR H.STATUS = '99')
AND ISNULL(H.CHECKED,'0') != '1'
ORDER BY STATUS_DATE DESC ,CHECKED ASC) A
union
SELECT * FROM (SELECT TOP 20 H.ORDER_ID, H.ORDER_NO, CONVERT(VARCHAR,H.ORDER_DATE,111) AS ORDER_DATE, H.RECEIV_NAME, O.REPLY_KIND, O.REPLY_AGREE, H.CHECKED, H.SHOP_ID, H.STATUS, C2.CODE_TXT AS ORDERSTATUS, H.STATUS_DATE
,CASE H.STATUS WHEN '90' THEN '訂單完成'　WHEN '20' THEN '出貨日:' +  CONVERT(VARCHAR,SSH.SHIP_DATE,111) ELSE ISNULL(MSG.MESSAGE_CONTENT,'') END AS MESSAGE_CONTENT
FROM GM_PUR_ORDER_HEAD H
LEFT JOIN SYSPASMI S ON S.SHOP_ID = H.SHOP_ID
LEFT JOIN SYSCOMMI C2 ON C2.COMM_NO = 'ORDER_STATUS'
--LEFT JOIN GM_SAL_VENDOR V ON V.VENDOR_ID = H.VENDOR_ID
LEFT JOIN GM_SAL_ORDER_REPLY O ON O.ORDER_ID = H.ORDER_ID
LEFT JOIN GM_BAS_MESSAGE MSG ON MSG.ORDER_NO = H.ORDER_NO
LEFT JOIN GM_SAL_SHIP_HEAD SSH ON SSH.ORDER_ID = H.ORDER_ID
WHERE 1=1 
AND S.PASS_NO =　@PASS_NO
AND C2.CODE_NO = H.STATUS
--AND H.STATUS_DATE >= CONVERT(varchar(100), GETDATE(), 111) 
AND( DATEDIFF(WEEK,H.STATUS_DATE,GETDATE()) <= 1 AND ISNULL(H.CHECKED,'0') = '1')
--AND (H.STATUS = '10' OR H.STATUS = '20'  OR H.STATUS = '40' OR H.STATUS = '90' OR H.STATUS = '99')
--AND ISNULL(H.CHECKED,'0') != '1'
ORDER BY STATUS_DATE DESC ,CHECKED ASC) B
ORDER BY CHECKED ASC,STATUS_DATE DESC
";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_STATUS", new StructureSQLParameter(l_oldRow["Order_Status_Q"], SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_DATE_B", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_B"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_DATE_E", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_E"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetNoticeNum".ToUpper())
            {
				string sql = @"SELECT COUNT(M.ORDER_ID) AS RESULT
									FROM GM_PUR_ORDER_HEAD M 
									WHERE ISNULL(M.CHECKED,'0') = '0' AND SHOP_ID = @SHOP_ID";
				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
				var num = l_dbc.DbExecuteScalar_Dec(sql, l_ht);
				dictResult.Add("Result", "true");
				dictResult.Add("dt1", num);
				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			if (l_name == "NoticeRead".ToUpper())
			{
				try
				{
					var shop_id = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID;
					//明細SQL
					String l_SQL_D1 = @"update GM_PUR_ORDER_HEAD
set CHECKED = '1'
where 1=1
and SHOP_ID = @SHOP_ID";

					l_ht.Clear();
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
					//l_ht.Add("@ORDER_STATUS", new StructureSQLParameter(l_oldRow["Order_Status_Q"], SqlDbType.NVarChar));
					//l_ht.Add("@ORDER_DATE_B", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_B"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));
					//l_ht.Add("@ORDER_DATE_E", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_E"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(l_SQL_D1, l_ht);

					dictResult.Add("Result", "true");
				}
				catch (Exception ex)
				{
					dictResult.Add("Result", "false");
				}


				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if(l_name == "NoticeReadOne".ToUpper())
            {
				try
				{
					var shop_id = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID;
					var order_id = l_oldRow["ORDER_ID"];
					string _sql = @"UPDATE GM_PUR_ORDER_HEAD SET CHECKED = '1' WHERE 1=1 AND SHOP_ID = @SHOP_ID AND ORDER_ID = @ORDER_ID";

					l_ht.Clear();
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(shop_id, SqlDbType.NVarChar));
					l_ht.Add("@ORDER_ID", new StructureSQLParameter(order_id, SqlDbType.NVarChar));
					l_dbc.DbExecuteNonQuery(_sql, l_ht);

					dictResult.Add("Result", "true");
				}
				catch (Exception ex)
				{
					dictResult.Add("Result", "false");
				}

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
				}

			if(l_name == "NoticeCoupon".ToUpper())
            {
				string sql = @"SELECT MESSAGE_CONTENT,CONVERT(NVARCHAR,MESSAGE_DATE,111) AS MESSAGE_DATE,MESSAGE_NO,ISREAD AS MESSAGE_DATE FROM GM_BAS_MESSAGE MSG 
WHERE 1=1 
AND SHOP_ID IS NOT NULL 
AND ORDER_STATUS IS NULL 
AND ORDER_NO IS NULL 
AND ISREAD IS NULL
AND SHOP_ID = @SHOP_ID";
				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
				var result = l_dbc.FillDataTable(sql, l_ht);
				dictResult.Add("Result", "true");
				dictResult.Add("dt2", result);
				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			if(l_name == "NoticeCouponRead".ToUpper())
			{
                try
                {
					var MESSAGE_NO = l_oldRow["MESSAGE_NO"].ToString();
					string sql = @"UPDATE GM_BAS_MESSAGE SET ISREAD = 1 WHERE SHOP_ID = @SHOP_ID AND ORDER_STATUS IS NULL AND ORDER_NO IS NULL AND MESSAGE_NO = @MESSAGE_NO";
					l_ht.Clear();
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
					l_ht.Add("@MESSAGE_NO", new StructureSQLParameter(MESSAGE_NO, SqlDbType.NVarChar));
					l_dbc.DbExecuteNonQuery(sql, l_ht);
					dictResult.Add("Result", "true");
					return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
				}
				catch(Exception ex)
                {
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", ex.ToString());
					return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
				}
				
			}

			#region 操作流程
			if (l_name == "OperationProcess".ToUpper())
			{
				string sql = @" SELECT CODE_NO as [KEY], CODE_TXT as [DESC] FROM SYSCOMMI WHERE COMM_NO = 'OPERATION_PROCESS' ORDER BY PARA_NUM1 ";
				l_ht.Clear();
				var result = l_dbc.FillDataTable(sql, l_ht);
				dictResult.Add("Result", "true");
				dictResult.Add("dt2", result);
				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			#endregion

			return new OkObjectResult(dictResult);
		}

	}

}
