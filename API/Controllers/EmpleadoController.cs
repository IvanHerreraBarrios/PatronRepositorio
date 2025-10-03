using System.Net;
using AutoMapper;
using Core.Dto;
using Core.Entidades;
using Core.Pagination;
using Infraestructura.Data;
using Infraestructura.Data.Repositorio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace empleadosBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmpleadoController : ControllerBase
{
    private ResponsePaginatorDto _responsePaginatorDto;
    private readonly IUnidadTrabajo _unidadTrabajo;
    private readonly ILogger<EmpleadoController> _logger;
    private readonly IMapper _mapper;

    private ResponseDto _response;

    public EmpleadoController(IUnidadTrabajo _unidadTrabajo,  
        ILogger<EmpleadoController> logger, IMapper mapper)  
    {
        
        this._unidadTrabajo = _unidadTrabajo;
        _logger = logger;
        _mapper = mapper;
        _response = new ResponseDto();
        _responsePaginatorDto = new ResponsePaginatorDto();
    }
    
    //Cuando uso async le sigue Task
    [HttpGet]
    public async Task<ActionResult<ResponseDto>> GetEmpleados()
    {
        _logger.LogInformation("Get empleados");
        var lista = await _unidadTrabajo.Empleado.obtenerTodos(incluirPropiedades:"Compania");

        _response.Resultado = _mapper.Map<IEnumerable<Empleado>, IEnumerable<EmpleadoReadDto>>(lista);
        //_response.Resultado = lista;
        _response.Message = "Empleado listo";
        _response.StatusCode = HttpStatusCode.OK;
        return Ok(_response);
    }
    
    //Cuando uso async le sigue Task
    [HttpGet("paginado")]
    public async Task<ActionResult<ResponsePaginatorDto>> GetEmpleadosPorPaginacion([FromQuery] Parameters parameters)
    {
        _logger.LogInformation("Get empleados");
        var lista = await _unidadTrabajo.Empleado.obtenerTodosPaginado(parameters, incluirPropiedades:"Compania", orderBy: e=> e.OrderBy(e => e.Apellidos).ThenBy(e => e.Nombre));

        _responsePaginatorDto.Resultado = _mapper.Map<IEnumerable<Empleado>, IEnumerable<EmpleadoReadDto>>(lista);
        //_response.Resultado = lista;
        
        _responsePaginatorDto.PageSize = lista.MetaData.PageSize;
        _responsePaginatorDto.TotalPaginas = lista.MetaData.TotalPages;
        _responsePaginatorDto.TotalRegistros = lista.MetaData.TotalCount;
        
        
        _responsePaginatorDto.Message = "Empleado listo";
        _responsePaginatorDto.StatusCode = HttpStatusCode.OK;
        return Ok(_responsePaginatorDto);
    }

    
    [HttpGet("{id}", Name = "GetEmpleado")]
    //Este endpoiunt quiero que solamente acepte ciertos codigo de estado
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ResponseDto>> GetEmpleado(int id)
    {
        if (id == 0)
        {
            _logger.LogError("Enviar id"); 
            _response.Message = "Deebe enviar Id";
            _response.IsExistoso = false;   
            _response.StatusCode = HttpStatusCode.BadRequest;
            return BadRequest(_response);
        }
        var empleado = await _unidadTrabajo.Empleado.obtenerPrimero(e => e.Id == id, incluirPropiedades: "Compania");

        if (empleado == null)
        {
            _logger.LogError("Empleado no existe");
            _response.Message = "Empleado no encontrada";
            _response.IsExistoso = false;
            _response.StatusCode = HttpStatusCode.NotFound;
            return NotFound(_response);
        }
        _response.Resultado = _mapper.Map<Empleado, EmpleadoReadDto>(empleado);
        _response.Message = "Empleado";
        
        return Ok(_response);
    }

    
    [HttpGet("PorCompania/{companiaId}")]
    public async Task<ActionResult<ResponseDto>> GetEmpleadosPorCompania(int companiaId)
    {
        _logger.LogInformation("Lista de empleados");
        var lista = await _unidadTrabajo.Empleado.obtenerTodos(e => e.CompaniaId == companiaId, incluirPropiedades: "Compania");
        
        _response.Resultado = _mapper.Map<IEnumerable<Empleado>, IEnumerable<EmpleadoReadDto>>(lista);  
        _response.IsExistoso = true;
        _response.StatusCode = HttpStatusCode.OK;
        _response.Message = "Empleados lista";
        return Ok(_response);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ResponseDto>> PostEmpleado([FromBody] EmpleadoUpsertDto empleadoDto)
    {
        if (empleadoDto == null)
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
        
        var empleadoExiste = await _unidadTrabajo.Empleado.obtenerPrimero(e => e.Nombre.ToLower() == empleadoDto.Nombre.ToLower() && e.Apellidos == empleadoDto.Apellidos);

        if (empleadoExiste != null)
        {
            ModelState.AddModelError("NombreDuplicado", "Nombre empleado ya existe");
            return BadRequest(ModelState);  
        }
        
        Empleado empleado = _mapper.Map<Empleado>(empleadoDto);
        await _unidadTrabajo.Empleado.Agregar(empleado);
        await _unidadTrabajo.Guardar();
        _response.Message = "Empleado agregado";
        _response.StatusCode = HttpStatusCode.Created;
        _response.IsExistoso = true;
        return CreatedAtRoute("GetCompania", new {id = empleado.Id}, _response); //sTATUS 201
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> PutEmpleado(int id, [FromBody] EmpleadoUpsertDto empleadoDto)
    {
        
        
        if (id != empleadoDto.Id)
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
        
        var empleadoExiste = await _unidadTrabajo.Empleado.obtenerPrimero(
            e => e.Apellidos.ToLower() == empleadoDto.Apellidos.ToLower()
                 && e.Nombre.ToLower() == empleadoDto.Nombre.ToLower()
            && e.Id != empleadoDto.Id);

        if (empleadoExiste != null)
        {
            ModelState.AddModelError("Nombre duplicado", "Nombre empleado ya existe");
        }
        
        Empleado empleado = _mapper.Map<Empleado>(empleadoDto); 
        _unidadTrabajo.Empleado.Actualizar(empleado);
        await _unidadTrabajo.Guardar(); 
        
        _response.Message = "Empleado actualizado";
        _response.StatusCode = HttpStatusCode.NoContent;
        
        return Ok(_response);
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteEmpleado(int id)
    {
        var empleado = await _unidadTrabajo.Empleado.obtenerPrimero(e => e.Id == id);

        if (empleado == null)
        {
            _response.Message = "Empleado no existe";
            _response.StatusCode = HttpStatusCode.NotFound;
            _response.IsExistoso = false;
            return NotFound(_response);
        }
        _unidadTrabajo.Empleado.Eliminar(empleado);
        await _unidadTrabajo.Guardar();

        _response.Message = "Empleado eliminado";
        _response.StatusCode = HttpStatusCode.NoContent;
        
        return Ok(_response);
    }
}