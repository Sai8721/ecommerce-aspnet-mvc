using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Timers;
using System.Runtime.InteropServices;

namespace OnlineShoppingProject.Controllers
{
    [HandleError(View ="Error")]
    public class ShopController : Controller
    {
        FlipkartEntities4 dbc = new FlipkartEntities4();
        // GET: Shop
        [HttpGet]
        public ActionResult HomePage()
        {
            Session["uId"] = null;
            ViewBag.Message = "";
            return View();
        }
        [HttpPost]
        public ActionResult HomePage(FormCollection f1)
        {
            Session["Name"] = Request.Form["txt1"];
            return RedirectToAction("SearchProducts");
        }
        public ActionResult SearchProducts()
        {
            string name = Session["Name"].ToString();
            var l1 = dbc.Search(name);
            if (l1 != null)
            {
                return View(l1.ToList());
            }
            else return View();

        }
        public ActionResult ProductDetails(int id)
        {
            Product p = dbc.Products.Find(id);
            return View(p);
        }

        [HttpGet]
        public ActionResult Login()
        {
            ViewBag.Message = "";
            return View();
        }
        [HttpPost]
        public ActionResult Login(FormCollection f1)
        {
            var uname = Request.Form["txt1"].ToString();
            var pwd = Request.Form["txt2"].ToString();
            var role = Request.Form["RoleList"].ToString();

            UserDetail obj = dbc.UserDetails.FirstOrDefault(x => x.User_Name == uname && x.Password == pwd && x.Role == role);
            if (obj == null)
                obj = dbc.UserDetails.FirstOrDefault(x => x.Contact_no.ToString() == uname && x.Password == pwd && x.Role == role);
            if (obj != null)
            {
                Session["uId"] = obj.User_id;
                Session["uname"] = obj.User_Name;

                if (role == "Customer")
                {
                    return RedirectToAction("CustomerHomePage");
                }
                else
                {
                    return RedirectToAction("AdminPage", "Admin");
                }
            }
            else
            {
                ViewBag.Message = "Invalid Login Id/Password";
            }
            return View();
        }
        [HttpGet]
        public ActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Registration(UserDetail U)
        {
            ViewBag.Register = "Registration Successful. Please Login.";
            dbc.UserDetails.Add(U);
            dbc.SaveChanges();
            //return RedirectToAction("Login");
            return View("Login");
        }

        public ActionResult CustomerHome()
        { return View(); }

        [HttpGet]
        public ActionResult CustomerHomePage()
        {
            ViewBag.Message = "";
            ViewBag.Register = "";
            return View();
        }
        [HttpPost]
        public ActionResult CustomerHomePage(FormCollection f1)
        {
            Session["CustomerSearch"] = Request.Form["Customer_Search"];
            return RedirectToAction("CustomerSearchProducts");
        }
        public ActionResult CustomerSearchProducts()
        {
            string name = Session["CustomerSearch"].ToString();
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
        [HttpGet]
        public ActionResult EditUserDetail(int id)
        {
            var l1 = dbc.UserDetails.Find(id);
            return View(l1);
        }
        [HttpPost]
        public ActionResult EditUserDetail(UserDetail U, FormCollection f)
        {
            UserDetail l1 = dbc.UserDetails.Find(U.User_id);
            l1.User_Name = U.User_Name;
            l1.Password = U.Password;
            l1.Confirm_pwd = U.Confirm_pwd;
            l1.Email = U.Email;
            l1.Address = U.Address;
            l1.Contact_no = U.Contact_no;
            dbc.SaveChanges();
            return RedirectToAction("CustomerHomePage");
        }
        
        public ActionResult ProductDetails_Customer(int id)
        {
            Product p = dbc.Products.Find(id);
            return View(p);
        }
        public PartialViewResult Getmenu()
        {
            using (FlipkartEntities4 dbc = new FlipkartEntities4())
            {
                var d = dbc.Categories.Include(c => c.SubCategories).Include(c => c.SubCategories.Select(s => s.Products)).ToList();
                return PartialView(d);
            }
        }
        public PartialViewResult Getmenu_Customer()
        {
            using (FlipkartEntities4 dbc = new FlipkartEntities4())
            {
                var d = dbc.Categories.Include(c => c.SubCategories).Include(c => c.SubCategories.Select(s => s.Products)).ToList();
                return PartialView(d);
            }
        }

        [HttpPost]
        public ActionResult AddToCart(int productId)
        {
            var l = dbc.Products.FirstOrDefault(x => x.Product_id == productId);
            if (Session["uId"] != null)
            {



                if (l.Available_Qty > 0)
                {
                    int uId = (int)Session["uId"];
                    Product product = dbc.Products.FirstOrDefault(p => p.Product_id == productId);



                    var l1 = dbc.Cart1.Count(x => x.userid == uId);



                    if (l1 < 4)
                    {
                        TempData["AddToCartMsg"] = "Item added to Cart";
                        if (product != null && product.Available_Qty > 0)
                        {
                            Cart1 k = dbc.Cart1.FirstOrDefault(x => x.prodid == productId);



                            if (k != null)
                            {
                                k.qty += 1;
                                k.bill = Convert.ToInt32(k.qty * product.Price);
                            }
                            else
                            {
                                Cart1 c = new Cart1();
                                c.prodid = product.Product_id;





                                c.prodName = product.Product_Name;
                                c.prodDesc = product.Product_Desc;
                                c.imagepath = product.Image_Path;
                                double mrp = Convert.ToDouble(product.Price * 100 / (100 - product.Discount));
                                c.userid = (int)Session["uId"];
                                c.unit = (int)mrp;
                                c.discount = c.unit - (int)product.Price;
                                c.qty = 1;
                                c.bill = (int)product.Price;
                                dbc.Cart1.Add(c);
                            }
                            product.Available_Qty -= 1;
                            dbc.SaveChanges();
                        }
                    }
                    else
                    {
                        TempData["AddToCartMsg"] = "Cart is full.Item cannot be added";
                    }



                }
                else
                {
                    TempData["AddToCartMsg"] = "outofstock";
                }
            }
            else
            {
                TempData["AddToCartMsg"] = "Login/SignUp to proceed";
            }
            return Redirect(System.IO.Path.GetFileName(Request.UrlReferrer.ToString()));
            //return RedirectToAction("Cart3");
        }



        public ActionResult UpdateQuantity(int cartId, int productId, int quantity)
        {
            Cart1 cartItem = dbc.Cart1.FirstOrDefault(c => c.cart1_id == cartId);




            if (cartItem != null)
            {
                Product product = dbc.Products.FirstOrDefault(p => p.Product_id == productId);

                if (product != null)
                {
                    int previousQuantity = Convert.ToInt32(cartItem.qty);
                    if (quantity < product.Available_Qty)
                    {




                        if (quantity > previousQuantity)
                        {
                            int quantityDifference = quantity - previousQuantity;
                            if (product.Available_Qty >= quantityDifference)
                            {
                                cartItem.qty = quantity;



                                cartItem.bill = Convert.ToInt32(cartItem.unit - cartItem.discount) * cartItem.qty;



                                // Update the quantity in the Product table



                                product.Available_Qty -= quantityDifference;



                                dbc.SaveChanges();
                            }
                        }
                        else if (quantity < previousQuantity)
                        {
                            int quantityDifference = previousQuantity - quantity;



                            cartItem.qty = quantity;



                            cartItem.bill = Convert.ToInt32(cartItem.unit - cartItem.discount) * cartItem.qty;
                            //cartItem.bill = Convert.ToInt32(quantity * (product.Price - cartItem.discount));

                            // Update the quantity in the Product table



                            product.Available_Qty += quantityDifference;



                            dbc.SaveChanges();
                        }
                    }
                    else
                    {
                        TempData["msg"] = "outofstock";
                    }
                }



            }
            return RedirectToAction("Cart3");
        }

        public ActionResult Cart3()
        {
            List<Cart1> c1 = new List<Cart1>();
            var d = (int)Session["uId"];

            var l1 = dbc.Cart1.Where(x => x.userid == d).ToList();
            return View(l1);
        }
        public ActionResult RemoveFromCart(int cartId, int productId)
        {
            Cart1 cart = dbc.Cart1.FirstOrDefault(c => c.cart1_id == cartId);
            if (cart != null)
            {
                Product product = dbc.Products.FirstOrDefault(p => p.Product_id == productId);
                if (product != null)
                {
                    // Restore the quantity in the Product table
                    product.Available_Qty += cart.qty;
                    dbc.SaveChanges();
                }

                // Remove the item from the Cart table
                dbc.Cart1.Remove(cart);
                dbc.SaveChanges();
            }
 
            return RedirectToAction("Cart3");
        }
        
        public ActionResult delete()
        {
            int uid = (int)Session["uId"];
            double amt = 0;
            ViewBag.OrderId = 0;
            List<Cart1> l1 = dbc.Cart1.Where(c => c.userid == uid).ToList();
            if (l1 != null && l1.Count() > 0)
            {
                OrderDetails1 OD = new OrderDetails1();
                OD.UserID = uid;
                OD.Order_date = DateTime.Now;
                foreach (Cart1 cartItem in l1)
                {   
                    if(OD.Product1ID == null && OD.Quantity1 == null)
                    {
                        OD.Product1ID = Convert.ToInt32(cartItem.prodid);
                        OD.Quantity1 = cartItem.qty;
                        amt = Convert.ToDouble(cartItem.unit * cartItem.qty);
                    }
                    else if(OD.Product2ID == null && OD.Quantity2 == null)
                    {
                        OD.Product2ID = Convert.ToInt32(cartItem.prodid);
                        OD.Quantity2 = cartItem.qty;
                        amt += Convert.ToDouble(cartItem.unit * cartItem.qty);
                    }
                    else if (OD.Product3ID == null && OD.Quantity3 == null)
                    {
                        OD.Product3ID = Convert.ToInt32(cartItem.prodid);
                        OD.Quantity3 = cartItem.qty;
                        amt += Convert.ToDouble(cartItem.unit * cartItem.qty);
                    }
                    else if (OD.Product4ID == null && OD.Quantity4 == null)
                    {
                        OD.Product4ID = Convert.ToInt32(cartItem.prodid);
                        OD.Quantity4 = cartItem.qty;
                        amt += Convert.ToDouble(cartItem.unit * cartItem.qty);
                    }
                    
                }
                OD.Order_Amount = amt;
                dbc.OrderDetails1.Add(OD);
                dbc.SaveChanges();
                dbc.Cart1.RemoveRange(l1);
                TempData["OrderStatus"] = "success";
                dbc.SaveChanges();
            }
            return RedirectToAction("CustomerHome");
        }
        public ActionResult orderdetails()
        {
            using (FlipkartEntities4 db = new FlipkartEntities4())
            {
                var v = (int)Session["uId"];
                var l1 = db.OrderDetails1.Include(x => x.Product).Include(x => x.Product1).Include(x => x.Product2).Include(x => x.Product3).Include(c => c.UserDetail).Where(c => c.UserID == v).ToList();

                return View(l1);
            }
        }

        public ActionResult Cart4()
        {
            int uid = (int)Session["uId"];
            var l2 = dbc.UserDetails.FirstOrDefault(x => x.User_id == uid);
            TempData["address"] = l2.Address;

            var l3 = dbc.Cart1.Where(c => c.userid == uid);
            List<Cart1> c1 = new List<Cart1>();
            int s = 0;
            int d = 0;
            int money = 0;
            foreach (var item in l3)
            {
                s += (int)item.bill;
                d += (int)item.discount * (int)item.qty;
                money += (int)item.unit * (int)item.qty;
            }

            TempData["discount"] = d;
            TempData["total"] = s;
            TempData["actual"] = money;
            var l1 = dbc.Cart1.Where(x => x.userid == uid).ToList();
            return View(l1);
        }
        [HttpGet] public ActionResult SaveRating() 
        { return View(); }
        [HttpPost]
        public ActionResult SaveRating(int productId, int rating, string comments)
        {
            int uid = (int)Session["uId"];
            var l1 = dbc.UserDetails.FirstOrDefault(x => x.User_id == uid);
            var l2 = dbc.Products.FirstOrDefault(c => c.Product_id == productId);

            Review R = new Review();
            {
                R.ProdID = l2.Product_id;
                R.Rating = rating;
                R.comments = comments;
                R.CustID = uid;
                R.Date = DateTime.Now;
            };
            dbc.Reviews.Add(R);
            dbc.SaveChanges();

            return RedirectToAction("ProductDetails_Customer", new { id = productId });
        }
        public ActionResult revieworder(int id)
        {




            var l1 = dbc.Products.Find(id);
            return View(l1);



        }
    }
}


    