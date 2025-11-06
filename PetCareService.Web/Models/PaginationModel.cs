namespace PetCareService.Web.Models;

public class PaginationModel
{
 public int Page { get; set; }
 public int TotalPages { get; set; }
 public int PageSize { get; set; }
 public int TotalCount { get; set; }
 public Dictionary<string, string?> RouteValues { get; set; } = new();
}
