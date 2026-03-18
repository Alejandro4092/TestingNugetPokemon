using Microsoft.AspNetCore.Mvc;
using PokemonNugetRGM.Models;
using PokemonNugetRGM.Repositories;

namespace TestingNugetPokemon.Controllers
{
    public class PokemonController : Controller
    {
        public RepositoryPokemon repo;

        public PokemonController(RepositoryPokemon repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            List<PokemonCard> pokemons = this.repo.GetPokemonCards();
            return View(pokemons);
        }

        public IActionResult Buscar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Buscar(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                return View(new List<PokemonCard>());
            }
            var resultado = this
                .repo.GetPokemonCards()
                .Where(x => x.Nombre != null && x.Nombre.ToLower().Contains(nombre.ToLower()))
                .ToList();
            return View(resultado);
        }
    }
}
