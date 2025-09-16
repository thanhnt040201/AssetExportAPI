using AssetExportAPI.Controllers;
using Azure;
using BizsMain.Repositories;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Spreadsheet;
using General.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System.Reflection.Metadata;
using System.Security.Policy;
using System.Text;

namespace AssetExportAPI
{
    public interface IAssetService
    {
        List<T_Asset> GetGroupAssetListConfirm1(
        int groupCD,
        string groupCDs,
        int userCD,
        int userType,
        int unitCD,
        int departmentCD,
        int inSummary,
        int not_finished,
        int disposeKbnSelected,
        int excludeAssetCD,
        string expiredDate,
        string confirmPeriod,
        int assetObj,
        int processStatus,
        int loginUserCD,
        int pageIdx,
        int pageSize,
        string order,
        out int totalRecord,
        out int totalProcess,
        out int totalCost
    );

        Task<List<AssetDto>> GetAssetsAsync(ExportRequest request);

        byte[] GenerateExcel(List<AssetDto> assets);

        byte[] GenerateCsv(List<AssetDto> assets);
    }



    public class AssetService : IAssetService
    {
        private readonly HttpClient _http;
        public List<T_Asset> GetGroupAssetListConfirm1(
        int groupCD,
        string groupCDs,
        int userCD,
        int userType,
        int unitCD,
        int departmentCD,
        int inSummary,
        int not_finished,
        int disposeKbnSelected,
        int excludeAssetCD,
        string expiredDate,
        string confirmPeriod,
        int assetObj,
        int processStatus,
        int loginUserCD,
        int pageIdx,
        int pageSize,
        string order,
        out int totalRecord,
        out int totalProcess,
        out int totalCost)
        {
            return AssetGroupRepository.GetGroupAssetListConfirm1(
                groupCD, groupCDs, userCD, userType, unitCD, departmentCD,
                inSummary, not_finished, disposeKbnSelected, excludeAssetCD,
                expiredDate, confirmPeriod, assetObj, processStatus, loginUserCD,
                pageIdx, pageSize, order,
            out totalRecord, out totalProcess, out totalCost
            );
        }
        public AssetService(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("BackendMVC");
        }




        public async Task<List<AssetDto>> GetAssetsAsync(ExportRequest request)
        {
            return await Task.Run(() =>
            {
                // Parse DisposeKbnSelected -> int bitmask
                int disposeMask = 0;
                if (!string.IsNullOrEmpty(request.DisposeKbnSelected))
                {
                    disposeMask = request.DisposeKbnSelected
                        .Split(',')
                        .Where(x => int.TryParse(x, out _))
                        .Select(int.Parse)
                        .Aggregate(0, (acc, x) => acc | x);
                }

                var query = new AssetQuery
                {
                    GroupCDs = request.GroupCDs,
                    DepartmentCD = int.TryParse(request.SelectedDepartment, out var dept) ? dept : 0,
                    UnitCD = int.TryParse(request.SelectedUnit, out var unit) ? unit : 0,
                    UserCD = int.TryParse(request.SelectedUser, out var user) ? user : 0,
                    UserType = request.SelectedUserType,
                    ConfirmPeriod = request.ConfirmPeriod,
                    AssetObj = int.TryParse(request.SelectedAssetObj, out var obj) ? obj : 0,
                    ProcessStatus = int.TryParse(request.ProcessStatus, out var status) ? status : 0,
                    DisposeKbnSelected = disposeMask,
                    Order = request.OrderObj ?? ""
                };

                int totalRecord, totalProcess, totalCost;
                var assets = AssetGroupRepository.GetGroupAssetListConfirm1(
                    query.GroupCD, query.GroupCDs, query.UserCD, query.UserType,
                    query.UnitCD, query.DepartmentCD, query.InSummary, query.NotFinished,
                    query.DisposeKbnSelected, query.ExcludeAssetCD, query.ExpiredDate,
                    query.ConfirmPeriod, query.AssetObj, query.ProcessStatus,
                    query.LoginUserCD, query.PageIdx, query.PageSize, query.Order,
                    out totalRecord, out totalProcess, out totalCost
                );

                return assets?.Select(a => new AssetDto
                {
                    KanriNo = a.KanriNo,
                    KaikeiNo = a.KaikeiNo,
                    AssetName = a.AssetName,
                    GroupName = a.GroupName,
                    PurchaseInitCost = a.PurchaseInitCost,
                    InstallLocation = a.InstallLocation,
                    UsingUserName = a.UsingUserName,
                    KanriUserName = a.KanriUserName,
                    ConfirmDate = a.ConfirmDate,
                    ConfirmUser = a.ConfirmUser,
                    PurchaseDateString = a.PurchaseDate?.ToString("yyyy/MM/dd"),
                    DisposeDateString = a.DisposeDate?.ToString("yyyy/MM/dd")
                }).ToList() ?? new List<AssetDto>();
            });
        }


        public byte[] GenerateExcel(List<AssetDto> assets)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("資産確認");

            var headers = new[]
            {
            "資産番号","会計資産番号","資産補助番号","購入日","除売却日",
            "資産グループ名","資産名","購入金額（円）","設置場所",
            "使用者","管理者","確認日","確認時間","確認者"
        };

            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            int row = 2;
            foreach (var asset in assets)
            {
                ws.Cell(row, 1).Value = asset.KanriNo;
                ws.Cell(row, 2).Value = asset.KaikeiNo;
                ws.Cell(row, 3).Value = "";
                ws.Cell(row, 4).Value = asset.PurchaseDateString;
                ws.Cell(row, 5).Value = asset.DisposeDateString;
                ws.Cell(row, 6).Value = asset.GroupName;
                ws.Cell(row, 7).Value = asset.AssetName;
                ws.Cell(row, 8).Value = asset.PurchaseInitCost;
                ws.Cell(row, 9).Value = asset.InstallLocation;
                ws.Cell(row, 10).Value = asset.UsingUserName;
                ws.Cell(row, 11).Value = asset.KanriUserName;
                ws.Cell(row, 12).Value = asset.ConfirmDate?.ToString("yyyy/MM/dd") ?? "";
                ws.Cell(row, 13).Value = asset.ConfirmDate?.ToString("HH:mm") ?? "";
                ws.Cell(row, 14).Value = asset.ConfirmUser;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GenerateCsv(List<AssetDto> assets)
        {
            var sb = new StringBuilder();
            sb.AppendLine("資産番号,会計資産番号,資産補助番号,購入日,除売却日,資産グループ名,資産名,購入金額（円）,設置場所,使用者,管理者,確認日,確認時間,確認者");

            foreach (var a in assets)
            {
                var row = string.Join(",",
                    a.KanriNo,
                    a.KaikeiNo,
                    "",
                    a.PurchaseDateString,
                    a.DisposeDateString,
                    a.GroupName,
                    a.AssetName,
                    a.PurchaseInitCost,
                    a.InstallLocation,
                    a.UsingUserName,
                    a.KanriUserName,
                    a.ConfirmDate?.ToString("yyyy/MM/dd") ?? "",
                    a.ConfirmDate?.ToString("HH:mm") ?? "",
                    a.ConfirmUser
                );
                sb.AppendLine(row);
            }

            return Encoding.GetEncoding(932).GetBytes(sb.ToString());
        }
    }

}
