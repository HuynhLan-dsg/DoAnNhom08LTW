using System.Text.Json.Serialization;

namespace DoAnNhom08LTW.Models.ViewModels
{
    public class TinhThanhViewModel
    {
        [JsonPropertyName("code")]
        public int MaTinh { get; set; }

        [JsonPropertyName("name")]
        public string TenTinh { get; set; } = "";

        [JsonPropertyName("wards")]
        public List<PhuongXaViewModel> PhuongXas { get; set; }
            = new();
    }

    public class PhuongXaViewModel
    {
        [JsonPropertyName("code")]
        public int MaXa { get; set; }

        [JsonPropertyName("name")]
        public string TenXa { get; set; } = "";
    }
}