using Employee.Application.Commands;
using Employee.Application.Queries;
using Employee.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Employee(ISender sender) : ControllerBase
    {
        [HttpGet ]

        public async Task<IActionResult> GetAllEmployee()
        {
            var result = await sender.Send(new GetAllEmployeeQuery());

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute] Guid id)
        {
            var result = await sender.Send(new GetEmployeeByIdQuery(id));
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployeeAsync([FromBody] EmployeeEntity employee)
        {
            var result = await sender.Send(new AddEmployeeCommand(employee));
            return Ok(result);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee([FromRoute] Guid id, EmployeeEntity employee)
        {

            var result = await sender.Send(new UpdateEmployeeCommand(id, employee));
            return Ok(result);
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee([FromRoute] Guid id)
        {

            var result = await sender.Send(new DeleteEmployeeCommand(id));
            return Ok(result);
        }


    }
}
