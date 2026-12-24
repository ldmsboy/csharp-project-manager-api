using Microsoft.AspNetCore.Mvc;

using System.Data;
using System.IO;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Gestor_de_Proyectos.Contracts;
using Gestor_de_Proyectos.Entities.Dashboard;
using Gestor_de_Proyectos.Entities.Models;

using Gestor_de_Proyectos.Entities.Profiles;
using Gestor_de_Proyectos.Entities.RequestFeatures;
using AutoMapper;
using Newtonsoft.Json;
using System.Drawing;
using Gestor_de_Proyectos.Entities.BancoEntities;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Gestor_de_Proyectos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {

        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public AccountsController(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        // GET: api/<ProyectsController>

        [HttpGet]
        public async Task<ActionResult> GetAllAccounts(string id, [FromQuery] EmployeeParameters parameters)
        {

            var documentos = await _repository.Account.GetAllAccounts(id, true, parameters);

            Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(documentos));

            return Ok(JsonConvert.SerializeObject(documentos));

        }
 
        [HttpPost]
        public async Task<ActionResult> CreateAccount([FromBody] Account account)
        {
            if (account == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _repository.Account.CreateAccount(account);
            _repository.Save();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var documento = await _repository.Account.GetAccount(id, true);
            if (documento == null)
            {
                return NotFound();
            }

            _repository.Account.DeleteAccount(documento);
            await _repository.SaveAsync();

            return Ok();
        }





    }
}
