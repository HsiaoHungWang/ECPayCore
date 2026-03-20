using ECPayCore.Models;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace ECPayCore.Services
{
    public class EcPayService
    {
        // 測試環境金鑰，正式環境請替換
        private const string HashKey = "5294y06JbISpM5x9";
        private const string HashIV = "v77hoKGq4kWxNNIS";

        public const string StageApiUrl = "https://payment-stage.ecpay.com.tw/Cashier/AioCheckOut/V5";
        public const string ProdApiUrl = "https://payment.ecpay.com.tw/Cashier/AioCheckOut/V5";

        /// <summary>
        /// 產生 CheckMacValue
        /// </summary>
        public string GenerateCheckMacValue(Dictionary<string, string> parameters)
        {
            // Step 1: 依參數名稱英文字母 a-z 排序
            var sorted = parameters
                .OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase)
                .ToList();

            // Step 2: 組合字串 HashKey=...&參數=值&...&HashIV=...
            var raw = $"HashKey={HashKey}&" +
                      string.Join("&", sorted.Select(p => $"{p.Key}={p.Value}")) +
                      $"&HashIV={HashIV}";

            // Step 3: URL Encode 後轉小寫
            var encoded = HttpUtility.UrlEncode(raw).ToLower();

            // Step 4: SHA256 加密後轉大寫（依官方範例）
            return SHA256Encrypt(encoded);
        }


        /// <summary>
        /// 依照官方範例進行 SHA256 加密
        /// </summary>
        private static string SHA256Encrypt(string originalString)
        {
            using var crypto = SHA256.Create(); // ✅ 取代 SHA256CryptoServiceProvider

            byte[] source = Encoding.Default.GetBytes(originalString);
            byte[] hash = crypto.ComputeHash(source);

            string result = string.Empty;
            for (int i = 0; i < hash.Length; i++)
            {
                result += hash[i].ToString("X2");
            }

            return result.ToUpper();
        }

        /// <summary>
        /// 建立綠界訂單參數 (含 CheckMacValue)
        /// </summary>
        public Dictionary<string, string> BuildOrderParameters(ECPayOrder order)
        {
            var parameters = new Dictionary<string, string>
        {
            { "MerchantID",        order.MerchantID },
            { "MerchantTradeNo",   order.MerchantTradeNo },
            { "MerchantTradeDate", order.MerchantTradeDate },
            { "PaymentType",       order.PaymentType },
            { "TotalAmount",       order.TotalAmount.ToString() },
            { "TradeDesc",         order.TradeDesc },
            { "ItemName",          order.ItemName },
            { "ReturnURL",         order.ReturnURL },
            { "ChoosePayment",     order.ChoosePayment },
            { "EncryptType",       order.EncryptType.ToString() },
        };

            if (!string.IsNullOrEmpty(order.OrderResultURL))
                parameters["OrderResultURL"] = order.OrderResultURL;

            if (!string.IsNullOrEmpty(order.ClientBackURL))
                parameters["ClientBackURL"] = order.ClientBackURL;

            parameters["CheckMacValue"] = GenerateCheckMacValue(parameters);

            return parameters;
        }

        /// <summary>
        /// 驗證綠界回傳的 CheckMacValue
        /// </summary>
        public bool VerifyCheckMacValue(IFormCollection form)
        {
            var parameters = form.Keys
                .Where(k => k != "CheckMacValue")
                .ToDictionary(k => k, k => form[k].ToString());

            var expected = GenerateCheckMacValue(parameters);
            return string.Equals(expected, form["CheckMacValue"].ToString(),
                                 StringComparison.OrdinalIgnoreCase);
        }
    }
}
