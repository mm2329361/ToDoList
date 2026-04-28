using Microsoft.AspNetCore.Mvc;

namespace ToDoList.Controllers
{
    public class TaskController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index(DateTime? date , int page = 1)
        {
            var task = _context.Messions.ToList();
            int pageSize = 5;
            var totalTasks = task.Count();
            var totalPages = (int)Math.Ceiling((double)totalTasks / pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            task = task.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            if (date.HasValue)
            {
                task = task.Where(t => t.DeadLine.Date == date.Value.Date).ToList();
            }
            return View(task);
        }
        [HttpGet]
        public IActionResult Create()
        {
            //var task = _context.Messions();
            return View();
        }
        
        [HttpPost]
        public IActionResult Create(Mession task, IFormFile file)
        {
            // 1. نحفظ الأول عشان ناخد الـ Id
            _context.Messions.Add(task);
            _context.SaveChanges();

            // 2. نحفظ الملف في wwwroot/Files
            if (file != null)
            {
                var fileName = task.Id + Path.GetExtension(file.FileName);

                var path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/Files",
                    fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
            }

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var task = _context.Messions.Find(id);
            if (task != null)
            {
                _context.Messions.Remove(task);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var task = _context.Messions.FirstOrDefault(m => m.Id == id);
            if (task != null)
            {
                return View(task);
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Edit(Mession task)
        {
            var existingTask = _context.Messions.FirstOrDefault(m => m.Id == task.Id);
            if (existingTask != null)
            {
                existingTask.Title = task.Title;
                existingTask.Description = task.Description;
                existingTask.DeadLine = task.DeadLine;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult Download(string file)
        {
            if (string.IsNullOrEmpty(file))
                return NotFound();

            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/Files",
                file);

            if (!System.IO.File.Exists(path))
                return NotFound();

            var bytes = System.IO.File.ReadAllBytes(path);

            return File(bytes, "application/octet-stream", file);
        }

    }
}
