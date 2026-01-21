using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tp4Auth.Data;
using Tp4Auth.Models;

namespace Tp4Auth.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
        .Include(p => p.Category)
        .Include(p => p.ProductIngredients)
        .ThenInclude(pi => pi.Ingredient)
        .ToListAsync();

            return View(products);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name");
            ViewData["Ingredients"] = _context.Ingredients.ToList();

            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile, List<int> selectedIngredients)
        {
            if (ModelState.IsValid)
            {
                // Vérifier si un produit avec le même nom existe
                var existingProduct = await _context.Products
                    .Include(p => p.ProductIngredients)
                    .FirstOrDefaultAsync(p => p.Name == product.Name);

                if (existingProduct != null)
                {
                    // Sauvegarder temporairement l'image si elle existe
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        string wwwRootPath = _webHostEnvironment.WebRootPath;
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                        string imagePath = Path.Combine(wwwRootPath, "images", fileName);

                        using (var fileStream = new FileStream(imagePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(fileStream);
                        }

                        product.ImageUrl = "/images/" + fileName;
                    }

                    // Attacher les ingrédients au produit
                    product.ProductIngredients = selectedIngredients
                        .Select(id => new ProductIngredient
                        {
                            IngredientId = id,
                            Product = product
                        }).ToList();

                    ViewData["ProductExists"] = true;
                    ViewData["ExistingProductId"] = existingProduct.ProductId;
                    ViewData["Ingredients"] = new MultiSelectList(_context.Ingredients, "IngredientId", "Name", selectedIngredients);
                    ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", product.CategoryId);

                    return View(product); 
                }

                // Image du produit 
                if (imageFile != null && imageFile.Length > 0 && string.IsNullOrEmpty(product.ImageUrl))
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    string imagePath = Path.Combine(wwwRootPath, "images", fileName);

                    using (var fileStream = new FileStream(imagePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }

                    product.ImageUrl = "/images/" + fileName;
                }

                // Ingredients du produit
                product.ProductIngredients = selectedIngredients
                    .Select(id => new ProductIngredient
                    {
                        IngredientId = id,
                        Product = product
                    }).ToList();

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["Ingredients"] = new MultiSelectList(_context.Ingredients, "IngredientId", "Name", selectedIngredients);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Replace(Product product, List<int> selectedIngredients)
        {
            var existingProduct = await _context.Products
                .Include(p => p.ProductIngredients)
                .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

            if (existingProduct == null)
                return NotFound();

            // Mise a jour des champs
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.ImageUrl = product.ImageUrl;

            // Mise à jour des ingrédients
            existingProduct.ProductIngredients.Clear();
            existingProduct.ProductIngredients = selectedIngredients
                .Select(id => new ProductIngredient
                {
                    IngredientId = id,
                    ProductId = product.ProductId
                }).ToList();

            _context.Update(existingProduct);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }



        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            // Récupérer tous les ingrédients et les ingrédients déjà associés au produit
            var allIngredients = await _context.Ingredients.ToListAsync();
            var selectedIngredients = product.ProductIngredients.Select(pi => pi.IngredientId).ToList();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", product.CategoryId);
            ViewData["Ingredients"] = allIngredients;
            ViewData["SelectedIngredients"] = selectedIngredients;

            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public async Task<IActionResult> Edit(int id, Product updatedProduct, IFormFile? imageFile, List<int> selectedIngredients)
        {
            if (id != updatedProduct.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // 1️⃣ Récupérer le produit existant depuis la base de données
                    var existingProduct = await _context.Products
                        .Include(p => p.ProductIngredients) // Inclure les ingrédients liés
                        .FirstOrDefaultAsync(p => p.ProductId == id);

                    if (existingProduct == null)
                    {
                        return NotFound();
                    }

                    // 2️⃣ Mise à jour des propriétés modifiées
                    existingProduct.Name = updatedProduct.Name;
                    existingProduct.Description = updatedProduct.Description;
                    existingProduct.Price = updatedProduct.Price;
                    existingProduct.CategoryId = updatedProduct.CategoryId;

                    // 3️⃣ Vérifier si une nouvelle image a été téléchargée
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        string wwwRootPath = _webHostEnvironment.WebRootPath;
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                        string imagePath = Path.Combine(wwwRootPath, "images", fileName);

                        // Enregistrer la nouvelle image
                        using (var stream = new FileStream(imagePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        // Supprimer l'ancienne image si elle existe
                        if (!string.IsNullOrEmpty(existingProduct.ImageUrl))
                        {
                            string oldImagePath = Path.Combine(wwwRootPath, existingProduct.ImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }

                        // Mettre à jour l'URL de l'image
                        existingProduct.ImageUrl = "/images/" + fileName;
                    }

                    // 4️⃣ Mettre à jour les ingrédients sélectionnés
                    existingProduct.ProductIngredients.Clear();
                    if (selectedIngredients != null)
                    {
                        existingProduct.ProductIngredients = selectedIngredients
                            .Select(ingredientId => new ProductIngredient
                            {
                                IngredientId = ingredientId,
                                ProductId = existingProduct.ProductId
                            }).ToList();
                    }

                    // 5️⃣ Enregistrer les changements
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(updatedProduct.ProductId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Recharger les données pour la vue en cas d'erreur
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", updatedProduct.CategoryId);
            ViewData["Ingredients"] = await _context.Ingredients.ToListAsync();
            ViewData["SelectedIngredients"] = selectedIngredients;

            return View(updatedProduct);
        }

     

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var product = _context.Products
                          .Include(p => p.Category)  // Inclure la catégorie du produit
                          .Include(p => p.ProductIngredients)  // Inclure les ingrédients du produit
                              .ThenInclude(pi => pi.Ingredient)  // Inclure les ingrédients
                          .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        
    }
}
