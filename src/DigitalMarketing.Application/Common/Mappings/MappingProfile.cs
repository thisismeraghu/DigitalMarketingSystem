using AutoMapper;
using DigitalMarketing.Application.Common.DTOs;
using DigitalMarketing.Domain.Aggregates.Ad;
using DigitalMarketing.Domain.Aggregates.Client;
using DigitalMarketing.Domain.Aggregates.Lead;
using DigitalMarketing.Domain.Aggregates.Platform;

namespace DigitalMarketing.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Client, ClientDto>()
            .ForCtorParam("Id", opt => opt.MapFrom(src => (Guid)src.Id))
            .ForCtorParam("Permissions", opt => opt.MapFrom(src => src.Permissions));

        CreateMap<ClientPermission, ClientPermissionDto>();

        CreateMap<Ad, AdDto>()
            .ForCtorParam("Id", opt => opt.MapFrom(src => (Guid)src.Id))
            .ForCtorParam("ClientId", opt => opt.MapFrom(src => (Guid)src.ClientId))
            .ForCtorParam("CreativeType", opt => opt.MapFrom(src => src.CreativeType.ToString()))
            .ForCtorParam("TargetPlatforms", opt => opt.MapFrom(src => src.TargetPlatforms.Select(p => p.ToString()).ToList()))
            .ForCtorParam("Status", opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<Lead, LeadDto>()
            .ForCtorParam("Id", opt => opt.MapFrom(src => (Guid)src.Id))
            .ForCtorParam("AdId", opt => opt.MapFrom(src => (Guid)src.AdId))
            .ForCtorParam("Platform", opt => opt.MapFrom(src => src.Platform.ToString()));

        CreateMap<Platform, PlatformDto>()
            .ForCtorParam("Id", opt => opt.MapFrom(src => (Guid)src.Id))
            .ForCtorParam("Type", opt => opt.MapFrom(src => src.Type.ToString()));
    }
}
