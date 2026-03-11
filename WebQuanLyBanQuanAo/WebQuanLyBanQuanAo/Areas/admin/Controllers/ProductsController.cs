using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using X.PagedList;
using Newtonsoft.Json;

namespace WebQuanLyBanQuanAo.Areas.admin.Controllers
{
    [Area("admin")]
    [Route("admin/products/[action]/{id?}")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _dbconnect;

        public ProductsController(ApplicationDbContext dbconnect)
        {
            _dbconnect = dbconnect;
        }

        // ========== INDEX ==========
        public IActionResult Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            var items = _dbconnect.TbProducts
                .Include(x => x.CategoryProduct)
                .Include(x => x.TbDetailProducts)
                .OrderByDescending(x => x.Id)
                .ToPagedList(pageNumber, pageSize);

            return View(items);
        }

        // ========== ADD - GET ==========
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.CategoryList = new SelectList(
                _dbconnect.TbProductCategories.Where(x => x.IsActive).ToList(),
                "Id",
                "Title"
            );
            return View();
        }

        // ========== ADD - POST (LƯU VÀO TEMPDATA) ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(TbProduct model)
        {
            if (!string.IsNullOrEmpty(model.Title))
            {
                model.Alias = model.Title.Trim().ToLower().Replace(" ", "-");
            }

            ModelState.Remove("Alias");
            ModelState.Remove("Price");
            ModelState.Remove("PriceSale");

            if (ModelState.IsValid)
            {
                try
                {
                    var productData = new TbProduct
                    {
                        Title = model.Title,
                        Alias = model.Alias,
                        CategoryProductId = model.CategoryProductId,
                        ProductCode = model.ProductCode ?? $"SP{DateTime.Now.Ticks}",
                        Description = model.Description,
                        Detail = model.Detail,
                        Image = model.Image,
                        SeoTitle = model.SeoTitle,
                        SeoDescription = model.SeoDescription,
                        SeoKeyword = model.SeoKeyword,
                        IsActive = model.IsActive,
                        IsHome = model.IsHome,
                        IsFeature = model.IsFeature,
                        IsSale = model.IsSale
                    };

                    TempData["ProductData"] = JsonConvert.SerializeObject(productData);
                    TempData["Success"] = $"Thông tin sản phẩm '{model.Title}' đã được lưu. Tiếp tục thêm biến thể!";

                    return RedirectToAction("Add", "ProductDetail");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi: {ex.Message}");
                }
            }

            ViewBag.CategoryList = new SelectList(
                _dbconnect.TbProductCategories.Where(x => x.IsActive).ToList(),
                "Id",
                "Title",
                model.CategoryProductId
            );
            return View(model);
        }

        // ========== EDIT - GET ==========
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _dbconnect.TbProducts.Find(id);
            if (item == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm!";
                return RedirectToAction("Index");
            }

            ViewBag.CategoryList = new SelectList(
                _dbconnect.TbProductCategories.Where(x => x.IsActive).ToList(),
                "Id",
                "Title",
                item.CategoryProductId
            );
            return View(item);
        }

        // ========== EDIT - POST ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TbProduct model)
        {
            if (!string.IsNullOrEmpty(model.Title))
            {
                model.Alias = model.Title.Trim().ToLower().Replace(" ", "-");
            }

            ModelState.Remove("Alias");

            if (ModelState.IsValid)
            {
                try
                {
                    var item = _dbconnect.TbProducts.Find(model.Id);
                    if (item == null)
                    {
                        TempData["Error"] = "Không tìm thấy sản phẩm!";
                        return RedirectToAction("Index");
                    }

                    item.Title = model.Title;
                    item.Alias = model.Alias;
                    item.CategoryProductId = model.CategoryProductId;
                    item.ProductCode = model.ProductCode;
                    item.Description = model.Description;
                    item.Detail = model.Detail;
                    item.Image = model.Image;
                    item.Price = model.Price;
                    item.PriceSale = model.PriceSale;
                    item.SeoTitle = model.SeoTitle;
                    item.SeoDescription = model.SeoDescription;
                    item.SeoKeyword = model.SeoKeyword;
                    item.IsActive = model.IsActive;
                    item.IsHome = model.IsHome;
                    item.IsFeature = model.IsFeature;
                    item.IsSale = model.IsSale;
                    item.ModifierDate = DateTime.Now;
                    item.ModifierBy = "Admin";

                    _dbconnect.Update(item);
                    await _dbconnect.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật sản phẩm thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi: {ex.Message}");
                }
            }

            ViewBag.CategoryList = new SelectList(
                _dbconnect.TbProductCategories.Where(x => x.IsActive).ToList(),
                "Id",
                "Title",
                model.CategoryProductId
            );
            return View(model);
        }

        // ========== TOGGLE ACTIVE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            try
            {
                var item = _dbconnect.TbProducts.Find(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                }

                item.IsActive = !item.IsActive;
                item.ModifierDate = DateTime.Now;
                item.ModifierBy = "Admin";

                _dbconnect.Update(item);
                await _dbconnect.SaveChangesAsync();

                string status = item.IsActive ? "hiển thị" : "ẩn";
                return Json(new
                {
                    success = true,
                    isActive = item.IsActive,
                    message = $"Đã chuyển sản phẩm sang trạng thái {status}!"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // ========== TOGGLE SALE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSale(int id)
        {
            try
            {
                var item = _dbconnect.TbProducts.Find(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                }

                item.IsSale = !item.IsSale;
                item.ModifierDate = DateTime.Now;
                item.ModifierBy = "Admin";

                _dbconnect.Update(item);
                await _dbconnect.SaveChangesAsync();

                string status = item.IsSale ? "đang sale" : "không sale";
                return Json(new
                {
                    success = true,
                    isSale = item.IsSale,
                    message = $"Đã chuyển sản phẩm sang trạng thái {status}!"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // ========== TOGGLE HOME ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleHome(int id)
        {
            try
            {
                var item = _dbconnect.TbProducts.Find(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                }

                item.IsHome = !item.IsHome;
                item.ModifierDate = DateTime.Now;
                item.ModifierBy = "Admin";

                _dbconnect.Update(item);
                await _dbconnect.SaveChangesAsync();

                string status = item.IsHome ? "hiển thị trang chủ" : "ẩn khỏi trang chủ";
                return Json(new
                {
                    success = true,
                    isHome = item.IsHome,
                    message = $"Đã {status}!"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // ========== TOGGLE FEATURE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeature(int id)
        {
            try
            {
                var item = _dbconnect.TbProducts.Find(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                }

                item.IsFeature = !item.IsFeature;
                item.ModifierDate = DateTime.Now;
                item.ModifierBy = "Admin";

                _dbconnect.Update(item);
                await _dbconnect.SaveChangesAsync();

                string status = item.IsFeature ? "nổi bật" : "không nổi bật";
                return Json(new
                {
                    success = true,
                    isFeature = item.IsFeature,
                    message = $"Đã chuyển sản phẩm sang trạng thái {status}!"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // ========== DELETE (XÓA SẢN PHẨM VÀ TOÀN BỘ DỮ LIỆU LIÊN QUAN) ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var item = await _dbconnect.TbProducts.FindAsync(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                }

                // ✅ BƯỚC 1: Kiểm tra sản phẩm đã có trong đơn hàng chưa (TbOrderDetail)
                var hasOrders = await _dbconnect.TbOrderDetails
                    .AnyAsync(x => x.ProductID == id);

                if (hasOrders)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không thể xóa! Sản phẩm này đã có trong lịch sử đơn hàng. Vui lòng chọn 'Ẩn' sản phẩm thay vì xóa."
                    });
                }

                // ✅ BƯỚC 2: Lấy danh sách ID các biến thể (DetailProduct)
                var detailProductIds = await _dbconnect.TbDetailProducts
                    .Where(x => x.ProductID == id)
                    .Select(x => x.Id)
                    .ToListAsync();

                // ✅ BƯỚC 3: XÓA TRONG GIỎ HÀNG (TbCartDetail)
                if (detailProductIds.Any())
                {
                    var cartDetailsToRemove = await _dbconnect.TbCartDetails
                        .Where(cd => detailProductIds.Contains(cd.DetailProductID))
                        .ToListAsync();

                    if (cartDetailsToRemove.Any())
                    {
                        _dbconnect.TbCartDetails.RemoveRange(cartDetailsToRemove);
                        await _dbconnect.SaveChangesAsync();
                    }
                }

                // ✅ BƯỚC 4: XÓA HÌNH ẢNH (TbProductImage)
                var imagesToRemove = await _dbconnect.TbProductImages
                    .Where(x => x.ProductId == id) // Lấy tất cả ảnh thuộc ProductId này (bao gồm cả ảnh biến thể)
                    .ToListAsync();

                if (imagesToRemove.Any())
                {
                    _dbconnect.TbProductImages.RemoveRange(imagesToRemove);
                    await _dbconnect.SaveChangesAsync();
                }

                // ✅ BƯỚC 5: XÓA BIẾN THỂ (TbDetailProduct)
                if (detailProductIds.Any())
                {
                    var detailProducts = await _dbconnect.TbDetailProducts
                        .Where(x => x.ProductID == id)
                        .ToListAsync();

                    _dbconnect.TbDetailProducts.RemoveRange(detailProducts);
                    await _dbconnect.SaveChangesAsync();
                }

                // ✅ BƯỚC 6: XÓA SẢN PHẨM CHÍNH (TbProduct)
                _dbconnect.TbProducts.Remove(item);
                await _dbconnect.SaveChangesAsync();

                return Json(new { success = true, message = $"Đã xóa sản phẩm '{item.Title}' thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Đã xảy ra lỗi khi xóa sản phẩm.",
                    errorDetail = ex.Message
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleNew(int id)
        {
            try
            {
                var item = await _dbconnect.TbProducts.FindAsync(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                }

                item.IsNew = !item.IsNew; // Đảo ngược trạng thái
                item.ModifierDate = DateTime.Now;
                item.ModifierBy = "Admin";

                _dbconnect.Update(item);
                await _dbconnect.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    isNew = item.IsNew,
                    message = item.IsNew ? "Đã gán nhãn MỚI" : "Đã bỏ nhãn MỚI"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }
    }
}