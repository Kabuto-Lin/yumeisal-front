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
    public class CouponController : Controller
    {
        //private int pageSize = 5;
        public IActionResult couponList( )
        {
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
			
			return View();
        }
      
    }

	public class apiCouponController : ControllerBase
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

            if (l_name == "GetCoupon".ToUpper())
            {
                Dictionary<string, object> l_dic = new Dictionary<string, object>();

                // 2026.01.21 修改後的 SQL：
                // 1. 日期使用 CONVERT(varchar, GETDATE(), 111) 轉為 'yyyy/MM/dd' 格式進行比較
                //    這確保了 '2023/10/31' (資料庫) >= '2023/10/31' (今天) 成立
                string sql = @" 
        SELECT M.*, M1.MEMO, M1.COUPON_NAME, 
               CONVERT(nvarchar, M.COUPON_EDATE, 111) AS COUPON_EDATE2,
               S1.CODE_TXT AS COUPON_KIND_NM, 
               S2.CODE_TXT AS COUPON_TYPE_NM,
               CONVERT(nvarchar, M.SEND_DATE, 111) AS SEND_DATE2 
        FROM GM_SAL_COUPON_D M
        LEFT JOIN SYSCOMMI S1 ON S1.COMM_NO = 'COUPON_KIND' AND S1.CODE_NO = M.COUPON_KIND
        LEFT JOIN SYSCOMMI S2 ON S2.COMM_NO = 'COUPON_TYPE' AND S2.CODE_NO = M.COUPON_TYPE
        LEFT JOIN GM_SAL_COUPON M1 ON M.COUPON_ID = M1.COUPON_ID
        WHERE M.SHOP_ID = @SHOP_ID 
          AND M.STATUS != '90' 
          AND M.ORDER_HEAD_ID IS NULL 
          AND M.COUPON_BDATE <= CONVERT(varchar, GETDATE(), 111) 
          AND M.COUPON_EDATE >= CONVERT(varchar, GETDATE(), 111) 
        ORDER BY COUPON_EDATE2 ASC";

                l_ht.Clear();

                // 取得當前使用者 Session 中的 SHOP_ID
                var userInfo = UserInfo_fronted.getUserInfo(HttpContext.Session);
                string userShopId = "";

                if (userInfo != null && !string.IsNullOrEmpty(userInfo.SHOP_ID))
                {
                    userShopId = userInfo.SHOP_ID;
                }
                else
                {
                    // 如果 Session 抓不到 ID (例如閒置過久)，直接回傳空結果或錯誤，避免 SQL 錯誤
                    l_dic.Add("Result", "false");
                    l_dic.Add("Msg", "無法識別店家身分，請重新登入");
                    return new OkObjectResult(JsonConvert.SerializeObject(l_dic));
                }

                l_ht.Add("@SHOP_ID", new StructureSQLParameter(userShopId, SqlDbType.NVarChar));

                var result = l_dbc.FillDataTable(sql, l_ht);

                l_dic.Add("Result", "true");
                l_dic.Add("dt1", result);
                return new OkObjectResult(JsonConvert.SerializeObject(l_dic));
            }

            return new OkObjectResult(dictResult);
		}


	}

}


