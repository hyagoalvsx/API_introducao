using API_introducao.Context;
using API_introducao.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_introducao.Controllers
{

    [ApiController]
    [Route("[Controller]")]
    public class PlanoController:ControllerBase
    {
        private readonly AppDbContext _contexto;
        public PlanoController(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_contexto.Planos.ToList());
        }
        [HttpPost]
        public IActionResult Post(Plano plano)
        {
            _contexto.Planos.Add(plano);
            _contexto.SaveChanges();
            return Ok("Plano cadastrado com sucesso");
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            Plano planoDelete = _contexto.Planos.FirstOrDefault(x => x.Id_plano == id);
            _contexto.Remove(planoDelete);
            _contexto.SaveChanges();
            return Ok("Deletado com sucesso");
        }
        [HttpPut]
        public IActionResult Put(int ? id, Plano plano)
        {
            if (id is null || id <= 0)
                return NotFound("ID não encontrado");
            _contexto.Update(plano);
            _contexto.SaveChanges();
            return Ok("Atualizado com sucesso");
        }
    }
}
