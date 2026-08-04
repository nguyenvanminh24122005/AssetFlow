using AssetFlow.Api.DTOs.Employees;
using AssetFlow.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AssetFlow.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(
        IEmployeeService employeeService
    )
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? keyword,
        [FromQuery] string? department,
        [FromQuery] bool? isActive
    )
    {// thực hiện 
        var employees = await _employeeService.GetAllAsync(
            keyword,
            department,
            isActive
        );

        return Ok(employees);// 200 +
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedEmployeeResponseDto>> GetPaged(
        [FromQuery] EmployeePaginationQueryDto query// n
    )
    {// thực hien
        var result = await _employeeService.GetPagedAsync(
            query.Keyword,
            query.Department,
            query.IsActive,
            query.PageNumber,
            query.PageSize
        );

        return Ok(result);// 200 +
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);// TK theo ID

        if (employee is null)
        {
            return NotFound(new
            {
                message = "Không tìm thấy nhân viên."// 404
            });
        }

        return Ok(employee);//200 +
    }

    [HttpPost]
    public async Task<ActionResult> Create(
        [FromBody] CreateEmployeeDto request// n
    )
    {
        try
        {
            var employee = //ktr
                await _employeeService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = employee.Id },
                employee
            );// 200+
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new// 409 
            {
                message = exception.Message
            });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(
        int id,
        [FromBody] UpdateEmployeeDto request//n
    )
    {
        try
        {
            var employee =// ktr
                await _employeeService.UpdateAsync(id, request);

            if (employee is null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhân viên."// 404
                });
            }

            return Ok(employee);//200+
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new//409
            {
                message = exception.Message
            });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Deactivate(int id)
    {
        var success =//ktr T|F
            await _employeeService.DeactivateAsync(id);

        if (!success)
        {
            return NotFound(new
            {
                message = "Không tìm thấy nhân viên."
            });
        }

        return Ok(new
        {
            message = "Đã ngừng hoạt động nhân viên."
        });
    }
}