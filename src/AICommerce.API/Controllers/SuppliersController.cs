using AICommerce.Application.DTOs.Suppliers;
using AICommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AICommerce.API.Controllers;

[ApiController]
[Route("api/suppliers")]
[Produces("application/json")]
public sealed class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService
            ?? throw new ArgumentNullException(nameof(supplierService));
    }

    // ==========================================
    // GET: api/suppliers
    // ==========================================

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyCollection<SupplierResponse>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<SupplierResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var suppliers = await _supplierService.GetAllAsync(
            cancellationToken);

        return Ok(suppliers);
    }

    // ==========================================
    // GET: api/suppliers/{id}
    // ==========================================

    [HttpGet("{id:guid}")]
    [ProducesResponseType(
        typeof(SupplierResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SupplierResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var supplier = await _supplierService.GetByIdAsync(
            id,
            cancellationToken);

        if (supplier is null)
        {
            return NotFound();
        }

        return Ok(supplier);
    }

    // ==========================================
    // POST: api/suppliers
    // ==========================================

    [HttpPost]
    [ProducesResponseType(
        typeof(SupplierResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SupplierResponse>> Create(
        [FromBody] CreateSupplierRequest request,
        CancellationToken cancellationToken)
    {
        var supplier = await _supplierService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = supplier.Id },
            supplier);
    }

    // ==========================================
    // PUT: api/suppliers/{id}
    // ==========================================

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateSupplierRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _supplierService.UpdateAsync(
            id,
            request,
            cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // ==========================================
    // DELETE: api/suppliers/{id}
    // ==========================================

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _supplierService.DeleteAsync(
            id,
            cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    // ==========================================
    // PATCH: api/suppliers/{id}/activate
    // ==========================================

    [HttpPatch("{id:guid}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var activated = await _supplierService.ActivateAsync(
            id,
            cancellationToken);

        if (!activated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // ==========================================
    // PATCH: api/suppliers/{id}/deactivate
    // ==========================================

    [HttpPatch("{id:guid}/deactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deactivated = await _supplierService.DeactivateAsync(
            id,
            cancellationToken);

        if (!deactivated)
        {
            return NotFound();
        }

        return NoContent();
    }
}