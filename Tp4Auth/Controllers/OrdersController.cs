    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.EntityFrameworkCore;
    using Tp4Auth.Data;
    using Tp4Auth.Models;


    namespace Tp4Auth.Controllers
    {
    
        public class OrdersController : Controller
        {
            private readonly ApplicationDbContext _context;
            private Repository<Product> _products;
            private Repository<Order> _orders;
            private readonly UserManager<ApplicationUser> _userManager;

            public OrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
            {
                _context = context;
                _userManager = userManager;
                _products = new Repository<Product>(context);
                _orders = new Repository<Order>(context);
            }

            

          



            [HttpGet]
            // GET: Orders/Create
            public async Task<IActionResult> Create()
            {
                var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel") ?? new OrderViewModel
                {
                    OrderItems = new List<OrderItemViewModel>(),
                    Products = await _products.GetAllAsync()
                };
                return View(model);
                /*ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id");
                return View();*/
            }


            [HttpPost]
            [Authorize(Roles = "Client")]
            public async Task<IActionResult> AddItem(int prodId , int prodQty)
            {
                var product = await _context.Products.FindAsync(prodId);
                if (product == null)
                {
                    return NotFound();
                }

                var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel") ?? new OrderViewModel
                {
                    OrderItems = new List<OrderItemViewModel>(),
                    Products = await _products.GetAllAsync()
                };

                //verif si le produit existe deja dans order
                var existingItem = model.OrderItems.FirstOrDefault(oi => oi.ProductId == prodId);
           
                //mise a jour de la qte si le prod existe 
                if(existingItem != null)
                {
                    existingItem.Quantity += prodQty;
                }
                //ajouer l'element si il n'existe pas 
                else
                {
                    model.OrderItems.Add(new OrderItemViewModel
                    {
                        ProductId = product.ProductId,
                        Price = product.Price,
                        Quantity = prodQty,
                        ProductName = product.Name
                    });
                }

                //mise a jour du TotAmount
                model.TotalAmount = model.OrderItems.Sum(oi => oi.Price * oi.Quantity);

                //update orderviewModel to session
                HttpContext.Session.Set("OrderViewModel", model);

                return RedirectToAction("Create", model); // modifier redirect to la liste des commandes
            }


            [HttpGet]
            [Authorize(Roles = "Client")]
            public async Task<IActionResult> Cart()
            {
                //avoir orderViewModel de la session
                var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel");
                if(model==null || model.OrderItems.Count == 0)
                {
                    return RedirectToAction("Create");
                }
                return View(model);
            }
        
        
            [HttpPost]
            [Authorize(Roles = "Client")]
            public async Task<IActionResult> PlaceOrder()
            {
            var model = HttpContext.Session.Get<OrderViewModel>("OrderViewModel");
            if (model == null || model.OrderItems.Count == 0)
            {
                return RedirectToAction("Create");
            }

            Order order = new Order
            {
                OrderDate = DateTime.Now,
                TotalAmout = model.TotalAmount,
                UserId = _userManager.GetUserId(User),
               
            };

            foreach (var item in model.OrderItems)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            await _orders.AddAsync(order);
            HttpContext.Session.Remove("OrderViewModel");

            return RedirectToAction("ViewOrders");
        }

            [HttpGet]
            [Authorize]
            public async Task<IActionResult> ViewOrders()
            {
                var userId = _userManager.GetUserId(User);

                var userOrders = await _orders.GetAllByIdAsync(userId, "UserId", new QueryOptions<Order>
                {
                    Includes = "OrderItems.Product"
                });

                return View(userOrders);
            }



            // POST: Orders/Create
            // To protect from overposting attacks, enable the specific properties you want to bind to.
            // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create([Bind("OrderId,OrderDate,UserId,TotalAmout")] Order order)
            {
                if (ModelState.IsValid)
                {
                    _context.Add(order);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", order.UserId);
                return View(order);
            }

            private bool OrderExists(int id)
            {
                return _context.Orders.Any(e => e.OrderId == id);
            }


            /*
             Gestion Etat Commande par l'admin
            */

            // afficher la liste des commandes à l'administrateur
            [Authorize(Roles = "Admin")]
            public IActionResult ManageOrders( string statusFilter)
            {
            var query = _context.Orders
        .Include(o => o.User)
        .Include(o => o.OrderItems)
        .ThenInclude(oi => oi.Product)
        .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter))
            {
                if (Enum.TryParse(statusFilter, out OrderStatus status))
                {
                    query = query.Where(o => o.Status == status);
                }
            }

            var orders = query.ToList();
            return View(orders);
        }

            //modifier l'état d'une commande
            [Authorize(Roles = "Admin")]
            public IActionResult EditStatus(int id)
            {
                var order = _context.Orders.Find(id);
                if (order == null)
                {
                    return NotFound();
                }
                return View(order);
            }

            //enregistrer la modification de l'état
            [HttpPost]
            [Authorize(Roles = "Admin")]
            public IActionResult EditStatus(Order order)
            {
                if (ModelState.IsValid)
                {
                    var existingOrder = _context.Orders.Find(order.OrderId);
                    if (existingOrder == null)
                    {
                        return NotFound();
                    }
                    existingOrder.Status = order.Status;
                    _context.SaveChanges();
                    return RedirectToAction("ManageOrders");
                }
                return View(order);
            }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOrderStatus(List<int> OrderIds, List<string> Statuses)
        {
            if (OrderIds == null || Statuses == null || OrderIds.Count != Statuses.Count)
            {
                return BadRequest();
            }

            for (int i = 0; i < OrderIds.Count; i++)
            {
                var order = await _context.Orders.FindAsync(OrderIds[i]);

                if (order != null && Enum.TryParse<OrderStatus>(Statuses[i], out var newStatus))
                {
                    order.Status = newStatus;
                    _context.Orders.Update(order);
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Les statuts des commandes ont été mis à jour.";
            return RedirectToAction(nameof(ManageOrders));
        }


        [HttpPost]
        public IActionResult SubmitRating(int orderId, int rating)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
                return NotFound();

            order.Avis = rating;
            _context.SaveChanges();

            return RedirectToAction("ViewOrders"); // ou "MesCommandes"
        }






    }
}
