using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Contracts;
using Kingdee.BOS.Core;
using Kingdee.BOS.Core.Metadata;
using Kingdee.BOS.Core.Metadata.Util;
using Kingdee.BOS.JSON;
using Kingdee.BOS.Log;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Resource;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;
using Kingdee.K3.SCM.Core.SAL;
using Kingdee.K3.SCM.ServiceHelper;
using Newtonsoft.Json.Linq;
using System;

namespace BD.Standard.YCWH.ListServicePlugIn
{
    /// <summary>
    /// 收料通知单定时任务插件
    /// </summary>
    public class LogisticsUpdates1 : IScheduleService
    {
        public void Run(Context ctx, Schedule schedule)
        {
            string json=string.Empty;
            
            //创建快递100配置类
            Kuadi100LogisticsQueryParameter parameter = null;
            //获取调拨申请单元数据
            FormMetadata metadataStroge = (FormMetadata)MetaDataServiceHelper.Load(ctx, "PUR_ReceiveBill", true);
            //获取快递100参数设置公司及秘钥
            string customer = Convert.ToString(SystemParameterServiceHelper.GetParamter(ctx, 0L, 0L, "BD_KD100Parameter", "Customer", 0L));
            string comkey = Convert.ToString(SystemParameterServiceHelper.GetParamter(ctx, 0L, 0L, "BD_KD100Parameter", "Comkey", 0L));
            bool enableLog = Convert.ToBoolean(SystemParameterServiceHelper.GetParamter(ctx, 0L, 0L, "BD_KD100Parameter", "FEnableLog", 0L));
            if (ObjectUtils.IsNullOrEmptyOrWhiteSpace(customer) || ObjectUtils.IsNullOrEmptyOrWhiteSpace(comkey))
            {
                Logger.Info("调拨申请单物流更新", string.Format(ResManager.LoadKDString("快递100帐号设置有误，请检查系统参数", "004001000039060", (SubSystemType)5, new object[0]), new object[0]));
                return;
            }
            //获取调拨申请单30天内单据fid
            string time = DateTime.Now.AddDays(0 - 30).ToString("yyyy-MM-dd");
            string sql = "select fid from  T_PUR_Receive where fdate>'" + time + "' ";
            string com = string.Empty;
            string FCarryBillNo = string.Empty;
            string PHONENUMBER = string.Empty;
            DynamicObjectCollection logisics=DBUtils.ExecuteDynamicObject(ctx, sql) as DynamicObjectCollection;
            //遍历单据fid
            foreach (DynamicObject item in logisics)
            {
                try
                {
                      
                    //通过元数据查找当前fid的表单数据
                    DynamicObject StrogetranObj = BusinessDataServiceHelper.LoadSingle(ctx, item["fid"].ToString(), metadataStroge.BusinessInfo.GetDynamicObjectType());
                    //获取物流跟踪明细实体
                    DynamicObjectCollection ReceiveTrace = StrogetranObj["ReceiveTrace"] as DynamicObjectCollection;
                    if (ReceiveTrace.Count > 0)
                    {
                        //遍历明细行
                        foreach (DynamicObject Receive in ReceiveTrace)
                        {
                            //判断物流状态为签收状态时，跳过当前快递数据
                            if (!Receive["State"].IsNullOrEmptyOrWhiteSpace() && Receive["State"].Equals("3")) continue;
                            //获取物流公司与快递单号
                            com = Convert.ToString(((DynamicObject)Receive["LogComId"])["code"]);
                            FCarryBillNo = Receive["CarryBillNo"].ToString();
                            PHONENUMBER = Receive["PHONENUMBER"].ToString();
                            //封装快递100参数
                            parameter = new Kuadi100LogisticsQueryParameter
                            {
                                customer = customer,
                                key = comkey,
                                EnableLog = true,
                                param = new Kuadi100LogisticsQueryParameter.Param
                                {
                                    com = com,
                                    num = FCarryBillNo,
                                    phone = PHONENUMBER,
                                    from = string.Empty,
                                    to = string.Empty,
                                    resultv2 = 1
                                }
                            };
                            string results = KuaidiBillServiceHelper.QueryLogisticsTraceInfo(ctx, parameter);
                            json = results.ToString();
                            JObject result = JObject.Parse(results);
                            //获取物流子单据体，清空数据，
                            //如果当数据返回并不是200时，返回更新时间及返回信息；
                            //否则新增行，录入物流数据
                            DynamicObjectCollection TraceDetail = Receive["TraceDetail"] as DynamicObjectCollection;
                            TraceDetail.Clear();
                            if (result.Property("returnCode") != null && !result["returnCode"].ToString().Equals("200"))
                            {
                                DynamicObject entry = new DynamicObject(metadataStroge.BusinessInfo.GetEntryEntity("FTraceDetail").DynamicObjectType);
                                entry["seq"] = 1;
                                entry["TDTIME"] = DateTime.Now.ToString("yyyy-MM-dd");
                                entry["TDcontent"] = result.Property("message") == null ? "" : result["message"].ToString();
                                TraceDetail.Add(entry);
                                BusinessDataServiceHelper.Save(ctx, StrogetranObj);
                                continue;
                            }
                            JArray data = (JArray)result["data"];
                            for (int i = 0; i < data.Count; i++)
                            {
                                string context = data[i]["context"].ToString();
                                DynamicObject entry = new DynamicObject(metadataStroge.BusinessInfo.GetEntryEntity("FTraceDetail").DynamicObjectType);
                                entry["seq"] = i + 1;
                                entry["TDTIME"] = data[i]["time"].ToString();
                                entry["TDcontent"] = data[i]["context"].ToString();
                                TraceDetail.Add(entry);
                            }
                            //主表体当前明细状态字段赋值
                            Receive["State"] = result["state"].ToString();
                            //保存元数据
                            BusinessDataServiceHelper.Save(ctx, StrogetranObj);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Info("调拨申请单物流更新", "↓↓↓↓↓↓↓↓↓↓↓↓↓↓↓\r\n异常信息:" + ex.Message + "\r\njson数据：" + json + "\r\n↑↑↑↑↑↑↑↑↑↑↑↑↑↑↑");
                }
                
            }

        }
    }
}
