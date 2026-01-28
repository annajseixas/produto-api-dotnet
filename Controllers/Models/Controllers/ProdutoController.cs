using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MinhaPrimeiraAPI.Models;

namespace MinhaPrimeiraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        // estoque em memória
        static List<Produto> produtos = new List<Produto>();
        static int proximoId = 1;

        // get api/produto
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(produtos);
        }

        // get api/produto/id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
           var produto = produtos.FirstOrDefault(p => p.id == id);

           if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            return Ok(produto);
        }
            // post api/produtos
     [HttpPost] 
     public IActionResult Post([FromBody] Produto produto)
    
            {
                if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            if (produtos.Any(p => p.Nome == produto.Nome))
                return BadRequest("Produto já cadastrado");

            produto.id = proximoId++;
            produtos.Add(produto);
            return Created($"api/produto/{produto.id}", produto); 
            }

            [HttpPost("venda")]
            public IActionResult Vender([FromBody] VendaRequest venda)
        {
            var produto = produtos.FirstOrDefault(p => p.id == venda.ProdutoId);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }
            
            if (produto.QuantidadedeEstoque < venda.Quantidade)
            {
                return BadRequest("Estoque insuficiente.");
            }

            produto.QuantidadedeEstoque -= venda.Quantidade;

            return Ok(produto);
        }
    }   
}