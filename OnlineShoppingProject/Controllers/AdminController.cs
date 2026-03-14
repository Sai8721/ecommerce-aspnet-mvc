using OnlineShoppingProject;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using PagedList;

namespace OnlineShoppingProject.Controllers
{
    public class AdminController : Controller
    {
        FlipkartEntities4 dbc = new FlipkartEntities4();
        // GET: Admin
        
        public ActionResult Admin()
        {

            return View();
        }
        public ActionResult Categorylist()
        {

            var b = dbc.Categories.ToList();
            return View(b);
        }
        
        [HttpGet]
        public ActionResult AddCategory()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult AddCategory(Category id)
        {
            dbc.Categories.Add(id);
            dbc.SaveChanges();
            //return View("Categorylist");
            return RedirectToAction("Categorylist");
        }
        [HttpGet]
        public ActionResult updatecategory(int id)
        {
            Category b = dbc.Categories.Find(id);
            if (b == null)
            {
                ViewBag.msg = "product not found";
                return View();
            }
            else
            {
                return View(b);
            }
        }
        [HttpPost]
        public ActionResult updatecategory(Category s, FormCollection f)
        {
            Category s1 = dbc.Categories.Find(s.Category_id);
            if (s1 == null)
            {
                ViewBag.msg = "no data available with this id";
                return View();
            }
            else
            {
                s1.Category_id = s.Category_id;
                s1.Category_Name = s.Category_Name;
                s1.Category_Desc = s.Category_Desc;
                s1.SubCategories = s.SubCategories;

                dbc.SaveChanges();
                return RedirectToAction("Categorylist");

            }

        }

        [HttpGet]
        public ActionResult Deletecategory(int id)
        {
            ViewBag.msg = "";
            var l = dbc.SubCategories.FirstOrDefault(x => x.Category_ID == id);
            if (l == null)
            {
                Category p = dbc.Categories.Find(id);
                return View(p);
            }
            else
            {
                ViewBag.msg = "Category cannot be deleted. SubCategory is availabe under this Category.";
                return View();
            }

        }

        [HttpPost]
        public ActionResult Deletecategory(int id, FormCollection f)
        {
            Category b = dbc.Categories.Find(id);
            dbc.Categories.Remove(b);
            dbc.SaveChanges();
            return RedirectToAction("Categorylist");
        }
        //subcategory//
        public ActionResult subCategorylist()
        {

            var b = dbc.SubCategories.ToList();
            return View(b);
        }
        
        [HttpGet]
        public ActionResult AddssubCategory()
        {
            ViewBag.addcategoryid = new SelectList(dbc.Categories, "Category_Name ", " Category_Name"); return View();
        }
        [HttpPost]
        public ActionResult AddssubCategory(SubCategory id)
        {
            ViewBag.addcategoryid = new SelectList(dbc.Categories, "Category_Name ", "Category_Name ");
            var m = Request.Form["addcategoryid"].ToString();
            Category obj = dbc.Categories.FirstOrDefault(x => x.Category_Name.Contains(m.ToString()));
            id.Category_ID = obj.Category_id;

            dbc.SubCategories.Add(id);
            dbc.SaveChanges();
            return RedirectToAction("subCategorylist");
        }
        [HttpGet]
        public ActionResult updatesubcategory(int id)
        {
            SubCategory b = dbc.SubCategories.Find(id);
            if (b == null)
            {
                ViewBag.msg = "product not found";
                return View();
            }
            else
            {
                return View(b);
            }


        }
        [HttpPost]
        public ActionResult updatesubcategory(SubCategory s, FormCollection f)
        {
            SubCategory s1 = dbc.SubCategories.Find(s.Sub_Category_id);
            if (s1 == null)
            {
                ViewBag.msg = "no data available with this name";
                return View();
            }
            else
            {
                s1.Sub_Category_id = s.Sub_Category_id;
                s1.Sub_Category_Name = s.Sub_Category_Name;
                s1.Sub_Category_Desc = s.Sub_Category_Desc;
                s1.Category_ID = s.Category_ID;

                dbc.SaveChanges();
                return RedirectToAction("subCategorylist");

            }

        }

        [HttpGet]
        public ActionResult Deletesubcategory(int id)
        {
            ViewBag.msg = "";
            var l = dbc.Products.FirstOrDefault(x => x.Sub_Category_ID == id);
            if (l == null)
            {
                SubCategory p = dbc.SubCategories.Find(id);
                return View(p);
            }
            else
            {
                ViewBag.msg = "SubCategory cannot be deleted. Products are available under this.";
                return View();
            }
        }
        [HttpPost]
        public ActionResult Deletesubcategory(int id, FormCollection f)
        {
            SubCategory b = dbc.SubCategories.Find(id);
            dbc.SubCategories.Remove(b);
            dbc.SaveChanges();
            return RedirectToAction("subCategorylist");
        }


        //produts
        public ActionResult productlist(int page = 1, int pageSize = 5)
        {

            var b = dbc.Products.ToList();
            PagedList<Product> model = new PagedList<Product>(b, page, pageSize);
            return View(model);
            //return View(b);
        }
        [HttpGet]
        public ActionResult Addproduct()
        {
            ViewBag.addproduct = new SelectList(dbc.SubCategories, "Sub_category_Name", "Sub_category_Name");
            return View();
        }
        [HttpPost]
        public ActionResult Addproduct(Product p, HttpPostedFileBase file)
        {
            ViewBag.addproduct = new SelectList(dbc.SubCategories, "Sub_category_Name", "Sub_category_Name");

            var m = Request.Form["addproduct"].ToString();
            SubCategory obj = dbc.SubCategories.FirstOrDefault(x => x.Sub_Category_Name.Contains(m.ToString()));
            p.Sub_Category_ID = obj.Sub_Category_id;

            if (file != null)
            {
                if (file.ContentLength > 0)
                {
                    // extract only the fielname
                    var fileName = Path.GetFileName(file.FileName);
                    // store the file inside ~/App_Data/uploads folder
                    var path = Path.Combine(Server.MapPath("~/images"), fileName);
                    string str = "~/images/" + fileName;
                    p.Image_Path = str;
                    file.SaveAs(path);
                }
            }
            dbc.Products.Add(p);
            dbc.SaveChanges();
            return RedirectToAction("productlist");

        }
        [HttpGet]
        public ActionResult updateproduct(int id)
        {

            Product b = dbc.Products.Find(id);
            if (b == null)
            {
                ViewBag.msg = "product not found";
                return View();
            }
            else
            {
                return View(b);
            }


        }
        [HttpPost]
        public ActionResult updateproduct(Product s, FormCollection f)
        {
            Product s1 = dbc.Products.Find(s.Product_id);
            if (s1 == null)
            {
                ViewBag.msg = "no data available with this name";
                return View();
            }
            else
            {
                s1.Product_id = s.Product_id;
                s1.Product_Name = s.Product_Name;
                s1.Product_Desc = s.Product_Desc;
                s1.Image_Path = s.Image_Path;
                s1.Available_Qty = s.Available_Qty;
                s1.Discount = s.Discount;
                s1.Price = s.Price;
                s1.SubCategory.Sub_Category_Name = s.SubCategory.Sub_Category_Name;

                dbc.SaveChanges();
                return RedirectToAction("productlist");

            }

        }

        [HttpGet]
        public ActionResult Deleteproduct(int id)
        {

            Product p = dbc.Products.Find(id);
            return View(p);
        }
        [HttpPost]
        public ActionResult Deleteproduct(int id, FormCollection f)
        {
            Product b = dbc.Products.Find(id);
            dbc.Products.Remove(b);
            dbc.SaveChanges();
            return RedirectToAction("productlist");
        }

        public ActionResult upload()
        {
            return View();
        }
        [HttpPost]
        public ActionResult upload(HttpPostedFileBase file)
        {
            var id = Session["pid"];
            Product p = dbc.Products.Find(id);
            if (file.ContentLength > 0)
            {
                string FileName = Path.GetFileName(file.FileName);
                string path = Path.Combine(Server.MapPath("~/images"), FileName);
                file.SaveAs(path);
                string str = "~/images/" + FileName;

                p.Image_Path = str;
                dbc.SaveChanges();
                ViewBag.msg = "uploaded";

            }

            return View();
        }

        public ActionResult AdminPage()
        {
            ViewBag.Message = "";
            return View();
        }
        [HttpPost]
        public ActionResult AdminPage(FormCollection f1)
        {
            Session["Name"] = Request.Form["Admin_Search"];
            return RedirectToAction("SearchProducts_Admin");
        }
        public ActionResult SearchProducts_Admin()
        {
            string name = Session["Name"].ToString();
            var l1 = dbc.Search(name);
            if (l1 != null)
            {
                return View(l1.ToList());
            }
            else
            {
                return View();
            }

        }
        public ActionResult ProductDetails_Admin(int id)
        {
            Product p = dbc.Products.Find(id);
            return View(p);
        }
        public ActionResult Orderhistory()
        {
            var l = dbc.OrderDetails1.ToList();
            return View(l);
        }
    }
}
