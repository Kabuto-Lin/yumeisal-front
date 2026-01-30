using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using System;
using yumeisal.App_Libs;
using yumeisal.Areas.SHOP.Models;
using yumeisal.Areas.SHOP.Service;

namespace yumeisal.Areas.SHOP.Controllers
{
    [Route("api/[controller]")]
    public class CheckoutApiController : ControllerBase
    {
        [HttpPost("sendOrder")]
        public ResultViewModel<string> sendOrder([FromBody] CheckoutModel data)
        {
            var PASS_NO = UserInfo_fronted.getUserInfo(HttpContext.Session).PASS_NO;
            try
            {
                if (string.IsNullOrWhiteSpace(data.salNo))
                {
                    throw new Exception("訂單單號不可為null");
                }
                var userIP = HttpContext.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress.ToString();
                string host = "https://" + HttpContext.Request.Host;

                MyPayResult result = PayService.sendOrder(data.salNo, userIP, host, HttpContext, data.pen);
                if (result.code == "200")
                {
                    return new ResultViewModel<string>(true, "", result.url);
                }
                else
                {
                    string message = "";
                    if (!String.IsNullOrEmpty(result.msg))
                    {
                        message = result.msg;
                    }
                    else
                    {
                        message = "錯誤代碼:" + result.code;
                    }
                    throw new Exception(message);
                }
            }
            catch (Exception e)
            {
                return new ResultViewModel<string>(false, e.Message, null);
            }
        }
    }
}
