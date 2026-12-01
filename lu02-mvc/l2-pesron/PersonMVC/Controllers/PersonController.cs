
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonMVC.Models;

public class PersonController : Controller
{
    private readonly PersonMVCContext _context;

    public PersonController(PersonMVCContext context)
    {
        _context = context;
    }

    // GET: PERSONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Person.ToListAsync());
    }

    // GET: PERSONS/Details/5
    public async Task<IActionResult> Details(System.Guid? personid)
    {
        if (personid == null)
        {
            return NotFound();
        }

        var person = await _context.Person
            .FirstOrDefaultAsync(m => m.PersonId == personid);
        if (person == null)
        {
            return NotFound();
        }

        return View(person);
    }

    // GET: PERSONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PERSONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PersonId,Name,Age")] Person person)
    {
        if (ModelState.IsValid)
        {
            _context.Add(person);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(person);
    }

    // GET: PERSONS/Edit/5
    public async Task<IActionResult> Edit(System.Guid? personid)
    {
        if (personid == null)
        {
            return NotFound();
        }

        var person = await _context.Person.FindAsync(personid);
        if (person == null)
        {
            return NotFound();
        }
        return View(person);
    }

    // POST: PERSONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(System.Guid? personid, [Bind("PersonId,Name,Age")] Person person)
    {
        if (personid != person.PersonId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(person);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonExists(person.PersonId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(person);
    }

    // GET: PERSONS/Delete/5
    public async Task<IActionResult> Delete(System.Guid? personid)
    {
        if (personid == null)
        {
            return NotFound();
        }

        var person = await _context.Person
            .FirstOrDefaultAsync(m => m.PersonId == personid);
        if (person == null)
        {
            return NotFound();
        }

        return View(person);
    }

    // POST: PERSONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(System.Guid? personid)
    {
        var person = await _context.Person.FindAsync(personid);
        if (person != null)
        {
            _context.Person.Remove(person);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PersonExists(System.Guid? personid)
    {
        return _context.Person.Any(e => e.PersonId == personid);
    }
}
