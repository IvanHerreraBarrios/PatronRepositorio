using System.Net;
using AutoMapper;
using Core.Dto;
using Core.Entidades;
using Infraestructura.Data;
using Infraestructura.Data.Repositorio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace empleadosBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompaniaController : ControllerBase
{
    private readonly ResponsePaginatorDto _responsePaginatorDto;
    private readonly IUnidadTrabajo _unidadTrabajo;
    private readonly ILogger<CompaniaController> _logger;
    private readonly IMapper _mapper;

    private ResponseDto _response;

    public CompaniaController(IUnidadTrabajo unidadTrabajo,
        ILogger<CompaniaController> logger, IMapper mapper)  
    {
        _unidadTrabajo = unidadTrabajo;
        _logger = logger;
        _mapper = mapper;
        _response = new ResponseDto();
        _responsePaginatorDto = new ResponsePaginatorDto();
    }
    
    //Cuando uso async le sigue Task
    [HttpGet]
    public async Task<ActionResult<ResponseDto>> GetCompanias()
    {
        _logger.LogInformation("Get Companias");
        var lista =  await _unidadTrabajo.Compania.obtenerTodos();
        _response.Resultado = lista;
        _response.Message = "Compania lista";
        _response.StatusCode = HttpStatusCode.OK;
        return Ok(_response);
    }

    
    [HttpGet("{id}", Name = "GetCompania")]
    //Este endpoiunt quiero que solamente acepte ciertos codigo de estado
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ResponseDto>> GetCompania(int id)
    {
        if (id == 0)
        {
            _logger.LogError("Enviar id"); 
            _response.Message = "Deebe enviar Id";
            _response.IsExistoso = false;  
            _response.StatusCode = HttpStatusCode.BadRequest;
            return BadRequest(_response);
        }

        var compania = await _unidadTrabajo.Compania.obtenerPrimero(c=> c.Id == id);

        if (compania == null)
        {
            _logger.LogError("Compania no existe");
            _response.Message = "Compania no encontrada";
            _response.IsExistoso = false;
            _response.StatusCode = HttpStatusCode.NotFound;
            return NotFound(_response);
        }
        _response.Resultado = compania;
        _response.Message = "Compania";
        _response.StatusCode = HttpStatusCode.OK;
        
        return Ok(_response);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ResponseDto>> PostCompania([FromBody] CompaniaDto companiaDto)
    {
        if (companiaDto == null)
        {
            _response.Message = "Informacion Incorrecta";
            _response.IsExistoso = false;
            _response.StatusCode = HttpStatusCode.BadRequest;
            return BadRequest(_response);
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);  
        }
        
        var companiaExtiste = await _unidadTrabajo.Compania.obtenerPrimero(c => c.NombreCompania.ToLower() == companiaDto.NombreCompania.ToLower());

        if (companiaExtiste != null)
        {
            ModelState.AddModelError("NombreDuplicado", "Nombre compania ya existe");
            return BadRequest(ModelState);  
        }
        
        Compania compania = _mapper.Map<Compania>(companiaDto);
        await _unidadTrabajo.Compania.Agregar(compania);
        await _unidadTrabajo.Guardar();  
        _response.IsExistoso = true;
        _response.StatusCode = HttpStatusCode.Created;
        _response.Message = "Compania Creada";
        return CreatedAtRoute("GetCompania", new {id = compania.Id}, _response); //sTATUS 201
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> PutCompania(int id, [FromBody] CompaniaDto companiaDto)
    {
        
        
        if (id != companiaDto.Id)
        {
            _response.IsExistoso = false;
            _response.StatusCode = HttpStatusCode.BadRequest;
            _response.Message = "Compania no encontrada";
            return BadRequest(_response);
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        var companiaExtiste = await _unidadTrabajo.Compania.obtenerPrimero(
            c => c.NombreCompania.ToLower() == companiaDto.NombreCompania.ToLower()
            && c.Id != companiaDto.Id);

        if (companiaExtiste != null)
        {
            ModelState.AddModelError("Nombre duplicado", "Nombre compania ya existe");
        }
        
        Compania compania = _mapper.Map<Compania>(companiaDto); 
        _unidadTrabajo.Compania.Actualizar(compania);
        await _unidadTrabajo.Guardar();
        _response.IsExistoso = true;
        _response.StatusCode = HttpStatusCode.NoContent;
        _response.Message = "Compania Actualizada";
        return Ok(_response);
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteCompania(int id)
    {
        var compania = await _unidadTrabajo.Compania.obtenerPrimero(c => c.Id == id);

        if (compania == null)
        {
            _response.IsExistoso = false;
            _response.StatusCode = HttpStatusCode.NotFound;
            _response.Message = "Compania no encontrada";
            return NotFound(_response);
        }
        _unidadTrabajo.Compania.Eliminar(compania);
        await _unidadTrabajo.Guardar();
        _response.IsExistoso = true;
        _response.StatusCode = HttpStatusCode.NoContent;
        _response.Message = "Compania Eliminada";
        return Ok(_response);
    }
}