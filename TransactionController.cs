using AutoMapper;
using Gestor_de_Proyectos.Contracts;
using Gestor_de_Proyectos.Entities.BancoEntities;
using Gestor_de_Proyectos.Entities.RequestFeatures;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Gestor_de_Proyectos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public TransactionController(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        // GET: api/<ProyectsController>

        [HttpGet]
        public async Task<ActionResult> GetLastTransaction(string id, [FromQuery] EmployeeParameters parameters)
        {
            parameters.SearchTerm = id;


            var documentos = await _repository.Transaction.GetAlllast(true,parameters);

            Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(documentos));

            return Ok(JsonConvert.SerializeObject(documentos));

        }
        [HttpGet("GetUserAllTransactions")]
        public async Task<ActionResult> GetUserTransactions(string id, [FromQuery] EmployeeParameters parameters)
        {
            parameters.SearchTerm = id;

            var documentos = await _repository.Transaction.GetAllTransactions(id,true, parameters);

            Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(documentos));

            return Ok(JsonConvert.SerializeObject(documentos));

        }

        [HttpGet("GetAcountAllTransactions")]
        public async Task<ActionResult> GetAccountTransactions(string id, [FromQuery] EmployeeParameters parameters)
        {
            parameters.SearchTerm = id;

            var documentos = await _repository.Transaction.GetAllParametro(id, true);

            Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(documentos));

            return Ok(JsonConvert.SerializeObject(documentos));

        }

        [HttpPost]
        public async Task<ActionResult> CreateTransaction([FromBody] Transaction transaction)
        {
            if (transaction == null)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _repository.Transaction.CreateTransaction(transaction);
            _repository.Account.makeTransaction(transaction.fromAccount, transaction.toAccount, transaction.Amount);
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
