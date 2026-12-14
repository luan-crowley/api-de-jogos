using Microsoft.AspNetCore.Mvc;

namespace First_API;
[ApiController]
[Route("Jogos")]
public class JogosController : ControllerBase
{

private static List<Jogo> jogos = new List<Jogo>();
    //Metodo Get
    [HttpGet]
    public List<Jogo> Get()
    {
        return jogos;
    }
    //Metodo Status
    [HttpGet("status")]
    public string Status()
    {
        return "API Funcionando";
    }

    //Metodo Get por ID
    [HttpGet("{id:int}")]
    public IActionResult GetPorId(int id)
    {
        foreach (Jogo jogo in jogos)
        {
            if (jogo.Id == id)
            {
                return Ok(jogo);
            }
        }
        return NotFound("Jogo não encontrado.");
    }

    //Metodo Post
    [HttpPost]
    public IActionResult Post([FromBody]Jogo jogo)
    {
        //Validações ID
        if (jogo.Id <= 0)
        {
            return BadRequest("O ID do jogo deve ser maior que zero.");
        }
        //Validações Nome
        if (string.IsNullOrWhiteSpace(jogo.Nome))
        {
            return BadRequest("O nome do jogo e obrigatorio.");
        }
        //Validações Genero
        if (string.IsNullOrWhiteSpace(jogo.Genero))
        {
            return BadRequest("O genero do jogo e obrigatorio.");
        }
        //Validações de ID duplicado
        foreach (Jogo jogoExistente in jogos)
        {
            if (jogoExistente.Id == jogo.Id)
            {
                return Conflict("Ja existe um jogo com esse ID.");
            }
        }
                jogos.Add(jogo);
        return Ok(jogo);
    }
    

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] Jogo jogoAtualizado)
    {

    // Validações de ID
    if (id != jogoAtualizado.Id) // Verifica se o ID da URL é igual ao ID do jogo atualizado
        {
            return BadRequest("O ID da URL deve ser igual ao ID do jogo.");
        }

        // Validações de Nome e Gênero
        if (string.IsNullOrWhiteSpace(jogoAtualizado.Nome))
        {
            return BadRequest("O nome do Jogo e Obrigatorio.");
        }

        // Validações de Gênero
        if (string.IsNullOrWhiteSpace(jogoAtualizado.Genero))
        {
            return BadRequest("O gênero do jogo é obrigatório.");
        }

        // Atualiza o jogo existente
        foreach (Jogo jogoExistente in jogos) // Percorre a lista de jogos
        {
        if (jogoExistente.Id == id)
            {
                jogoExistente.Nome = jogoAtualizado.Nome;
                jogoExistente.Genero = jogoAtualizado.Genero;
                return Ok(jogoExistente);
            }
        }
            return NotFound("Jogo não encontrado.");
    }

    [HttpDelete("{id:int}")]
public IActionResult Delete(int id)
    {
        foreach ( Jogo jogo in jogos)
        {
            if (jogo.Id == id)
            {
                jogos.Remove(jogo);
                return Ok("Jogo removido com sucesso.");
            }
        }
        return NotFound("Jogo não encontrado.");
    }
}