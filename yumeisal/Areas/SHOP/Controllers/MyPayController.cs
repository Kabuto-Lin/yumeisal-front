using KSIKernel_Core;
using KSIKernel_Core.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security;
using System.Text.Json;
using System.Web;
using yumeisal.App_Libs;
using yumeisal.Areas.SHOP.Models;
using static yumeisal.Areas.SHOP.Models.ProductModel;

namespace yumeisal.Areas.SHOP.Controllers
{
    [ApiController]
    [Route("api/PaymentCallBack")]
    public class MyPayController : ControllerBase
    {
        DBController l_db = new DBController();
        Hashtable l_ht = new Hashtable(); //創建一個Hashtable

        MyLogger myUserlogger = new MyLogger(LoggerType.SYSTEM, "MKFMYPAYRTT");

        [HttpPost]
        public int Post()
        {

            var form = Request.ReadFormAsync().Result;
            myUserlogger.WriteLog(LogType.Info, form["uid"].ToString() + "," + form["retmsg"].ToString());
            try
            {
                MKFMYPAYRTT data = new MKFMYPAYRTT()
                {
                    a_key = form["key"].ToString() ?? "",
                    prc = form["prc"].ToString() ?? "",
                    cardno = form["cardno"].ToString(),
                    acode = form["acode"].ToString(),
                    order_id = form["order_id"].ToString(),
                    user_id = form["user_id"].ToString(),
                    uid = form["uid"].ToString(),
                    cost = Convert.ToDecimal(form["cost"].ToString() == "" ? "0" : form["cost"].ToString()),
                    currency = form["currency"].ToString(),
                    actual_cost = Convert.ToDecimal(form["actual_cost"].ToString() == "" ? "0" : form["actual_cost"].ToString()),
                    actual_currency = form["actual_currency"].ToString(),
                    love_cost = Convert.ToDecimal(form["love_cost"].ToString() == "" ? "0" : form["love_cost"].ToString()),
                    retmsg = form["retmsg"].ToString(),
                    pfn = form["pfn"].ToString(),
                    finishtime = Convert.ToDateTime(form["finishtime"].ToString() == "" ? DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") : DateTime.ParseExact(form["finishtime"].ToString(), "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture).ToString("yyyy/MM/dd HH:mm:ss")),
                    payment_name = form["payment_name"].ToString(),
                    nois = Convert.ToInt32(form["nois"].ToString() == "" ? "0" : form["nois"].ToString()),
                    group_id = Convert.ToInt32(form["group_id"].ToString() == "" ? "0" : form["group_id"].ToString()),
                    echo_0 = form["echo_0"].ToString(),
                    echo_1 = form["echo_1"].ToString(),
                    echo_2 = form["echo_2"].ToString(),
                    echo_3 = form["echo_3"].ToString(),
                    echo_4 = form["echo_4"].ToString(),
                    CRT_NO = "API",
                    CRT_DATE = DateTime.Now,
                    UPD_DATE = DateTime.Now,
                    UPD_NO = "API"
                };

                string sql = @" INSERT INTO MKFMYPAYRTT(A_KEY
                                ,PRC,CARDNO,ACODE,ORDER_ID,USER_ID,UID,COST
                                ,CURRENCY,ACTUAL_COST,ACTUAL_CURRENCY,LOVE_COST
                                ,RETMSG,PFN,FINISHTIME,PAYMENT_NAME,NOIS,GROUP_ID,ECHO_0
                                ,ECHO_1,ECHO_2,ECHO_3,ECHO_4,UPD_NO,UPD_DATE,CRT_NO,CRT_DATE) 
                                VALUES(@A_KEY
                                ,@PRC,@CARDNO,@ACODE,@ORDER_ID,@USER_ID,@UID,@COST
                                ,@CURRENCY,@ACTUAL_COST,@ACTUAL_CURRENCY,@LOVE_COST
                                ,@RETMSG,@PFN,@FINISHTIME,@PAYMENT_NAME,@NOIS,@GROUP_ID,@ECHO_0
                                ,@ECHO_1,@ECHO_2,@ECHO_3,@ECHO_4,@UPD_NO,GETDATE(),@CRT_NO,GETDATE()) ";

                try
                {
                    l_ht.Clear();
                    l_ht.Add("@A_KEY", new StructureSQLParameter(data.a_key, SqlDbType.NVarChar));
                    l_ht.Add("@PRC", new StructureSQLParameter(data.prc, SqlDbType.NVarChar));
                    l_ht.Add("@CARDNO", new StructureSQLParameter(data.cardno, SqlDbType.NVarChar));
                    l_ht.Add("@ACODE", new StructureSQLParameter(data.acode, SqlDbType.NVarChar));
                    l_ht.Add("@ORDER_ID", new StructureSQLParameter(data.order_id, SqlDbType.NVarChar));
                    l_ht.Add("@USER_ID", new StructureSQLParameter(data.user_id, SqlDbType.NVarChar));
                    l_ht.Add("@UID", new StructureSQLParameter(data.uid, SqlDbType.NVarChar));
                    l_ht.Add("@COST", new StructureSQLParameter(data.cost, SqlDbType.NVarChar));
                    l_ht.Add("@CURRENCY", new StructureSQLParameter(data.currency, SqlDbType.NVarChar));
                    l_ht.Add("@ACTUAL_COST", new StructureSQLParameter(data.actual_cost, SqlDbType.NVarChar));
                    l_ht.Add("@ACTUAL_CURRENCY", new StructureSQLParameter(data.actual_currency, SqlDbType.NVarChar));
                    l_ht.Add("@LOVE_COST", new StructureSQLParameter(data.love_cost, SqlDbType.NVarChar));
                    l_ht.Add("@RETMSG", new StructureSQLParameter(data.retmsg, SqlDbType.NVarChar));
                    l_ht.Add("@PFN", new StructureSQLParameter(data.pfn, SqlDbType.NVarChar));
                    l_ht.Add("@FINISHTIME", new StructureSQLParameter(data.finishtime, SqlDbType.NVarChar));
                    l_ht.Add("@PAYMENT_NAME", new StructureSQLParameter(data.payment_name, SqlDbType.NVarChar));
                    l_ht.Add("@NOIS", new StructureSQLParameter(data.nois, SqlDbType.NVarChar));
                    l_ht.Add("@GROUP_ID", new StructureSQLParameter(data.group_id, SqlDbType.NVarChar));
                    l_ht.Add("@ECHO_0", new StructureSQLParameter(data.echo_0, SqlDbType.NVarChar));
                    l_ht.Add("@ECHO_1", new StructureSQLParameter(data.echo_1, SqlDbType.NVarChar));
                    l_ht.Add("@ECHO_2", new StructureSQLParameter(data.echo_2, SqlDbType.NVarChar));
                    l_ht.Add("@ECHO_3", new StructureSQLParameter(data.echo_3, SqlDbType.NVarChar));
                    l_ht.Add("@ECHO_4", new StructureSQLParameter(data.echo_4, SqlDbType.NVarChar));
                    l_ht.Add("@UPD_NO", new StructureSQLParameter(data.UPD_NO, SqlDbType.NVarChar));
                    l_ht.Add("@UPD_DATE", new StructureSQLParameter(data.UPD_DATE, SqlDbType.NVarChar));
                    l_ht.Add("@CRT_NO", new StructureSQLParameter(data.CRT_NO, SqlDbType.NVarChar));
                    l_ht.Add("@CRT_DATE", new StructureSQLParameter(data.CRT_DATE, SqlDbType.NVarChar));

                    l_db.DbExecuteNonQuery(sql, l_ht);

                    string OrderID = data.order_id;

                    ProductModel.OrderHeads OrderHeads = new ProductModel.OrderHeads();
                    ProductModel Model = new ProductModel();
                    OrderHeads = Model.getSaleOrderHeadsFromOrderNo(OrderID);
                    var NotifyMsg = "";
                    if(OrderHeads.PAYMENT_USE != "00")
                    {
                        switch (data.prc) {
                            //付款成功
                            case "250":
                                if(OrderHeads.PAYMENT_USE == "4")
                                {
                                    Model.updShipDate(OrderHeads.ORDER_ID.ToString(), OrderHeads.DELIVERY_GROUP_ID.ToString(), OrderHeads.SHIP_DATE.ToString("yyyy/MM/dd"));
                                }
                                if (OrderHeads.PAYMENT_USE == "6")
                                {
                                    Model.updShipDate(OrderHeads.ORDER_ID.ToString(), OrderHeads.DELIVERY_GROUP_ID.ToString(), OrderHeads.SHIP_DATE.ToString("yyyy/MM/dd"));
                                }
                                Model.updPayStatus(OrderHeads.ORDER_ID.ToString(), "02", data.prc);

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
                                    l_ht.Add("@SHOP_ID", new StructureSQLParameter(OrderHeads.SHOP_ID, SqlDbType.NVarChar));

                                    DataTable dt1 = l_db.FillDataTable(l_SQL_D1, l_ht);

                                    if (dt1.Rows.Count > 0)
                                    {
                                        DataRow pRow = dt1.Rows[0];
                                        SHOP_NAME = pRow["SHOP_NAME"].ToString();

                                        var news_msg = Utility.InsNews("訂單編號:" + OrderHeads.ORDER_NO, "訂購店家:" + SHOP_NAME +
                                                    " \n訂單狀態:下單成功" +
                                                    " \n付款方式:" + OrderHeads.PAYMENT_USE_NM +
                                                    " \n訂單進度:待處理" +
                                                    " \n訂單編號:" + OrderHeads.ORDER_NO +
                                                    " \n訂單日:" + OrderHeads.ORDER_DATE.ToString("yyyy/MM/dd") +
                                                    " \n預計出貨日:" + OrderHeads.SHIP_DATE +
                                                    " \n收到一筆" + SHOP_NAME + "訂購商品的訂單。" +
                                                    " \n備註:" + OrderHeads.MEMO);

                                        string PUSH_MSG_V = "訂購店家:" + SHOP_NAME +
                                                            " \n訂單狀態:下單成功" +
                                                            " \n付款方式:" + OrderHeads.PAYMENT_USE_NM +
                                                            " \n訂單進度:待處理" +
                                                            " \n訂單編號:" + OrderHeads.ORDER_NO +
                                                            " \n訂單日:" + OrderHeads.ORDER_DATE.ToString("yyyy/MM/dd") +
                                                            " \n預計出貨日:" + OrderHeads.SHIP_DATE.ToString("yyyy/MM/dd") +
                                                            " \n收到一筆" + SHOP_NAME + "訂購商品的訂單。";

                                        string L_SQL_D2 = @"SELECT A.PASS_NO,A.PASS_NA,A.LINE_NOTIFY_TOKEN
                                                            FROM SYSPASMI A
                                                            WHERE 1=1
                                                            AND  A.VENDOR_ID = '67'";

                                        l_ht.Clear();

                                        DataTable dt2 = l_db.FillDataTable(L_SQL_D2, l_ht);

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
                                catch (Exception ex)
                                {
                                    myUserlogger.WriteLog(LogType.Error, ex.Message);
                                }
                                #endregion
                                //NotifyMsg = "已完成交易";
                                break;
                            //退款成功
                            case "230":
                                Model.updPayStatus(OrderHeads.ORDER_ID.ToString(), "99", data.prc);
                                NotifyMsg = "退款成功";
                                break;
                            //超商代碼繳費-尚未付款完成
                            case "260":
                                break;
                            //虛擬帳號-尚未付款完成
                            case "270":
                                Model.updPayStatus(OrderHeads.ORDER_ID.ToString(), "03", data.prc);
                                NotifyMsg = "未完成付款，請盡速完成交易";
                                break;
                            //儲值/WEBATM-尚未付款完成
                            case "280":
                                Model.updPayStatus(OrderHeads.ORDER_ID.ToString(), "03", data.prc);
                                NotifyMsg = "未完成付款，請盡速完成交易";
                                break;
                            //交易成功，資訊不符
                            case "290":
                                break;
                            //交易失敗
                            case "300":
                                Model.updPayStatus(OrderHeads.ORDER_ID.ToString(), "99", data.prc);
                                NotifyMsg = "交易失敗";
                                break;
                            //逾期交易
                            case "380":
                                Model.updPayStatus(OrderHeads.ORDER_ID.ToString(), "99", data.prc);
                                NotifyMsg = "超過繳費期限，已取消該訂單";
                                break;
                            //系統錯誤訊息
                            case "400":
                                myUserlogger.WriteLog(LogType.Error, DateTime.Now.ToString() + "交易系統錯誤");
                                break;
                            //結帳完成
                            case "600":
                                break;
                            //交易待確認
                            case "A0001":
                                NotifyMsg = "回傳結果" + data.prc + ":交易待確認";
                                break;
                            //放棄交易
                            case "A0002":
                                Model.updPayStatus(OrderHeads.ORDER_ID.ToString(), "99", data.prc);
                                NotifyMsg = "放棄交易，已取消該訂單";
                                break;
                            //執行成功
                            case "B200":
                                break;
                            //執行失敗
                            case "B500":
                                break;
                           default:
                                break;
                        }
                        try
                        {
                            sendEmail(data, OrderHeads);
                            if (NotifyMsg != "")
                            {
                                //var line_msg = LineNotifyHelper.SendMessageAsync("API", "訂單編號 : " + OrderID + "於" + data.finishtime + " " + NotifyMsg);
                                myUserlogger.WriteLog(LogType.Info, "[MyPay][ORDER_ID]:"+ OrderID + " MSG:" + NotifyMsg + " 時間:" + DateTime.Now.ToString());
                            }
                        }
                        catch (Exception ex)
                        {
                            myUserlogger.WriteLog(LogType.Error, ex.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    myUserlogger.WriteLog(LogType.Error, ex.Message);
                }
            }
            catch (Exception ex)
            {
                myUserlogger.WriteLog(LogType.Error, ex.Message);
            }

            return 8888;
        }

        private void sendEmail(MKFMYPAYRTT data, OrderHeads OrderHeads)
        {
            //讀取WebConfig MailServer參數
            var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string smtpServer = config.GetValue<string>("MailServerSettings:SmtpServer");
            string smptMailFrom = config.GetValue<string>("MailServerSettings:SmtpMailFrom");
            bool smtpIsAuth = config.GetValue<bool>("MailServerSettings:SmtpIsAuth");
            string smtpAuthUsername = config.GetValue<string>("MailServerSettings:SmtpAuthUsername");
            SecureString smtpAuthPassword = getPwdSecurity(config.GetValue<string>("MailServerSettings:SmtpAuthPassword"));
            string email = config.GetValue<string>("MyPaySettings:Email");

            //發送email
            EmailHelper eh = new EmailHelper(smtpServer, "<" + email + ">", "Yumeisal@yumeifarm.tw", smtpIsAuth, smtpAuthUsername, SecureStringToString(smtpAuthPassword));
            eh.smtpEnabledSSL = false;
            eh.smtpPort = 587;
            eh.attachments = new List<System.Net.Mail.Attachment> { };

            var ORDER_ID = OrderHeads.ORDER_ID;
            var ORDER_NO = OrderHeads.ORDER_NO;
            var ORDER_DATE = OrderHeads.ORDER_DATE.ToString("yyyy/MM/dd");
            var PAYMENT_USE = OrderHeads.PAYMENT_USE_NM;
            var SHOP_NAME = OrderHeads.SHOP_NAME;
            var PRC = data.prc;
            var CRAD_NO = data.cardno;
            var STATUS_NAME = data.retmsg;
            var word = "";
            
            switch (OrderHeads.PAYMENT_USE)
            {
                case "1":
                    if(PRC == "250")
                    {
                        word = @"<tr><td colspan = ""2""> 付款卡號：{5}</td></tr>";
                    }
                    break;
                case "6":
                    if(PRC == "280")
                    {
                        word = @"<tr><td colspan = ""2""> 轉帳帳號：{6}</td></tr>";
                    }
                    break;
                default:
                    break;
            }
            var emailHtml = EmailHtml(word);

            eh.body = string.Format(emailHtml, ORDER_NO, SHOP_NAME, ORDER_DATE, PAYMENT_USE, STATUS_NAME, CRAD_NO, CRAD_NO);
            eh.subject = string.Format("[{0}] 下單通知", SHOP_NAME);

            try
            {
                eh.SendMail();
            }
            catch(Exception ex)
            {
                myUserlogger.WriteLog(LogType.Error, "MYPAY SendMail Error :" + ex.ToString());
            }
        }

        #region 信箱
        public string EmailHtml(string word)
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
    <tr><td colspan = ""2""> 訂單編號：{0}</td></tr>
    <tr><td colspan = ""2""> 訂購店家：{1}</td></tr>
    <tr><td colspan = ""2""> 下單日期：{2}</td></tr>
    <tr><td colspan = ""2""> 付款方式：{3}</td></tr> 
    <tr><td colspan = ""2""> 訂單狀態：{4}</td></tr>" + word + @"
  <table>
</body>
</html>";
            return html;
        }
        #endregion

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
    }
}
