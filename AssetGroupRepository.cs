using AssetExportAPI.Controllers;
using BizsDatabase;
using BizsGeneral.Models;

using BizsWeb;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BizsMain.Repositories
{
      class AssetGroupRepository
    {
        private static int err_cd;
        private static string err_msg;
        


        public static List<T_Asset> GetGroupAssetList(int groupCD, string groupCDs, int userCD, int userType, int unitCD, int departmentCD, int inSummary, int not_finished, int disposeKbnSelected, int excludeAssetCD, string expiredDate, int expiredType, string query, int loginUserCD, int pageIdx, int pageSize, string order, out int totalRecord, out int totalCost)
        {
            DateTime start = DateTime.Now;
            try
            {
                var queryStr = "";
                if (!string.IsNullOrEmpty(query))
                {
                    queryStr = query.Replace("'", "''");
                }
                List<IDbDataParameter> parameters = new List<IDbDataParameter>
                {
                    BizsConfiguration.DbContext.CreateInParameter("IN_GROUP_CD", DbType.Int32, groupCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_GROUP_LIST", DbType.String, groupCDs),
                    BizsConfiguration.DbContext.CreateInParameter("IN_USER_CD", DbType.Int32, userCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_USER_TYPE", DbType.Int32, userType),
                    BizsConfiguration.DbContext.CreateInParameter("IN_UNIT_CD", DbType.Int32, unitCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_DEPT_CD", DbType.Int32, departmentCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_SUMMARY", DbType.Int32, inSummary),
                    BizsConfiguration.DbContext.CreateInParameter("IN_NOT_FINISH", DbType.Int32, not_finished),
                    BizsConfiguration.DbContext.CreateInParameter("IN_DISPOSE_KBN", DbType.Int32, disposeKbnSelected),
                    BizsConfiguration.DbContext.CreateInParameter("IN_EXCLUDE_CD", DbType.Int32, excludeAssetCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_EXPIRED_DATE", DbType.String, expiredDate),
                    BizsConfiguration.DbContext.CreateInParameter("IN_EXPIRED_TYPE", DbType.String, expiredType),
                    BizsConfiguration.DbContext.CreateInParameter("IN_QUERY_STRING", DbType.String, queryStr),
                    BizsConfiguration.DbContext.CreateInParameter("IN_VIEWER_CD", DbType.Int32, loginUserCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_PAGE", DbType.Int32, pageIdx),
                    BizsConfiguration.DbContext.CreateInParameter("IN_PAGE_SIZE", DbType.Int32, pageSize),
                    BizsConfiguration.DbContext.CreateInParameter("IN_ORDER_BY", DbType.String, order),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_TOTAL_COST", DbType.Int32, 10),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_TOTAL_ROW", DbType.Int32, 10),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_ERR_CD", DbType.Int32, 10),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_ERR_MSG", DbType.String, 255)
                };

                BizsDbList<T_Asset> result = BizsConfiguration.DbContext.CallToList<T_Asset>("dbo.M_ASSET_LIST_BY_GROUP", parameters);
                err_cd = result.ErrorCode;
                err_msg = result.ErrorMessage;
                totalRecord = 0;
                totalCost = 0;
                if (err_cd != 0 && !string.IsNullOrEmpty(err_msg))
                {
                    totalRecord = 0;
                    totalCost = 0;
                    return null;
                }
                if (!string.IsNullOrEmpty(result.Output["OUT_TOTAL_ROW"] + ""))
                    totalRecord = Convert.ToInt32(result.Output["OUT_TOTAL_ROW"]);
                if (!string.IsNullOrEmpty(result.Output["OUT_TOTAL_COST"] + ""))
                    totalCost = Convert.ToInt32(result.Output["OUT_TOTAL_COST"]);

                return result.Value;
            }
            catch (Exception ex)
            {
                err_msg = ex.Message;
                err_cd = -1;
            }

            totalRecord = 0;
            totalCost = 0;
            return null;
        }

        
        public static List<T_Asset> GetGroupAssetListConfirm1(int groupCD, string groupCDs, int userCD, int userType, int unitCD, int departmentCD, int inSummary, int not_finished, int disposeKbnSelected, int excludeAssetCD, string expiredDate, string confirmPeriod, int assetObj, int processStatus, int loginUserCD, int pageIdx, int pageSize, string order, out int totalRecord, out int totalProcess, out int totalCost)
        {
            DateTime start = DateTime.Now;
            try
            {
                List<IDbDataParameter> parameters = new List<IDbDataParameter>
                {
                    BizsConfiguration.DbContext.CreateInParameter("IN_GROUP_CD", DbType.Int32, groupCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_GROUP_LIST", DbType.String, groupCDs),
                    BizsConfiguration.DbContext.CreateInParameter("IN_USER_CD", DbType.Int32, userCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_USER_TYPE", DbType.Int32, userType),
                    BizsConfiguration.DbContext.CreateInParameter("IN_UNIT_CD", DbType.Int32, unitCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_DEPT_CD", DbType.Int32, departmentCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_SUMMARY", DbType.Int32, inSummary),
                    BizsConfiguration.DbContext.CreateInParameter("IN_NOT_FINISH", DbType.Int32, not_finished),
                    BizsConfiguration.DbContext.CreateInParameter("IN_DISPOSE_KBN", DbType.Int32, disposeKbnSelected),
                    BizsConfiguration.DbContext.CreateInParameter("IN_EXCLUDE_CD", DbType.Int32, excludeAssetCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_EXPIRED_DATE", DbType.String, expiredDate),
                    BizsConfiguration.DbContext.CreateInParameter("IN_VIEWER_CD", DbType.Int32, loginUserCD),
                    BizsConfiguration.DbContext.CreateInParameter("IN_CONFIRM_PERIOD", DbType.String, confirmPeriod),
                    BizsConfiguration.DbContext.CreateInParameter("IN_ASSET_OBJ", DbType.Int32, assetObj),
                    BizsConfiguration.DbContext.CreateInParameter("IN_PROCESS_STATUS", DbType.Int32, processStatus),
                    BizsConfiguration.DbContext.CreateInParameter("IN_PAGE", DbType.Int32, pageIdx),
                    BizsConfiguration.DbContext.CreateInParameter("IN_PAGE_SIZE", DbType.Int32, pageSize),
                    BizsConfiguration.DbContext.CreateInParameter("IN_ORDER_BY", DbType.String, order),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_TOTAL_COST", DbType.Int32, 10),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_TOTAL_PROCESS", DbType.Int32, 10),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_TOTAL_ROW", DbType.Int32, 10),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_SQL_CHECK", DbType.String, 8000),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_ERR_CD", DbType.Int32, 10),
                    BizsConfiguration.DbContext.CreateOutParameter("OUT_ERR_MSG", DbType.String, 255)
                };

                BizsDbList<T_Asset> result = BizsConfiguration.DbContext.CallToList<T_Asset>("dbo.M_ASSET_CONFIRM_BY_GROUP_THANHNT", parameters);
                err_cd = result.ErrorCode;
                err_msg = result.ErrorMessage;
                totalRecord = 0;
                totalCost = 0;
                totalProcess = 0;
                if (err_cd != 0 && !string.IsNullOrEmpty(err_msg))
                {
                    totalRecord = 0;
                    totalCost = 0;
                    totalProcess = 0;
                    return null;
                }
                if (!string.IsNullOrEmpty(result.Output["OUT_TOTAL_ROW"] + ""))
                    totalRecord = Convert.ToInt32(result.Output["OUT_TOTAL_ROW"]);
                if (!string.IsNullOrEmpty(result.Output["OUT_TOTAL_COST"] + ""))
                    totalCost = Convert.ToInt32(result.Output["OUT_TOTAL_COST"]);
                if (!string.IsNullOrEmpty(result.Output["OUT_TOTAL_PROCESS"] + ""))
                    totalProcess = Convert.ToInt32(result.Output["OUT_TOTAL_PROCESS"]);

                return result.Value;
            }
            catch (Exception ex)
            {
                err_msg = ex.Message;
                err_cd = -1;
            }

            totalRecord = 0;
            totalCost = 0;
            totalProcess = 0;
            return null;
        }

       

    }
}
