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
        private readonly IMembershipRepository _membershipRepository;

        //Constructor: to ask for object who gets the data (framework automatically injects)  --> Dependency Injection
        //Need the Controller to tell the framework, that need to depend on existance of object from class which implements interface "IPlanRepository".
        //Also ask for automatically injection from framework
        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)   //Object will be injected inside "planRepository" parameter
        {
            // Save the injected repository into our private variable so we can use it later.
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        #endregion

         
        //The higher level deals with user, must see the CancellationToken.
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            // 1. The controller calls the injected repository.
            // 2. The repository uses the injected DbContext to execute the SQL query.
            // 3. The repository returns the data to the controller.
            var plans = await _planRepository.GetAllAsync(ct);

            // 4. The controller passes the data to the View.
            return View(plans);
        }


        //Edit Plan: deploy the action which will open the edit form.
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            //Valodations (business validations):-           
            //1.1 Plan is null => No edit will be applied
           //1.2 Plan Is not Active in DB => No edit
          //1.3 Plan has active Membership => No edit
          
            //1.1 & 1.2 Validations
          if(plan is null || !plan.IsActive) 
          {

                TempData["ErrorMessage"] = "This plan cannot be updated because either not active or not found.";
                //Pin in the same index, not open any edit form
                return RedirectToAction(nameof(Index));    //status code: 302
          }

            //1.3 Validation
            //Retrieve memberships from Membership table, which have the same PlanId, and check on their EndDate if > Date.Now, also check for thier active membership.
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            //Pin in the same index, not open any edit form
            if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This plan cannot be edited because it has active membership";
                return RedirectToAction(nameof(Index));
            }


            return View(plan);

        }









        //BaseUrl/Plan/IndexTest
        //public IActionResult IndexTest()
        //{

        //    //1st View:-
        //    return View();   //return view with same action name.  --> Search for "Plan" folder, then look for "Index Test" action.
        //    //Views/Plan/IndexTest.cshtml

        //    //2nd View:-
        //    //return View("Test");  //Don't need the view name as same as action name.
        //    //Views/Plan/Test.cshtml

        //    //3rd View:-
        //    //not all the time the controller call the view without sending data.
        //    //Need to send data from database
        //    //return View(new Member()
        //    //{
        //    //    Id = 10
        //    //});  //The view take data passing from controller to view. The view make model binding, demonstrates data type and deals with it.


        //    //4th View:-
        //    //Combination between the second and third
        //    //return View("Test", new Member() { Id = 10});  //not the same action name, and contains data.
        //}
    }
}
