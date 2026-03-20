using ECPayCore.Models;
using ECPayCore.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECPayCore.Controllers
{
    public class PaymentController : Controller
    {
        private readonly EcPayService _ecPayService;

        public PaymentController(EcPayService ecPayService)
        {
            _ecPayService = ecPayService;
        }

        public IActionResult Index()
        {
            return View();
        }

        // 顯示結帳頁，自動 Submit 表單到綠界
        [HttpGet]
        public IActionResult Checkout()
        {
            var order = new ECPayOrder
            {
                MerchantID = "2000132",
                MerchantTradeNo = "TEST" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                MerchantTradeDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
                TotalAmount = 100,
                TradeDesc = "測試訂單",
                ItemName = "測試商品A#測試商品B",
                ChoosePayment = "Credit",
                //以下網址請換成你實際可接收的位址
                ReturnURL = "https://yourdomain.com/Payment/Return",
                OrderResultURL = "https://yourdomain.com/Payment/Result",
                ClientBackURL = "https://yourdomain.com/Payment/Complete",
            };

            var parameters = _ecPayService.BuildOrderParameters(order);

            ViewBag.ApiUrl = EcPayService.StageApiUrl;
            ViewBag.FormFields = parameters;

            return View();
        }
    }
}
