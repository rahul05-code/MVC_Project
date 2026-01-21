using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project.DBCONTEXT;
using StudentDB = MVC_Project.DBCONTEXT.Student;

namespace MVC_Project.Controllers
{
    public class StudentController : Controller
    {
        StudentDB db = new StudentDB();
        // GET: Student
        public ActionResult ADDStudent()
        {
            return View();
        }

        public ActionResult ADDStudent(Models.Student s)
        {
            if (ModelState.IsValid)
            {
                db.AddStudent(s);
                ViewBag.Message = "Student Added Successfully";
                ModelState.Clear();
            }
            return View();
        }
    }
}