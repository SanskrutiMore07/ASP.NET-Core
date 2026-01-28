using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
//using SGM_Student_Management_System.Models;
using SGM_Student_Management_System;

namespace SGM_Student_Management_System.Controllers
{
    public class HomeController : Controller
    {
        MVCCRUDDBContext _context = new MVCCRUDDBContext();
        public ActionResult Index()
        {
            // var listofData = _context.Students.ToList();
            var listofData = _context.Students.ToList();
            return View(listofData);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Student model)
        {
            _context.Students.Add(model);
            _context.SaveChanges();

            ViewBag.Massage = "Data Inserted Succesfully";
            return View();
        }

        [HttpGet]

        public ActionResult Edit(int id)
        {
            var data = _context.Students.Where(x => x.SId == id).FirstOrDefault();
            return View(data);
        }
        [HttpPost]
        public ActionResult Edit(Student Model)
        {
            var data = _context.Students.Where(x => x.SId == Model.SId).FirstOrDefault();
            if(data != null)
            {
                data.SName = Model.SName;
                data.SCity = Model.SCity;
                data.SFees = Model.SFees;
                _context.SaveChanges();
            }
            return RedirectToAction("index");
        }

        public ActionResult Detail(int id)
        {
            // Find student by ID
            var student = _context.Students.FirstOrDefault(s => s.SId == id);

            // If no student found, redirect to Index
            if (student == null)
            {
                return RedirectToAction("Index");
            }

            return View(student);
        }

        public ActionResult Delete(int id)
        {
            var data = _context.Students.Where(x => x.SId == id).FirstOrDefault();
            _context.Students.Remove(data);
            _context.SaveChanges();
            ViewBag.Message = "Record Deleted Succesfully";
            return RedirectToAction("index");
        }
    }
}