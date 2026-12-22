using InventoryManagementWebAPIService.DAL;
using InventoryManagementWebAPIService.Models;
using InventoryManagementWebAPIService.Models.ViewModels;
using System;
using System.Linq;
using System.Web.Http;

namespace InventoryManagementWebAPIService.Controllers
{
    [RoutePrefix("API/SalesAPI")]
    public class SalesApiController : ApiController
    {
        InventoryDBContext db = new InventoryDBContext();


        [HttpPost]
        [Route("SaveSales")]
        public IHttpActionResult SaveSales(SalesVM model)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    Sales sales = new Sales();

                    sales.CustomerId = model.CustomerId;
                    sales.InvoiceNo = model.InvoiceNo;
                    sales.SalesDate = model.SalesDate;
                    sales.GrandTotal = model.GrandTotal;
                    sales.Remarks = model.Remarks;
                    sales.IsActive = true;
                    sales.CreatedDate = DateTime.Now;
                    sales.CreatedBy = model.CreatedBy;
                    sales.CompanyId = model.CompanyId;
                    db.Sales.Add(sales);

                    db.SaveChanges();

                    foreach (var item in model.SalesDetails)
                    {
                        SalesDetail detail = new SalesDetail();

                        detail.SalesId = sales.SalesId;
                        detail.ProductId = item.ProductId;
                        detail.Qty = (int)item.Qty;
                        detail.Rate = item.Rate;
                        detail.Amount = item.Amount;
                        detail.CompanyId = model.CompanyId;
                        detail.CreatedDate = DateTime.Now;
                        detail.CreatedBy = model.CreatedBy;
                        detail.IsActive = true;

                        db.SalesDetails.Add(detail);

                        var product = db.Products.FirstOrDefault(x => x.CompanyId == model.CompanyId && x.ProductId == item.ProductId && x.IsActive);

                        if (product == null)
                            throw new Exception("Product Not Found.");

                        if (product.CurrentStock < item.Qty)
                            throw new Exception(product.ProductName + " Stock Not Available.");

                        product.CurrentStock -= (int)item.Qty;
                    }

                    db.SaveChanges();

                    transaction.Commit();

                    return Ok(new
                    {
                        Success = true,
                        Message = "Sales Saved Successfully."
                    });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return BadRequest(ex.Message);
                }
            }
        }


        [HttpPut]
        [Route("UpdateSales")]
        public IHttpActionResult UpdateSales(SalesVM model)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var sales = db.Sales.FirstOrDefault(x => x.CompanyId == model.CompanyId && x.SalesId == model.SalesId);

                    if (sales == null)
                        return BadRequest("Sales Not Found.");

                    sales.CustomerId = model.CustomerId;
                    sales.InvoiceNo = model.InvoiceNo;
                    sales.SalesDate = model.SalesDate;
                    sales.GrandTotal = model.GrandTotal;
                    sales.Remarks = model.Remarks;
                    sales.ModifiedBy = model.ModifiedBy;
                    sales.ModifiedDate = DateTime.Now;
                    sales.CompanyId = model.CompanyId;
                    sales.IsActive = true;
                    db.SaveChanges();

                    var oldDetails = db.SalesDetails.Where(x => x.SalesId == model.SalesId).ToList();

                    foreach (var item in oldDetails)
                    {
                        var product = db.Products.FirstOrDefault(x => x.CompanyId == model.CompanyId && x.ProductId == item.ProductId);

                        if (product != null)
                        {
                            product.CurrentStock += item.Qty;
                        }
                    }
                    db.SalesDetails.RemoveRange(oldDetails);

                    db.SaveChanges();

                    foreach (var item in model.SalesDetails)
                    {
                        var product = db.Products.FirstOrDefault(x => x.CompanyId == model.CompanyId && x.ProductId == item.ProductId && x.IsActive);

                        if (product == null)
                            throw new Exception("Product Not Found.");

                        if (product.CurrentStock < item.Qty)
                            throw new Exception(product.ProductName + " Stock Not Available.");

                        SalesDetail detail = new SalesDetail();

                        detail.SalesId = sales.SalesId;
                        detail.ProductId = item.ProductId;
                        detail.Qty = (int)item.Qty;
                        detail.Rate = item.Rate;
                        detail.Amount = item.Amount;

                        detail.CompanyId = model.CompanyId;
                        detail.ModifiedDate = DateTime.Now;
                        detail.ModifiedBy = model.ModifiedBy;
                        detail.IsActive = true;

                        db.SalesDetails.Add(detail);

                        product.CurrentStock -= (int)item.Qty;
                    }

                    db.SaveChanges();

                    transaction.Commit();

                    return Ok(new
                    {
                        Success = true,
                        Message = "Sales Updated Successfully."
                    });

                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return BadRequest(ex.Message);
                }


            }
        }


        [HttpGet]
        [Route("GetSalesById")]
        public IHttpActionResult GetSalesById(Guid companyId , int id)
        {
            try
            {
                var sales = db.Sales.FirstOrDefault(x => x.CompanyId == companyId && x.SalesId == id && x.IsActive);

                if (sales == null)
                    return NotFound();

                SalesVM model = new SalesVM();

                model.SalesId = sales.SalesId;
                model.CustomerId = sales.CustomerId;
                model.InvoiceNo = sales.InvoiceNo;
                model.SalesDate = sales.SalesDate;
                model.GrandTotal = sales.GrandTotal;
                model.Remarks = sales.Remarks;

                model.SalesDetails = db.SalesDetails.Where(x => x.SalesId == id)
                                       .Select(x => new SalesDetailVM
                                       {
                                           ProductId = x.ProductId,
                                           Qty = x.Qty,
                                           Rate = x.Rate,
                                           Amount = x.Amount
                                       }).ToList();

                return Ok(model);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete]
        [Route("DeleteSales")]
        public IHttpActionResult DeleteSales(Guid companyId, int id, Guid userId)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    var sales = db.Sales.FirstOrDefault(x => x.CompanyId == companyId && x.SalesId == id && x.IsActive);

                    if (sales == null)
                        return BadRequest("Sales Not Found.");

                    var details = db.SalesDetails.Where(x => x.SalesId == id).ToList();

                    foreach (var item in details)
                    {
                        var product = db.Products.FirstOrDefault(x => x.CompanyId == companyId && x.ProductId == item.ProductId && x.IsActive);

                        if (product != null)
                        {
                            product.CurrentStock += item.Qty;
                        }
                    }

                    db.SalesDetails.RemoveRange(details);

                    // Soft Delete
                    sales.ModifiedBy = userId;
                    sales.ModifiedDate = DateTime.Now;
                    sales.IsActive = false;

                    db.SaveChanges();

                    transaction.Commit();

                    return Ok(new
                    {
                        Success = true,
                        Message = "Sales Deleted Successfully."
                    });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return BadRequest(ex.Message);
                }
            }
        }



        [HttpGet]
        [Route("GetSalesList")]
        public IHttpActionResult GetSalesList(Guid companyId)
        {
            try
            {
                var data = (from s in db.Sales
                            join c in db.Customers
                            on s.CustomerId equals c.CustomerId
                            where s.CompanyId == companyId && s.IsActive == true
                            orderby s.SalesId descending
                            select new SalesListVM
                            {
                                SalesId = s.SalesId,

                                InvoiceNo = s.InvoiceNo,

                                SalesDate = s.SalesDate,

                                CustomerName = c.CustomerName,

                                GrandTotal = s.GrandTotal

                            }).ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        [Route("GetInvoice")]
        public IHttpActionResult GetInvoice(Guid companyId, int id)
        {
            try
            {
                var sales = db.Sales.FirstOrDefault(x => x.CompanyId == companyId && x.SalesId == id && x.IsActive);

                if (sales == null)
                    return NotFound();

                var customer = db.Customers.FirstOrDefault(x => x.CompanyId == companyId && x.CustomerId == sales.CustomerId && x.IsActive);

                InvoiceVM invoice = new InvoiceVM();

                invoice.SalesId = sales.SalesId;
                invoice.InvoiceNo = sales.InvoiceNo;
                invoice.SalesDate = sales.SalesDate;
                invoice.CustomerName = customer.CustomerName;
                invoice.MobileNo = customer.MobileNo;
                invoice.Address = customer.Address;
                invoice.GrandTotal = sales.GrandTotal;

                invoice.InvoiceDetails = (from d in db.SalesDetails
                                          join p in db.Products
                                          on d.ProductId equals p.ProductId
                                          where d.SalesId == sales.SalesId
                                          select new InvoiceDetailVM
                                          {
                                              ProductName = p.ProductName,
                                              Qty = d.Qty,
                                              Rate = d.Rate,
                                              Amount = d.Amount
                                          }).ToList();

                return Ok(invoice);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




    }
}