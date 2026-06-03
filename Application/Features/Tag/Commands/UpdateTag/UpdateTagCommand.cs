using Application.Features.Tag.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Tag.Commands.UpdateTag;

public class UpdateTagCommand : IRequest<TagResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
}
