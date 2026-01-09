using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using InscriptionApp.Data;
using InscriptionApp.Models;

namespace InscriptionApp.Controllers
{
    public class InscriptionController : Controller
    {
        private InscriptionDbContext db = new InscriptionDbContext();

        // GET: Inscription
        public ActionResult Index()
        {
            var inscriptions = db.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnnéeScolaire)
                .ToList();

            return View(inscriptions);
        }

        // GET: Inscription/ListerParClasse?classeId=1
        public ActionResult ListerParClasse(int? classeId)
        {
            if (classeId == null)
            {
                var classes = db.Classes.ToList();
                ViewBag.Classes = new SelectList(classes, "Id", "Libelle");
                return View();
            }

            var inscriptionsParClasse = db.Inscriptions
                .Where(i => i.ClasseId == classeId)
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnnéeScolaire)
                .ToList();

            var classe = db.Classes.Find(classeId);
            ViewBag.ClasseLibelle = classe?.Libelle ?? "Classe non trouvée";
            ViewBag.ClasseId = classeId;

            return View(inscriptionsParClasse);
        }

        // GET: Inscription/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Inscription inscription = db.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnnéeScolaire)
                .FirstOrDefault(i => i.Id == id);

            if (inscription == null)
            {
                return HttpNotFound();
            }

            return View(inscription);
        }

        // GET: Inscription/Create
        public ActionResult Create()
        {
            ViewBag.EtudiantId = new SelectList(db.Etudiants, "Id", "Nom");
            ViewBag.ClasseId = new SelectList(db.Classes, "Id", "Libelle");
            ViewBag.AnnéeScolaireId = new SelectList(db.AnnéeScolaires, "Id", "Libelle");
            ViewBag.Statut = new SelectList(Enum.GetValues(typeof(Statut)).Cast<Statut>().Select(s => new { value = s, text = s.ToString() }), "value", "text");

            return View();
        }

        // POST: Inscription/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Date,Montant,Statut,EtudiantId,ClasseId,AnnéeScolaireId")] Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                db.Inscriptions.Add(inscription);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.EtudiantId = new SelectList(db.Etudiants, "Id", "Nom", inscription.EtudiantId);
            ViewBag.ClasseId = new SelectList(db.Classes, "Id", "Libelle", inscription.ClasseId);
            ViewBag.AnnéeScolaireId = new SelectList(db.AnnéeScolaires, "Id", "Libelle", inscription.AnnéeScolaireId);
            ViewBag.Statut = new SelectList(Enum.GetValues(typeof(Statut)).Cast<Statut>().Select(s => new { value = s, text = s.ToString() }), "value", "text", inscription.Statut);

            return View(inscription);
        }

        // GET: Inscription/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Inscription inscription = db.Inscriptions.Find(id);
            if (inscription == null)
            {
                return HttpNotFound();
            }

            ViewBag.EtudiantId = new SelectList(db.Etudiants, "Id", "Nom", inscription.EtudiantId);
            ViewBag.ClasseId = new SelectList(db.Classes, "Id", "Libelle", inscription.ClasseId);
            ViewBag.AnnéeScolaireId = new SelectList(db.AnnéeScolaires, "Id", "Libelle", inscription.AnnéeScolaireId);
            ViewBag.Statut = new SelectList(Enum.GetValues(typeof(Statut)).Cast<Statut>().Select(s => new { value = s, text = s.ToString() }), "value", "text", inscription.Statut);

            return View(inscription);
        }

        // POST: Inscription/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Date,Montant,Statut,EtudiantId,ClasseId,AnnéeScolaireId")] Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                db.Entry(inscription).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.EtudiantId = new SelectList(db.Etudiants, "Id", "Nom", inscription.EtudiantId);
            ViewBag.ClasseId = new SelectList(db.Classes, "Id", "Libelle", inscription.ClasseId);
            ViewBag.AnnéeScolaireId = new SelectList(db.AnnéeScolaires, "Id", "Libelle", inscription.AnnéeScolaireId);
            ViewBag.Statut = new SelectList(Enum.GetValues(typeof(Statut)).Cast<Statut>().Select(s => new { value = s, text = s.ToString() }), "value", "text", inscription.Statut);

            return View(inscription);
        }

        // GET: Inscription/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Inscription inscription = db.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnnéeScolaire)
                .FirstOrDefault(i => i.Id == id);

            if (inscription == null)
            {
                return HttpNotFound();
            }

            return View(inscription);
        }

        // POST: Inscription/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Inscription inscription = db.Inscriptions.Find(id);
            db.Inscriptions.Remove(inscription);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
