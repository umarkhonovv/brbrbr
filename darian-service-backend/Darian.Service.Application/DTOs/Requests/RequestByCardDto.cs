namespace Darian.Service.Application.DTOs.Requests;

public class RequestByCardDto 
{
    public string? Status { get; set; }
    
    public List<RequestGetDto> Requests { get; set; } = [];
}