using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebQuanLyBanQuanAo.Data;
using WebQuanLyBanQuanAo.Models.EF;
using Newtonsoft.Json;

namespace WebQuanLyBanQuanAo.Areas.admin.Controllers
{
    [Area("admin")]
    [Route("admin/productdetail")]
    public class ProductDetailController : Controller
    {
        private readonly ApplicationDbContext _dbconnect;

        public ProductDetailController(ApplicationDbContext dbconnect)
        {
            _dbconnect = dbconnect;
        }

        // ========== INDEX - Danh sách biến thể ==========
        [Route("index/{productId}")]
        public IActionResult Index(int productId)
        {
            var product = _dbconnect.TbProducts.Find(productId);
            if (product == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm!";
                return RedirectToAction("Index", "Products");
            }

            var details = _dbconnect.TbDetailProducts
                .Include(x => x.Size)
                .Include(x => x.Color)
                .Where(x => x.ProductID == productId)
                .OrderBy(x => x.Size.SizeName)
                .ThenBy(x => x.Color.ColorName)
                .ToList();

            ViewBag.Product = product;
            ViewBag.TotalQuantity = details.Sum(x => x.Quantity);
            ViewBag.TotalVariants = details.Count;

            return View(details);
        }

        // ========== ADD VARIANT - GET (Cho sản phẩm mới chưa lưu) ==========
        [HttpGet]
        [Route("add")]
        public IActionResult Add()
        {
            var productDataJson = TempData["ProductData"] as string;

            if (string.IsNullOrEmpty(productDataJson))
            {
                TempData["Error"] = "Không tìm thấy thông tin sản phẩm! Vui lòng thêm lại.";
                return RedirectToAction("Add", "Products");
            }

            var product = JsonConvert.DeserializeObject<TbProduct>(productDataJson);
            TempData.Keep("ProductData");

            ViewBag.Product = product;

            ViewBag.ExistingSizes = string.Join(", ",
                _dbconnect.TbSizeManages
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.SortOrder)
                    .Select(x => x.SizeName)
            );

            var colorsWithCodes = _dbconnect.TbColorManages
                .Where(x => x.IsActive)
                .Select(x => new {
                    Name = x.ColorName,
                    Code = x.ColorCode ?? "#000000"
                })
                .ToList();

            ViewBag.ExistingColorsJson = JsonConvert.SerializeObject(colorsWithCodes);
            ViewBag.ExistingColors = string.Join(", ", colorsWithCodes.Select(c => c.Name));

            return View("AddVariant");
        }

        // ========== ADD VARIANT - POST (Lưu cả Product + Variants) ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("addvariant")]
        public async Task<IActionResult> AddVariant(
            string sizes,
            string colors,
            string colorCodes,
            int quantity,
            decimal? priceAdjustment,
            List<string> images)
        {
            try
            {
                var productDataJson = TempData["ProductData"] as string;

                if (string.IsNullOrEmpty(productDataJson))
                {
                    TempData["Error"] = "Phiên làm việc đã hết hạn! Vui lòng thêm sản phẩm lại.";
                    return RedirectToAction("Add", "Products");
                }

                var product = JsonConvert.DeserializeObject<TbProduct>(productDataJson);

                if (string.IsNullOrWhiteSpace(product?.Title))
                {
                    TempData["Error"] = "Tên sản phẩm không được để trống!";
                    TempData["ProductData"] = productDataJson;
                    return RedirectToAction("Add");
                }

                if (product.Title.Length > 150)
                {
                    TempData["Error"] = "Tên sản phẩm không được quá 150 ký tự!";
                    TempData["ProductData"] = productDataJson;
                    return RedirectToAction("Add");
                }

                // ========== BƯỚC 1: LƯU SẢN PHẨM ==========
                product.CreateDate = DateTime.Now;
                product.ModifierDate = DateTime.Now;
                product.CreateBy = "Admin";
                product.IsActive = true;
                product.Price = 0;
                product.PriceSale = null;

                if (string.IsNullOrWhiteSpace(product.Alias))
                {
                    product.Alias = product.Title;
                }

                _dbconnect.TbProducts.Add(product);

                try
                {
                    await _dbconnect.SaveChangesAsync();
                }
                catch (DbUpdateException dbEx)
                {
                    var innerMsg = dbEx.InnerException?.InnerException?.Message ?? dbEx.InnerException?.Message ?? dbEx.Message;
                    TempData["Error"] = $"Lỗi lưu sản phẩm: {innerMsg}";
                    TempData["ProductData"] = productDataJson;
                    return RedirectToAction("Add");
                }

                int productId = product.Id;

                // ========== BƯỚC 2: XỬ LÝ SIZE ==========
                var sizeList = sizes?.Split(new[] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct()
                    .ToList() ?? new List<string>();

                if (!sizeList.Any())
                {
                    TempData["Error"] = "Vui lòng nhập ít nhất 1 size!";
                    TempData["ProductData"] = productDataJson;
                    return RedirectToAction("Add");
                }

                var sizeIds = new List<int>();
                foreach (var sizeName in sizeList)
                {
                    var existingSize = await _dbconnect.TbSizeManages
                        .FirstOrDefaultAsync(x => x.SizeName.ToLower() == sizeName.ToLower());

                    if (existingSize != null)
                    {
                        sizeIds.Add(existingSize.SizeID);
                    }
                    else
                    {
                        var newSize = new TbSizeManage
                        {
                            SizeName = sizeName,
                            IsActive = true,
                            SortOrder = (await _dbconnect.TbSizeManages.MaxAsync(x => (int?)x.SortOrder) ?? 0) + 1
                        };
                        _dbconnect.TbSizeManages.Add(newSize);
                        await _dbconnect.SaveChangesAsync();
                        sizeIds.Add(newSize.SizeID);
                    }
                }

                // ========== BƯỚC 3: XỬ LÝ COLOR ==========
                var colorList = colors?.Split(new[] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(c => c.Trim())
                    .Where(c => !string.IsNullOrEmpty(c))
                    .Distinct()
                    .ToList() ?? new List<string>();

                if (!colorList.Any())
                {
                    TempData["Error"] = "Vui lòng nhập ít nhất 1 màu!";
                    TempData["ProductData"] = productDataJson;
                    return RedirectToAction("Add");
                }

                var colorCodeDict = new Dictionary<string, string>();
                if (!string.IsNullOrEmpty(colorCodes))
                {
                    try
                    {
                        var colorCodePairs = JsonConvert.DeserializeObject<Dictionary<string, string>>(colorCodes);
                        if (colorCodePairs != null)
                        {
                            colorCodeDict = colorCodePairs;
                        }
                    }
                    catch
                    {
                        // Ignore parse error
                    }
                }

                var colorIds = new List<int>();
                foreach (var colorName in colorList)
                {
                    var existingColor = await _dbconnect.TbColorManages
                        .FirstOrDefaultAsync(x => x.ColorName.ToLower() == colorName.ToLower());

                    if (existingColor != null)
                    {
                        colorIds.Add(existingColor.ColorID);
                    }
                    else
                    {
                        var colorCode = colorCodeDict.ContainsKey(colorName)
                            ? colorCodeDict[colorName]
                            : "#000000";

                        var newColor = new TbColorManage
                        {
                            ColorName = colorName,
                            ColorCode = colorCode,
                            IsActive = true
                        };
                        _dbconnect.TbColorManages.Add(newColor);
                        await _dbconnect.SaveChangesAsync();
                        colorIds.Add(newColor.ColorID);
                    }
                }

                // ========== BƯỚC 4: TẠO TẤT CẢ BIẾN THỂ ==========
                var variantsCreated = 0;

                foreach (var sizeId in sizeIds)
                {
                    foreach (var colorId in colorIds)
                    {
                        var size = await _dbconnect.TbSizeManages.FindAsync(sizeId);
                        var color = await _dbconnect.TbColorManages.FindAsync(colorId);

                        var timestamp = DateTime.Now.Ticks;
                        var uniqueId = Guid.NewGuid().ToString().Substring(0, 8);
                        var sku = $"{product.ProductCode ?? "SP"}-{size?.SizeName}-{color?.ColorName}-{uniqueId}";

                        if (sku.Length > 100)
                        {
                            sku = sku.Substring(0, 100);
                        }

                        var detail = new TbDetailProduct
                        {
                            ProductID = productId,
                            SizeID = sizeId,
                            ColorID = colorId,
                            Quantity = quantity,
                            PriceAdjustment = priceAdjustment ?? 0,
                            SKU = sku,
                            IsActive = true
                        };

                        _dbconnect.TbDetailProducts.Add(detail);
                        variantsCreated++;
                    }
                }

                try
                {
                    await _dbconnect.SaveChangesAsync();

                    // ✅ UPDATE MASTER PRICE SAU KHI THÊM BIẾN THỂ
                    UpdateProductMasterPrice(productId);
                }
                catch (DbUpdateException dbEx)
                {
                    var innerMsg = dbEx.InnerException?.InnerException?.Message ?? dbEx.InnerException?.Message ?? dbEx.Message;
                    TempData["Error"] = $"Lỗi lưu biến thể: {innerMsg}";
                    return RedirectToAction("Index", new { productId });
                }

                // ========== BƯỚC 5: XỬ LÝ ẢNH ==========
                if (images != null && images.Any())
                {
                    foreach (var imageUrl in images.Where(x => !string.IsNullOrEmpty(x)))
                    {
                        var productImage = new TbProductImage
                        {
                            ProductId = productId,
                            Image = imageUrl,
                            IsDefault = false
                        };
                        _dbconnect.TbProductImages.Add(productImage);
                    }
                    await _dbconnect.SaveChangesAsync();
                }

                TempData["Success"] = $"Thêm sản phẩm '{product.Title}' và {variantsCreated} biến thể thành công!";
                return RedirectToAction("Index", new { productId });
            }
            catch (Exception ex)
            {
                var errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += " | Inner: " + ex.InnerException.Message;
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += " | Inner 2: " + ex.InnerException.InnerException.Message;
                    }
                }

                TempData["Error"] = $"Có lỗi xảy ra: {errorMessage}";
                return RedirectToAction("Add", "Products");
            }
        }

        // ========== ADD - GET (Cho sản phẩm đã có ID - Thêm biến thể bổ sung) ==========
        [HttpGet]
        [Route("add/{productId}")]
        public IActionResult AddToExisting(int productId)
        {
            var product = _dbconnect.TbProducts.Find(productId);
            if (product == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm!";
                return RedirectToAction("Index", "Products");
            }

            ViewBag.Product = product;

            ViewBag.ExistingSizes = string.Join(", ",
                _dbconnect.TbSizeManages
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.SortOrder)
                    .Select(x => x.SizeName)
            );

            var colorsWithCodes = _dbconnect.TbColorManages
                .Where(x => x.IsActive)
                .Select(x => new {
                    Name = x.ColorName,
                    Code = x.ColorCode ?? "#000000"
                })
                .ToList();

            ViewBag.ExistingColorsJson = JsonConvert.SerializeObject(colorsWithCodes);
            ViewBag.ExistingColors = string.Join(", ", colorsWithCodes.Select(c => c.Name));

            return View("Add");
        }

        // ========== ADD - POST (Cho sản phẩm đã có) ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("add/{productId}")]
        public async Task<IActionResult> AddToExisting(
            int productId,
            string sizes,
            string colors,
            string colorCodes,
            int quantity,
            decimal? priceAdjustment,
            List<string> images)
        {
            try
            {
                var product = _dbconnect.TbProducts.Find(productId);
                if (product == null)
                {
                    TempData["Error"] = "Không tìm thấy sản phẩm!";
                    return RedirectToAction("Index", "Products");
                }

                // ========== BƯỚC 1: XỬ LÝ SIZE ==========
                var sizeList = sizes?.Split(new[] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct()
                    .ToList() ?? new List<string>();

                if (!sizeList.Any())
                {
                    TempData["Error"] = "Vui lòng nhập ít nhất 1 size!";
                    return RedirectToAction("AddToExisting", new { productId });
                }

                var sizeIds = new List<int>();
                foreach (var sizeName in sizeList)
                {
                    var existingSize = await _dbconnect.TbSizeManages
                        .FirstOrDefaultAsync(x => x.SizeName.ToLower() == sizeName.ToLower());

                    if (existingSize != null)
                    {
                        sizeIds.Add(existingSize.SizeID);
                    }
                    else
                    {
                        var newSize = new TbSizeManage
                        {
                            SizeName = sizeName,
                            IsActive = true,
                            SortOrder = (await _dbconnect.TbSizeManages.MaxAsync(x => (int?)x.SortOrder) ?? 0) + 1
                        };
                        _dbconnect.TbSizeManages.Add(newSize);
                        await _dbconnect.SaveChangesAsync();
                        sizeIds.Add(newSize.SizeID);
                    }
                }

                // ========== BƯỚC 2: XỬ LÝ COLOR ==========
                var colorList = colors?.Split(new[] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(c => c.Trim())
                    .Where(c => !string.IsNullOrEmpty(c))
                    .Distinct()
                    .ToList() ?? new List<string>();

                if (!colorList.Any())
                {
                    TempData["Error"] = "Vui lòng nhập ít nhất 1 màu!";
                    return RedirectToAction("AddToExisting", new { productId });
                }

                var colorCodeDict = new Dictionary<string, string>();
                if (!string.IsNullOrEmpty(colorCodes))
                {
                    try
                    {
                        var colorCodePairs = JsonConvert.DeserializeObject<Dictionary<string, string>>(colorCodes);
                        if (colorCodePairs != null)
                        {
                            colorCodeDict = colorCodePairs;
                        }
                    }
                    catch
                    {
                        // Ignore parse error
                    }
                }

                var colorIds = new List<int>();
                foreach (var colorName in colorList)
                {
                    var existingColor = await _dbconnect.TbColorManages
                        .FirstOrDefaultAsync(x => x.ColorName.ToLower() == colorName.ToLower());

                    if (existingColor != null)
                    {
                        colorIds.Add(existingColor.ColorID);
                    }
                    else
                    {
                        var colorCode = colorCodeDict.ContainsKey(colorName)
                            ? colorCodeDict[colorName]
                            : "#000000";

                        var newColor = new TbColorManage
                        {
                            ColorName = colorName,
                            ColorCode = colorCode,
                            IsActive = true
                        };
                        _dbconnect.TbColorManages.Add(newColor);
                        await _dbconnect.SaveChangesAsync();
                        colorIds.Add(newColor.ColorID);
                    }
                }

                // ========== BƯỚC 3: TẠO TẤT CẢ BIẾN THỂ ==========
                var variantsCreated = 0;
                var variantsDuplicated = 0;

                foreach (var sizeId in sizeIds)
                {
                    foreach (var colorId in colorIds)
                    {
                        var exists = await _dbconnect.TbDetailProducts
                            .AnyAsync(x => x.ProductID == productId && x.SizeID == sizeId && x.ColorID == colorId);

                        if (exists)
                        {
                            variantsDuplicated++;
                            continue;
                        }

                        var size = await _dbconnect.TbSizeManages.FindAsync(sizeId);
                        var color = await _dbconnect.TbColorManages.FindAsync(colorId);

                        var detail = new TbDetailProduct
                        {
                            ProductID = productId,
                            SizeID = sizeId,
                            ColorID = colorId,
                            Quantity = quantity,
                            PriceAdjustment = priceAdjustment,
                            SKU = $"{product.ProductCode ?? "SP"}-{size?.SizeName}-{color?.ColorName}-{DateTime.Now.Ticks}",
                            IsActive = true // Default is active
                        };

                        _dbconnect.TbDetailProducts.Add(detail);
                        variantsCreated++;
                    }
                }

                await _dbconnect.SaveChangesAsync();

                // ✅ UPDATE MASTER PRICE SAU KHI THÊM BIẾN THỂ
                UpdateProductMasterPrice(productId);

                // ========== BƯỚC 4: XỬ LÝ ẢNH ==========
                if (images != null && images.Any())
                {
                    foreach (var imageUrl in images.Where(x => !string.IsNullOrEmpty(x)))
                    {
                        var productImage = new TbProductImage
                        {
                            ProductId = productId,
                            Image = imageUrl,
                            IsDefault = false
                        };
                        _dbconnect.TbProductImages.Add(productImage);
                    }
                    await _dbconnect.SaveChangesAsync();
                }

                var message = $"Đã tạo {variantsCreated} biến thể thành công!";
                if (variantsDuplicated > 0)
                {
                    message += $" ({variantsDuplicated} biến thể đã tồn tại, bỏ qua)";
                }

                TempData["Success"] = message;
                return RedirectToAction("Index", new { productId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToAction("AddToExisting", new { productId });
            }
        }

        // ========== EDIT - GET ==========
        [HttpGet]
        [Route("edit/{productId}/{id}")]
        public IActionResult Edit(int productId, int id)
        {
            var item = _dbconnect.TbDetailProducts
                .Include(x => x.Size)
                .Include(x => x.Color)
                .Include(x => x.Product)
                .Include(x => x.ProductImages)
                .FirstOrDefault(x => x.Id == id && x.ProductID == productId);

            if (item == null)
            {
                TempData["Error"] = "Không tìm thấy biến thể!";
                return RedirectToAction("Index", new { productId });
            }

            ViewBag.Product = item.Product;
            ViewBag.AllSizes = _dbconnect.TbSizeManages.Where(x => x.IsActive).ToList();
            ViewBag.AllColors = _dbconnect.TbColorManages.Where(x => x.IsActive).ToList();

            return View(item);
        }

        // ========== EDIT - POST ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("edit")]
        public async Task<IActionResult> Edit(
            int id,
            int? sizeId,
            int? colorId,
            int quantity,
            decimal? priceAdjustment,
            decimal? salePrice,
            int? discountPercent,
            DateTime? saleStartDate,
            DateTime? saleEndDate,
            string sku,
            List<string> newImages,
            List<int> deletedImageIds,
            int? defaultImageId)
        {
            try
            {
                var item = await _dbconnect.TbDetailProducts
                    .Include(x => x.ProductImages)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy biến thể!" });
                }

                var isDuplicate = await _dbconnect.TbDetailProducts
                    .AnyAsync(x => x.ProductID == item.ProductID &&
                                   x.SizeID == sizeId &&
                                   x.ColorID == colorId &&
                                   x.Id != id);

                if (isDuplicate)
                {
                    return Json(new { success = false, message = "Biến thể này đã tồn tại!" });
                }

                if (salePrice.HasValue)
                {
                    if (salePrice >= priceAdjustment)
                    {
                        return Json(new { success = false, message = "Giá khuyến mãi phải nhỏ hơn giá gốc!" });
                    }

                    if (saleStartDate.HasValue && saleEndDate.HasValue && saleStartDate >= saleEndDate)
                    {
                        return Json(new { success = false, message = "Ngày bắt đầu phải trước ngày kết thúc!" });
                    }
                }

                item.SizeID = sizeId;
                item.ColorID = colorId;
                item.Quantity = quantity;
                item.PriceAdjustment = priceAdjustment;
                item.SKU = sku;
                item.SalePrice = salePrice;
                item.DiscountPercent = discountPercent;
                item.SaleStartDate = saleStartDate;
                item.SaleEndDate = saleEndDate;

                if (deletedImageIds != null && deletedImageIds.Any())
                {
                    var imagesToDelete = await _dbconnect.TbProductImages
                        .Where(x => deletedImageIds.Contains(x.Id) && x.DetailProductId == id)
                        .ToListAsync();

                    _dbconnect.TbProductImages.RemoveRange(imagesToDelete);
                }

                if (newImages != null && newImages.Any())
                {
                    var maxSortOrder = await _dbconnect.TbProductImages
                        .Where(x => x.DetailProductId == id)
                        .MaxAsync(x => (int?)x.SortOrder) ?? 0;

                    foreach (var imageUrl in newImages.Where(x => !string.IsNullOrEmpty(x)))
                    {
                        var productImage = new TbProductImage
                        {
                            ProductId = item.ProductID,
                            DetailProductId = id,
                            Image = imageUrl,
                            IsDefault = false,
                            SortOrder = ++maxSortOrder
                        };
                        _dbconnect.TbProductImages.Add(productImage);
                    }
                }

                if (defaultImageId.HasValue)
                {
                    var allImages = await _dbconnect.TbProductImages
                        .Where(x => x.DetailProductId == id)
                        .ToListAsync();

                    foreach (var img in allImages)
                    {
                        img.IsDefault = (img.Id == defaultImageId.Value);
                    }
                }

                _dbconnect.Update(item);
                await _dbconnect.SaveChangesAsync();

                // ✅ UPDATE MASTER PRICE SAU KHI SỬA
                UpdateProductMasterPrice(item.ProductID);

                var message = "Cập nhật biến thể thành công!";
                if (salePrice.HasValue && salePrice < priceAdjustment)
                {
                    var savedAmount = priceAdjustment.Value - salePrice.Value;
                    var savedPercent = ((savedAmount / priceAdjustment.Value) * 100).ToString("0.0");
                    message += $" Giảm giá {savedPercent}% (tiết kiệm {savedAmount:N0} đ)";
                }

                if (newImages != null && newImages.Any())
                {
                    message += $" | Đã thêm {newImages.Count} ảnh mới";
                }

                TempData["Success"] = message;
                return Json(new { success = true, redirect = Url.Action("Index", new { productId = item.ProductID }) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // ========== DELETE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("delete")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var item = await _dbconnect.TbDetailProducts.FindAsync(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy biến thể!" });
                }

                // Lưu productId để update sau khi xóa
                int productId = item.ProductID;

                _dbconnect.TbDetailProducts.Remove(item);
                await _dbconnect.SaveChangesAsync();

                // ✅ UPDATE MASTER PRICE SAU KHI XÓA
                UpdateProductMasterPrice(productId);

                return Json(new { success = true, message = "Xóa biến thể thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // ========== DELETE MULTIPLE ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("deletemultiple")]
        public async Task<IActionResult> DeleteMultiple(List<int> ids)
        {
            try
            {
                if (ids == null || !ids.Any())
                {
                    return Json(new { success = false, message = "Chưa chọn biến thể nào!" });
                }

                var items = await _dbconnect.TbDetailProducts.Where(x => ids.Contains(x.Id)).ToListAsync();

                if (items.Any())
                {
                    // Lấy productId từ item đầu tiên (giả sử xóa cùng 1 sản phẩm)
                    int productId = items.First().ProductID;

                    _dbconnect.TbDetailProducts.RemoveRange(items);
                    await _dbconnect.SaveChangesAsync();

                    // ✅ UPDATE MASTER PRICE SAU KHI XÓA NHIỀU
                    UpdateProductMasterPrice(productId);
                }

                return Json(new { success = true, message = $"Đã xóa {items.Count} biến thể!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // Hàm này sẽ tìm giá thấp nhất trong các biến thể và cập nhật cho bảng cha
        private void UpdateProductMasterPrice(int productId)
        {
            var product = _dbconnect.TbProducts.Find(productId);
            if (product != null)
            {
                // 1. Lấy danh sách biến thể đang hoạt động
                var variants = _dbconnect.TbDetailProducts
                    .Where(x => x.ProductID == productId && x.IsActive)
                    .ToList();

                if (variants.Any())
                {
                    // 2. Tìm giá gốc thấp nhất (PriceAdjustment)
                    decimal minPrice = variants.Min(x => x.PriceAdjustment) ?? 0;
                    product.Price = minPrice;

                    // 3. Tìm giá Sale thấp nhất (SalePrice)
                    // Chỉ tính sale nếu sale > 0 và sale < giá gốc
                    var validSaleVariants = variants
                        .Where(x => x.SalePrice.HasValue && x.SalePrice > 0 && x.SalePrice < (x.PriceAdjustment ?? 0))
                        .ToList();

                    if (validSaleVariants.Any())
                    {
                        product.PriceSale = validSaleVariants.Min(x => x.SalePrice);
                        product.IsSale = true; // Bật cờ đang giảm giá
                    }
                    else
                    {
                        product.PriceSale = null;
                        product.IsSale = false; // Tắt cờ giảm giá
                    }
                }
                else
                {
                    // Trường hợp xóa hết biến thể -> Reset về 0
                    product.Price = 0;
                    product.PriceSale = null;
                    product.IsSale = false;
                }

                // 4. Lưu thay đổi vào bảng cha TbProduct
                _dbconnect.SaveChanges();
            }
        }
    }
}