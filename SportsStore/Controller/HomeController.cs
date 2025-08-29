using Microsoft.AspNetCore.Mvc;
using SportsStore.Models.ViewModels;

namespace SportsStore.Controllers
{
    public class HomeController : Controller
    {
        public int PageSize { get; private set; } = 4;
        IStoreRepository repository;

        public HomeController(IStoreRepository repo)
        {
            repository = repo;
        }

        public IActionResult Index(int page=1)
        {
            var products = repository.Products
                .OrderBy(p => p.ProductId)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();
            var ViewModel = new ProductsListViewModel
            {
                Products = products,
                PageInfo = new PageInfo
                {
                    TotalItems = repository.Products.Count(),
                    ItemsPerPage = PageSize,
                    CurrentPage = page
                }
            };
            return View(ViewModel);
        }
    }
}