using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace UtalvanyWeb.Controllers
{
    public class UtalvanyController : Controller
    {
        private string kapcsolat = ConfigurationManager.ConnectionStrings["Regi"].ConnectionString;

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Ellenorzes(string kod)
        {
            if (string.IsNullOrEmpty(kod))
            {
                ViewBag.Uzenet = "Add meg a kódot!";
                return View();
            }
            // 2014.03.02. KJ: sokan O betűt írnak nulla helyett
            kod = kod.Trim().ToUpper().Replace("O", "0");

            SqlConnection c = new SqlConnection(kapcsolat);
            c.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Utalvany WHERE Kod = '" + kod + "'", c);
            SqlDataReader r = cmd.ExecuteReader();
            if (!r.Read())
            {
                ViewBag.Uzenet = "Nincs ilyen utalvány.";
                c.Close();
                return View();
            }
            int maradek = (int)r["Osszeg"] - (int)r["Felhasznalt"];
            DateTime kiallitva = (DateTime)r["Kiallitva"];
            string tipus = r["Tipus"].ToString();
            c.Close();

            DateTime lejar = kiallitva.AddYears(1);
            if (tipus == "C")
                lejar = kiallitva.AddDays(730);
            if (tipus == "K")
                lejar = new DateTime(kiallitva.Year + 2, 1, 31);

            if (maradek < 500)
                maradek = 0;
            if (DateTime.Now > lejar)
            {
                // türelmi idő
                if (DateTime.Now < lejar.AddDays(30))
                    maradek = maradek - maradek / 10;
                else
                    maradek = 0;
            }
            ViewBag.Kod = kod;
            ViewBag.Maradek = maradek;
            ViewBag.Lejar = lejar;
            ViewBag.Uzenet = maradek == 0 ? "Már nem használható fel." : "Felhasználható.";
            return View();
        }

        public ActionResult Lista()
        {
            System.Collections.Generic.List<string> sorok = new System.Collections.Generic.List<string>();
            SqlConnection c = new SqlConnection(kapcsolat);
            c.Open();
            SqlDataReader r = new SqlCommand("SELECT Kod, Osszeg, Felhasznalt FROM Utalvany ORDER BY Kod", c).ExecuteReader();
            while (r.Read())
                sorok.Add(r["Kod"] + ": " + r["Osszeg"] + " Ft, elköltve " + r["Felhasznalt"] + " Ft");
            c.Close();
            return View(sorok);
        }
    }
}
