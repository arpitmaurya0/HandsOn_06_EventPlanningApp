using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace HandsOn_06_EventPlanningApp.Controllers
{
    public class EventOpsController : Controller
    {
        public readonly IEvent _ievent;
        public EventOpsController(IEvent ievent)
        {
            _ievent = ievent;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Event data)
        {
            if (ModelState.IsValid)
            {
                var res = await _ievent.CreateEvent(data);
                if (res == true)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(data);
                }
            }
            return View(data);
            
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
             var res = await _ievent.ViewAllEvents();
            return View(res);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) 
        {
            var res = await _ievent.ViewEventById(id);
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Event data)
        {
            if (ModelState.IsValid)
            {
                var res = await _ievent.UpdateEvent(data);
                if(res == true)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(data);
                }
            }
            else
            {
                return View(data);
            }
        }
    }
}
