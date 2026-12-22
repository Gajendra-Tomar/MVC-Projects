using InventoryManagementWebAPIService.DAL;
using InventoryManagementWebAPIService.Models;
using InventoryManagementWebAPIService.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace InventoryManagementWebAPIService.Controllers
{
    [RoutePrefix("API/PurchaseData")]
    public class PurchaseDataController : ApiController
    {
        InventoryDBContext db = new InventoryDBContext();

        [HttpGet]
        [Route("GetSuppliers")]
        public IHttpActionResult GetSuppliers(Guid companyId)
        {
            try
            {
                var data = db.Suppliers.Where(x => x.CompanyId == companyId && x.IsActive)
                             .OrderBy(x => x.SupplierName)
                             .Select(x => new
                             {
                                 x.SupplierId,
                                 x.SupplierName
                             })
                             .ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("SavePurchase")]
        public IHttpActionResult SavePurchase(PurchaseVM model)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    Purchase purchase = new Purchase();

                    purchase.SupplierId = model.SupplierId;
                    purchase.InvoiceNo = model.InvoiceNo;
                    purchase.PurchaseDate = model.PurchaseDate;
                    purchase.GrandTotal = model.GrandTotal;
                    purchase.Remarks = model.Remarks;
                    purchase.IsActive = true;
                    purchase.CreatedDate = DateTime.Now;
                    purchase.CompanyId = model.CompanyId;
                    purchase.CreatedBy = model.CreatedBy;

                    db.Purchases.Add(purchase);

                    db.SaveChanges();


                    foreach (var item in model.PurchaseDetails)
                    {
                        PurchaseDetail detail = new PurchaseDetail();

                        detail.PurchaseId = purchase.PurchaseId;
                        detail.ProductId = item.ProductId;
                        detail.Qty = item.Qty;
                        detail.Rate = item.Rate;
                        detail.Amount = item.Amount;
                        detail.CompanyId = model.CompanyId;
                        detail.CreatedBy = model.CreatedBy;
                        detail.CreatedDate = DateTime.Now;
                        detail.IsActive = true;

                        db.PurchaseDetails.Add(detail);

                        Product product = db.Products.FirstOrDefault(x => x.CompanyId == model.CompanyId && x.ProductId == item.ProductId);

                        if (product != null)
                        {
                            product.CurrentStock += Convert.ToInt32(item.Qty);

                            db.Entry(product).State = EntityState.Modified;
                        }

                    }
                    db.SaveChanges();

                    transaction.Commit();

                    return Ok(new
                    {
                        Success = true,
                        Message = "Purchase Saved Successfully."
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
        [Route("GetPurchaseList")]
        public IHttpActionResult GetPurchaseList(Guid companyId)
        {
            try
            {
                var data = (from p in db.Purchases
                            join s in db.Suppliers
                            on p.SupplierId equals s.SupplierId

                            where p.CompanyId == companyId && p.IsActive == true

                            select new PurchaseListVM
                            {
                                PurchaseId = p.PurchaseId,

                                InvoiceNo = p.InvoiceNo,

                                SupplierName = s.SupplierName,

                                PurchaseDate = p.PurchaseDate,

                                GrandTotal = p.GrandTotal ?? 0m
                            }).OrderByDescending(x => x.PurchaseId).ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetPurchaseById")]
        public IHttpActionResult GetPurchaseById(Guid companyId, int id)
        {
            try
            {
                var purchase = db.Purchases.FirstOrDefault(x => x.CompanyId == companyId && x.PurchaseId == id);

                if (purchase == null)
                    return NotFound();

                PurchaseVM model = new PurchaseVM();

                model.PurchaseId = purchase.PurchaseId;
                model.SupplierId = purchase.SupplierId;
                model.InvoiceNo = purchase.InvoiceNo;
                model.PurchaseDate = purchase.PurchaseDate;
                model.GrandTotal = purchase.GrandTotal ?? 0m;
                model.Remarks = purchase.Remarks;

                model.PurchaseDetails = db.PurchaseDetails
                                          .Where(x => x.CompanyId == companyId && x.PurchaseId == id)
                                          .Select(x => new PurchaseDetailVM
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


        [HttpPut]
        [Route("UpdatePurchase")]
        public IHttpActionResult UpdatePurchase(PurchaseVM model)
        {
            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {

                    Purchase purchase = db.Purchases.FirstOrDefault(x => x.CompanyId == model.CompanyId && x.PurchaseId == model.PurchaseId);

                    purchase.SupplierId = model.SupplierId;

                    purchase.InvoiceNo = model.InvoiceNo;

                    purchase.PurchaseDate = model.PurchaseDate;

                    purchase.GrandTotal = model.GrandTotal;

                    purchase.Remarks = model.Remarks;
                    purchase.ModifiedBy = model.ModifiedBy;
                    purchase.ModifiedDate = DateTime.Now;

                    db.Entry(purchase).State = EntityState.Modified;

                    var oldDetails = db.PurchaseDetails.Where(x => x.CompanyId == model.CompanyId && x.PurchaseId == model.PurchaseId).ToList();

                    foreach (var item in oldDetails)
                    {
                        Product product = db.Products.FirstOrDefault(x => x.CompanyId == model.CompanyId && x.ProductId == item.ProductId);

                        if (product != null)
                        {
                            product.CurrentStock -= Convert.ToInt32(item.Qty);

                            db.Entry(product).State = EntityState.Modified;
                        }
                    }
                    db.PurchaseDetails.RemoveRange(oldDetails);

                    db.SaveChanges();

                    foreach (var item in model.PurchaseDetails)
                    {
                        PurchaseDetail detail = new PurchaseDetail();

                        detail.PurchaseId = model.PurchaseId;

                        detail.ProductId = item.ProductId;

                        detail.Qty = item.Qty;

                        detail.Rate = item.Rate;

                        detail.Amount = item.Amount;
                        detail.ModifiedBy = model.ModifiedBy;
                        detail.ModifiedDate = DateTime.Now;
                        detail.CompanyId = model.CompanyId;
                        detail.IsActive = true;

                        db.PurchaseDetails.Add(detail);

                        Product product = db.Products.FirstOrDefault(x => x.CompanyId == model.CompanyId && x.ProductId == item.ProductId);

                        if (product != null)
                        {
                            product.CurrentStock += Convert.ToInt32(item.Qty);

                            db.Entry(product).State = EntityState.Modified;
                        }

                    }

                    db.SaveChanges();

                    transaction.Commit();

                    return Ok(new
                    {
                        Success = true,
                        Message = "Purchase Updated Successfully."
                    });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return BadRequest(ex.Message);
                }

            }
        }


        [Route("DeletePurchase")]
        [HttpPost]
        public IHttpActionResult DeletePurchase(int id, Guid companyId, Guid userId)
        {
            var data = db.Purchases.FirstOrDefault(x =>
                x.PurchaseId == id &&
                x.CompanyId == companyId &&
                x.IsActive);

            if (data == null)
            {
                return NotFound();
            }

            data.IsActive = false;

            data.ModifiedBy = userId;

            data.ModifiedDate = DateTime.Now;

            db.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "Purchase deleted successfully."
            });
        }

    }
}