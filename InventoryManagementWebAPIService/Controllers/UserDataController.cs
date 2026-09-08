using InventoryManagementWebAPIService.DAL;
using InventoryManagementWebAPIService.Models;
using System;
using System.Linq;
using System.Web.Http;

namespace InventoryManagementWebAPIService.Controllers
{
    [RoutePrefix("API/UserData")]
    public class UserDataController : ApiController
    {
        private readonly InventoryDBContext db = new InventoryDBContext();   
        
        
    }
}