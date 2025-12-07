using BookstoreManager.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace BookstoreManager.Controllers
{
    [Route("library/[controller]")] //definindo uma rota base
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected static List<Book> books = new List<Book>();
    }
}
