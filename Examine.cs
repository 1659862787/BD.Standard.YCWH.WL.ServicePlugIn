/*using Kingdee.BOS;
using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Core.List;
using Kingdee.BOS.Core.List.PlugIn;
using Kingdee.BOS.Core.Permission;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Resource;
using Kingdee.BOS.ServiceHelper;
using Kingdee.BOS.Util;
using Kingdee.K3.SCM.Core.SAL;
using Kingdee.K3.SCM.ServiceHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;


namespace BD.Standard.SC.ListServicePlugIn1
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("列表操作插件")]
    public class Examine : AbstractListPlugIn
    {
        /// <summary>
        /// 菜单按钮集合方法
        /// </summary>
        /// <param name="e"></param>
        public override void BarItemClick(BarItemClickEventArgs e)
        {
            base.BarItemClick(e);
            try
            {
                //判断选中按钮的标识
                if (e.BarItemKey.Equals("refresh"))
                {
                    //获取列表选中行
                    ListSelectedRowCollection listcoll = this.ListView.SelectedRowsInfo;
                    //获取选中行的key值集合（fid）
                    string[] listKey = listcoll.GetPrimaryKeyValues();
                    //循环key集合
                    foreach (string key in listKey)
                    {
                        #region 插件查询数据库数据
                        //获取当前表单fid
                        string fid = key;
                        //sql语句调用存储过程，参数：fid
                      *//*  string sql = "exec 存储过程名称 '" + fid + "'";
                        //插件获取数据库数据内容
                        DynamicObjectCollection dy = DBUtils.ExecuteDynamicObject(this.Context, sql);
                        if (dy.Count > 0)
                        {
                            //获取值
                            string fbillno = Convert.ToString(dy[0]["fid"]);
                        }*//*
                        #endregion 插件查询数据库数据


                        string customer = Convert.ToString(SystemParameterServiceHelper.GetParamter(this.Context, 0L, 0L, "BD_KD100Parameter", "Customer", 0L));
                        string comkey = Convert.ToString(SystemParameterServiceHelper.GetParamter(base.Context, 0L, 0L, "BD_KD100Parameter", "Comkey", 0L));
                        //string comkey=string.Empty;
                        bool enableLog = Convert.ToBoolean(SystemParameterServiceHelper.GetParamter(base.Context, 0L, 0L, "BD_KD100Parameter", "FEnableLog", 0L));
                        if (ObjectUtils.IsNullOrEmptyOrWhiteSpace(customer) || ObjectUtils.IsNullOrEmptyOrWhiteSpace(comkey))
                        {
                            this.View.ShowErrMessage(ResManager.LoadKDString("快递100帐号设置有误，请检查系统参数", "004072000021738", (SubSystemType)5, new object[0]), "", 0);
                            return;
                        }

                        Kuadi100LogisticsQueryParameter parameter = new Kuadi100LogisticsQueryParameter
                        {
                            customer = customer,
                            key = comkey,
                            EnableLog = true,
                            param = new Kuadi100LogisticsQueryParameter.Param {
                                com = "zhongtong",
                                num = "78705030107942",
                                phone = string.Empty,
                                from = string.Empty,
                                to = string.Empty,
                                resultv2 = 1
                            }
                        };

                        string result=KuaidiBillServiceHelper.QueryLogisticsTraceInfo(base.Context, parameter);
                        



                    }
                }
            }
            catch (Exception ex)
            {
                this.View.ShowErrMessage("异常信息："+ex.Message+"\r\n异常调用栈信息："+ex.StackTrace);
            }

        }
    }
}

*/