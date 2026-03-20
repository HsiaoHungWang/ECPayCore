namespace ECPayCore.Models
{
    public class ECPayOrder
    {
       
        
            public string MerchantID { get; set; } = "2000132"; // 測試商店代號
            public string MerchantTradeNo { get; set; } = string.Empty;
            public string MerchantTradeDate { get; set; } = string.Empty;
            public string PaymentType { get; set; } = "aio";
            public int TotalAmount { get; set; }
            public string TradeDesc { get; set; } = string.Empty;
            public string ItemName { get; set; } = string.Empty;
            public string ReturnURL { get; set; } = string.Empty;
            public string ChoosePayment { get; set; } = "ALL";
            public string CheckMacValue { get; set; } = string.Empty;
            public int EncryptType { get; set; } = 1;
            public string OrderResultURL { get; set; } = string.Empty;
            public string ClientBackURL { get; set; } = string.Empty;
        }
 
}
