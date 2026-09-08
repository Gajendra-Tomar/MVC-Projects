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
using System.Web.Security;

namespace InventoryManagementSystem.Controllers
{
    [RoutePrefix("Dashboard")]
    [SessionAuthorize]
    public class DashboardController : BaseController
    {
        String apiUrl = ConfigurationManager.AppSettings["InventoryWebAPI"];

        // GET: Dashboard
        [Route("")]
        public ActionResult Index()
        {
            var ticket = FormsAuthentication.Decrypt(HttpContext.Request.Cookies[FormsAuthentication.FormsCookieName].Value);


            string userId = Convert.ToString(ticket.UserData);

            if (HttpContext.User.Identity.Name == null)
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
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/DashboardData/GetDashboard?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<DashboardVM>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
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
            finally
            {

            }

        }


        [HttpGet]
        public async Task<JsonResult> GetRecentSales()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/DashboardData/GetRecentSales?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<List<RecentSalesVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(null, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Error = ex.Message,
                    Inner = ex.InnerException?.Message
                }, JsonRequestBehavior.AllowGet);
            }
            finally
            {

            }


        }


        [HttpGet]
        public async Task<JsonResult> GetRecentPurchases()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/DashboardData/GetRecentPurchases?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<List<RecentPurchaseVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(null, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(ex.ToString());
            }
            finally
            {

            }

        }


        [HttpGet]
        public async Task<JsonResult> GetLowStockProducts()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/DashboardData/GetLowStockProducts?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<List<LowStockVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(null, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
            finally
            {

            }

        }


        [HttpGet]
        public async Task<JsonResult> GetMonthlySales()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/DashboardData/GetMonthlySales?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<List<MonthlySalesVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Error = ex.Message,
                    Inner = ex.InnerException?.Message
                }, JsonRequestBehavior.AllowGet);
            }
            finally
            {

            }

        }


        [HttpGet]
        public async Task<JsonResult> GetMonthlyPurchase()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/DashboardData/GetMonthlyPurchase?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<List<MonthlyPurchaseVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
            catch(Exception ex)
            {
                return Json(new
                {
                    Error = ex.Message,
                    Inner = ex.InnerException?.Message
                }, JsonRequestBehavior.AllowGet);
            }

        }


        [HttpGet]
        public async Task<JsonResult> GetMonthlyChart()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);

                    HttpResponseMessage response = await client.GetAsync("API/DashboardData/GetMonthlyChart?companyId=" + CurrentCompanyId);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var data = JsonConvert.DeserializeObject<List<MonthlyChartVM>>(json);

                        return Json(data, JsonRequestBehavior.AllowGet);
                    }

                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
            catch(Exception ex)
            {
                throw;
            }
            finally
            {

            }

        }



    }
}