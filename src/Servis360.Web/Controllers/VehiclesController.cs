using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Servis360.Web.Data;
using Servis360.Web.Models;
using Servis360.Web.ViewModels;

namespace Servis360.Web.Controllers;

public sealed class VehiclesController(ServisDbContext db) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
        => View(await db.Vehicles.AsNoTracking().Include(x => x.Customer).OrderBy(x => x.LicensePlate).ToListAsync(cancellationToken));

    public async Task<IActionResult> Details(long id, CancellationToken cancellationToken)
    {
        var entity = await LoadAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
        => await FormAsync(new VehicleForm(), cancellationToken);

    [HttpPost]
    public async Task<IActionResult> Create(VehicleForm form, CancellationToken cancellationToken)
        => await SaveAsync(null, form, cancellationToken);

    public async Task<IActionResult> Edit(long id, CancellationToken cancellationToken)
    {
        var entity = await db.Vehicles.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
            return NotFound();

        ViewData["Id"] = id;
        var form = new VehicleForm
        {
            CustomerId = entity.CustomerId,
            LicensePlate = entity.LicensePlate,
            Make = entity.Make,
            Model = entity.Model,
            ModelYear = entity.ModelYear
        };
        return await FormAsync(form, cancellationToken);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(long id, VehicleForm form, CancellationToken cancellationToken)
        => await SaveAsync(id, form, cancellationToken);

    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var entity = await LoadAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(long id, CancellationToken cancellationToken)
    {
        var entity = await db.Vehicles.FindAsync([id], cancellationToken);
        if (entity is null)
            return NotFound();

        db.Vehicles.Remove(entity);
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
            ModelState.AddModelError("", "Randevu kaydı bulunan araç silinemez.");
            return View("Delete", current);
        }

        TempData["Success"] = "Araç silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> SaveAsync(long? id, VehicleForm form, CancellationToken cancellationToken)
    {
        ViewData["Id"] = id;
        Vehicle? entity = id is long existingId
            ? await db.Vehicles.FindAsync([existingId], cancellationToken)
            : new Vehicle();
        if (entity is null)
            return NotFound();

        if (form.CustomerId is long ownerId
            && !await db.Customers.AnyAsync(x => x.Id == ownerId, cancellationToken))
            ModelState.AddModelError(nameof(form.CustomerId), "Seçilen müşteri bulunamadı.");

        if (!ModelState.IsValid)
            return await FormAsync(form, cancellationToken);

        entity.CustomerId = form.CustomerId!.Value;
        entity.LicensePlate = form.LicensePlate.ToUpperInvariant();
        entity.Make = form.Make.Trim();
        entity.Model = form.Model.Trim();
        entity.ModelYear = form.ModelYear!.Value;
        if (!id.HasValue)
            db.Vehicles.Add(entity);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception) when (DatabaseErrors.IsUnique(exception, "vehicles_license_plate_key"))
        {
            ModelState.AddModelError(nameof(form.LicensePlate), "Bu plaka başka bir araçta kayıtlı.");
            return await FormAsync(form, cancellationToken);
        }
        catch (DbUpdateException exception) when (DatabaseErrors.IsRelationshipConflict(exception))
        {
            ModelState.AddModelError(nameof(form.CustomerId), "Seçilen müşteri artık mevcut değil.");
            return await FormAsync(form, cancellationToken);
        }

        TempData["Success"] = id.HasValue ? "Araç güncellendi." : "Araç eklendi.";
        return RedirectToAction(nameof(Details), new { id = entity.Id });
    }

    private async Task<IActionResult> FormAsync(VehicleForm form, CancellationToken cancellationToken)
    {
        var owners = await db.Customers.AsNoTracking()
            .OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ThenBy(x => x.Id)
            .Select(x => new { x.Id, Name = x.FirstName + " " + x.LastName })
            .ToListAsync(cancellationToken);
        ViewData["Owners"] = new SelectList(owners, "Id", "Name", form.CustomerId);
        return View("Form", form);
    }

    private Task<Vehicle?> LoadAsync(long id, CancellationToken cancellationToken)
        => db.Vehicles.AsNoTracking().Include(x => x.Customer).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
}
