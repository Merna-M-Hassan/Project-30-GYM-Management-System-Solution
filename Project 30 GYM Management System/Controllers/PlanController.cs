using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_30_GYM_Management_System.Contexts;
using Project_30_GYM_Management_System.Entities;

namespace Project_30_GYM_Management_System.Controllers
{
    public class PlanController : Controller
    {

        private GymDbContext dbContext = new GymDbContext();

        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }


        //BaseUrl/Plan/IndexTest
        public IActionResult IndexTest()
        {

            //1st View:-
            return View();   //return view with same action name.  --> Search for "Plan" folder, then look for "Index Test" action.
            //Views/Plan/IndexTest.cshtml

            //2nd View:-
            //return View("Test");  //Don't need the view name as same as action name.
            //Views/Plan/Test.cshtml

            //3rd View:-
            //not all the time the controller call the view without sending data.
            //Need to send data from database
            //return View(new Member()
            //{
            //    Id = 10
            //});  //The view take data passing from controller to view. The view make model binding, demonstrates data type and deals with it.


            //4th View:-
            //Combination between the second and third
            //return View("Test", new Member() { Id = 10});  //not the same action name, and contains data.
        }
    }
}
