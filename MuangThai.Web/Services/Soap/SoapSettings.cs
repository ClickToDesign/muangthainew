using MuangThai.Web.Infrastructure;

namespace MuangThai.Web.Properties
{
    /// <summary>ตัวแทน Settings.Default ของ Web Reference เดิม ค่า URL อ่านจาก appsettings "SoapServices"</summary>
    internal sealed class Settings
    {
        public static Settings Default { get; } = new();
        private static string Url(string key) => AppHttp.Config["SoapServices:" + key] ?? "";

        public string MuangThai_Web_MTIBlueService_MtiBlueService => Url("MtiBlueService");
        public string MuangThai_Web_MTIService_Service => Url("MtiService");
        public string MuangThai_Web_MTILookupDataService_svLookupData => Url("LookupData");
        public string MuangThai_Web_MTISVRunning_svRunning => Url("Running");
    }
}
