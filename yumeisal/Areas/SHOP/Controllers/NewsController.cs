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
using X.PagedList;
using X.PagedList.Mvc.Core;


namespace yumeisal.Areas.SHOP.Controllers
{
    [Area(nameof(SHOP))]
    public class NewsController : Controller
    {
        //private int pageSize = 5;
        public IActionResult News( int Page = 1)
        {
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//var student = db.Student.OrderBy(p => p.StudentID).ToPagedList(Page, pageSize);
				//最新消息
				return View();
			}
			
        }
        public IActionResult NewsIn(string NEWS_ID)
        {
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//最新消息內頁

				ViewBag.NEWS_ID = NEWS_ID;


				return View();
			}
        }
    }

	public class apiNewsController : ControllerBase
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
AND (((SELECT COUNT(*) FROM GM_PLA_NEWS_DETAIL B WHERE A.NEWS_ID = B.NEWS_ID) =0)
OR ((SELECT COUNT(*) FROM GM_PLA_NEWS_DETAIL B WHERE A.NEWS_ID = B.NEWS_ID AND B.SHOP_ID =@SHOP_ID) >0))
ORDER BY NEWS_DATE DESC";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_STATUS", new StructureSQLParameter(l_oldRow["Order_Status_Q"], SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_DATE_B", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_B"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));
				//l_ht.Add("@ORDER_DATE_E", new StructureSQLParameter(Convert.ToDateTime(l_oldRow["Order_Date_E"]).ToString("yyyy-MM-dd"), SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);

				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}

			if (l_name == "GetNewsEntity".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT A.NEWS_ID,convert(nvarchar,convert(DATE,A.NEWS_DATE))NEWS_DATE,A.NEWS_KIND,A.NEWS_TITLE
,A.NEWS_CONTENT,A.NEWS_BDATE,A.NEWS_EDATE,ISNULL(A.NEWS_IMG,'')NEWS_IMG,A.IS_ON
FROM GM_PLA_NEWS A
WHERE 1=1
AND (A.NEWS_ID = @NEWS_ID)
ORDER BY NEWS_DATE DESC";

				l_ht.Clear();
				l_ht.Add("@NEWS_ID", new StructureSQLParameter(l_oldRow["NEWS_ID"], SqlDbType.NVarChar));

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
	}

}


