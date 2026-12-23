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
using System;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Gestor_de_Proyectos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {

        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public ClientsController(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        // GET: api/<ProyectsController>

        [HttpGet]
        public async Task<ActionResult> GetAllClients([FromQuery] EmployeeParameters parameters)
        {

            var documentos = await _repository.Clients.GetAllClients(true,parameters);

            Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(documentos));

            return Ok(JsonConvert.SerializeObject(documentos));

        }
 
        [HttpPost]
        public async Task<ActionResult> CreateClients([FromBody] Client Clients)
        {
            if (Clients == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _repository.Clients.CreateClient(Clients);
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

            var documento = await _repository.Clients.GetAccount(id, true);
            if (documento == null)
            {
                return NotFound();
            }

            _repository.Clients.DeleteClient(documento);
            await _repository.SaveAsync();

            return Ok();
        }





    }
}
