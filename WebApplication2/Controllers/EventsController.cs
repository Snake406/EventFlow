using Microsoft.AspNetCore.Mvc;
using Common.Interfaces;
using Common.Models;
using WebApplication2.Services.DocumentGeneration;

namespace WebApplication2.Controllers
{
    public class EventsController(IEventRepository eventRepository) : Controller
    {
        private readonly IEventRepository _eventRepository = eventRepository;

        // Display all events
        [HttpGet]
        public IActionResult Index()
        {
            var events = _eventRepository.GetEvents();

            return View(events);
        }
        // Display the event creation form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        // Create an event
        [HttpPost]
        public IActionResult Create(Event e, IFormFile? file,[FromServices] IWebHostEnvironment host)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["error"] = "Check your inputs";
                    return View(e);
                }

                // Check whether the event already exists
                var count = _eventRepository.GetEvents()
                    .Where(x => x.Title == e.Title &&
                                x.Date == e.Date &&
                                x.Venue == e.Venue)
                    .Count();

                if (count == 0)
                {
                    // Ensure server-controlled properties
                    // are not supplied by the user
                    e.Id = 0;
                    e.ImagePath = null;
                    e.Sessions = new List<Session>();

                    if (file != null && file.Length > 0)
                    {
                        // Check the image extension
                        string extension = Path.GetExtension(file.FileName)
                            .ToLowerInvariant();

                        if (extension != ".jpg" &&
                            extension != ".jpeg" &&
                            extension != ".png")
                        {
                            TempData["error"] = "Invalid image format";
                            return View(e);
                        }

                        // Generate a unique filename
                        string filename = Guid.NewGuid().ToString()
                            + extension;

                        // Absolute path is needed to save the physical file
                        string folderPath = Path.Combine(
                            host.WebRootPath, "images");

                        Directory.CreateDirectory(folderPath);

                        string absolutePath = Path.Combine(
                            folderPath, filename);

                        using (var fsOut = new FileStream(
                            absolutePath, FileMode.CreateNew))
                        {
                            using (var f = file.OpenReadStream())
                            {
                                f.CopyTo(fsOut);
                            }
                        }

                        // Relative path is stored in the database
                        string relativePath = "/images/" + filename;

                        e.ImagePath = relativePath;
                    }

                    // Save the event to the database
                    _eventRepository.CreateEvent(e);

                    ModelState.Clear();

                    TempData["message"] = "Event added successfully";

                    return View();
                }
                else
                {
                    TempData["error"] = "Event already exists";
                }
            }
            catch (Exception ex)
            {
                // Log ex into a file or cloud
                TempData["error"] =
                    "Event was not added. Check your inputs";
            }

            return View(e);
        }

        // Display the selected event
        [HttpGet]
        public IActionResult Details(int id)
        {
            var eventItem = _eventRepository.GetEvent(id);

            if (eventItem == null)
            {
                return RedirectToAction("Index");
            }

            return View(eventItem);
        }

        // Display the document selection form
        [HttpGet]
        public IActionResult Documents()
        {
            var events = _eventRepository.GetEvents();

            return View(events);
        }

        // Generate pdf
        [HttpGet]
        public IActionResult GenerateDocument(int eventId, string documentType,
            [FromServices] DocumentGenerationService documentService,string? layout = null)
        {
            var eventItem = _eventRepository.GetEvent(eventId);

            if (eventItem == null)
            {
                return RedirectToAction("Documents");
            }

            if (documentType == "poster" &&
                string.IsNullOrWhiteSpace(layout))
            {
                TempData["error"] = "Please select a poster layout";

                return RedirectToAction("Documents");
            }

            byte[] pdfBytes = documentService.GenerateDocument(eventItem, documentType, layout);

            string fileName = $"{documentType}_{eventId}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // Generate and save a PDF
        [HttpPost]
        public IActionResult PublishDocument(int eventId, string documentType,
            [FromServices] DocumentGenerationService documentService,string? layout = null)
        {
            var eventItem = _eventRepository.GetEvent(eventId);

            if (eventItem == null)
            {
                return RedirectToAction("Documents");
            }

            if (documentType == "poster" &&
                string.IsNullOrWhiteSpace(layout))
            {
                TempData["error"] = "Please select a poster layout";

                return RedirectToAction("Documents");
            }

            byte[] pdfBytes = documentService.GenerateDocument(
                eventItem, documentType, layout);

            string fileName = $"{documentType}_{eventId}.pdf";

            string result = documentService.SaveDocument(
                pdfBytes, fileName);

            return Content(result);
        }

        // Display the session creation form
        [HttpGet]
        public IActionResult AddSession(int eventId)
        {
            var eventItem = _eventRepository.GetEvent(eventId);

            if (eventItem == null)
            {
                return RedirectToAction("Index");
            }

            Session session = new Session
            {
                EventId = eventId,
                Event = eventItem,
                StartTime = eventItem.Date,
                EndTime = eventItem.Date.AddHours(1)
            };

            return View(session);
        }

        // Add a session to an existing event
        [HttpPost]
        public IActionResult AddSession(Session session)
        {
            var eventItem = _eventRepository.GetEvent(session.EventId);

            if (eventItem == null)
            {
                return RedirectToAction("Index");
            }

            // Reset the database-generated ID
            session.Id = 0;

            // Assign the existing event to the session
            session.Event = eventItem;

            // The navigation property is not submitted by the form
            ModelState.Remove(nameof(Session.Event));

            // Ensure the session ends after it starts
            if (session.EndTime <= session.StartTime)
            {
                ModelState.AddModelError(
                    nameof(Session.EndTime),
                    "End time must be after start time.");
            }

            if (ModelState.IsValid)
            {
                _eventRepository.AddSession(
                    session.EventId, session);

                TempData["message"] = "Session added successfully";

                return RedirectToAction(
                    "Sessions",
                    new { eventId = session.EventId });
            }

            return View(session);
        }

        // Display sessions belonging to an event
        [HttpGet]
        public IActionResult Sessions(int eventId)
        {
            var eventItem = _eventRepository.GetEvent(eventId);

            if (eventItem == null)
            {
                return RedirectToAction("Index");
            }

            var sessions = _eventRepository.GetSessions(eventId);

            ViewBag.EventTitle = eventItem.Title;
            ViewBag.EventId = eventId;

            return View(sessions);
        }
    }
}