var operation = {
    /*手機首頁桌面設置(IOS)*/
    "Phone_IOS": [
        "手機開啟玉美採購網頁，選取下方 符號", 
        "選擇”加入主畫面”",
        "可自行設定網頁名稱",
        "完成後即可在手機頁面上快速開啟網頁"
    ],
    /*手機首頁桌面設置(Android)*/
    "Phone_Android": [
        "手機開啟玉美採購網頁，選取下方符號 ",
        "選擇”加到主畫面”",
        "可自行設定網頁名稱",
        "完成後即可在手機頁面上快速開啟網頁"
    ],
    /*LINE 推播綁定與解除*/
    "Notify": [
        "點選會員中心→選擇LINE推播綁定",
        "點選綁定到Line Notify，如無任何反應IOS請<div style=color:red;>手機需先至設定->Safari->關閉阻擋彈跳視窗</div>",
        "彈跳出LINE登入畫面→點選下方使用”LINE應用程式登入”",
        "登入後可選綁定”個人”或”群組”",
        "綁定成功Line Notify回傳成功訊息",
        "下單出貨等各種訊息將會在此帳號或群組出現",
        "點選會員中心→選擇LINE推播綁定→選擇解除連動至Line Notify"
    ],
    /*付款方式教學 */
    "Payment": [
        `商品訂購→購物車→結帳→”送出”畫面</br>
        配送方式下方，可依照自行情況選擇付款方式</br>
        <p>1. 貨到付款</p>
        <p>2. 信用卡(需自行打卡號)</p>
        <p>3. APPLY PAY(IOS通用手機下單付款)</p>
        <p>4. GOOGLE PAY(Android通用手機下單付款)</p>
        <p>5. ATM虛擬帳號(網路銀行或超商ATM付款)</p>`,
        "信用卡付款教學",
        `ATM虛擬帳號付款教學 1</br>
        ※訂單會依據付款後隔日出貨或付款後指定日期出貨，未付款狀態下出貨日將會順延</br>
        ※請依照付款頁面指定日期匯款，逾時將無法收到款項`,
        `ATM虛擬帳號付款教學 2</br>
        查詢付款帳號</br>
        訂單查詢→查詢付款訂單`
    ],
    /*出貨日設定 */
    "Shipdate": [],
    /*宅配配送狀態查詢 */
    "DeliveryStatus": [],
    /*折價卷教學 */
    "Coupon": [
        "商品訂購→購物車→結帳→”送出”畫面</br>點選付款放式下方折價劵",
        "",
        "查詢未使用折價劵"
    ],
    /*訂單狀態說明 */
    "Order": [],
    /*配送方式選擇 */
    "DeliveryMethod": [],
    /*商品快速搜尋 */
    "ProductSearch": [],
    /*商品異常教學 */
    "Exception": [],
    /*商品置頂 */
    "Top": [],
    /*結帳教學 */
    "Checkout": [],
    /*會員中心-公司資料修改 */
    "Company": [],
    /*會員中心-分店建立 */
    "Branch": [
        "",
        "",
        "",
        `建立資料完成後，記得點選啟用</br>
        ※發票統編資料如和總公司相同請直接勾選”同總公司發票資訊”`
    ],
    /*會員中心-收件資料新增 */
    "Receiving": [],
    /*會員中心密碼修改 */
    "Password": [],
    /*對帳單下載 */
    "Download": [],
    /*訂單取消 */
    "Cancel": [],

}

var tab = [
   /*手機首頁桌面設置(IOS)*/
   {
        "CODE_NO": "Phone_IOS",
        "CODE_TXT": "手機首頁桌面設置(IOS)",
        "NUM": 4,
        "sort": 1
   },
    /*手機首頁桌面設置(Android)*/
    {
        "CODE_NO": "Phone_Android",
        "CODE_TXT": "手機首頁桌面設置(Android)",
        "NUM": 4,
        "sort": 2
    },
    /*訂單狀態說明*/
    {
        "CODE_NO": "Order",
        "CODE_TXT": "訂單狀態說明",
        "NUM": 2,
        "sort": 3
    },
    /*出貨日設定*/
    {
        "CODE_NO": "Shipdate",
        "CODE_TXT": "出貨日設定",
        "NUM": 2,
        "sort": 4
    },
    /*取消訂單*/
    {
        "CODE_NO": "Cancel",
        "CODE_TXT": "取消訂單",
        "NUM": 3,
        "sort": 5
    },
    /*商品品質異常處理*/
    {
        "CODE_NO": "Exception",
        "CODE_TXT": "商品品質異常處理",
        "NUM": 4,
        "sort": 6
    },
    /*配送方式選擇*/
    {
        "CODE_NO": "DeliveryMethod",
        "CODE_TXT": "配送方式選擇",
        "NUM": 1,
        "sort": 7
    },
    /*付款方式教學*/
    {
        "CODE_NO": "Payment",
        "CODE_TXT": "付款方式教學",
        "NUM": 4,
        "sort": 8
    },
    /*宅配配送狀態查詢*/
    {
        "CODE_NO": "DeliveryStatus",
        "CODE_TXT": "宅配配送狀態查詢",
        "NUM": 4,
        "sort": 9
    },
    /*折價卷教學*/
    {
        "CODE_NO": "Coupon",
        "CODE_TXT": "折價卷教學",
        "NUM": 3,
        "sort": 10
    },
    /*商品快速搜尋*/
    {
        "CODE_NO": "ProductSearch",
        "CODE_TXT": "商品快速搜尋",
        "NUM": 2,
        "sort": 11
    },
    /*商品置頂*/
    {
        "CODE_NO": "Top",
        "CODE_TXT": "商品置頂",
        "NUM": 2,
        "sort": 12
    },
    /*結帳教學*/
    {
        "CODE_NO": "Checkout",
        "CODE_TXT": "結帳教學",
        "NUM": 2,
        "sort": 13
    },
    /*LINE 推播綁定與解除*/
    {
        "CODE_NO": "Notify",
        "CODE_TXT": "LINE 推播綁定與解除",
        "NUM": 7,
        "sort": 14
    },
    /*會員中心-公司資料修改*/
    {
        "CODE_NO": "Company",
        "CODE_TXT": "會員中心-公司資料修改",
        "NUM": 3,
        "sort": 15
    },
    /*會員中心-分店建立*/
    {
        "CODE_NO": "Branch",
        "CODE_TXT": "會員中心-分店建立",
        "NUM": 4,
        "sort": 16
    },
    /*會員中心-收件資料新增*/
    {
        "CODE_NO": "Receiving",
        "CODE_TXT": "會員中心-收件資料新增",
        "NUM": 3,
        "sort": 17
    },
    /*會員中心密碼修改*/
    {
        "CODE_NO": "Password",
        "CODE_TXT": "會員中心密碼修改",
        "NUM": 2,
        "sort": 18
    },
    /*對帳單下載*/ 
    {
        "CODE_NO": "Download",
        "CODE_TXT": "對帳單下載",
        "NUM": 1,
        "sort": 19
    },
]