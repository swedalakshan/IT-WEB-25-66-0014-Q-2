public IActionResult Index(string searchString)
{
    var students = from s in _context.Students
                   select s;

    if (!String.IsNullOrEmpty(searchString))
    {
        students = students.Where(s => s.FirstName.Contains(searchString) || s.LastName.Contains(searchString));
    }

    return View(students.ToList());
}
