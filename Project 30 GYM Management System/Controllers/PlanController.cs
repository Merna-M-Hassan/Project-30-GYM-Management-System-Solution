using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_30_GYM_Management_System.Contexts;
using Project_30_GYM_Management_System.Entities;
using Project_30_GYM_Management_System.Repositories;
using Project_30_GYM_Management_System.Repositories.Contract;

namespace Project_30_GYM_Management_System.Controllers
{
    public class PlanController : Controller
    {


        #region old ways to connect with database
        //private GymDbContext dbContext = new GymDbContext();    //Will use the PlanRepository instead.

        //Object from PlanRepository 
        //private PlanRepository planRepository = new PlanRepository();

        //private IPlanRepository planRepository = new PlanRepository();    //manually created
        #endregion

        #region Dependency Injection
        private readonly IPlanRepository _planRepository;

        //Constructor: to ask for object who gets the data (framework automatically injects)  --> Dependency Injection
        //Need the Controller to tell the framework, that need to depend on existance of object from class which implements interface "IPlanRepository".
        //Also ask for automatically injection from framework
        public PlanController(IPlanRepository planRepository)   //Object will be injected inside "planRepository" parameter
        {
            // Save the injected repository into our private variable so we can use it later.
            _planRepository = planRepository;
        }

        #endregion


        //The higher level deals with user, must see the CancellationToken.
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);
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
