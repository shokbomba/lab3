using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

public class FilmController : Controller
{
    private static List<Film> films = new List<Film>()
    {
        new Film { Id = 1, Ime = "Inception", Zanr = "Sci-Fi" },
        new Film { Id = 2, Ime = "Titanic", Zanr = "Romance" },
        new Film { Id = 3, Ime = "Gladiator", Zanr = "Action" },
        new Film { Id = 4, Ime = "Avatar", Zanr = "Fantasy" },
        new Film { Id = 5, Ime = "Joker", Zanr = "Drama" }
    };

    // INDEX
    public ActionResult Index()
    {
        return View(films);
    }

    // CREATE
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public ActionResult Create(Film f)
    {
        f.Id = films.Max(x => x.Id) + 1;
        films.Add(f);
        return RedirectToAction("Index");
    }

    // EDIT
    public ActionResult Edit(int id)
    {
        var f = films.FirstOrDefault(x => x.Id == id);
        return View(f);
    }

    [HttpPost]
    public ActionResult Edit(Film f)
    {
        var old = films.FirstOrDefault(x => x.Id == f.Id);
        old.Ime = f.Ime;
        old.Zanr = f.Zanr;
        return RedirectToAction("Index");
    }

    // DELETE
    [HttpPost]
    public ActionResult Delete(int id)
    {
        var f = films.FirstOrDefault(x => x.Id == id);
        films.Remove(f);
        return RedirectToAction("Index");
    }
}