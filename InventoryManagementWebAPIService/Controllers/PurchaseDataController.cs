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
    public class PurchaseDataController : ApiController
    {
        InventoryDBContext db = new InventoryDBContext();

        [HttpGet]
        [Route("api/Purchase/GetSuppliers")]
        public IHttpActionResult GetSuppliers()
        {
            try
            {
                var data = db.Suppliers
                             .Where(x => x.IsActive)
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


        [HttpGet]
        [Route("api/Purchase/GetProducts")]
        public IHttpActionResult GetProducts()
        {
            try
            {
                var data = db.Products
                             .Where(x => x.IsActive)
                             .OrderBy(x => x.ProductName)
                             .Select(x => new
                             {
                                 x.ProductId,
                                 x.ProductName,
                                 x.PurchasePrice,
                                 x.CurrentStock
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

                        db.PurchaseDetails.Add(detail);

                        Product product = db.Products.FirstOrDefault(x => x.ProductId == item.ProductId);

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
        public IHttpActionResult GetPurchaseList()
        {
            try
            {
                var data = (from p in db.Purchases
                            join s in db.Suppliers
                            on p.SupplierId equals s.SupplierId

                            where p.IsActive == true

                            select new PurchaseListVM
                            {
                                PurchaseId = p.PurchaseId,

                                InvoiceNo = p.InvoiceNo,

                                SupplierName = s.SupplierName,

                                PurchaseDate = p.PurchaseDate,

                                GrandTotal = p.GrandTotal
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
        public IHttpActionResult GetPurchaseById(int id)
        {
            try
            {
                var purchase = db.Purchases
                                 .FirstOrDefault(x => x.PurchaseId == id);

                if (purchase == null)
                    return NotFound();

                PurchaseVM model = new PurchaseVM();

                model.PurchaseId = purchase.PurchaseId;
                model.SupplierId = purchase.SupplierId;
                model.InvoiceNo = purchase.InvoiceNo;
                model.PurchaseDate = purchase.PurchaseDate;
                model.GrandTotal = purchase.GrandTotal;
                model.Remarks = purchase.Remarks;

                model.PurchaseDetails = db.PurchaseDetails
                                          .Where(x => x.PurchaseId == id)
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

                    Purchase purchase = db.Purchases
                      .FirstOrDefault(x => x.PurchaseId == model.PurchaseId);

                    purchase.SupplierId = model.SupplierId;

                    purchase.InvoiceNo = model.InvoiceNo;

                    purchase.PurchaseDate = model.PurchaseDate;

                    purchase.GrandTotal = model.GrandTotal;

                    purchase.Remarks = model.Remarks;

                    db.Entry(purchase).State = EntityState.Modified;

                    var oldDetails = db.PurchaseDetails
                   .Where(x => x.PurchaseId == model.PurchaseId)
                   .ToList();

                    foreach (var item in oldDetails)
                    {
                        Product product = db.Products
                                            .FirstOrDefault(x => x.ProductId == item.ProductId);

                        if (product != null)
                        {
                            product.CurrentStock -= item.Qty;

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

                        db.PurchaseDetails.Add(detail);

                        Product product = db.Products
                    .FirstOrDefault(x => x.ProductId == item.ProductId);

                        if (product != null)
                        {
                            product.CurrentStock += item.Qty;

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


    }
}