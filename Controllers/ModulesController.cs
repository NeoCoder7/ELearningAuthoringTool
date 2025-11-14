using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ELearningAuthoringTool.Data;
using ELearningAuthoringTool.Models;

namespace ELearningAuthoringTool.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModulesController : ControllerBase
    {
        private readonly DataContext _context;

        public ModulesController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Module>>> GetAll()
        {
            return await _context.Modules.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Module>> Get(int id)
        {
            var module = await _context.Modules.FindAsync(id);
            if (module == null) return NotFound();
            return module;
        }

        [HttpPost]
        public async Task<ActionResult> Create(Module module)
        {
            module.CreatedAt = DateTime.UtcNow;
            _context.Modules.Add(module);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = module.Id }, module);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Module updated)
        {
            var module = await _context.Modules.FindAsync(id);
            if (module == null) return NotFound();

            module.Title = updated.Title;
            module.Content = updated.Content;
            module.Author = updated.Author;
            module.Published = updated.Published;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var module = await _context.Modules.FindAsync(id);
            if (module == null) return NotFound();

            _context.Modules.Remove(module);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
