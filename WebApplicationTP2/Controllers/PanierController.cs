// Dans Controllers/PanierController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplicationTP2.Models;
using WebApplicationTP2.Models.Help;
using WebApplicationTP2.Models.Repositories;
using WebApplicationTP2.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplicationTP2.Controllers
{
    [Authorize]
    public class PanierController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly UserManager<IdentityUser> _userManager;

        public PanierController(
            IProductRepository productRepository,
            IOrderRepository orderRepository,
            UserManager<IdentityUser> userManager)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _userManager = userManager;
        }

        // GET: /Panier
        public IActionResult Index()
        {
            ViewBag.Liste = ListeCart.Instance.Items;
            ViewBag.total = ListeCart.Instance.GetSubTotal();
            return View();
        }

        // GET: /Panier/AddProduct/5
        public IActionResult AddProduct(int id)
        {
            var product = _productRepository.GetById(id);
            if (product != null)
            {
                ListeCart.Instance.AddItem(product);
                TempData["SuccessMessage"] = $"{product.Name} ajouté au panier !";
            }
            return RedirectToAction("Index");
        }

        // POST: /Panier/PlusProduct
        [HttpPost]
        public IActionResult PlusProduct(int id)
        {
            var product = _productRepository.GetById(id);
            ListeCart.Instance.AddItem(product);

            var item = ListeCart.Instance.Items.FirstOrDefault(a => a.Prod.ProductId == id);
            var results = new
            {
                Total = ListeCart.Instance.GetSubTotal(),
                Quantite = item?.Quantite ?? 0,
                TotalRow = item?.TotalPrice ?? 0,
                ct = 1
            };
            return Json(results);
        }

        // POST: /Panier/MinusProduct
        [HttpPost]
        public IActionResult MinusProduct(int id)
        {
            var product = _productRepository.GetById(id);
            ListeCart.Instance.SetLessOneItem(product);

            var item = ListeCart.Instance.Items.FirstOrDefault(a => a.Prod.ProductId == id);
            if (item != null)
            {
                var results = new
                {
                    Total = ListeCart.Instance.GetSubTotal(),
                    Quantite = item.Quantite,
                    TotalRow = item.TotalPrice,
                    ct = 1
                };
                return Json(results);
            }
            else
            {
                var results = new { ct = 0 };
                return Json(results);
            }
        }

        // POST: /Panier/RemoveProduct
        [HttpPost]
        public IActionResult RemoveProduct(int id)
        {
            var product = _productRepository.GetById(id);
            ListeCart.Instance.RemoveItem(product);

            var results = new
            {
                Total = ListeCart.Instance.GetSubTotal()
            };
            return Json(results);
        }

        // GET: /Panier/Checkout
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Panier/Checkout" });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { returnUrl = "/Panier/Checkout" });
            }

            var cartItems = ListeCart.Instance.Items.ToList();
            var totalAmount = ListeCart.Instance.GetSubTotal();

            if (cartItems.Count == 0)
            {
                TempData["ErrorMessage"] = "Votre panier est vide !";
                return RedirectToAction("Index");
            }

            var viewModel = new OrderViewModel
            {
                CartItems = cartItems.Select(item => new CartItemViewModel
                {
                    ProductName = item.Prod.Name,
                    Quantity = item.Quantite,
                    Price = item.Prod.Price
                }).ToList(),
                TotalAmount = totalAmount
            };

            return View(viewModel);
        }

        // POST: /Panier/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(OrderViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "Utilisateur non authentifié.";
                    return RedirectToAction("Login", "Account", new { returnUrl = "/Panier/Checkout" });
                }

                // Recharger les articles du panier
                var cartItems = ListeCart.Instance.Items.ToList();
                model.CartItems = cartItems.Select(item => new CartItemViewModel
                {
                    ProductName = item.Prod.Name,
                    Quantity = item.Quantite,
                    Price = item.Prod.Price
                }).ToList();

                model.TotalAmount = ListeCart.Instance.GetSubTotal();

                var order = new Order
                {
                    CustomerName = user.UserName,
                    Email = user.Email,
                    Address = model.Address,
                    TotalAmount = model.TotalAmount,
                    OrderDate = System.DateTime.Now,
                    UserId = user.Id,
                    Items = model.CartItems.Select(item => new OrderItem
                    {
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList()
                };

                _orderRepository.Add(order);
                ListeCart.Instance.Clear();

                TempData["SuccessMessage"] = "Votre commande a été passée avec succès !";
                return RedirectToAction("Confirmation", new { orderId = order.Id });
            }

            TempData["ErrorMessage"] = "Une erreur est survenue. Veuillez vérifier les informations.";
            return View(model);
        }

        // GET: /Panier/Confirmation/5
        public IActionResult Confirmation(int orderId)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }
    }
}