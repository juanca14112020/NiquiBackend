namespace NiquiBackend.Application.DTOs.Customer;

public class CustomerQueryFilter
{
  public int Page { get; set; } = 1;
  public int PageSize { get; set; } = 20;
  public string? Search { get; set; } // Busqueda por nombre y apellido
  public string? PhoneNumber { get; set; } // Busqueda por numero de telefono
  public string? Convenio { get; set; }
  public bool? IsCalled { get; set; }
  public bool? IsApproved { get; set; }
  public bool? HasCalledBack { get; set; } // Clientes que devolvieron la llamada

  // Solo para exportar a Excel: grupos a incluir (se combinan con OR).
  // Valores: aceptaron, llamados_no_aceptaron, llamados, no_llamados, devolvieron
  public List<string>? Segments { get; set; }
}