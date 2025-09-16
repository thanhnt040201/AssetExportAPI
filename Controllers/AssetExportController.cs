using BizsWeb.Extensions.Attribute;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;


namespace AssetExportAPI.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    [BizsApiAuthorize]
    public class AssetExportController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetExportController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        /// <summary>
        /// Xuất Excel
        /// </summary>
        [HttpPost("excel")]
        public async Task<IActionResult> ExportExcel([FromBody] ExportRequest req)
        {
            try
            {
                var lstAsset = await _assetService.GetAssetsAsync(req);
                if (lstAsset == null || lstAsset.Count == 0)
                    return BadRequest(new { Status = "00", Message = "該当データはありません。" });

                var bytes = _assetService.GenerateExcel(lstAsset);
                return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"資産確認_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "99", Message = ex.Message, Stack = ex.StackTrace });
            }
        }


        /// <summary>
        /// Xuất CSV
        /// </summary>
        [AllowAnonymous]
        [HttpPost("csv")]
        public async Task<IActionResult> ExportCsv([FromBody] ExportRequest req)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var lstAsset = await _assetService.GetAssetsAsync(req);

            if (lstAsset == null || lstAsset.Count == 0)
                return BadRequest(new { Status = "00", Message = "該当データはありません。" });

            var bytes = _assetService.GenerateCsv(lstAsset);
            var fileName = $"資産確認_{DateTime.Now:yyyyMMddHHmmss}.csv";

            return File(bytes, "text/csv; charset=shift_jis", fileName);
        }
        [AllowAnonymous]
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("thanh cong");
        }

    }


    /// <summary>
    /// Model nhận từ client
    /// </summary>
    public class ExportRequest
    {
        public string GroupCDs { get; set; }
        public int UserCD { get; set; }

        public string SelectedDepartment { get; set; }
        public string SelectedUnit { get; set; }
        public string SelectedUser { get; set; }
        public int SelectedUserType { get; set; }
        public string ConfirmPeriod { get; set; }
        public string SelectedAssetObj { get; set; }
        public string ProcessStatus { get; set; }

        // Nhận chuỗi "1,2,4,8" và convert sang int (bitmask)
        public string DisposeKbnSelected { get; set; }

        // Nhận list order object
        public string OrderObj { get; set; }
    }

    public class OrderItem
    {
        public int Column { get; set; }
        public string Dir { get; set; }
    }


    public class AssetQuery
    {
        public int GroupCD { get; set; }
        public string GroupCDs { get; set; }
        public int UserCD { get; set; }
        public int UserType { get; set; }
        public int UnitCD { get; set; }
        public int DepartmentCD { get; set; }
        public int InSummary { get; set; } = 0;
        public int NotFinished { get; set; } = 0;
        public int DisposeKbnSelected { get; set; }
        public int ExcludeAssetCD { get; set; } = 0;
        public string ExpiredDate { get; set; } = "";
        public string ConfirmPeriod { get; set; }
        public int AssetObj { get; set; }
        public int ProcessStatus { get; set; }
        public int LoginUserCD { get; set; }
        public int PageIdx { get; set; } = 1;
        public int PageSize { get; set; } = 100000;
        public string Order { get; set; }
    }
    public class AssetDto
    {
        public string KanriNo { get; set; }
        public string KaikeiNo { get; set; }
        public string GroupName { get; set; }
        public string AssetName { get; set; }
        public string PurchaseDateString { get; set; }
        public string DisposeDateString { get; set; }
        public decimal PurchaseInitCost { get; set; }
        public string InstallLocation { get; set; }
        public string UsingUserName { get; set; }
        public string KanriUserName { get; set; }
        public DateTime? ConfirmDate { get; set; }
        public string ConfirmUser { get; set; }
    }
    public class T_Asset
    {
        public int AssetCD { get; set; }
        public int AssetTypeCD { get; set; }
        public string AssetTypeName { get; set; }
        public string? AbbreviationName { get; set; }
        public int AssetGroupCD { get; set; }
        public string GroupName { get; set; }
        public string GroupDispOrder { get; set; }
        public string AssetName { get; set; }
        public string KanriNo { get; set; }
        public string DeviceNo { get; set; }
        public int KanriUserCD { get; set; }
        public int UsingStatusKbn { get; set; }
        public int ProvideKbn { get; set; }
        public int SharedKbn { get; set; }
        public int CustomerUseKbn { get; set; }
        public int ProductionKbn { get; set; }
        public int UsingUserCD { get; set; }
        public string? Rto { get; set; }
        public string? Knumber { get; set; }
        public int UsingPlaceKbn { get; set; }
        public DateTime? StartUseDate { get; set; }
        public DateTime? EndUseDate { get; set; }
        public int? ManagementUnitCD { get; set; }
        public int PurchaseKbn { get; set; }
        public string PurchaseCompany { get; set; }
        public int KeiyakuKbn { get; set; }

        public string RingoNo { get; set; }
        public int PurchaseInitCost { get; set; }
        public string PurchaseInitCostFormated
        {
            get
            {
                return PurchaseInitCost.ToString("C", CultureInfo.GetCultureInfo("ja-JP"));
            }
        }
        public int MonthlyCost { get; set; }
        public string Remarks { get; set; }
        public int DelFlg { get; set; }
        public int CreateUserCD { get; set; }
        public string CreateUserName { get; set; }
        public DateTime CreateDate { get; set; }
        public int ModifyUserCD { get; set; }
        public string ModifyUserName { get; set; }
        public DateTime? ModifyDate { get; set; }
        public string Item1 { get; set; }
        public string Item2 { get; set; }
        public string Item3 { get; set; }
        public string Item4 { get; set; }
        public string Item5 { get; set; }
        public string Item6 { get; set; }
        public string Item7 { get; set; }
        public string Item8 { get; set; }
        public string Item9 { get; set; }
        public string Item10 { get; set; }
        public string Item11 { get; set; }
        public string Item12 { get; set; }
        public string Item13 { get; set; }
        public string Item14 { get; set; }
        public string Item15 { get; set; }
        public string Item16 { get; set; }
        public string Item17 { get; set; }
        public string Item18 { get; set; }
        public string Item19 { get; set; }
        public string Item20 { get; set; }
        public string Item21 { get; set; }
        public string Item22 { get; set; }
        public string Item23 { get; set; }
        public string Item24 { get; set; }
        public string Item25 { get; set; }
        public string Item26 { get; set; }
        public string Item27 { get; set; }
        public string Item28 { get; set; }
        public string Item29 { get; set; }
        public string Item30 { get; set; }
        public int AssetObjFlg { get; set; }
        public string AssetObjText { get; set; }
        public int DisposeObjKbn { get; set; }
        public DateTime? DisposeDate { get; set; }
        public int PaymentKbn { get; set; }
        public int PaymentDeptKbn { get; set; }
        public int OyaFlg { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public int InstallLocationKbn { get; set; }
        public string KaikeiNo { get; set; }
        public string ImageLocation { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string KanriBu { get; set; }
        public string ConfirmStatus { get; set; }
        public DateTime? ConfirmDate { get; set; }
        public string ConfirmUser { get; set; }
        public string confirmDateString
        {
            get
            {
                return ConfirmDate != null ? ConfirmDate.Value.ToString("yyyy/MM/dd HH:mm:ss") : "";
            }
        }
        public string ReturnDateString
        {
            get
            {
                return ReturnDate != null ? ReturnDate.Value.ToString("yyyy/MM/dd") : "";
            }
        }
        // ------------- Extra ----------------
        public string UsingUserName { get; set; }
        public string KanriUserName { get; set; }
        public string UsingStatus { get; set; }
        public string UsingPlace { get; set; }
        public string ContractType { get; set; }
        public string PurchaseKbnString { get; set; }
        public string AssetObjString { get; set; }
        public string DisposeObjString { get; set; }
        public string InstallLocation { get; set; }
        public string DisposeDateString
        {
            get
            {
                return DisposeDate != null ? DisposeDate.Value.ToString("yyyy/MM/dd") : "";
            }
        }
        public string PurchaseDateString
        {
            get
            {
                return PurchaseDate != null ? PurchaseDate.Value.ToString("yyyy/MM/dd") : "";
            }
        }
        public string PaymentKbnString { get; set; }
        public string PaymentDeptKbnString { get; set; }
        public string OyaFlgString
        {
            get
            {
                if (OyaFlg == 1)
                    return "親";
                else if (OyaFlg == 2)
                    return "子";
                else
                    return "無し";
            }
        }
        public string ModifyDateString
        {
            get
            {
                return ModifyDate != null ? ModifyDate.Value.ToString("yyyy/MM/dd") : "";
            }
        }
        public string CreateDateString
        {
            get
            {
                return CreateDate.ToString("yyyy/MM/dd");
            }
        }
        public string RowColor
        {
            get
            {
                if (UsingStatusKbn == 9)
                    return "new";
                else if (UsingStatusKbn == 8)
                    return "repeal";
                else
                    return "";
            }
        }
        public string StartUseDateString
        {
            get
            {
                return StartUseDate != null ? StartUseDate.Value.ToString("yyyy/MM/dd") : "";
            }
        }
        public string EndUseDateString
        {
            get
            {
                return EndUseDate != null ? EndUseDate.Value.ToString("yyyy/MM/dd") : "";
            }
        }
        public int ParentCD { get; set; }
        public string ParentString1 { get; set; }
        public void setExtendItemsFromString(string listItems)
        {
            var items = listItems.Split(',');

            if (items.Length >= 1)
            {
                Item1 = items[0];
            }
            if (items.Length >= 2)
            {

                Item2 = items[1];
            }
            if (items.Length >= 3)
            {

                Item3 = items[2];
            }
            if (items.Length >= 4)
            {

                Item4 = items[3];
            }
            if (items.Length >= 5)
            {

                Item5 = items[4];
            }
            if (items.Length >= 6)
            {
                Item6 = items[5];
            }
            if (items.Length >= 7)
            {
                Item7 = items[6];
            }
            if (items.Length >= 8)
            {
                Item8 = items[7];
            }
            if (items.Length >= 9)
            {
                Item9 = items[8];
            }
            if (items.Length >= 10)
            {
                Item10 = items[9];
            }
            if (items.Length >= 11)
            {
                Item11 = items[10];
            }
            if (items.Length >= 12)
            {
                Item12 = items[11];
            }
            if (items.Length >= 13)
            {
                Item13 = items[12];
            }
            if (items.Length >= 14)
            {
                Item14 = items[13];
            }
            if (items.Length >= 15)
            {
                Item15 = items[14];
            }
            if (items.Length >= 16)
            {
                Item16 = items[15];
            }
            if (items.Length >= 17)
            {
                Item17 = items[16];
            }
            if (items.Length >= 18)
            {
                Item18 = items[17];
            }
            if (items.Length >= 19)
            {
                Item19 = items[18];
            }
            if (items.Length >= 20)
            {
                Item20 = items[19];
            }
            if (items.Length >= 21)
            {
                Item21 = items[20];
            }
            if (items.Length >= 22)
            {
                Item22 = items[21];
            }
            if (items.Length >= 23)
            {
                Item23 = items[22];
            }
            if (items.Length >= 24)
            {
                Item24 = items[23];
            }
            if (items.Length >= 25)
            {
                Item25 = items[24];
            }
            if (items.Length >= 26)
            {
                Item26 = items[25];
            }
            if (items.Length >= 27)
            {
                Item27 = items[26];
            }
            if (items.Length >= 28)
            {
                Item28 = items[27];
            }
            if (items.Length >= 29)
            {
                Item29 = items[28];
            }
            if (items.Length >= 30)
            {
                Item30 = items[29];
            }
        }
        public bool HasAssetImage { get; set; }
        public string GetExtendItemByIndex(int idx)
        {
            if (idx == 1)
                return Item1;
            if (idx == 2)
                return Item2;
            if (idx == 3)
                return Item3;
            if (idx == 4)
                return Item4;
            if (idx == 5)
                return Item5;
            if (idx == 6)
                return Item6;
            if (idx == 7)
                return Item7;
            if (idx == 8)
                return Item8;
            if (idx == 9)
                return Item9;
            if (idx == 10)
                return Item10;
            if (idx == 11)
                return Item11;
            if (idx == 12)
                return Item12;
            if (idx == 13)
                return Item13;
            if (idx == 14)
                return Item14;
            if (idx == 15)
                return Item15;
            if (idx == 16)
                return Item16;
            if (idx == 17)
                return Item17;
            if (idx == 18)
                return Item18;
            if (idx == 19)
                return Item19;
            if (idx == 20)
                return Item20;
            if (idx == 21)
                return Item21;
            if (idx == 22)
                return Item22;
            if (idx == 23)
                return Item23;
            if (idx == 24)
                return Item24;
            if (idx == 25)
                return Item25;
            if (idx == 26)
                return Item26;
            if (idx == 27)
                return Item27;
            if (idx == 28)
                return Item28;
            if (idx == 29)
                return Item29;
            if (idx == 30)
                return Item30;
            else
                return "";
        }
    }
}
