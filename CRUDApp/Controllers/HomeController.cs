using CRUDApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using CRUDApp.Interface;

namespace CRUDApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly SingletonSvc _singletonSvc;
        private readonly SingletonSvc _singletonSvc2;

        private readonly ScopeSvc _scopeSvc;
        private readonly ScopeSvc _scopeSvc2;

        private readonly TransientSvc _transientSvc;
        private readonly TransientSvc _transientSvc2;

        public HomeController(
            SingletonSvc singletonSvc1, 
            SingletonSvc singletonSvc2, 
            ScopeSvc scopeSvc1, 
            ScopeSvc scopeSvc2, 
            TransientSvc transientSvc1,
            TransientSvc transientSvc2)
        {
            _singletonSvc = singletonSvc1;
            _singletonSvc2 = singletonSvc2;
            _scopeSvc = scopeSvc1;
            _scopeSvc2 = scopeSvc2;
            _transientSvc = transientSvc1;
            _transientSvc2 = transientSvc2;
        }

        
        public IActionResult Index()
        {
            ViewBag.Singleton1 = _singletonSvc.Guid;
            ViewBag.Singleton2 = _singletonSvc2.Guid;
            ViewBag.Scope1 = _scopeSvc.Guid;
            ViewBag.Scope2 = _scopeSvc2.Guid;
            ViewBag.Transient1 = _transientSvc.Guid;
            ViewBag.Transient2 = _transientSvc2.Guid;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
