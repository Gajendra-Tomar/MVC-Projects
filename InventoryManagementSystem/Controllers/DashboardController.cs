using InventoryManagementSystem.Models.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [RoutePrefix("Dashboard")]
    public class DashboardController : Controller
    {
        String apiUrl = ConfigurationManager.AppSettings["InventoryWebAPI"];

        // GET: Dashboard
        [Route("")]
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }



        [HttpGet]
        public async Task<JsonResult> GetDashboard()
        {
            try
            {
                using (HttpClientHandler handler = new HttpClientHandler())
                {
                    // ye Code Development ke liye he, Production pr nhi jana Chahiye ye Code  Niche Comment kr deta hu jo code nhi jana Chahiye Production pr

                    //  using (HttpClientHandler handler = new HttpClientHandler())
                    //    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;


                    using (HttpClient client = new HttpClient(handler))
                    {
                        client.BaseAddress = new Uri(apiUrl);

                        HttpResponseMessage response =
                            await client.GetAsync("api/DashboardData/GetDashboard");

                        if (response.IsSuccessStatusCode)
                        {
                            var json = await response.Content.ReadAsStringAsync();

                            var data = JsonConvert.DeserializeObject<DashboardVM>(json);

                            return Json(data, JsonRequestBehavior.AllowGet);
                        }

                        return Json(null, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetRecentSales()
        {
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                // ye Code Development ke liye he, Production pr nhi jana Chahiye ye Code  Niche Comment kr deta hu jo code nhi jana Chahiye Production pr

                //  using (HttpClientHandler handler = new HttpClientHandler())
                //    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;


                using (HttpClient client = new HttpClient(handler))
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response =
                        await client.GetAsync("api/DashboardData/GetRecentSales");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data =
                            JsonConvert.DeserializeObject<List<RecentSalesVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetRecentPurchases()
        {
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                // ye Code Development ke liye he, Production pr nhi jana Chahiye ye Code  Niche Comment kr deta hu jo code nhi jana Chahiye Production pr

                //  using (HttpClientHandler handler = new HttpClientHandler())
                //    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;


                using (HttpClient client = new HttpClient(handler))
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response =
                        await client.GetAsync("api/DashboardData/GetRecentPurchases");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data =
                            JsonConvert.DeserializeObject<List<RecentPurchaseVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetLowStockProducts()
        {
            try
            {
                using (HttpClientHandler handler = new HttpClientHandler())
                {
                    // ye Code Development ke liye he, Production pr nhi jana Chahiye ye Code  Niche Comment kr deta hu jo code nhi jana Chahiye Production pr

                    //  using (HttpClientHandler handler = new HttpClientHandler())
                    //    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;


                    using (HttpClient client = new HttpClient(handler))
                    {
                        client.BaseAddress = new Uri(apiUrl);

                        HttpResponseMessage response =
                            await client.GetAsync("api/DashboardData/GetLowStockProducts");

                        if (response.IsSuccessStatusCode)
                        {
                            var json = await response.Content.ReadAsStringAsync();

                            var data =
                                JsonConvert.DeserializeObject<List<LowStockVM>>(json);

                            return Json(data, JsonRequestBehavior.AllowGet);
                        }
                    }
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetMonthlySales()
        {
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                // ye Code Development ke liye he, Production pr nhi jana Chahiye ye Code  Niche Comment kr deta hu jo code nhi jana Chahiye Production pr

                //  using (HttpClientHandler handler = new HttpClientHandler())
                //    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;


                using (HttpClient client = new HttpClient(handler))
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response =
                        await client.GetAsync("api/DashboardData/GetMonthlySales");

                    if (response.IsSuccessStatusCode)
                    {
                        var json =
                            await response.Content.ReadAsStringAsync();

                        var data =
                            JsonConvert.DeserializeObject<List<MonthlySalesVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetMonthlyPurchase()
        {
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                // ye Code Development ke liye he, Production pr nhi jana Chahiye ye Code  Niche Comment kr deta hu jo code nhi jana Chahiye Production pr

                //  using (HttpClientHandler handler = new HttpClientHandler())
                //    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;


                using (HttpClient client = new HttpClient(handler))
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response =
                        await client.GetAsync("api/DashboardData/GetMonthlyPurchase");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data =
                            JsonConvert.DeserializeObject<List<MonthlyPurchaseVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }


        [HttpGet]
        public async Task<JsonResult> GetMonthlyChart()
        {
            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.ServerCertificateCustomValidationCallback =
                    (message, cert, chain, sslPolicyErrors) => true;


                using (HttpClient client = new HttpClient(handler))
                {
                    client.BaseAddress = new Uri(apiUrl);


                    HttpResponseMessage response =
                        await client.GetAsync("api/DashboardData/GetMonthlyChart");


                    if (response.IsSuccessStatusCode)
                    {
                        var json =
                            await response.Content.ReadAsStringAsync();


                        var data =
                            JsonConvert.DeserializeObject<List<MonthlyChartVM>>(json);


                        return Json(data, JsonRequestBehavior.AllowGet);
                    }


                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }




    }
}