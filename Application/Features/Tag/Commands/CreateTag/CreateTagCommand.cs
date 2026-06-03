using Application.Features.Tag.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Tag.Commands.CreateTag;

public class CreateTagCommand : IRequest<TagResponseDto>
{
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
}
