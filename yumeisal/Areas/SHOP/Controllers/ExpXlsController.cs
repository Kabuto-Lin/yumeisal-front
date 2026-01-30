using KSIKernel_Core;
using KSIKernel_Core.Database;
using yumeisal.App_Libs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Security;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Newtonsoft.Json.Linq;
using System.Web.Http.Results;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Configuration;
using System.Drawing;

namespace yumeisal.Areas.SHOP.Controllers
{
	[Area(nameof(SHOP))]
	public class ExpXlsController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}

	public class apiExpXlsController : MasterApiController, IApiController.R
	{
		[System.Web.Http.HttpGet]
		public IActionResult Init()
		{

			return doInitResult();
		}
		public override MasterClass getMaster(ISession session)
		{
			//SQL必須加入1=1條件
			StringBuilder l_SQL = new StringBuilder();
			l_SQL.Append(@"SELECT M.PRODUCT_GROUP_ID
,M.PRODUCT_GROUP_NAME,M.IS_ON
,M.UPD_DATE
,M.CRT_NO
,M.CRT_DATE
,M.UPD_NO
FROM GM_SAL_PRODUCT_GROUP M
WHERE 1=1
ORDER BY M.CRT_DATE");
			return new MasterClass()
			{
				tableName = "GM_SAL_PRODUCT_GROUP",
				isNoDataFirstLoad = false,
				sQL = l_SQL.ToString().ToUpper(),
				keyField = new string[1] { "PRODUCT_GROUP_ID" },
				notNullField = new string[] { "PRODUCT_GROUP_ID", "PRODUCT_GROUP_NAME" },
				noEditButInsertField = new string[1] { "PRODUCT_GROUP_ID" },
				noEditField = new string[] { },
				noCopyField = null,
				searchData = new SearchClass() { }
			};
		}

		[HttpPost]
		public IActionResult ExpXls([FromBody] DeltaQuOther a_delta)
		{
			Dictionary<string, object> l_oldRow = a_delta.oldRow;
			Dictionary<string, object> dictResult = a_delta.oldRow;
			string l_name = a_delta.name.ToUpper();


			SearchClass a_Search = new SearchClass();
			XlsTool l_xlsTool = new XlsTool();
			DBController dbc = new DBController();
			Hashtable ht = new Hashtable();
			var passno = UserInfo_fronted.PassNo(HttpContext.Session);
			a_Search.PASSNO = UserInfo_fronted.PassNo(HttpContext.Session);
			a_Search.NAME = l_name;
			a_Search.START_DATE = l_oldRow["Order_Date_B"].ToString();
			a_Search.END_DATE = l_oldRow["Order_Date_E"].ToString();
			a_Search.REPORTKIND = l_oldRow["reportKind"].ToString();
			if (l_oldRow["Order_Status_Q"] != null)
			{
				a_Search.AUDITSTATUS = l_oldRow["Order_Status_Q"].ToString();

			}

            try
            {
				//對帳清單
				#region 
				if(a_Search.NAME == "ORDER")
				{
					string status = "";

					if(l_oldRow["STATUS"] != null)
					{
						status = l_oldRow["STATUS"].ToString();
					}
					string s_date = l_oldRow["START_DATE"].ToString();
					string e_date = l_oldRow["END_DATE"].ToString();

					string sql = @"SELECT H.ORDER_NO, 
                                 Convert(varchar,H.ORDER_DATE,111) AS ORDER_DATE, 
Convert(varchar,H.SHIP_DATE,111) AS SHIP_DATE, 
                                 SHOP.SHOP_NAME,H.RECEIV_NAME,H.RECEIV_TEL,H.RECEIV_CITY+H.RECEIV_COUNTRY+H.RECEIV_ADDR AS ADDR,
                                 --V.VENDOR_NAME, V.VENDOR_CONTACT, 
                                 --V.VENDOR_TEL, 
                                 --(H.SHIP_CITY + H.SHIP_COUNTRY + H.SHIP_ADDR) AS V_ADDR, 
                                 C.CODE_TXT AS STATUS,
                                 C2.CODE_TXT AS PAY_METHOD,
                                 DG.DELIVERY_GROUP_NAME AS SHIP_KIND,
                                 PD.PRODUCT_NO, 
                                 ISNULL(PD.DISPLAY_NAME,PD.PRODUCT_NAME) AS DISPLAY_NAME,
                                 ISNULL(D.QTY_NEW,D.QTY) AS QTY,
                                 D.PRICE,  
                                 H.FREIGHT,
                                 R.REPLY_MEMO,R.MEMO,H.TRACK_NO
								 ,Convert(nvarchar,CD.COUPON_DISCOUNT) AS COUPON_DISCOUNT,CM.COUPON_NAME
                                 FROM GM_PUR_ORDER_HEAD H 
                                 LEFT JOIN GM_PUR_ORDER_DETAIL D ON D.ORDER_ID = H.ORDER_ID 
                                 LEFT JOIN GM_SAL_PRODUCT PD ON PD.PRODUCT_ID = D.PRODUCT_ID
                                 LEFT JOIN GM_SAL_PRODUCT_FORM PF ON PF.PRODUCT_ID = PD.PRODUCT_ID 
                                 LEFT JOIN GM_SAL_VENDOR V ON V.VENDOR_ID = H.VENDOR_ID
                                 LEFT JOIN SYSPASMI S ON S.SHOP_ID = H.SHOP_ID
                                 LEFT JOIN SYSCOMMI C ON C.COMM_NO = 'ORDER_STATUS' AND　C.CODE_NO = H.STATUS
                                 LEFT JOIN SYSCOMMI C2 ON C2.COMM_NO = 'PAYMENT_METHOD' AND　C2.CODE_NO = H.PAYMENT_METHOD
                                 LEFT JOIN GM_BAS_DELIVERY_GROUP DG ON DG.DELIVERY_GROUP_ID = H.DELIVERY_GROUP_ID
                                 LEFT JOIN GM_PUR_SHOP SHOP ON SHOP.SHOP_ID = H.SHOP_ID
                                 LEFT JOIN GM_SAL_ORDER_REPLY R ON R.ORDER_ID = H.ORDER_ID
								 LEFT JOIN GM_SAL_COUPON_D CD ON CD.ORDER_HEAD_ID = H.ORDER_ID
								 LEFT JOIN GM_SAL_COUPON CM ON CM.COUPON_ID = CD.COUPON_ID
                                 WHERE 1=1 
                                 --AND (H.STATUS  = @OrderState or isnull(@OrderState,'') = '')
                                 --AND S.PASS_NO = @PASS_NO
						
								 AND C.CODE_NO in ('20','90')
                                 ORDER BY ORDER_NO";
					string dateSql = "";
					ht.Clear();
                    if(l_oldRow["START_DATE"] != null)
					{
						dateSql = dateSql + "AND CONVERT(date, H.ORDER_DATE) >=CONVERT(date, @StartDate) ";
						ht.Add("@StartDate", new StructureSQLParameter(l_oldRow["START_DATE"], SqlDbType.NVarChar));
					}
					if(l_oldRow["END_DATE"] != null)
					{
						dateSql = dateSql + "AND CONVERT(date, H.ORDER_DATE) <= CONVERT(date,@EndDate)  ";
						ht.Add("@EndDate", new StructureSQLParameter(l_oldRow["END_DATE"], SqlDbType.NVarChar));
					}
					if(l_oldRow["TSHOP_ID"].ToString() != "0")
					{
						dateSql = dateSql + "AND SHOP.SHOP_ID = @SHOP_ID  ";
						ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["TSHOP_ID"], SqlDbType.NVarChar));
					}
					else
					{
						dateSql = dateSql + "AND (SHOP.SHOP_ID = @SHOP_ID OR SHOP.FARTHER_ID = @SHOP_ID) ";
						ht.Add("@SHOP_ID", new StructureSQLParameter(l_oldRow["SHOP_ID"], SqlDbType.NVarChar));
					}

					sql = sql.Replace("1=1", "1=1 " + dateSql);
					//ht.Add("@OrderState", new StructureSQLParameter(a_Search.AUDITSTATUS, SqlDbType.NVarChar));
					//ht.Add("@PASS_NO", new StructureSQLParameter(a_Search.PASSNO, SqlDbType.NVarChar));
					DataTable l_dt = dbc.FillDataTable(sql, ht);
			
					//加入序號、小計、總計欄位、訂單狀態設定
					l_dt.Columns.Add("INDEX");
					l_dt.Columns.Add("SUBTOTAL", typeof(Int32));
					l_dt.Columns.Add("TOTAL", typeof(Int32));


					l_dt.Columns["ORDER_DATE"].ReadOnly = false;
					//l_dt.Columns["V_ADDR"].ReadOnly = false;
					l_dt.Columns["STATUS"].ReadOnly = false;
					l_dt.Columns["PAY_METHOD"].ReadOnly = false;
					l_dt.Columns["SHIP_KIND"].ReadOnly = false;
					l_dt.Columns["INDEX"].SetOrdinal(9);
					l_dt.Columns["SUBTOTAL"].SetOrdinal(14);
					l_dt.Columns["TOTAL"].SetOrdinal(15);

					int Rownum = l_dt.Rows.Count;
					int Colnum = l_dt.Columns.Count;
					int index = 0;

					//剔除已退貨數量為0的商品
					if(Rownum >= 1)
					{
						for(int i = 0; i < Rownum; i++)
						{
							if(Convert.ToInt32(l_dt.Rows[i]["QTY"]) == 0 && i != Rownum && index != Rownum - 1)
							{
								l_dt.Rows[i].Delete();
								l_dt.AcceptChanges();
								//l_dt.Rows.RemoveAt(i);
								Rownum--;
							}
							else if(Convert.ToInt32(l_dt.Rows[i]["QTY"]) == 0)
							{
								//最後一行剔除不將行數-1
								l_dt.Rows[i].Delete();
								l_dt.AcceptChanges();
							}
						}
					}

					if(Rownum >= 1)
					{
						int order_index = 1;
						for(int i = index + 1; i <= Rownum; i++)
						{
							foreach(DataColumn col in l_dt.Columns)
							{
								//不包含最後
								if(i != Rownum && index != Rownum - 1)
								{

									if(col.ToString() == "INDEX")
									{
										l_dt.Rows[i - 1][col] = order_index;
									}
									if(col.ToString() == "SUBTOTAL")
									{
										l_dt.Rows[i - 1][col] = Convert.ToInt32(l_dt.Rows[i - 1]["QTY"]) * Convert.ToInt32(l_dt.Rows[i - 1]["PRICE"]);
									}

									//清除重複
									if(col.ToString() == "TRACK_NO" || col.ToString() == "ORDER_NO" || col.ToString() == "ORDER_DATE" || col.ToString() == "SHIP_DATE" || col.ToString() == "SHOP_NAME" || col.ToString() == "RECEIV_NAME" || col.ToString() == "RECEIV_TEL" || col.ToString() == "ADDR" || col.ToString() == "STATUS" || col.ToString() == "PAY_METHOD" || col.ToString() == "SHIP_KIND" || col.ToString() == "REPLY_MEMO" || col.ToString() == "MEMO")
									{

										if(l_dt.Rows[index][col].ToString() == l_dt.Rows[i][col].ToString())
										{
											if(col.ToString() == "ORDER_DATE")
											{
												l_dt.Rows[i][col] = DBNull.Value;
											}
											if(col.ToString() == "SHIP_DATE")
											{
												l_dt.Rows[i][col] = DBNull.Value;
											}
											else
											{
												l_dt.Rows[i][col] = null;
											}
										}
										else
										{
											l_dt.Rows[i - 1]["INDEX"] = order_index;
											l_dt.Rows[i - 1]["SUBTOTAL"] = Convert.ToInt32(l_dt.Rows[i - 1]["QTY"]) * Convert.ToInt32(l_dt.Rows[i - 1]["PRICE"]);

											index = i;
											order_index = 1;
											break;
										}
									}
								}
								//最後
								else
								{
									l_dt.Rows[i - 1]["INDEX"] = order_index;
									l_dt.Rows[i - 1]["SUBTOTAL"] = Convert.ToInt32(l_dt.Rows[i - 1]["QTY"]) * Convert.ToInt32(l_dt.Rows[i - 1]["PRICE"]);
								}
							}
							if(index != 0 && index != i)
							{
								order_index++;
							}
							else if(index == 0)
							{
								order_index++;
							}
						}
					}


					//加入空白列及總計
					DataTable newDt = l_dt.Clone();
					int newIndex = 0;
					int newTotal = 0;


					for(int i = newIndex + 1; i <= Rownum; i++)
					{
						newDt.Rows.Add(l_dt.Rows[i - 1].ItemArray);
						DataRow newShipRow = newDt.NewRow();
						DataRow newRow = newDt.NewRow();
						DataRow newCouponRow = newDt.NewRow();
						//DataRow newCouponRow = newDt.NewRow();
						//最後兩列計算運費與總計
						if(i != Rownum && newIndex != Rownum - 1)
						{
							newTotal += Convert.ToInt32(l_dt.Rows[i - 1]["SUBTOTAL"]);
                            var discount = Convert.IsDBNull(l_dt.Rows[i - 1]["COUPON_DISCOUNT"]) ? 0 : Convert.ToInt32(l_dt.Rows[i - 1]["COUPON_DISCOUNT"]);
                            if(l_dt.Rows[i]["INDEX"].ToString() == "1" && l_dt.Rows[newIndex]["INDEX"].ToString() == l_dt.Rows[i]["INDEX"].ToString())
							{	//折扣
								if(discount > 0)
                                {
                                    for(int x = 0; x < Colnum; x++)
                                    {
                                        if(x == 12)
                                        {
                                            newCouponRow[x] = l_dt.Rows[i - 1]["COUPON_NAME"] + "(折扣)";
                                        }
                                        else if(x == 13)
                                        {
                                            newCouponRow[x] = 1;
                                        }
                                        else if(x == 14)
                                        {
                                            newCouponRow[x] = l_dt.Rows[i - 1]["COUPON_DISCOUNT"];
                                        }
                                        else if(x == 16)
                                        {
                                            newCouponRow[x] = l_dt.Rows[i - 1]["COUPON_DISCOUNT"];
                                        }
                                        else
                                        {
                                            newCouponRow[x] = DBNull.Value;
                                        }
                                    }
                                    newDt.Rows.Add(newCouponRow);
                                }
                                //運費
                                for(int x = 0; x < Colnum; x++)
								{
									if(x == 12)
									{
										newShipRow[x] = "運費";
									}
									else if(x == 13)
									{
										newShipRow[x] = 1;
									}
									else if(x == 14)
									{
										newShipRow[x] = l_dt.Rows[i - 1]["FREIGHT"];
									}
									else if(x == 16)
									{
										newShipRow[x] = l_dt.Rows[i - 1]["FREIGHT"];
									}
									else if(x == 21)
									{
										newShipRow[x] = 0;
									}
									else
									{
                                        newShipRow[x] = DBNull.Value;
                                    }
								}
                                for(int x = 0; x < Colnum; x++)
                                {
                                    if(x == 12)
                                    {
                                        newRow[x] = "總計";
                                    }
                                    else if(x == 15)
                                    {
                                        newRow[x] = newTotal + (Int32)newShipRow[14] - discount;
                                        //newRow[x] = newTotal + (Int32)newShipRow[14];
                                    }
                                    else
                                    {
                                        newRow[x] = DBNull.Value;
                                    }
                                }
                                newDt.Rows.Add(newShipRow);

                                newDt.Rows.Add(newRow);
                                DataRow newRow_2 = newDt.NewRow();
								for(int x = 0; x < Colnum; x++)
								{
									newRow_2.ItemArray[x] = DBNull.Value;
								}
								newDt.Rows.Add(newRow_2);
								newIndex = i;
								newTotal = 0;
							}
						}
						else
						{
							newTotal += Convert.ToInt32(l_dt.Rows[i - 1]["SUBTOTAL"]);
                            var discount = Convert.IsDBNull(l_dt.Rows[i - 1]["COUPON_DISCOUNT"]) ? 0 : Convert.ToInt32(l_dt.Rows[i - 1]["COUPON_DISCOUNT"]);
							//折扣
							if(discount > 0)
							{
								for(int x = 0; x < Colnum; x++)
								{
									if(x == 12)
									{
										newCouponRow[x] = l_dt.Rows[i - 1]["COUPON_NAME"] + "(折扣)";
									}
									else if(x == 13)
									{
										newCouponRow[x] = 1;
									}
									else if(x == 14)
									{
										newCouponRow[x] = l_dt.Rows[i - 1]["COUPON_DISCOUNT"];
									}
									else if(x == 16)
									{
										newCouponRow[x] = l_dt.Rows[i - 1]["COUPON_DISCOUNT"];
									}
									else
									{
										newCouponRow[x] = DBNull.Value;
									}
								}
								newDt.Rows.Add(newCouponRow);
							}
							
							//運費
							for(int x = 0; x < Colnum; x++)
							{
								if(x == 12)
								{
									newShipRow[x] = "運費";
								}
								else if(x == 13)
								{
									newShipRow[x] = 1;
								}
								else if(x == 14)
								{
									newShipRow[x] = l_dt.Rows[i - 1]["FREIGHT"];
								}
								else if(x == 16)
								{
									newShipRow[x] = l_dt.Rows[i - 1]["FREIGHT"];
								}
								else if(x == 21)
                                {
									newShipRow[x] = 0;
                                }
								else
								{
                                    newShipRow[x] = DBNull.Value;
                                }
							}

							for(int x = 0; x < Colnum; x++)
							{
								if(x == 12)
								{
									newRow[x] = "總計";
								}
								else if(x == 15)
								{
									newRow[x] = newTotal + (Int32)newShipRow[14] - discount;
									//newRow[x] = newTotal + (Int32)newShipRow[14];
								}
								else
								{
									newRow[x] = DBNull.Value;
								}
							}
							newDt.Rows.Add(newShipRow);

                            newDt.Rows.Add(newRow);

                            newIndex = i;
						}
					}

					l_xlsTool.DataSource = newDt;
					l_xlsTool.isUseTemplate = true;
					l_xlsTool.TemplateFileName = "對帳清單匯出範本_供應商.xlsx";
					l_xlsTool.SaveFileName = "對帳清單";
					l_xlsTool.isXlsColumns = false;

                    #region EXCEL欄位
                   
                    List<XlsColumn> l_cols = new List<XlsColumn>();
					l_cols.Add(new XlsColumn("ORDER_NO", "訂單編號"));
					l_cols.Add(new XlsColumn("ORDER_DATE", "訂單日期", XlsColumnType.DateTime));
					l_cols.Add(new XlsColumn("SHIP_DATE", "訂單日期", XlsColumnType.DateTime));

					l_cols.Add(new XlsColumn("SHOP_NAME", "訂購店家"));
					l_cols.Add(new XlsColumn("RECEIV_NAME", "收件人"));
                    l_cols.Add(new XlsColumn("RECEIV_TEL", "電話"));
                    l_cols.Add(new XlsColumn("ADDR", "地址"));
                    l_cols.Add(new XlsColumn("TRACK_NO", "託運單號"));

                    //l_cols.Add(new XlsColumn("STATUS", "訂單狀態"));
                    l_cols.Add(new XlsColumn("PAY_METHOD", "付款方式"));
                    l_cols.Add(new XlsColumn("SHIP_KIND", "配送方式"));
                    l_cols.Add(new XlsColumn("INDEX", "序號"));
					//l_cols.Add(new XlsColumn("PRODUCT_NO", "產品編號"));
					l_cols.Add(new XlsColumn("DISPLAY_NAME", "產品名稱"));
					l_cols.Add(new XlsColumn("QTY", "數量"));
					l_cols.Add(new XlsColumn("PRICE", "單價"));
					l_cols.Add(new XlsColumn("SUBTOTAL", "金額小計"));
					l_cols.Add(new XlsColumn("TOTAL", "總金額"));
					//l_cols.Add(new XlsColumn("REPLY_MEMO", "驗收狀況說明"));
					//l_cols.Add(new XlsColumn("MEMO", "玉美回覆"));
					#endregion

					#region 自訂欄位值
					List<XlsCustomCell> l_cells = new List<XlsCustomCell>();
					//取得報表表頭所需資料
					string strSql = @"SELECT S.PASS_NO, S.PASS_NA, P.SHOP_ID, ISNULL(P.SHOP_NO,P.SHOP_ID) AS SHOP_NO, P.SHOP_NAME FROM GM_PUR_SHOP P 
                                     LEFT JOIN SYSPASMI S ON S.SHOP_ID = P.SHOP_ID
                                     WHERE 1=1 AND S.PASS_NO = @PASS_NO";
					ht.Clear();
					ht.Add("@PASS_NO", new StructureSQLParameter(a_Search.PASSNO, SqlDbType.NVarChar));
					var shop = dbc.FillToList<REPORT_INFO>(strSql, ht);
					//

					string RP_START_DATE;
					string RP_END_DATE;

					//報表起訖日
					if(l_oldRow["START_DATE"] == null)
					{
						RP_START_DATE = "日期：";
					}
					else
					{
						RP_START_DATE = "日期：" + l_oldRow["START_DATE"].ToString();
					}
					if(l_oldRow["END_DATE"] == null)
					{
						RP_END_DATE = " ";
					}
					else
					{
						RP_END_DATE = l_oldRow["END_DATE"].ToString();
					}
					//供應商編號
					//l_cells.Add(new XlsCustomCell()
					//{
					//	row_index = 2,
					//	col_index = 1,
					//	value = "餐廳編號：" + shop[0].SHOP_NO.ToString(), //SHOP_NO
					//	type = XlsColumnType.Text
					//});
					//供應商名稱
					l_cells.Add(new XlsCustomCell()
					{
						row_index = 2,
						col_index = 1,
						value = "餐廳名稱：" + shop[0].SHOP_NAME.ToString(),
						type = XlsColumnType.Text
					});
					//印表人
					l_cells.Add(new XlsCustomCell()
					{
						row_index = 2,
						col_index = 16,
						value = "印表人：" + shop[0].PASS_NA.ToString(),
						type = XlsColumnType.Text
					});
					//報表區間_起訖日
					l_cells.Add(new XlsCustomCell()
					{
						row_index = 3,
						col_index = 1,
						value = RP_START_DATE + "~" + RP_END_DATE,
						type = XlsColumnType.Text
					});
					//印表日期
					l_cells.Add(new XlsCustomCell()
					{
						row_index = 3,
						col_index = 16,
						value = "印表日期：" + DateTime.Now.ToString("yyyy/MM/dd"),
						type = XlsColumnType.Text
					});
					#endregion

					#region Sheet 設定
					string l_SheetName1 = "對帳清單";
					l_xlsTool.XlsSheets.Add(new XlsSheet()
					{
						SheetName = l_SheetName1,
						isCreateHeader = false,
						XlsColumns = l_cols,
						XlsCustomCells = l_cells,
						StartPoint = new Point(1, 5)
					});
					#endregion

					l_dt.TableName = l_SheetName1;
				}

				#endregion
			}
			catch(Exception ex)
            {
				
            }
			
			return doExpXlsResult(l_xlsTool);

		}

		//定義查詢欄位內容（欄位請一律用大寫）
		public class SearchClass : ISearchClass
		{
			//供應商帳號
			public string PASSNO { get; set; }
			//訂單狀態
			public string AUDITSTATUS { get; set; }
			//起始日期
			public string START_DATE { get; set; }
			//結束日期
			public string END_DATE { get; set; }
			//匯出name(判斷用)
			public string NAME { get; set; }
			public string REPORTKIND { get; set; }

		}

		public class REPORT_INFO
		{
			public string PASS_NO { get; set; }
			public string PASS_NA { get; set; }
			public int SHOP_ID { get; set; }
			public string SHOP_NO { get; set; }
			public string SHOP_NAME { get; set; }
		}
	}
}
