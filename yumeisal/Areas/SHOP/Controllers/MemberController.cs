using KSIKernel_Core;
using KSIKernel_Core.CryptoHelper;
using KSIKernel_Core.Database;
using yumeisal.App_Libs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Newtonsoft.Json;
using yumeisal.Services;
using System.Data.SqlClient;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Text;
using System.Data.Common;
using Newtonsoft.Json;
using System.Net;
using System.Linq;

namespace yumeisal.Areas.SHOP.Controllers
{
	[Area(nameof(SHOP))]
	public class MemberController : Controller
	{
		private readonly IStringLocalizer _stringLocalizer;
		private IActionContextAccessor _actionContextAccessor;
		private IConfiguration _config;
		private IUrlHelper _urlHelper;
		public IActionResult UserCenter()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//會員中心
				ViewBag.SHOP_ID = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID;
				ViewBag.SHOP_KIND = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_KIND;
				ViewBag.SHOP_TYPE = UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_TYPE;
				return View();
			}
			
		}
		public IActionResult UserApply()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//帳號申請
				return View();
			}
		}
		public IActionResult UserProtect()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//使用者資料維護
				return View();
			}
		}

		public IActionResult UserLineNotify()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//使用者資料維護
				return View();
			}
		}
		public IActionResult UserBranch()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//分店建立
				return View();
			}
		}
		public IActionResult UserBranchCreate()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//分店建立-新增
				return View();
			}
		}
		public IActionResult UserShip()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//出貨地點
				return View();
			}
		}
		public IActionResult UserShipCreate()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				//出貨地點-新增
				return View();
			}
		}
		public IActionResult ShopData()
		{
			if (UserInfo_fronted.PassNo(HttpContext.Session) == "")
			{
				return RedirectToAction("Login", "Login", new { Area = "HOMEWEB" });
            }
            else
            {
				return View();
			}
		}
		public MemberController(IStringLocalizerFactory factory, IConfiguration config, IActionContextAccessor actionContextAccessor, IUrlHelperFactory urlHelperFactory)
		{
			this._stringLocalizer = factory.Create("Views.Home.Forget", System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);
			this._actionContextAccessor = actionContextAccessor;
			this._config = config;
			this._urlHelper = urlHelperFactory.GetUrlHelper(actionContextAccessor.ActionContext);
		}

		public ActionResult GetLineNotifyLoginUrl()
		{

			//if (Request.IsAjaxRequest() == false)
			//{
			//	return Content("");
			//}
			//只讓本機Ajax讀取LineLoginUrl
			#region line notify參數
			string _clientid = _config.GetValue<string>("LineNotifySettings:LineNotifyClientId");
			string _redirecturi = _config.GetValue<string>("LineNotifySettings:LineNotifyUrl");
			string _clientsecret = _config.GetValue<string>("LineNotifySettings:LineNotifyClientSecret");
			#endregion
			HttpContext.Session.SetString("user", "2"); // 2為前台使用者

			//state使用隨機字串比較安全
			//每次Ajax Request都產生不同的state字串，避免駭客拿固定的state字串將網址掛載自己的釣魚網站獲取用戶的Line個資授權(CSRF攻擊)
			string state = Guid.NewGuid().ToString();
			TempData["state"] = state;//利用TempData被取出資料後即消失的特性，來防禦CSRF攻擊
									  //如果是ASP.net Form，就改成放入Session或Cookie，之後取出資料時再把Session或Cookie設為null刪除資料
			string LineLoginUrl = $@"https://notify-bot.line.me/oauth/authorize?response_type=code&client_id={_clientid}&redirect_uri={_redirecturi}&scope=notify&state={state}";

			//scope給openid是程式為了抓id_token用，設email則為了id_token的Payload裡才會有用戶的email資訊
			return Content(LineLoginUrl);
		}
	}

	public class apiMemberController : ControllerBase
	{

		private IConfiguration _config;
		public apiMemberController(IStringLocalizerFactory factory, IConfiguration config, IActionContextAccessor actionContextAccessor, IUrlHelperFactory urlHelperFactory)
		{
			this._config = config;
		}

		SeqNumService SeqNumService = new SeqNumService();
		private const string revokeUri = "https://notify-api.line.me/api/revoke";

		MyLogger myUserlogger = new MyLogger(LoggerType.USER, "HomeController");

		public static async Task<bool> RevokeAsync(string PASS_NO)
		{
			DBController l_dbc = new DBController();
			Hashtable l_ht = new Hashtable();
			string sql = @"SELECT LINE_NOTIFY_TOKEN FROM SYSPASMI WHERE PASS_NO=@PASS_NO ";
			l_ht.Add("@PASS_NO", new StructureSQLParameter(PASS_NO, SqlDbType.NVarChar));

			var token = l_dbc.DbExecuteScalar_Str(sql, l_ht);

			if (string.IsNullOrEmpty(token))
			{
				throw new Exception("此用戶尚未綁定Line Notify");
			}

			sql = @"UPDATE SYSPASMI SET LINE_NOTIFY_TOKEN=@TOKEN WHERE PASS_NO=@PASS_NO ";
			l_ht.Clear();
			l_ht.Add("@PASS_NO", new StructureSQLParameter(PASS_NO, SqlDbType.NVarChar));
			l_ht.Add("@TOKEN", new StructureSQLParameter("", SqlDbType.NVarChar));

			l_dbc.DbExecuteNonQuery(sql, l_ht);

			//if (!await IsTokenAvailableAsync(token))
			//{
			//	return true;
			//}

			try
			{
				using (HttpClient httpClient = new HttpClient())
				{
					httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

					var respond = await httpClient.PostAsync(new Uri(revokeUri), null);

					if (respond.IsSuccessStatusCode)
					{
						var result = JsonConvert.DeserializeObject<JObject>(await respond.Content.ReadAsStringAsync());

						if (result["status"].Value<string>() == "200")
						{
							return true;
						}
						else
						{
							throw new Exception($"解除綁定時發生錯誤:{result["message"].Value<string>()}");
						}
					}
					else
					{
						throw new Exception($"解除綁定時發生錯誤，Http code:{respond.StatusCode} {respond.Content.ReadAsStringAsync().Result}");
					}
				}
			}
			catch (Exception ex)
			{

				throw;
			}
		}




		[HttpPost]
		public IActionResult QuOther([FromBody] DeltaQuOther a_delta)
		{
			Hashtable l_ht = new Hashtable();
			DBController l_dbc = new DBController();
			DataTable dt = new DataTable();
			Dictionary<string, object> l_oldRow = a_delta.oldRow;
			Dictionary<string, object> dictResult = a_delta.oldRow;

			string l_name = a_delta.name.ToUpper();



			if (l_name == "GetMember".ToUpper())
			{
                //明細SQL
                String l_SQL_D1 = @"SELECT A.PASS_NO,A.PASS_NA,A.PASS_WD,A.PASS_SALT,A.PASS_TYPE,A.E_MAIL,A.SHOP_ID
,A.FLOWFLAG,A.STR_NO,A.START_DATE,A.END_DATE,A.CRT_NO,A.CRT_DATE,A.PWD_RESET_DATE
,A.PWD_CHG_DATE,A.DEL_CD,A.UPD_NO,A.UPD_DATE,A.LINE_USERID,A.LINE_NOTIFY_TOKEN
FROM SYSPASMI A
WHERE 1=1
AND A.PASS_NO = @PASS_NO";

				l_ht.Clear();
				l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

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
			if (l_name == "updMember".ToUpper())
			{
				SqlConnection conn = new SqlConnection();
				conn.ConnectionString = l_dbc.ConnStr;
				conn.Open();
				SqlTransaction trans;
				trans = conn.BeginTransaction();

				try
				{
					string _strSql = @"UPDATE SYSPASMI
SET PASS_NA = @PASS_NA
,E_MAIL = @E_MAIL
,UPD_DATE = GETDATE()
,UPD_NO = @UPD_NO
WHERE 1=1
and PASS_NO = @PASS_NO";

					l_ht.Clear();
					l_ht.Add("@PASS_NA", new StructureSQLParameter(l_oldRow["PASS_NA"], SqlDbType.NVarChar));
					l_ht.Add("@E_MAIL", new StructureSQLParameter(l_oldRow["E_MAIL"], SqlDbType.NVarChar));
					l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(_strSql, l_ht, conn, trans);

					if (l_oldRow["PASS_WD"] != null && l_oldRow["PASS_WD"].ToString() != "")
					{
						string l_PASS_WD = l_oldRow["PASS_WD"].ToString();
						string SHA_PassWd = "";
						SHA_PassWd = SHACryptoHelper.EncryptSHA256(l_oldRow["PASS_SALT"] + l_PASS_WD);

						_strSql = @"UPDATE SYSPASMI
SET PASS_WD = @PASS_WD
,UPD_DATE = GETDATE()
,UPD_NO = @UPD_NO
WHERE 1=1
and PASS_NO = @PASS_NO";

						l_ht.Clear();
						l_ht.Add("@PASS_WD", new StructureSQLParameter(SHA_PassWd, SqlDbType.NVarChar));
						l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

						l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

						l_dbc.DbExecuteNonQuery(_strSql, l_ht, conn, trans);
					}

					trans.Commit();

					dictResult.Add("Result", "true");

				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
					trans.Rollback();
				}
				trans.Dispose();


				return new OkObjectResult(dictResult);
			}
			if (l_name == "updLineNotify".ToUpper())
			{
				SqlConnection conn = new SqlConnection();
				conn.ConnectionString = l_dbc.ConnStr;
				conn.Open();
				SqlTransaction trans;
				trans = conn.BeginTransaction();

				try
				{
					string _strSql = @"UPDATE SYSPASMI
SET LINE_NOTIFY_TOKEN = @LineToken
,UPD_DATE = GETDATE()
,UPD_NO = @UPD_NO
WHERE 1=1
and PASS_NO = @PASS_NO";

					l_ht.Clear();
					l_ht.Add("@LineToken", new StructureSQLParameter(l_oldRow["LineToken"], SqlDbType.NVarChar));
					l_ht.Add("@PASS_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_ht.Add("@UPD_NO", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(_strSql, l_ht, conn, trans);

					trans.Commit();

					dictResult.Add("Result", "true");

				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
					trans.Rollback();
				}
				trans.Dispose();


				return new OkObjectResult(dictResult);
			}
			if (l_name == "lineTokenRevoke".ToUpper())
			{


				try
				{

					var msg = RevokeAsync(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO);
					dictResult.Add("Result", "true");
					dictResult.Add("Msg", msg.Result);
				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
				}


				return new OkObjectResult(dictResult);
			}
			if (l_name == "GetUserShop".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT M.SHOP_KIND,M.SHOP_TYPE
									FROM GM_PUR_SHOP M 
									WHERE M.SHOP_ID = @SHOP_ID";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			if (l_name == "GetOtherShop".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT M.SHOP_ID,CONVERT(NVARCHAR,M.CRT_DATE,111) AS CRT_DATE,
									(SELECT SHOP_NAME FROM GM_PUR_SHOP WHERE SHOP_ID = @SHOP_ID ) AS FATHER_NAME,
									M.STATUS,
									M.SHOP_NAME,M.SHOP_CONTACT,M.SHOP_CONTACT_TEL,M.SHOP_BRANCH
									FROM GM_PUR_SHOP M 
									WHERE 1=1 AND M.FARTHER_ID = @SHOP_ID";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));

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
			if (l_name == "UploadOtherShop".ToUpper())
			{
				//CallAPI((l_oldRow["data"]).ToString());
			}
			if (l_name == "AddOtherShop".ToUpper())
			{
				SqlConnection conn = new SqlConnection();
				conn.ConnectionString = l_dbc.ConnStr;
				SqlTransaction trans;
				conn.Open();
				trans = conn.BeginTransaction();
				var data = DeserializeInJson(l_oldRow["data"]).ToString();
				//            JArray editRow = (JArray) data;
				//foreach(var item in editRow)
				//            {
				//	var a = item["Status"];
				//            }
				SHOP_DATA data1 = JsonConvert.DeserializeObject<SHOP_DATA>(data);
				var Status = data1.STATUS;
				var Shop_Name = data1.SHOP_NAME;
				var Branch_Name = data1.SHOP_BRANCH;
				var Corp_Status = data1.CORP_STATUS;
				var Corp_No = data1.SHOP_CORP_NO;
				var Buyer_Name = data1.SHOP_BUYER_NA;
				var Group_Status = data1.GROUP_STATUS;
				var ProudctGroupId = data1.PRODUCT_GROUP_ID;
				var DeliveryTypeId = data1.DELIVERY_TYPE_ID;
				var PaymentMethod = data1.PAYMENT_METHOD;
				var Principal = data1.SHOP_PRINCIPAL;
				var Shop_Tel = data1.SHOP_PRINCIPAL_TEL;
				var Contact = data1.SHOP_CONTACT;
				var Contact_Tel = data1.SHOP_CONTACT_TEL;
				var Contact_Email = data1.SHOP_MAIL;
				var Shop_City = data1.SHOP_CITY;
				var Shop_Country = data1.SHOP_COUNTRY;
				var Shop_Addr = data1.SHOP_ADDR;
				var Ship_City = data1.SHIP_CITY;
				var Ship_Country = data1.SHIP_COUNTRY;
				var Ship_Addr = data1.SHIP_ADDR;
				var Account = data1.PASS_NO;
				var Password = data1.PASS_WD;
				var PRICE_DISPLAY = data1.PRICE_DISPLAY;

				string strSalt = Guid.NewGuid().ToString("N");
				var Shop_Kind = 2; //連鎖
				var Shop_Type = 2; //分店

				try
				{
					string strSha256PassWd = SHACryptoHelper.EncryptSHA256(strSalt + Password);

					string strSql_R = "SELECT PASS_NO FROM SYSPASMI WHERE PASS_NO = @strPassNo";

					l_ht.Clear();
					l_ht.Add("@strPassNo", new StructureSQLParameter(Account, SqlDbType.NVarChar));

					string result = l_dbc.DbExecuteScalar_Str(strSql_R, l_ht);
					if (result != null && result != "")
					{
						dictResult.Add("Msg", "此帳號已經註冊過");
						dictResult.Add("Result", "account_exists");
						trans.Rollback();
					}
					else
					{
						//						string PRODUCT_GROUP_ID = "0";
						//						string DELIVERY_TYPE_ID = "0";

						//						string _shop_group_SQL = @"SELECT top 1 M.PRODUCT_GROUP_ID
						//FROM GM_SAL_PRODUCT_GROUP M
						//WHERE 1=1
						//AND M.IS_PRESET = '1'
						//ORDER BY M.CRT_DATE";
						//						l_ht.Clear();
						//						string PRODUCT_GROUP_ID_RESULT = l_dbc.DbExecuteScalar_Str(_shop_group_SQL, l_ht, conn, trans);

						//						string _shop_delivery_group_SQL = @"SELECT top 1 M.DELIVERY_GROUP_ID
						//FROM GM_BAS_DELIVERY_GROUP M 
						//WHERE 1=1
						//AND M.IS_PRESET = '1'
						//ORDER BY M.DELIVERY_GROUP_ID";
						//						l_ht.Clear();
						//						string DELIVERY_GROUP_ID_RESULT = l_dbc.DbExecuteScalar_Str(_shop_delivery_group_SQL, l_ht, conn, trans);

						//						if (PRODUCT_GROUP_ID_RESULT != null && PRODUCT_GROUP_ID_RESULT != "")
						//						{
						//							PRODUCT_GROUP_ID = PRODUCT_GROUP_ID_RESULT;
						//						}

						//						if (DELIVERY_GROUP_ID_RESULT != null && DELIVERY_GROUP_ID_RESULT != "")
						//						{
						//							DELIVERY_TYPE_ID = DELIVERY_GROUP_ID_RESULT;
						//						}

						//判斷：申辦分店時的發票資訊、商品及配送資訊
						if (Corp_Status.ToString() == "1" || Group_Status.ToString() == "1")
						{
							string shop_crop_sql = @"SELECT * FROM GM_PUR_SHOP WHERE SHOP_ID= @shopID ";
							l_ht.Clear();
							l_ht.Add("@shopID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
							DataTable shop = l_dbc.FillDataTable(shop_crop_sql, l_ht);
							if (Corp_Status.ToString() == "1")
							{
								Corp_No = shop.Rows[0]["SHOP_CORP_NO"].ToString();
								Buyer_Name = shop.Rows[0]["SHOP_BUYER_NA"].ToString();
							}
							if (Group_Status.ToString() == "1")
							{
								ProudctGroupId = Convert.ToInt32(shop.Rows[0]["PRODUCT_GROUP_ID"]);
								DeliveryTypeId = Convert.ToInt32(shop.Rows[0]["DELIVERY_TYPE_ID"]);
								PaymentMethod = Convert.ToInt32(shop.Rows[0]["PAYMENT_METHOD"]);
							}

						}

						string insert_syspasmi_sql = @"insert into [SYSPASMI] 
                            ([pass_no], [pass_na], [pass_eng], [pass_wd], [pass_salt], [pass_code],
                            [pass_id], [dpd_no], [ros_no], [rob_no], [emp_no], [pass_type],[spe_code],
                            [e_mail], [SHOP_ID], [VENDOR_ID],[FLOWFLAG],[str_no],[start_date],[end_date],
                            [crt_no],[crt_date],[pwd_reset_date],[pwd_chg_date],[rol_no],[tel_m],[f_cnt],
                            [del_cd],[ldate],[fdate],[upd_no],[upd_date])
                            values(@strPassNo , @strPassNa , @strPassEng , @strPassWd , @strPassSalt , @strPassCode,
                                    @strPassId , @strDpdNo , @strRosNo , @strRobNo , @strEmpNo , @strPassType, @strSpeCode , 
                                    @strEmail , @strShopId , @strVendorId , @strFlowFlag , @strStrNo, @strStartDate , @strEndDate , 
                                    @strCrtNo , @strCrtDate , @strPwdResetDate , @strPwdChgDate, @strRolNo , @strTelM , @strFcnt , 
                                    @strDelCd , @strLDate , @strFDate , @strUpdNo , @strUpdDate)";

						l_ht.Add("@strPassNo", new StructureSQLParameter(Account, SqlDbType.NVarChar));
						l_ht.Add("@strPassNa", new StructureSQLParameter(Shop_Name, SqlDbType.NVarChar));
						l_ht.Add("@strPassEng", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strPassWd", new StructureSQLParameter(strSha256PassWd, SqlDbType.NVarChar));
						l_ht.Add("@strPassSalt", new StructureSQLParameter(strSalt, SqlDbType.NVarChar));
						l_ht.Add("@strPassCode", new StructureSQLParameter("0", SqlDbType.NVarChar));
						l_ht.Add("@strPassId", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strDpdNo", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strRosNo", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strRobNo", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strEmpNo", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strPassType", new StructureSQLParameter("M", SqlDbType.NVarChar));
						l_ht.Add("@strSpeCode", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strEmail", new StructureSQLParameter(Contact_Email, SqlDbType.NVarChar));
						l_ht.Add("@strShopId", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strVendorId", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strFlowFlag", new StructureSQLParameter("3", SqlDbType.NVarChar));
						l_ht.Add("@strStrNo", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strStartDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
						l_ht.Add("@strEndDate", new StructureSQLParameter("2099-12-31 12:00:00.000", SqlDbType.NVarChar));
						l_ht.Add("@strCrtNo", new StructureSQLParameter(Shop_Name, SqlDbType.NVarChar));
						l_ht.Add("@strCrtDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
						l_ht.Add("@strPwdResetDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
						l_ht.Add("@strPwdChgDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
						l_ht.Add("@strRolNo", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strTelM", new StructureSQLParameter("", SqlDbType.NVarChar));
						l_ht.Add("@strFcnt", new StructureSQLParameter("0", SqlDbType.NVarChar));
						l_ht.Add("@strLDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
						l_ht.Add("@strFDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
						l_ht.Add("@strDelCd", new StructureSQLParameter("0", SqlDbType.NVarChar));
						l_ht.Add("@strUpdNo", new StructureSQLParameter(Shop_Name, SqlDbType.NVarChar));
						l_ht.Add("@strUpdDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
						l_dbc.DbExecuteNonQuery(insert_syspasmi_sql, l_ht, conn, trans);

						string insert_shop_sql = @"insert into GM_PUR_SHOP
                             (SHOP_NAME,SHOP_BRANCH,SHOP_MAIL,SHOP_CORP_NO,SHOP_BUYER_NA,SHOP_PRINCIPAL,SHOP_PRINCIPAL_TEL,SHOP_CONTACT,SHOP_CONTACT_TEL,SHOP_CITY,SHOP_COUNTRY,SHOP_ADDR,SHIP_CITY,SHIP_COUNTRY,SHIP_ADDR,PRODUCT_GROUP_ID,DELIVERY_TYPE_ID,PAYMENT_METHOD,SHOP_KIND,SHOP_TYPE,FARTHER_ID,STATUS,[IS_ON],[SHOP_AUDIT],[SHOP_AUDIT_DATE],[UPD_DATE],[UPD_NO],[CRT_DATE],[CRT_NO],PRICE_DISPLAY)
                            OUTPUT INSERTED.*
                             values(@strPassNa,@SHOP_BRANCH,@strEmail,@SHOP_CORP_NO,@SHOP_BUYER_NA,@SHOP_PRINCIPAL,@SHOP_PRINCIPAL_TEL,@SHOP_CONTACT,@SHOP_CONTACT_TEL,@SHOP_CITY,@SHOP_COUNTRY,@SHOP_ADDR,@SHIP_CITY,@SHIP_COUNTRY,@SHIP_ADDR,@strPRODUCT_GROUP_ID,@strDELIVERY_TYPE_ID,@PAYMENT_METHOD ,'02','02',@FARTHER_ID,@STATUS,'1','90',GETDATE(),@strUpdDate,@strUpdNo,@strCrtDate,@strCrtNo,@PRICE_DISPLAY)";
						l_ht.Add("@SHOP_BRANCH", new StructureSQLParameter(Branch_Name, SqlDbType.NVarChar));
						l_ht.Add("@strPRODUCT_GROUP_ID", new StructureSQLParameter(ProudctGroupId, SqlDbType.NVarChar));
						l_ht.Add("@strDELIVERY_TYPE_ID", new StructureSQLParameter(DeliveryTypeId, SqlDbType.NVarChar));
						l_ht.Add("@PAYMENT_METHOD", new StructureSQLParameter(PaymentMethod, SqlDbType.NVarChar));
						l_ht.Add("@SHOP_CORP_NO", new StructureSQLParameter(Corp_No, SqlDbType.NVarChar));
						l_ht.Add("@SHOP_BUYER_NA", new StructureSQLParameter(Buyer_Name, SqlDbType.NVarChar));
						l_ht.Add("@FARTHER_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
						l_ht.Add("@STATUS", new StructureSQLParameter(Status, SqlDbType.NVarChar));
						l_ht.Add("@SHOP_PRINCIPAL", new StructureSQLParameter(Principal, SqlDbType.NVarChar));
						l_ht.Add("@SHOP_PRINCIPAL_TEL", new StructureSQLParameter(Shop_Tel, SqlDbType.NVarChar));
						l_ht.Add("@SHOP_CONTACT", new StructureSQLParameter(Contact, SqlDbType.NVarChar));
						l_ht.Add("@SHOP_CONTACT_TEL", new StructureSQLParameter(Contact_Tel, SqlDbType.NVarChar));
						l_ht.Add("@SHOP_CITY", new StructureSQLParameter(Shop_City, SqlDbType.NVarChar));
						l_ht.Add("@SHOP_COUNTRY", new StructureSQLParameter(Shop_Country, SqlDbType.NVarChar));
						l_ht.Add("@SHOP_ADDR", new StructureSQLParameter(Shop_Addr, SqlDbType.NVarChar));
						l_ht.Add("@SHIP_CITY", new StructureSQLParameter(Ship_City, SqlDbType.NVarChar));
						l_ht.Add("@SHIP_COUNTRY", new StructureSQLParameter(Ship_Country, SqlDbType.NVarChar));
						l_ht.Add("@SHIP_ADDR", new StructureSQLParameter(Ship_Addr, SqlDbType.NVarChar));
						l_ht.Add("@PRICE_DISPLAY", new StructureSQLParameter(PRICE_DISPLAY, SqlDbType.NVarChar));
						DataTable SHOP_RESULT = l_dbc.FillDataTable(conn, trans, insert_shop_sql, l_ht);
						l_ht.Add("@id", new StructureSQLParameter(SHOP_RESULT.Rows[0]["SHOP_ID"].ToString(), SqlDbType.NVarChar));

						string insert_audit_sql = @"insert into [GM_PLA_AUDIT] 
                             ([ORIGIN_TYPE],[ORIGIN_ID],[ORIGIN_NA],[AUDIT_STATUS],[AUDIT_DATE],[UPD_DATE],[UPD_NO],[CRT_DATE],[CRT_NO])
                             values('2',@id ,@strPassNa,'90',GETDATE(),@strUpdDate,@strUpdNo,@strCrtDate,@strCrtNo)";
						l_dbc.DbExecuteNonQuery(insert_audit_sql, l_ht, conn, trans);

						string update_syspasmi_sql = @"UPDATE [SYSPASMI] SET  [SHOP_ID]=@id WHERE PASS_NO=@strPassNo";
						l_dbc.DbExecuteNonQuery(update_syspasmi_sql, l_ht, conn, trans);

						trans.Commit();
						dictResult.Add("Result", "true");
						string l_Msg = "";
						try
						{
							CallAPI(SHOP_RESULT.Rows[0]["SHOP_ID"].ToString());
						}
						catch (Exception ex)
						{
						}

						//UserInfo l_user = new UserInfo(Account, Password, HttpContext.Session, ref l_Msg);
					}
				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
					trans.Rollback();
				}
				trans.Dispose();
			}
			if (l_name == "GetShop".ToUpper())
			{
				var SHOP_ID = l_oldRow["SHOP_ID"];
				//明細SQL
				String l_SQL_D1 = @"SELECT  S.pass_no ,M.* 
									FROM GM_PUR_SHOP M
									JOIN SYSPASMI S ON S.SHOP_ID = M.SHOP_ID
									WHERE M.SHOP_ID = @SHOP_ID";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(SHOP_ID, SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			if (l_name == "GetShopEntity".ToUpper())
			{
				//明細SQL
				String l_SQL_D1 = @"SELECT  S.pass_no ,M.* 
									FROM GM_PUR_SHOP M
									JOIN SYSPASMI S ON S.SHOP_ID = M.SHOP_ID
									WHERE M.SHOP_ID = @SHOP_ID";

				l_ht.Clear();
				l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			if (l_name == "EditShop".ToUpper())
			{
				SqlConnection conn = new SqlConnection();
				conn.ConnectionString = l_dbc.ConnStr;
				SqlTransaction trans;
				conn.Open();
				trans = conn.BeginTransaction();
				var data = DeserializeInJson(l_oldRow["data"]).ToString();
				//            JArray editRow = (JArray) data;
				//foreach(var item in editRow)
				//            {
				//	var a = item["Status"];
				//            }
				SHOP_DATA data1 = JsonConvert.DeserializeObject<SHOP_DATA>(data);
				var Status = data1.STATUS;
				var Shop_Name = data1.SHOP_NAME;
				var Branch_Name = data1.SHOP_BRANCH;
				var Corp_Status = data1.CORP_STATUS;
				var Corp_No = data1.SHOP_CORP_NO;
				var Buyer_Name = data1.SHOP_BUYER_NA;
				var Group_Status = data1.GROUP_STATUS;
				var ProudctGroupId = data1.PRODUCT_GROUP_ID;
				var DeliveryTypeId = data1.DELIVERY_TYPE_ID;
				var PaymentMethod = data1.PAYMENT_METHOD;
				var Principal = data1.SHOP_PRINCIPAL;
				var Shop_Tel = data1.SHOP_PRINCIPAL_TEL;
				var Contact = data1.SHOP_CONTACT;
				var Contact_Tel = data1.SHOP_CONTACT_TEL;
				var Contact_Email = data1.SHOP_MAIL;
				var Shop_City = data1.SHOP_CITY;
				var Shop_Country = data1.SHOP_COUNTRY;
				var Shop_Addr = data1.SHOP_ADDR;
				var Ship_City = data1.SHIP_CITY;
				var Ship_Country = data1.SHIP_COUNTRY;
				var Ship_Addr = data1.SHIP_ADDR;
				var Account = data1.PASS_NO;
				var Password = data1.PASS_WD;
				var PRICE_DISPLAY = data1.PRICE_DISPLAY;
				//string strSalt = Guid.NewGuid().ToString("N");
				try
				{
					//判斷：申辦分店時的發票資訊、商品及配送資訊
					if (Corp_Status.ToString() == "1" || Group_Status.ToString() == "1")
					{
						string shop_crop_sql = @"SELECT * FROM GM_PUR_SHOP WHERE SHOP_ID= @shopID ";
						l_ht.Clear();
						l_ht.Add("@shopID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
						DataTable shop = l_dbc.FillDataTable(shop_crop_sql, l_ht);
						if (Corp_Status.ToString() == "1")
						{
							Corp_No = shop.Rows[0]["SHOP_CORP_NO"].ToString();
							Buyer_Name = shop.Rows[0]["SHOP_BUYER_NA"].ToString();
						}
						if (Group_Status.ToString() == "1")
						{
							ProudctGroupId = Convert.ToInt32(shop.Rows[0]["PRODUCT_GROUP_ID"]);
							DeliveryTypeId = Convert.ToInt32(shop.Rows[0]["DELIVERY_TYPE_ID"]);
							PaymentMethod = Convert.ToInt32(shop.Rows[0]["PAYMENT_METHOD"]);
						}

					}
					string pass_salt_sql = @"SELECT PASS_SALT FROM SYSPASMI WHERE 1=1 AND PASS_NO = @PASS_NO";
					l_ht.Clear();
					l_ht.Add("@PASS_NO", new StructureSQLParameter(Account, SqlDbType.NVarChar));
					string pass_salt_result = l_dbc.DbExecuteScalar_Str(pass_salt_sql, l_ht, conn, trans);

					string SHA_PassWd = SHACryptoHelper.EncryptSHA256(pass_salt_result + Password);

					string update_shop_sql = @"	UPDATE GM_PUR_SHOP SET 
											STATUS = @STATUS,
											SHOP_NAME = @SHOP_NAME,
											SHOP_BRANCH = @SHOP_BRANCH,
											SHOP_CORP_NO = @SHOP_CORP_NO,
											SHOP_BUYER_NA = @SHOP_BUYER_NA,
											PRODUCT_GROUP_ID = @PRODUCT_GROUP_ID,
											DELIVERY_TYPE_ID = @DELIVERY_TYPE_ID,
											PAYMENT_METHOD = @PAYMENT_METHOD,
											SHOP_PRINCIPAL = @SHOP_PRINCIPAL,
											SHOP_PRINCIPAL_TEL = @SHOP_PRINCIPAL_TEL,
											SHOP_CONTACT = @SHOP_CONTACT,
											SHOP_CONTACT_TEL = @SHOP_CONTACT_TEL,
											SHOP_MAIL = @SHOP_EMAIL,
											SHOP_CITY = @SHOP_CITY,
											SHOP_COUNTRY = @SHOP_COUNTRY,
											SHOP_ADDR = @SHOP_ADDR,
											SHIP_CITY = @SHIP_CITY,
											SHIP_COUNTRY = @SHIP_COUNTRY,
											SHIP_ADDR = @SHIP_ADDR,
											PRICE_DISPLAY = @PRICE_DISPLAY
											WHERE SHOP_ID = @SHOP_ID";
					l_ht.Clear();
					l_ht.Add("@STATUS", new StructureSQLParameter(Status, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_NAME", new StructureSQLParameter(Shop_Name, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_BRANCH", new StructureSQLParameter(Branch_Name, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_CORP_NO", new StructureSQLParameter(Corp_No, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_BUYER_NA", new StructureSQLParameter(Buyer_Name, SqlDbType.NVarChar));
					l_ht.Add("@PRODUCT_GROUP_ID", new StructureSQLParameter(ProudctGroupId, SqlDbType.NVarChar));
					l_ht.Add("@DELIVERY_TYPE_ID", new StructureSQLParameter(DeliveryTypeId, SqlDbType.NVarChar));
					l_ht.Add("@PAYMENT_METHOD", new StructureSQLParameter(PaymentMethod, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_PRINCIPAL", new StructureSQLParameter(Principal, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_PRINCIPAL_TEL", new StructureSQLParameter(Shop_Tel, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_CONTACT", new StructureSQLParameter(Contact, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_CONTACT_TEL", new StructureSQLParameter(Contact_Tel, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_CITY", new StructureSQLParameter(Shop_City, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_COUNTRY", new StructureSQLParameter(Shop_Country, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_ADDR", new StructureSQLParameter(Shop_Addr, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_EMAIL", new StructureSQLParameter(Contact_Email, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"].ToString(), SqlDbType.NVarChar));
					l_ht.Add("@SHIP_CITY", new StructureSQLParameter(Ship_City, SqlDbType.NVarChar));
					l_ht.Add("@SHIP_COUNTRY", new StructureSQLParameter(Ship_Country, SqlDbType.NVarChar));
					l_ht.Add("@SHIP_ADDR", new StructureSQLParameter(Ship_Addr, SqlDbType.NVarChar));
					l_ht.Add("@PRICE_DISPLAY", new StructureSQLParameter(PRICE_DISPLAY, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(update_shop_sql, l_ht, conn, trans);

					string update_syspasmi_sql = @"	UPDATE SYSPASMI SET 
												PASS_NA = @SHOP_NAME, PASS_WD = @PASS_WD, E_MAIL = @SHOP_MAIL
												WHERE SHOP_ID = @SHOP_ID";
					l_ht.Clear();
					l_ht.Add("@PASS_NO", new StructureSQLParameter(Account, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_NAME", new StructureSQLParameter(Shop_Name, SqlDbType.NVarChar));
					l_ht.Add("@PASS_WD", new StructureSQLParameter(SHA_PassWd, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_MAIL", new StructureSQLParameter(Contact_Email, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"].ToString(), SqlDbType.NVarChar));
					if (Password != null && Password != "")
					{
						l_dbc.DbExecuteNonQuery(update_syspasmi_sql, l_ht, conn, trans);

					}

					trans.Commit();
					dictResult.Add("Result", "true");
					string l_Msg = "";
				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
					trans.Rollback();
				}
				trans.Dispose();
			}
			if (l_name == "BatchAddOtherShop".ToUpper())
			{
				//批次匯入分店資料
				JArray data_csv = (JArray)DeserializeInJson(l_oldRow["csvdata"]);

				string l_root = Path.GetFullPath("zTmpUp");
				string ErrMsg = "";//紀錄錯誤訊息
				bool status = true;
				List<DeltaRow> listDetail = new List<DeltaRow>();
				try
				{
					foreach (var item in data_csv)
					{
						string path = l_root + "\\" + item["TMP"];
						using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
						{
							//成功開啟excel
							//載入Excel檔案


							using (StreamReader sr = new StreamReader(fs, Encoding.GetEncoding(950), true))
							{

								if (sr.EndOfStream)
								{
									status = true;
								}
								var SHOP_STATUS_ROW = 0;
								var SHOP_NAME_ROW = 0;
								var SHOP_BRANCH_ROW = 0;
								var BUYER_NAME_ROW = 0;
								var CORP_NO_ROW = 0;
								var PRINCIPAL_ROW = 0;
								var SHOP_TEL_ROW = 0;
								var CONTACT_ROW = 0;
								var CONTACT_TEL_ROW = 0;
								var CONTACT_EMAIL_ROW = 0;
								var CITY_ROW = 0;
								var COUNTRY_ROW = 0;
								var ADDR_ROW = 0;
								var SHIP_CITY_ROW = 0;
								var SHIP_COUNTRY_ROW = 0;
								var SHIP_ADDR_ROW = 0;
								var ACCOUNT_ROW = 0;
								var PASSWORD_ROW = 0;
								if (!sr.EndOfStream)
								{
									//List<string> title = new List<string>();
									var title = sr.ReadLine().Split("\t");
									//找尋對應欄位位置 (a=欄位號碼)
									for (var a = 0; a < title.Length; a++)
									{
										if (title[a].IndexOf("分店狀態") > -1)
										{
											SHOP_STATUS_ROW = a;
										}
										else if (title[a].IndexOf("餐廳/商店名稱") > -1)
										{
											SHOP_NAME_ROW = a;
										}
										else if (title[a].IndexOf("發票抬頭") > -1)
										{
											BUYER_NAME_ROW = a;
										}
										else if (title[a].IndexOf("統一編號") > -1)
										{
											CORP_NO_ROW = a;
										}
										else if (title[a].IndexOf("負責人") > -1)
										{
											PRINCIPAL_ROW = a;
										}
										else if (title[a].IndexOf("公司電話") > -1)
										{
											SHOP_TEL_ROW = a;
										}
										else if (title[a].IndexOf("分店/門市") > -1)
										{
											SHOP_BRANCH_ROW = a;
										}
										else if (title[a].IndexOf("聯絡人電話") > -1)
										{
											CONTACT_TEL_ROW = a;
										}
										else if (title[a].IndexOf("聯絡人Email") > -1)
										{
											CONTACT_EMAIL_ROW = a;
										}
										else if (title[a].IndexOf("聯絡人") > -1)
										{
											CONTACT_ROW = a;
										}
										else if (title[a].IndexOf("分店縣市") > -1)
										{
											CITY_ROW = a;
										}
										else if (title[a].IndexOf("分店區域") > -1)
										{
											COUNTRY_ROW = a;
										}
										else if (title[a].IndexOf("分店詳細地址") > -1)
										{
											ADDR_ROW = a;
										}
										else if (title[a].IndexOf("送貨縣市") > -1)
										{
											SHIP_CITY_ROW = a;
										}
										else if (title[a].IndexOf("送貨區域") > -1)
										{
											SHIP_COUNTRY_ROW = a;
										}
										else if (title[a].IndexOf("送貨詳細地址") > -1)
										{
											SHIP_ADDR_ROW = a;
										}
										else if (title[a].IndexOf("帳號") > -1)
										{
											ACCOUNT_ROW = a;
										}
										else if (title[a].IndexOf("密碼") > -1)
										{
											PASSWORD_ROW = a;
										}
									}
									//title.Add(sr.ReadLine());
									//string[] title = csv.ReadLine().Split();
								}
								int i = 0;
								var SHOP_STATUS = "";
								var SHOP_NAME = "";
								var SHOP_BRANCH = "";
								var BUYER_NAME = "";
								var CORP_NO = "";
								var PRINCIPAL = "";
								var SHOP_TEL = "";
								var CONTACT = "";
								var CONTACT_TEL = "";
								var CONTACT_EMAIL = "";
								var CITY = "";
								var COUNTRY = "";
								var ADDR = "";
								var SHIP_CITY = "";
								var SHIP_COUNTRY = "";
								var SHIP_ADDR = "";
								var ACCOUNT = "";
								var PASSWORD = "";
								var data_row = 2;
								while (!sr.EndOfStream)
								{
									var csvLine = sr.ReadLine();

									var rows = csvLine.Split(',');
									string check = csvLine != null || csvLine != "" ? csvLine.Replace(",", "") : "";
									if (rows.Length > 0 && check != "")
									{
										SHOP_STATUS = rows[SHOP_STATUS_ROW];
										SHOP_NAME = rows[SHOP_NAME_ROW];
										SHOP_BRANCH = rows[SHOP_BRANCH_ROW];
										BUYER_NAME = rows[BUYER_NAME_ROW];
										CORP_NO = rows[CORP_NO_ROW];
										PRINCIPAL = rows[PRINCIPAL_ROW];
										SHOP_TEL = rows[SHOP_TEL_ROW];
										CONTACT = rows[CONTACT_ROW];
										CONTACT_TEL = rows[CONTACT_TEL_ROW];
										CONTACT_EMAIL = rows[CONTACT_EMAIL_ROW];
										CITY = rows[CITY_ROW];
										COUNTRY = rows[COUNTRY_ROW];
										ADDR = rows[ADDR_ROW];
										SHIP_CITY = rows[SHIP_CITY_ROW];
										SHIP_COUNTRY = rows[SHIP_COUNTRY_ROW];
										SHIP_ADDR = rows[SHIP_ADDR_ROW];
										ACCOUNT = rows[ACCOUNT_ROW];
										PASSWORD = rows[PASSWORD_ROW];
										if (SHOP_STATUS == "")
										{
											ErrMsg += "第" + data_row + "列分店狀態欄位資料錯誤\n";
											status = false;
										}
										if (SHOP_NAME == "")
										{
											ErrMsg += "第" + data_row + "列餐廳/商店名稱欄位資料錯誤\n";
											status = false;
										}
										if (SHOP_BRANCH == "")
										{
											ErrMsg += "第" + data_row + "列分店/門市名稱欄位資料錯誤\n";
											status = false;
										}
										if (BUYER_NAME == "")
										{
											ErrMsg += "第" + data_row + "列發票抬頭欄位資料錯誤\n";
											status = false;
										}
										if (CORP_NO == "")
										{
											ErrMsg += "第" + data_row + "列統一發票欄位資料錯誤\n";
											status = false;
										}
										if (PRINCIPAL == "")
										{
											ErrMsg += "第" + data_row + "列負責人欄位資料錯誤\n";
											status = false;
										}
										if (SHOP_TEL == "")
										{
											ErrMsg += "第" + data_row + "列公司電話欄位資料錯誤\n";
											status = false;
										}
										if (CONTACT == "")
										{
											ErrMsg += "第" + data_row + "列聯絡人欄位資料錯誤\n";
											status = false;
										}
										if (CONTACT_TEL == "")
										{
											ErrMsg += "第" + data_row + "列聯絡人電話欄位資料錯誤\n";
											status = false;
										}
										if (CONTACT_EMAIL == "")
										{
											ErrMsg += "第" + data_row + "列聯絡人Email欄位資料錯誤\n";
											status = false;
										}
										if (CITY == "")
										{
											ErrMsg += "第" + data_row + "列分店縣市欄位資料錯誤\n";
											status = false;
										}
										if (COUNTRY == "")
										{
											ErrMsg += "第" + data_row + "列分店區域欄位資料錯誤\n";
											status = false;
										}
										if (ADDR == "")
										{
											ErrMsg += "第" + data_row + "列分店詳細地址欄位資料錯誤\n";
											status = false;
										}
										if (SHIP_CITY == "")
										{
											ErrMsg += "第" + data_row + "列送貨縣市欄位資料錯誤\n";
											status = false;
										}
										if (SHIP_COUNTRY == "")
										{
											ErrMsg += "第" + data_row + "列送貨區域欄位資料錯誤\n";
											status = false;
										}
										if (SHIP_ADDR == "")
										{
											ErrMsg += "第" + data_row + "列送貨詳細地址欄位資料錯誤\n";
											status = false;
										}
										if (ACCOUNT == "")
										{
											ErrMsg += "第" + data_row + "列帳號欄位資料錯誤\n";
											status = false;
										}
										if (PASSWORD == "")
										{
											ErrMsg += "第" + data_row + "列密碼欄位資料錯誤\n";
											status = false;
										}
										DeltaRow temp_md = new DeltaRow
										{
											newRow = new Dictionary<string, object>()
										};

										temp_md.newRow.Add("SHOP_STATUS", SHOP_STATUS);//分店狀態
										temp_md.newRow.Add("SHOP_NAME", SHOP_NAME);//分店名稱
										temp_md.newRow.Add("SHOP_BRANCH", SHOP_BRANCH);//分店名稱
										temp_md.newRow.Add("BUYER_NAME", BUYER_NAME);//發票抬頭
										temp_md.newRow.Add("CORP_NO", CORP_NO);//統一編號
										temp_md.newRow.Add("PRINCIPAL", PRINCIPAL);//負責人
										temp_md.newRow.Add("SHOP_TEL", SHOP_TEL);//公司電話
										temp_md.newRow.Add("CONTACT", CONTACT);//聯絡人
										temp_md.newRow.Add("CONTACT_TEL", CONTACT_TEL);//聯絡人電話
										temp_md.newRow.Add("CONTACT_EMAIL", CONTACT_EMAIL);//聯絡人Email
										temp_md.newRow.Add("CITY", CITY);//縣市
										temp_md.newRow.Add("COUNTRY", COUNTRY);//區域
										temp_md.newRow.Add("ADDR", ADDR);//詳細地址
										temp_md.newRow.Add("SHIP_CITY", SHIP_CITY);//送貨縣市
										temp_md.newRow.Add("SHIP_COUNTRY", SHIP_COUNTRY);//送貨區域
										temp_md.newRow.Add("SHIP_ADDR", SHIP_ADDR);//送貨詳細地址
										temp_md.newRow.Add("ACCOUNT", ACCOUNT);//帳號
										temp_md.newRow.Add("PASSWORD", PASSWORD);//密碼

										listDetail.Add(temp_md);
									}
									data_row++;
								}
							}
							//批次存檔
							if (ErrMsg == "" && status == true)
							{
								using (DbConnection conn = l_dbc.NewConnection())
								{
									string shop_crop_sql = @"SELECT * FROM GM_PUR_SHOP WHERE SHOP_ID= @shopID ";
									l_ht.Clear();
									l_ht.Add("@shopID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
									DataTable shop = l_dbc.FillDataTable(shop_crop_sql, l_ht);
									var ProudctGroupId = Convert.ToInt32(shop.Rows[0]["PRODUCT_GROUP_ID"]);
									var DeliveryTypeId = Convert.ToInt32(shop.Rows[0]["DELIVERY_TYPE_ID"]);
									var PaymentMethod = Convert.ToInt32(shop.Rows[0]["PAYMENT_METHOD"]);
									var shop_id = new List<string>();
									//建立連線
									DbTransaction trans;
									//建立交易序
									if (l_dbc.dataBaseType == DBController.DataBaseType.SQLServer)
									{
										trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted);
									}
									else
									{
										trans = conn.BeginTransaction();
									}

									try
									{
										for (var i = 0; i < listDetail.Count; i++)
										{
											if (listDetail[i].newRow["ACCOUNT"].ToString() != "")
											{
												var Status = listDetail[i].newRow["SHOP_STATUS"];
												var Shop_Name = listDetail[i].newRow["SHOP_NAME"];
												var Shop_Branch = listDetail[i].newRow["SHOP_BRANCH"];
												var Corp_No = listDetail[i].newRow["CORP_NO"];
												var Buyer_Name = listDetail[i].newRow["BUYER_NAME"];
												var Principal = listDetail[i].newRow["PRINCIPAL"];
												var Shop_Tel = listDetail[i].newRow["SHOP_TEL"];
												var Contact = listDetail[i].newRow["CONTACT"];
												var Contact_Tel = listDetail[i].newRow["CONTACT_TEL"];
												var Contact_Email = listDetail[i].newRow["CONTACT_EMAIL"];
												var Shop_City = listDetail[i].newRow["CITY"];
												var Shop_Country = listDetail[i].newRow["COUNTRY"];
												var Shop_Addr = listDetail[i].newRow["ADDR"];
												var Ship_City = listDetail[i].newRow["SHIP_CITY"];
												var Ship_Country = listDetail[i].newRow["SHIP_COUNTRY"];
												var Ship_Addr = listDetail[i].newRow["SHIP_ADDR"];
												var Account = listDetail[i].newRow["ACCOUNT"];
												var Password = listDetail[i].newRow["PASSWORD"];
												string strSalt = Guid.NewGuid().ToString("N");

												string strSha256PassWd = SHACryptoHelper.EncryptSHA256(strSalt + Password);

												string strSql_R = "SELECT PASS_NO FROM SYSPASMI WHERE PASS_NO = @strPassNo";

												l_ht.Clear();
												l_ht.Add("@strPassNo", new StructureSQLParameter(Account, SqlDbType.NVarChar));

												string result = l_dbc.DbExecuteScalar_Str(strSql_R, l_ht);
												if (result != null && result != "")
												{
													ErrMsg += result + "，此帳號已經註冊過";
													//dictResult.Add("Msg", "此帳號已經註冊過");
													dictResult.Add("MSG", ErrMsg);
													dictResult.Add("Result", "account_exists");
													trans.Rollback();
												}
												else
												{
													//string PRODUCT_GROUP_ID = "0";
													//string DELIVERY_TYPE_ID = "0";

													//string _shop_group_SQL = @"	SELECT top 1 M.PRODUCT_GROUP_ID
													//							FROM GM_SAL_PRODUCT_GROUP M
													//							WHERE 1=1
													//							AND M.IS_PRESET = '1'
													//							ORDER BY M.CRT_DATE";
													//l_ht.Clear();
													//string PRODUCT_GROUP_ID_RESULT = l_dbc.DbExecuteScalar_Str(_shop_group_SQL, l_ht, conn, trans);

													//string _shop_delivery_group_SQL = @"SELECT top 1 M.DELIVERY_GROUP_ID
													//									FROM GM_BAS_DELIVERY_GROUP M 
													//									WHERE 1=1
													//									AND M.IS_PRESET = '1'
													//									ORDER BY M.DELIVERY_GROUP_ID";
													//l_ht.Clear();
													//string DELIVERY_GROUP_ID_RESULT = l_dbc.DbExecuteScalar_Str(_shop_delivery_group_SQL, l_ht, conn, trans);

													//if (PRODUCT_GROUP_ID_RESULT != null && PRODUCT_GROUP_ID_RESULT != "")
													//{
													//	PRODUCT_GROUP_ID = PRODUCT_GROUP_ID_RESULT;
													//}

													//if (DELIVERY_GROUP_ID_RESULT != null && DELIVERY_GROUP_ID_RESULT != "")
													//{
													//	DELIVERY_TYPE_ID = DELIVERY_GROUP_ID_RESULT;
													//}

													//判斷：申辦分店時的發票資訊
													//if (Corp_Status.ToString() == "1")
													//{
													//	string shop_crop_sql = @"SELECT * FROM GM_PUR_SHOP WHERE SHOP_ID= @shopID ";
													//	l_ht.Clear();
													//	l_ht.Add("@shopID", new StructureSQLParameter(UserInfo.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
													//	DataTable shop = l_dbc.FillDataTable(shop_crop_sql, l_ht);
													//	Corp_No = shop.Rows[0]["SHOP_CORP_NO"].ToString();
													//	Buyer_Name = shop.Rows[0]["SHOP_BUYER_NA"].ToString();
													//}
													//判斷：申辦分店時的發票資訊、商品及配送資訊



													string insert_syspasmi_sql = @"	insert into [SYSPASMI] 
																						([pass_no], [pass_na], [pass_eng], [pass_wd], [pass_salt], [pass_code],
																						[pass_id], [dpd_no], [ros_no], [rob_no], [emp_no], [pass_type],[spe_code],
																						[e_mail], [SHOP_ID], [VENDOR_ID],[FLOWFLAG],[str_no],[start_date],[end_date],
																						[crt_no],[crt_date],[pwd_reset_date],[pwd_chg_date],[rol_no],[tel_m],[f_cnt],
																						[del_cd],[ldate],[fdate],[upd_no],[upd_date])
																						values(@strPassNo , @strPassNa , @strPassEng , @strPassWd , @strPassSalt , @strPassCode,
																								@strPassId , @strDpdNo , @strRosNo , @strRobNo , @strEmpNo , @strPassType, @strSpeCode , 
																								@strEmail , @strShopId , @strVendorId , @strFlowFlag , @strStrNo, @strStartDate , @strEndDate , 
																								@strCrtNo , @strCrtDate , @strPwdResetDate , @strPwdChgDate, @strRolNo , @strTelM , @strFcnt , 
																								@strDelCd , @strLDate , @strFDate , @strUpdNo , @strUpdDate)";
													l_ht.Clear();
													l_ht.Add("@strPassNo", new StructureSQLParameter(Account, SqlDbType.NVarChar));
													l_ht.Add("@strPassNa", new StructureSQLParameter(Shop_Name, SqlDbType.NVarChar));
													l_ht.Add("@strPassEng", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strPassWd", new StructureSQLParameter(strSha256PassWd, SqlDbType.NVarChar));
													l_ht.Add("@strPassSalt", new StructureSQLParameter(strSalt, SqlDbType.NVarChar));
													l_ht.Add("@strPassCode", new StructureSQLParameter("0", SqlDbType.NVarChar));
													l_ht.Add("@strPassId", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strDpdNo", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strRosNo", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strRobNo", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strEmpNo", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strPassType", new StructureSQLParameter("M", SqlDbType.NVarChar));
													l_ht.Add("@strSpeCode", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strEmail", new StructureSQLParameter(Contact_Email, SqlDbType.NVarChar));
													l_ht.Add("@strShopId", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strVendorId", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strFlowFlag", new StructureSQLParameter("3", SqlDbType.NVarChar));
													l_ht.Add("@strStrNo", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strStartDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
													l_ht.Add("@strEndDate", new StructureSQLParameter("2099-12-31 12:00:00.000", SqlDbType.NVarChar));
													l_ht.Add("@strCrtNo", new StructureSQLParameter(Shop_Name, SqlDbType.NVarChar));
													l_ht.Add("@strCrtDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
													l_ht.Add("@strPwdResetDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
													l_ht.Add("@strPwdChgDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
													l_ht.Add("@strRolNo", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strTelM", new StructureSQLParameter("", SqlDbType.NVarChar));
													l_ht.Add("@strFcnt", new StructureSQLParameter("0", SqlDbType.NVarChar));
													l_ht.Add("@strLDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
													l_ht.Add("@strFDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
													l_ht.Add("@strDelCd", new StructureSQLParameter("0", SqlDbType.NVarChar));
													l_ht.Add("@strUpdNo", new StructureSQLParameter(Shop_Name, SqlDbType.NVarChar));
													l_ht.Add("@strUpdDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
													l_dbc.DbExecuteNonQuery(insert_syspasmi_sql, l_ht, conn, trans);

													string insert_shop_sql = @"insert into [GM_PUR_SHOP] 
																				([SHOP_NAME],SHOP_BRANCH,[SHOP_MAIL],SHOP_CORP_NO,SHOP_BUYER_NA,SHOP_PRINCIPAL,SHOP_PRINCIPAL_TEL,SHOP_CONTACT,SHOP_CONTACT_TEL,SHOP_CITY,SHOP_COUNTRY,SHOP_ADDR,SHIP_CITY,SHIP_COUNTRY,SHIP_ADDR,PRODUCT_GROUP_ID,DELIVERY_TYPE_ID,PAYMENT_METHOD,SHOP_KIND,SHOP_TYPE,FARTHER_ID,STATUS,[IS_ON],[SHOP_AUDIT],[SHOP_AUDIT_DATE],[UPD_DATE],[UPD_NO],[CRT_DATE],[CRT_NO])
																				OUTPUT INSERTED.*
																				values(@strPassNa,@SHOP_BRANCH,@strEmail,@SHOP_CORP_NO,@SHOP_BUYER_NA,@SHOP_PRINCIPAL,@SHOP_PRINCIPAL_TEL,@SHOP_CONTACT,@SHOP_CONTACT_TEL,@SHOP_CITY,@SHOP_COUNTRY,@SHOP_ADDR,@SHIP_CITY,@SHIP_COUNTRY,@SHIP_ADDR,@strPRODUCT_GROUP_ID,@strDELIVERY_TYPE_ID,@PAYMENT_METHOD ,'02','02',@FARTHER_ID,@STATUS,'1','90',GETDATE(),@strUpdDate,@strUpdNo,@strCrtDate,@strCrtNo)";

													l_ht.Add("@SHOP_BRANCH", new StructureSQLParameter(Shop_Branch, SqlDbType.NVarChar));
													l_ht.Add("@strPRODUCT_GROUP_ID", new StructureSQLParameter(ProudctGroupId, SqlDbType.NVarChar));
													l_ht.Add("@strDELIVERY_TYPE_ID", new StructureSQLParameter(DeliveryTypeId, SqlDbType.NVarChar));
													l_ht.Add("@PAYMENT_METHOD", new StructureSQLParameter(PaymentMethod, SqlDbType.NVarChar));
													l_ht.Add("@SHOP_CORP_NO", new StructureSQLParameter(Corp_No, SqlDbType.NVarChar));
													l_ht.Add("@SHOP_BUYER_NA", new StructureSQLParameter(Buyer_Name, SqlDbType.NVarChar));
													l_ht.Add("@FARTHER_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
													l_ht.Add("@STATUS", new StructureSQLParameter(Status, SqlDbType.NVarChar));
													l_ht.Add("@SHOP_PRINCIPAL", new StructureSQLParameter(Principal, SqlDbType.NVarChar));
													l_ht.Add("@SHOP_PRINCIPAL_TEL", new StructureSQLParameter(Shop_Tel, SqlDbType.NVarChar));
													l_ht.Add("@SHOP_CONTACT", new StructureSQLParameter(Contact, SqlDbType.NVarChar));
													l_ht.Add("@SHOP_CONTACT_TEL", new StructureSQLParameter(Contact_Tel, SqlDbType.NVarChar));
													l_ht.Add("@SHOP_CITY", new StructureSQLParameter(Shop_City, SqlDbType.NVarChar));
													l_ht.Add("@SHOP_COUNTRY", new StructureSQLParameter(Shop_Country, SqlDbType.NVarChar));
													l_ht.Add("@SHOP_ADDR", new StructureSQLParameter(Shop_Addr, SqlDbType.NVarChar));
													l_ht.Add("@SHIP_CITY", new StructureSQLParameter(Ship_City, SqlDbType.NVarChar));
													l_ht.Add("@SHIP_COUNTRY", new StructureSQLParameter(Ship_Country, SqlDbType.NVarChar));
													l_ht.Add("@SHIP_ADDR", new StructureSQLParameter(Ship_Addr, SqlDbType.NVarChar));
													DataTable SHOP_RESULT = l_dbc.FillDataTable(conn, trans, insert_shop_sql, l_ht);
													l_ht.Add("@id", new StructureSQLParameter(SHOP_RESULT.Rows[0]["SHOP_ID"].ToString(), SqlDbType.NVarChar));

													string insert_audit_sql = @"insert into [GM_PLA_AUDIT] 
																					 ([ORIGIN_TYPE],[ORIGIN_ID],[ORIGIN_NA],[AUDIT_STATUS],[UPD_DATE],[UPD_NO],[CRT_DATE],[CRT_NO])
																					 values('2',@id ,@strPassNa,'90',@strUpdDate,@strUpdNo,@strCrtDate,@strCrtNo)";
													l_dbc.DbExecuteNonQuery(insert_audit_sql, l_ht, conn, trans);

													string update_syspasmi_sql = @"UPDATE [SYSPASMI] SET  [SHOP_ID]=@id WHERE PASS_NO=@strPassNo";
													l_dbc.DbExecuteNonQuery(update_syspasmi_sql, l_ht, conn, trans);
													shop_id.Add(SHOP_RESULT.Rows[0]["SHOP_ID"].ToString());

													//UserInfo l_user = new UserInfo(Account, Password, HttpContext.Session, ref l_Msg);
												}
											}

										}

										trans.Commit();
										try
										{
											foreach (var item2 in shop_id)
											{
												CallAPI(item2);

											}
										}
										catch (Exception ex)
										{
										}
										dictResult.Add("OK", "TRUE");
										string l_Msg = "";
									}
									catch (Exception ex)
									{
										try { if (trans.Connection != null) trans.Rollback(); } catch (Exception) { }
										dictResult.Add("MSG", ErrMsg);
										trans.Rollback();
										//l_Msg = ex.Message == null ? "NullException" : ex.Message;
									}
									finally
									{
										trans.Dispose();//釋放資源
									}
								}
							}
							else
							{
								dictResult.Add("FALSE", "FALSE");
								dictResult.Add("MSG", ErrMsg);
							}

						}
					}
				}
				catch (Exception e)
				{
					dictResult.Add("FALSE", "FALSE");
					//dictResult.Add("MSG", e.ToString());
				}
			}
			if (l_name == "GetProductGroup".ToUpper())
			{
				//var SHOP_ID = l_oldRow["SHOP_ID"];
				//明細SQL
				String l_SQL_D1 = @"Select M.PRODUCT_GROUP_ID as [KEY], M.PRODUCT_GROUP_NAME as [DESC] FROM GM_SAL_PRODUCT_GROUP M ORDER BY M.PRODUCT_GROUP_ID";

				l_ht.Clear();
				//l_ht.Add("@SHOP_ID", new StructureSQLParameter(SHOP_ID, SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			if (l_name == "GetShipMethod".ToUpper())
			{
				//var SHOP_ID = l_oldRow["SHOP_ID"];
				//明細SQL
				String l_SQL_D1 = @"Select M.DELIVERY_GROUP_ID as [KEY], M.DELIVERY_GROUP_NAME as [DESC] 
                            FROM GM_BAS_DELIVERY_GROUP M 
                            ORDER BY M.DELIVERY_GROUP_ID";

				l_ht.Clear();
				//l_ht.Add("@SHOP_ID", new StructureSQLParameter(SHOP_ID, SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			if (l_name == "GetPaymentMethod".ToUpper())
			{
				//var SHOP_ID = l_oldRow["SHOP_ID"];
				//明細SQL
				String l_SQL_D1 = @"SELECT A.CODE_NO as [KEY],A.CODE_TXT as [DESC]
                            FROM SYSCOMMI A
                            WHERE 1=1
                            AND A.COMM_NO = 'PAYMENT_METHOD'";

				l_ht.Clear();
				//l_ht.Add("@SHOP_ID", new StructureSQLParameter(SHOP_ID, SqlDbType.NVarChar));

				DataTable dt1 = l_dbc.FillDataTable(l_SQL_D1, l_ht);


				dictResult.Add("Result", "true");
				dictResult.Add("dt1", dt1);

				return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
			}
			if (l_name == "AddShip".ToUpper())
			{
				SqlConnection conn = new SqlConnection();
				conn.ConnectionString = l_dbc.ConnStr;
				SqlTransaction trans;
				conn.Open();
				trans = conn.BeginTransaction();
				var name = l_oldRow["name"];
				var tel = l_oldRow["tel"];
				var city = l_oldRow["city"];
				var country = l_oldRow["country"];
				var addr = l_oldRow["addr"];
				try
				{
					string insert_sql = @"INSERT INTO GM_PUR_SHOP_CONSIGNEE(CONSIGNEE_NAME,SHOP_ID,SHIP_CITY,SHIP_COUNTRY,SHIP_ADDR,SHIP_TEL,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
										OUTPUT INSERTED.*
										  VALUES(@name,@shopId,@city,@country,@addr,@tel,@UpdDate,@UpdNo,@CrtDate,@CrtNo)";
					l_ht.Clear();
					//UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID
					l_ht.Add("@name", new StructureSQLParameter(name, SqlDbType.NVarChar));
					l_ht.Add("@tel", new StructureSQLParameter(tel, SqlDbType.NVarChar));
					l_ht.Add("@city", new StructureSQLParameter(city, SqlDbType.NVarChar));
					l_ht.Add("@country", new StructureSQLParameter(country, SqlDbType.NVarChar));
					l_ht.Add("@addr", new StructureSQLParameter(addr, SqlDbType.NVarChar));
					l_ht.Add("@shopId", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
					l_ht.Add("@CrtNo", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
					l_ht.Add("@CrtDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
					l_ht.Add("@UpdNo", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
					l_ht.Add("@UpdDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
					//l_dbc.DbExecuteNonQuery(insert_sql, l_ht, conn, trans);
					DataTable dt1 = l_dbc.FillDataTable(conn, trans, insert_sql, l_ht);
					dictResult.Add("Result", "true");
					trans.Commit();

					try
					{
						CallAPI2(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, dt1.Rows[0]["CONSIGNEE_ID"].ToString());
					}
					catch (Exception ex)
					{
					}

				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
					trans.Rollback();
				}
				trans.Dispose();

			}
			if (l_name == "EditShip".ToUpper())
			{
				SqlConnection conn = new SqlConnection();
				conn.ConnectionString = l_dbc.ConnStr;
				SqlTransaction trans;
				conn.Open();
				trans = conn.BeginTransaction();
				var name = l_oldRow["name"];
				var tel = l_oldRow["tel"];
				var city = l_oldRow["city"];
				var country = l_oldRow["country"];
				var addr = l_oldRow["addr"];
				var CONSIGNEE_ID = l_oldRow["CONSIGNEE_ID"];
				try
				{
					string update_sql = @"
						UPDATE GM_PUR_SHOP_CONSIGNEE 
						SET CONSIGNEE_NAME = @name, SHIP_CITY = @city, SHIP_COUNTRY = @country,
						SHIP_ADDR = @addr, SHIP_TEL = @tel, UPD_DATE = @UpdDate, UPD_NO = @UpdNo
						WHERE SHOP_ID = @shopId AND CONSIGNEE_ID = @CONSIGNEE_ID
					";
					l_ht.Clear();
					//UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID
					l_ht.Add("@name", new StructureSQLParameter(name, SqlDbType.NVarChar));
					l_ht.Add("@tel", new StructureSQLParameter(tel, SqlDbType.NVarChar));
					l_ht.Add("@city", new StructureSQLParameter(city, SqlDbType.NVarChar));
					l_ht.Add("@country", new StructureSQLParameter(country, SqlDbType.NVarChar));
					l_ht.Add("@addr", new StructureSQLParameter(addr, SqlDbType.NVarChar));
					l_ht.Add("@shopId", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
					l_ht.Add("@CONSIGNEE_ID", new StructureSQLParameter(CONSIGNEE_ID, SqlDbType.NVarChar));
					l_ht.Add("@UpdNo", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
					l_ht.Add("@UpdDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
					l_dbc.DbExecuteNonQuery(update_sql, l_ht, conn, trans);
					dictResult.Add("Result", "true");
					trans.Commit();
				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);
					trans.Rollback();
				}
				trans.Dispose();

			}
			if (l_name == "GetShip".ToUpper())
			{

				try
				{
					string select_sql = @"SELECT *,CONVERT(NVARCHAR,upd_date,111) as DATE FROM GM_PUR_SHOP_CONSIGNEE WHERE SHOP_ID = @SHOP_ID ORDER BY CONSIGNEE_ID";
					l_ht.Clear();
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
					DataTable dt1 = l_dbc.FillDataTable(select_sql, l_ht);

					dictResult.Add("Result", "true");
					dictResult.Add("dt1", dt1);
					return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);

				}
			}
			if (l_name == "GetAssignShip".ToUpper())
			{
				var CONSIGNEE_ID = l_oldRow["CONSIGNEE_ID"];
				try
				{
					string select_sql = @"SELECT * FROM GM_PUR_SHOP_CONSIGNEE WHERE SHOP_ID = @SHOP_ID AND CONSIGNEE_ID = @CONSIGNEE_ID ORDER BY CONSIGNEE_ID";
					l_ht.Clear();
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
					l_ht.Add("@CONSIGNEE_ID", new StructureSQLParameter(CONSIGNEE_ID, SqlDbType.NVarChar));
					DataTable dt1 = l_dbc.FillDataTable(select_sql, l_ht);

					dictResult.Add("Result", "true");
					dictResult.Add("dt1", dt1);
					return new OkObjectResult(JsonConvert.SerializeObject(dictResult));
				}
				catch (Exception e)
				{
					dictResult.Add("Result", "false");
					dictResult.Add("Msg", e.Message + "--" + e.InnerException + "--" + e.StackTrace);

				}
			}
			if (l_name == "BatchAddShip".ToUpper())
			{
				//批次匯入分店資料
				JArray data_csv = (JArray)DeserializeInJson(l_oldRow["csvdata"]);

				string l_root = Path.GetFullPath("zTmpUp");
				string ErrMsg = "";//紀錄錯誤訊息
				bool status = true;
				List<DeltaRow> listDetail = new List<DeltaRow>();
				try
				{
					foreach (var item in data_csv)
					{
						string path = l_root + "\\" + item["TMP"];
						using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
						{
							//成功開啟excel
							//載入Excel檔案


							using (StreamReader sr = new StreamReader(fs, Encoding.GetEncoding(950), true))
							{

								if (sr.EndOfStream)
								{
									status = true;
								}
								var CONSIGNEE_NAME_ROW = 0;
								var SHIP_CITY_ROW = 0;
								var SHIP_COUNTRY_ROW = 0;
								var SHIP_ADDR_ROW = 0;
								var SHIP_TEL_ROW = 0;
								if (!sr.EndOfStream)
								{
									//List<string> title = new List<string>();
									var title = sr.ReadLine().Split(",");
									//找尋對應欄位位置 (a=欄位號碼)
									for (var a = 0; a < title.Length; a++)
									{
										if (title[a].IndexOf("連絡人") > -1)
										{
											CONSIGNEE_NAME_ROW = a;
										}
										else if (title[a].IndexOf("電話") > -1)
										{
											SHIP_TEL_ROW = a;
										}
										else if (title[a].IndexOf("收貨縣市") > -1)
										{
											SHIP_CITY_ROW = a;
										}
										else if (title[a].IndexOf("收貨區域") > -1)
										{
											SHIP_COUNTRY_ROW = a;
										}
										else if (title[a].IndexOf("收貨詳細地址") > -1)
										{
											SHIP_ADDR_ROW = a;
										}
									}
									//title.Add(sr.ReadLine());
									//string[] title = csv.ReadLine().Split();
								}
								var CONSIGNEE_NAME = "";
								var SHIP_CITY = "";
								var SHIP_COUNTRY = "";
								var SHIP_ADDR = "";
								var SHIP_TEL = "";
								var data_row = 2;
								while (!sr.EndOfStream)
								{
									var csvLine = sr.ReadLine();

									var rows = csvLine.Split(',');
									string check = csvLine != null || csvLine != "" ? csvLine.Replace(",", "") : "";
									if (rows.Length > 0 && check != "")
									{
										CONSIGNEE_NAME = rows[CONSIGNEE_NAME_ROW];
										SHIP_TEL = rows[SHIP_TEL_ROW];
										SHIP_CITY = rows[SHIP_CITY_ROW];
										SHIP_COUNTRY = rows[SHIP_COUNTRY_ROW];
										SHIP_ADDR = rows[SHIP_ADDR_ROW];
										if (CONSIGNEE_NAME == "")
										{
											ErrMsg += "第" + data_row + "列連絡人欄位資料錯誤\n";
											status = false;
										}
										if (SHIP_CITY == "")
										{
											ErrMsg += "第" + data_row + "列收貨縣市欄位資料錯誤\n";
											status = false;
										}
										if (SHIP_COUNTRY == "")
										{
											ErrMsg += "第" + data_row + "列收貨區域欄位資料錯誤\n";
											status = false;
										}
										if (SHIP_ADDR == "")
										{
											ErrMsg += "第" + data_row + "列收貨詳細地址欄位資料錯誤\n";
											status = false;
										}
										if (SHIP_TEL == "")
										{
											ErrMsg += "第" + data_row + "列電話欄位資料錯誤\n";
											status = false;
										}
										DeltaRow temp_md = new DeltaRow
										{
											newRow = new Dictionary<string, object>()
										};

										temp_md.newRow.Add("CONSIGNEE_NAME", CONSIGNEE_NAME);//連絡人
										temp_md.newRow.Add("SHIP_TEL", SHIP_TEL);//電話
										temp_md.newRow.Add("SHIP_CITY", SHIP_CITY);//出貨縣市
										temp_md.newRow.Add("SHIP_COUNTRY", SHIP_COUNTRY);//出貨區域
										temp_md.newRow.Add("SHIP_ADDR", SHIP_ADDR);//出貨詳細地址

										listDetail.Add(temp_md);
									}
									data_row++;
								}
							}
							//批次存檔
							if (ErrMsg == "" && status == true)
							{
								using (DbConnection conn = l_dbc.NewConnection())
								{
									//建立連線
									DbTransaction trans;
									//建立交易序
									if (l_dbc.dataBaseType == DBController.DataBaseType.SQLServer)
									{
										trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted);
									}
									else
									{
										trans = conn.BeginTransaction();
									}

									try
									{
										for (var i = 0; i < listDetail.Count; i++)
										{
											if (listDetail[i].newRow["CONSIGNEE_NAME"].ToString() != "")
											{
												var Consignee_Name = listDetail[i].newRow["CONSIGNEE_NAME"];
												var Ship_Tel = listDetail[i].newRow["SHIP_TEL"];
												var Ship_City = listDetail[i].newRow["SHIP_CITY"];
												var Ship_Country = listDetail[i].newRow["SHIP_COUNTRY"];
												var Ship_Addr = listDetail[i].newRow["SHIP_ADDR"];

												string insert_sql = @"INSERT INTO GM_PUR_SHOP_CONSIGNEE(CONSIGNEE_NAME,SHOP_ID,SHIP_CITY,SHIP_COUNTRY,SHIP_ADDR,SHIP_TEL,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
										  VALUES(@name,@shopId,@city,@country,@addr,@tel,@UpdDate,@UpdNo,@CrtDate,@CrtNo)";
												l_ht.Clear();
												//UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID
												l_ht.Add("@name", new StructureSQLParameter(Consignee_Name, SqlDbType.NVarChar));
												l_ht.Add("@city", new StructureSQLParameter(Ship_City, SqlDbType.NVarChar));
												l_ht.Add("@country", new StructureSQLParameter(Ship_Country, SqlDbType.NVarChar));
												l_ht.Add("@addr", new StructureSQLParameter(Ship_Addr, SqlDbType.NVarChar));
												l_ht.Add("@tel", new StructureSQLParameter("0" + Ship_Tel, SqlDbType.NVarChar));
												l_ht.Add("@shopId", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
												l_ht.Add("@CrtNo", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
												l_ht.Add("@CrtDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
												l_ht.Add("@UpdNo", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO, SqlDbType.NVarChar));
												l_ht.Add("@UpdDate", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), SqlDbType.NVarChar));
												l_dbc.DbExecuteNonQuery(insert_sql, l_ht, conn, trans);
											}
										}
										string l_Msg = "";
										dictResult.Add("OK", "TRUE");
										trans.Commit();
									}
									catch (Exception ex)
									{
										try { if (trans.Connection != null) trans.Rollback(); } catch (Exception) { }
										dictResult.Add("MSG", ErrMsg);
										trans.Rollback();
										//l_Msg = ex.Message == null ? "NullException" : ex.Message;
									}
									finally
									{
										trans.Dispose();//釋放資源
									}
								}
							}

						}
					}
				}
				catch (Exception e)
				{
					dictResult.Add("FALSE", "FALSE");
					//dictResult.Add("MSG", e.ToString());
				}
			}
			if (l_name == "DeleteShip".ToUpper())
			{
				var CONSIGNEE_ID = l_oldRow["CONSIGNEE_ID"];
				string delete_sql = @"DELETE FROM GM_PUR_SHOP_CONSIGNEE WHERE CONSIGNEE_ID =@CONSIGNEE_ID";
				l_ht.Add("@CONSIGNEE_ID", new StructureSQLParameter(CONSIGNEE_ID, SqlDbType.NVarChar));
				l_dbc.DbExecuteNonQuery(delete_sql, l_ht);
				dictResult.Add("Result", "true");
			}

			if (l_name == "EditShopByMyself".ToUpper())
			{
				try
				{
					var data = DeserializeInJson(l_oldRow["data"]).ToString();
					String l_SQL_D1 = @"UPDATE GM_PUR_SHOP SET 
SHOP_PRINCIPAL=@SHOP_PRINCIPAL,
SHOP_PRINCIPAL_TEL=@SHOP_PRINCIPAL_TEL,
SHOP_CONTACT=@SHOP_CONTACT,
SHOP_CONTACT_TEL=@SHOP_CONTACT_TEL,
SHOP_MAIL=@SHOP_MAIL,
SHOP_CITY=@SHOP_CITY,
SHOP_COUNTRY=@SHOP_COUNTRY,
SHOP_ADDR=@SHOP_ADDR,
SHIP_CITY=@SHIP_CITY,
SHIP_COUNTRY=@SHIP_COUNTRY,
SHIP_ADDR=@SHIP_ADDR
WHERE SHOP_ID = @SHOP_ID";
					SHOP_DATA data1 = JsonConvert.DeserializeObject<SHOP_DATA>(data);
					l_ht.Clear();
					l_ht.Add("@SHOP_ID", new StructureSQLParameter(UserInfo_fronted.getUserInfo(HttpContext.Session).SHOP_ID, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_PRINCIPAL", new StructureSQLParameter(data1.SHOP_PRINCIPAL != null ? data1.SHOP_PRINCIPAL : "", SqlDbType.NVarChar));
					l_ht.Add("@SHOP_PRINCIPAL_TEL", new StructureSQLParameter(data1.SHOP_PRINCIPAL_TEL != null ? data1.SHOP_PRINCIPAL_TEL : "", SqlDbType.NVarChar));
					l_ht.Add("@SHOP_CONTACT", new StructureSQLParameter(data1.SHOP_CONTACT != null ? data1.SHOP_CONTACT : "", SqlDbType.NVarChar));
					l_ht.Add("@SHOP_CONTACT_TEL", new StructureSQLParameter(data1.SHOP_CONTACT_TEL != null ? data1.SHOP_CONTACT_TEL : "", SqlDbType.NVarChar));
					l_ht.Add("@SHOP_MAIL", new StructureSQLParameter(data1.SHOP_MAIL != null ? data1.SHOP_MAIL : "", SqlDbType.NVarChar));
					l_ht.Add("@SHOP_CITY", new StructureSQLParameter(data1.SHOP_CITY, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_COUNTRY", new StructureSQLParameter(data1.SHOP_COUNTRY, SqlDbType.NVarChar));
					l_ht.Add("@SHOP_ADDR", new StructureSQLParameter(data1.SHOP_ADDR, SqlDbType.NVarChar));
					l_ht.Add("@SHIP_CITY", new StructureSQLParameter(data1.SHIP_CITY, SqlDbType.NVarChar));
					l_ht.Add("@SHIP_COUNTRY", new StructureSQLParameter(data1.SHIP_COUNTRY, SqlDbType.NVarChar));
					l_ht.Add("@SHIP_ADDR", new StructureSQLParameter(data1.SHIP_ADDR, SqlDbType.NVarChar));

					l_dbc.DbExecuteNonQuery(l_SQL_D1, l_ht);
					dictResult.Add("Result", "true");
					dictResult.Add("dt1", "更改成功");
				}
				catch (Exception ex)
				{
					var msg = ex.ToString();
					dictResult.Add("Result", "false");
					dictResult.Add("dt1", msg);
				}

			}
			return new OkObjectResult(dictResult);
		}

		public string CallAPI(string shop_id)
		{
			string _clientid = _config.GetValue<string>("ProgramPrj:Type");

			//if (_clientid == "3")
			//{
			//	return "";
			//}

			Hashtable ht = new Hashtable();
			DBController dbc = new DBController();
			string _sql = @"SELECT M.*
, CONVERT(varchar, AUDIT_RECIEVE_DATE, 111) AS AUDIT_RECIEVE_DATE1 , CONVERT(varchar, AUDIT_DATE, 111) AS AUDIT_DATE1 
,P.PASS_NA,P.PASS_NO
,M1.AUDIT_DATE,M1.AUDIT_RECIEVE_DATE,M1.AUDIT_STATUS,M1.AUDIT_ID
,C.CODE_TXT AS ORIGIN_TYPE_2 , D.CODE_TXT AS AUDIT_STATUS_2
,M2.PRODUCT_GROUP_NAME,M3.DELIVERY_GROUP_NAME
FROM GM_PUR_SHOP M
LEFT JOIN GM_PLA_AUDIT M1 ON M.SHOP_ID = M1.ORIGIN_ID AND ORIGIN_TYPE = '2'
LEFT JOIN SYSPASMI P on  M.SHOP_ID = P.SHOP_ID 
LEFT JOIN SYSCOMMI D on (D.comm_no = 'FLOWFLAG' and M1.AUDIT_STATUS = D.code_no )
LEFT JOIN SYSCOMMI C on(C.comm_no = 'ORIGIN_TYPE' and C.code_no = M1.ORIGIN_TYPE)
LEFT JOIN GM_SAL_PRODUCT_GROUP M2 ON M.PRODUCT_GROUP_ID = M2.PRODUCT_GROUP_ID
LEFT JOIN GM_BAS_DELIVERY_GROUP M3 ON M.DELIVERY_TYPE_ID = M3.DELIVERY_GROUP_ID
WHERE 1=1 
and M.shop_id = @shop_id
ORDER BY M1.AUDIT_DATE DESC";
			ht.Clear();
			ht.Add("@shop_id", new StructureSQLParameter(shop_id, SqlDbType.NVarChar));
			DataTable shop = dbc.FillDataTable(_sql, ht);

			if (shop.Rows.Count > 0)
			{
				Member Member = new Member();
				Member.CUSTOMER_NAME = shop.Rows[0]["SHOP_BUYER_NA"].ToString();
				Member.CORP_ID_ID = shop.Rows[0]["SHOP_CORP_NO"].ToString();
				//Member.CUSTOMER_TYPE = "";
				//Member.CHANNEL_CODE = "";

				Member.CONSIGNEE_NAME = shop.Rows[0]["SHOP_CONTACT"].ToString();
				Member.ADDR = shop.Rows[0]["SHIP_CITY"].ToString() + shop.Rows[0]["SHIP_COUNTRY"].ToString() + shop.Rows[0]["SHIP_ADDR"].ToString();
				Member.TEL = shop.Rows[0]["SHOP_CONTACT_TEL"].ToString();
				Member.CELL_PHONE = shop.Rows[0]["SHOP_TEL"].ToString();
				Member.CUSTOMER_ID = "";
				Member.CONSIGNEE_ID = "";
				//var serializer = new JavaScriptSerializer();

				string _sql_new = @"select top 1 a.BTY_CUSTOMER_ID,a.SHOP_CORP_NO,a.SHOP_ID
from GM_PUR_SHOP A
where 1=1
and (A.SHOP_ID = @SHOP_ID or A.FARTHER_ID = @SHOP_ID)
and SHOP_CORP_NO = @SHOP_CORP_NO
and BTY_CUSTOMER_ID is not null";

				ht.Clear();
				ht.Add("@shop_id", new StructureSQLParameter(shop.Rows[0]["FARTHER_ID"].ToString(), SqlDbType.NVarChar));
				ht.Add("@SHOP_CORP_NO", new StructureSQLParameter(shop.Rows[0]["SHOP_CORP_NO"].ToString(), SqlDbType.NVarChar));

				DataTable shop2 = dbc.FillDataTable(_sql_new, ht);
				if (shop2.Rows.Count > 0)
				{
					Member.CUSTOMER_ID = shop2.Rows[0]["BTY_CUSTOMER_ID"].ToString();
				}

				//return "1";

				List<Member> List = new List<Member>();
				List.Add(Member);
				var jsonText = Newtonsoft.Json.JsonConvert.SerializeObject(List);

				WebClient client = new WebClient();
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
				client.Encoding = Encoding.UTF8;
				client.Headers.Add(HttpRequestHeader.ContentType, "application/json");
                // 1. 註解掉原本連線的那行
                // var api_response = Encoding.UTF8.GetString(client.UploadData("https://isn.sinon.com.tw/...", ...));

                // 2. 假資料，騙過後面的程式
                var api_response = "{\"ReturnCode\":\"0000\", \"ReturnMsg\":\"測試模式假裝成功\"}";


                reponsed msg = new reponsed();

				msg = JsonConvert.DeserializeObject<List<reponsed>>(api_response).FirstOrDefault();
				if (msg.RESPONSECODE == "200")
				{

					ht.Clear();
					ht.Add("@SHOP_ID", new StructureSQLParameter(shop_id, SqlDbType.NVarChar));
					ht.Add("@CUSTOMER_ID", new StructureSQLParameter(msg.CUSTOMER_ID, SqlDbType.NVarChar));
					ht.Add("@CUSTOMER_NO", new StructureSQLParameter(msg.CUSTOMER_NO, SqlDbType.NVarChar));
					ht.Add("@CONSIGNEE_ID", new StructureSQLParameter(msg.CONSIGNEE_ID, SqlDbType.NVarChar));
					string Update_SHOP = @"UPDATE GM_PUR_SHOP SET BTY_CUSTOMER_ID = @CUSTOMER_ID 
												, BTY_CONSIGNEE_ID = @CONSIGNEE_ID 
												, SHOP_NO = @CUSTOMER_NO 
												WHERE 1=1 AND SHOP_ID = @SHOP_ID";
					int Update_SHOP_STATUS = dbc.DbExecuteNonQuery(Update_SHOP, ht);

					string MIS_sql = @"INSERT INTO MIS_LOG(MIS_LOG_MSG,MIS_LOG_TYPE,UPD_DATE,UPD_NO,CRT_DATE,CRT_NO)
								   VALUES(@MSG,'修改客戶資料(前台)',GETDATE(),@USER,GETDATE(),@USER)";
					ht.Clear();
					//ht.Add("@ORDER_ID", new StructureSQLParameter(ORDER_ID, SqlDbType.NVarChar));
					ht.Add("@MSG", new StructureSQLParameter(api_response, SqlDbType.NVarChar));
					//ht.Add("@ORDER_STATUS", new StructureSQLParameter(ORDER.Rows[0]["STATUS"].ToString(), SqlDbType.NVarChar));
					ht.Add("@USER", new StructureSQLParameter(UserInfo.getUserInfo(HttpContext.Session).PASS_NA, SqlDbType.NVarChar));
					dbc.DbExecuteNonQuery(MIS_sql, ht);

					//string Get_Check_Update = "UPDATE GM_PLA_AUDIT SET AUDIT_STATUS = @AUDIT_STATUS , AUDIT_DATE = @AUDIT_DATE WHERE 1=1 AND AUDIT_ID = @AUDIT_ID";
					//string Get_Check_UpdateShop = "UPDATE GM_PUR_SHOP SET SHOP_AUDIT_DATE = @AUDIT_DATE , SHOP_AUDIT = @AUDIT_STATUS  WHERE 1=1 AND  SHOP_ID = @SHOP_ID ";
					//string Get_Check_UpdateShopFlag = "UPDATE SYSPASMI SET FLOWFLAG = @FLOWFLAG  WHERE 1=1 AND SHOP_ID = @SHOP_ID";
					//ht.Clear();
					//ht.Add("@AUDIT_STATUS", new StructureSQLParameter("90", SqlDbType.NVarChar));
					//ht.Add("@AUDIT_ID", new StructureSQLParameter(shop.Rows[0]["AUDIT_ID"], SqlDbType.Int));
					//ht.Add("@AUDIT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), SqlDbType.DateTime));
					//ht.Add("@SHOP_ID", new StructureSQLParameter(shop_id, SqlDbType.NVarChar));
					//ht.Add("@FLOWFLAG", new StructureSQLParameter("3", SqlDbType.NVarChar));
					//int Get_CheckUpdate = dbc.DbExecuteNonQuery(Get_Check_Update, ht);
					//int Get_CheckUpdateShop = dbc.DbExecuteNonQuery(Get_Check_UpdateShop, ht);
					//int Get_CheckUpdateShopFlag = dbc.DbExecuteNonQuery(Get_Check_UpdateShopFlag, ht);
					// && Get_CheckUpdate > 1 && Get_CheckUpdateShop > 1 && Get_CheckUpdateShopFlag > 1
					if (Update_SHOP_STATUS >= 1)
					{
						return "1";

					}

				}
				else
				{
					return msg.STATUSMSG;
				}
			}
			else
			{
			}

			return "0";
		}

		public string CallAPI2(string shop_id, string CONSIGNEE_ID)
		{
			string _clientid = _config.GetValue<string>("ProgramPrj:Type");

			if (_clientid == "3")
			{
				return "";
			}

			Hashtable ht = new Hashtable();
			DBController dbc = new DBController();
			string _sql = @"select A.CONSIGNEE_NAME,A.SHIP_CITY,A.SHIP_COUNTRY,A.SHIP_COUNTRY,A.SHIP_ADDR
,A.SHIP_TEL
,B.BTY_CUSTOMER_ID,B.SHOP_NAME,B.SHOP_CORP_NO,B.SHOP_CONTACT, B.SHOP_BUYER_NA
from GM_PUR_SHOP_CONSIGNEE A
join GM_PUR_SHOP B on A.SHOP_ID =B.SHOP_ID
where 1=1
and a.CONSIGNEE_ID = @CONSIGNEE_ID
and a.SHOP_ID = @SHOP_ID";
			ht.Clear();
			ht.Add("@SHOP_ID", new StructureSQLParameter(shop_id, SqlDbType.NVarChar));
			ht.Add("@CONSIGNEE_ID", new StructureSQLParameter(CONSIGNEE_ID, SqlDbType.NVarChar));

			DataTable shop = dbc.FillDataTable(_sql, ht);

			if (shop.Rows.Count > 0)
			{
				Member Member = new Member();
				Member.CUSTOMER_NAME = shop.Rows[0]["SHOP_BUYER_NA"].ToString();
				Member.CORP_ID_ID = shop.Rows[0]["SHOP_CORP_NO"].ToString();
				//Member.CUSTOMER_TYPE = "";
				//Member.CHANNEL_CODE = "";

				Member.CONSIGNEE_NAME = shop.Rows[0]["CONSIGNEE_NAME"].ToString();
				Member.ADDR = shop.Rows[0]["SHIP_CITY"].ToString() + shop.Rows[0]["SHIP_COUNTRY"].ToString() + shop.Rows[0]["SHIP_ADDR"].ToString();
				Member.TEL = shop.Rows[0]["SHIP_TEL"].ToString();
				Member.CELL_PHONE = "";
				Member.CUSTOMER_ID = shop.Rows[0]["BTY_CUSTOMER_ID"].ToString();
				Member.CONSIGNEE_ID = "";
				//var serializer = new JavaScriptSerializer();
				List<Member> List = new List<Member>();
				List.Add(Member);
				var jsonText = Newtonsoft.Json.JsonConvert.SerializeObject(List);

				WebClient client = new WebClient();
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
				client.Encoding = Encoding.UTF8;
				client.Headers.Add(HttpRequestHeader.ContentType, "application/json");
                //var api_response = Encoding.UTF8.GetString(client.UploadData("http://isn.sinon.com.tw/api/API_UP_CMS_CUSTOMER", "POST", Encoding.UTF8.GetBytes(jsonText)));
                // 2. 假資料，騙過後面的程式
                var api_response = "{\"ReturnCode\":\"0000\", \"ReturnMsg\":\"測試模式假裝成功\"}";

                reponsed msg = new reponsed();

				msg = JsonConvert.DeserializeObject<List<reponsed>>(api_response).FirstOrDefault();
				if (msg.RESPONSECODE == "200")
				{

					ht.Clear();
					ht.Add("@SHOP_ID", new StructureSQLParameter(shop_id, SqlDbType.NVarChar));
					ht.Add("@CONSIGNEE_ID", new StructureSQLParameter(CONSIGNEE_ID, SqlDbType.NVarChar));

					ht.Add("@BTY_CUSTOMER_ID", new StructureSQLParameter(msg.CUSTOMER_ID, SqlDbType.NVarChar));
					ht.Add("@BTY_CONSIGNEE_ID", new StructureSQLParameter(msg.CONSIGNEE_ID, SqlDbType.NVarChar));
					string Update_SHOP = @"UPDATE GM_PUR_SHOP_CONSIGNEE SET BTY_CUSTOMER_ID = @BTY_CUSTOMER_ID 
												, BTY_CONSIGNEE_ID = @BTY_CONSIGNEE_ID 
												WHERE 1=1 AND SHOP_ID = @SHOP_ID AND CONSIGNEE_ID = @CONSIGNEE_ID";
					int Update_SHOP_STATUS = dbc.DbExecuteNonQuery(Update_SHOP, ht);

					//string Get_Check_Update = "UPDATE GM_PLA_AUDIT SET AUDIT_STATUS = @AUDIT_STATUS , AUDIT_DATE = @AUDIT_DATE WHERE 1=1 AND AUDIT_ID = @AUDIT_ID";
					//string Get_Check_UpdateShop = "UPDATE GM_PUR_SHOP SET SHOP_AUDIT_DATE = @AUDIT_DATE , SHOP_AUDIT = @AUDIT_STATUS  WHERE 1=1 AND  SHOP_ID = @SHOP_ID ";
					//string Get_Check_UpdateShopFlag = "UPDATE SYSPASMI SET FLOWFLAG = @FLOWFLAG  WHERE 1=1 AND SHOP_ID = @SHOP_ID";
					//ht.Clear();
					//ht.Add("@AUDIT_STATUS", new StructureSQLParameter("90", SqlDbType.NVarChar));
					//ht.Add("@AUDIT_ID", new StructureSQLParameter(shop.Rows[0]["AUDIT_ID"], SqlDbType.Int));
					//ht.Add("@AUDIT_DATE", new StructureSQLParameter(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), SqlDbType.DateTime));
					//ht.Add("@SHOP_ID", new StructureSQLParameter(shop_id, SqlDbType.NVarChar));
					//ht.Add("@FLOWFLAG", new StructureSQLParameter("3", SqlDbType.NVarChar));
					//int Get_CheckUpdate = dbc.DbExecuteNonQuery(Get_Check_Update, ht);
					//int Get_CheckUpdateShop = dbc.DbExecuteNonQuery(Get_Check_UpdateShop, ht);
					//int Get_CheckUpdateShopFlag = dbc.DbExecuteNonQuery(Get_Check_UpdateShopFlag, ht);
					// && Get_CheckUpdate > 1 && Get_CheckUpdateShop > 1 && Get_CheckUpdateShopFlag > 1
					if (Update_SHOP_STATUS >= 1)
					{
						return "1";

					}

				}
				else
				{
					return msg.STATUSMSG;
				}
			}
			else
			{
			}

			return "0";
		}

		public class reponsed
		{
			public string RESPONSECODE { get; set; }
			public string STATUSMSG { get; set; }
			public string CUSTOMER_ID { get; set; }
			public string CUSTOMER_NO { get; set; }
			public string CONSIGNEE_ID { get; set; }
			public string DESCRPITION { get; set; }

		}
		public class Member
		{
			public string CUSTOMER_NAME { get; set; }
			public string CORP_ID_ID { get; set; }
			public string CUSTOMER_TYPE { get; set; }
			public string CHANNEL_CODE { get; set; }
			public string CONSIGNEE_NAME { get; set; }
			public string ADDR { get; set; }
			public string TEL { get; set; }
			public string CELL_PHONE { get; set; }
			public string CUSTOMER_ID { get; set; }
			public string CONSIGNEE_ID { get; set; }
		}

		public static object DeserializeInJson(object obj)
		{
			var SerObj = JsonConvert.SerializeObject(obj);
			var DesObj = JsonConvert.DeserializeObject(SerObj);

			return DesObj;
		}
		public class SHOP_DATA
		{
			public string STATUS { get; set; }
			public string SHOP_NAME { get; set; }
			public string SHOP_BRANCH { get; set; }
			public string CORP_STATUS { get; set; }
			public string SHOP_CORP_NO { get; set; }
			public string SHOP_BUYER_NA { get; set; }
			public string GROUP_STATUS { get; set; }
			public int PRODUCT_GROUP_ID { get; set; }
			public int DELIVERY_TYPE_ID { get; set; }
			public int PAYMENT_METHOD { get; set; }
			public string SHOP_PRINCIPAL { get; set; }
			public string SHOP_PRINCIPAL_TEL { get; set; }
			public string SHOP_CONTACT { get; set; }
			public string SHOP_CONTACT_TEL { get; set; }
			public string SHOP_MAIL { get; set; }
			public string SHOP_CITY { get; set; }
			public string SHOP_COUNTRY { get; set; }
			public string SHOP_ADDR { get; set; }
			public string SHIP_CITY { get; set; }
			public string SHIP_COUNTRY { get; set; }
			public string SHIP_ADDR { get; set; }
			public string PASS_NO { get; set; }
			public string PASS_WD { get; set; }
			public string PRICE_DISPLAY { get; set; }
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
