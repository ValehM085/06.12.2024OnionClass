using Microsoft.AspNetCore.Mvc;
using Service.Helpers.DTOs.Region;
using Service.Services.Interfaces;

namespace Onion_Api.Controllers.Admin
{
    public class RegionController : BaseController
    {
        private readonly IRegionService _service;

        public RegionController(IRegionService service)
        {
            _service = service;
        }
        [ProducesResponseType(typeof(RegionDto),StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        [ProducesResponseType(typeof(RegionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(RegionDto), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById ([FromRoute] int id)
        {
            return Ok(await _service.GetByIdAsync(id));
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [HttpPost]
        public async Task<IActionResult> Create(RegionCreateDto request)
        {
            await _service.CreateAsync(request);
            return CreatedAtAction(nameof(Create),"Successfully Created");
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id, [FromBody] RegionEditDto request)
        {
            await _service.EditAsync(id, request);
            return Ok();
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }
    }
}
