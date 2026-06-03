using Application.Features.Profile.Dtos;
using MediatR;

namespace Application.Features.Profile.Queries.GetOwnerProfile;

public class GetOwnerProfileQuery : IRequest<OwnerProfileDto>
{
    public Guid CurrentUserId { get; set; }
}