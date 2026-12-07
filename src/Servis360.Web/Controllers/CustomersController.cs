using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servis360.Web.Data;
using Servis360.Web.Models;
using Servis360.Web.ViewModels;

namespace Servis360.Web.Controllers;

public sealed class CustomersController(ServisDbContext db) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
        => View(await db.Customers.AsNoTracking().OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ThenBy(x => x.Id).ToListAsync(cancellationToken));

    public async Task<IActionResult> Details(long id, CancellationToken cancellationToken)
    {
        var entity = await LoadAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    public IActionResult Create() => View("Form", new CustomerForm());

    [HttpPost]
    public async Task<IActionResult> Create(CustomerForm form, CancellationToken cancellationToken)
        => await SaveAsync(null, form, cancellationToken);

    public async Task<IActionResult> Edit(long id, CancellationToken cancellationToken)
    {
        var entity = await db.Customers.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
            return NotFound();

        ViewData["Id"] = id;
        var form = new CustomerForm
        {
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email,
            Phone = entity.Phone
        };
        return View("Form", form);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(long id, CustomerForm form, CancellationToken cancellationToken)
        => await SaveAsync(id, form, cancellationToken);

    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var entity = await LoadAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(long id, CancellationToken cancellationToken)
    {
        var entity = await db.Customers.FindAsync([id], cancellationToken);
        if (entity is null)
            return NotFound();

        db.Customers.Remove(entity);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception) when (DatabaseErrors.IsRelationshipConflict(exception))
        {
            // Yabancı anahtar, form açıldıktan sonra eklenen ilişkileri de korur.
            db.Entry(entity).State = EntityState.Detached;
            var current = await LoadAsync(id, cancellationToken);
            if (current is null)
                return NotFound();

            Response.StatusCode = StatusCodes.Status409Conflict;
            ModelState.AddModelError("", "Araç kaydı bulunan müşteri silinemez.");
            return View("Delete", current);
        }

        TempData["Success"] = "Müşteri silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> SaveAsync(long? id, CustomerForm form, CancellationToken cancellationToken)
    {
        ViewData["Id"] = id;
        Customer? entity = id is long existingId
            ? await db.Customers.FindAsync([existingId], cancellationToken)
            : new Customer();
        if (entity is null)
            return NotFound();

        if (!ModelState.IsValid)
            return View("Form", form);

        entity.FirstName = form.FirstName.Trim();
        entity.LastName = form.LastName.Trim();
        entity.Email = form.Email?.Trim();
        entity.Phone = form.Phone?.Trim();
        if (!id.HasValue)
            db.Customers.Add(entity);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception) when (DatabaseErrors.IsUnique(exception, "uq_customers_email"))
        {
            ModelState.AddModelError(nameof(form.Email), "Bu e-posta adresi başka bir müşteride kayıtlı.");
            return View("Form", form);
        }

        TempData["Success"] = id.HasValue ? "Müşteri güncellendi." : "Müşteri eklendi.";
        return RedirectToAction(nameof(Details), new { id = entity.Id });
    }

    private Task<Customer?> LoadAsync(long id, CancellationToken cancellationToken)
        => db.Customers.AsNoTracking().Include(x => x.Vehicles).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
}
