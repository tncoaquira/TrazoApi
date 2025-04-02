using AutoMapper;
using TrazoApi.Application.Dtos.Connection;
using TrazoApi.Application.Dtos.Field;
using TrazoApi.Application.Dtos.Container;
using TrazoApi.Application.Dtos.Node;
using TrazoApi.Application.Dtos.Workflow;
using TrazoApi.Application.Models;

namespace TrazoApi.Application.Settings
{
  public class AppAutoMapperProfiles : Profile
  {
    public AppAutoMapperProfiles()
    {
      CreateMap<WorkflowToCreateDto, Workflow>();
      CreateMap<WorkflowToUpdateDto, Workflow>()
      .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

      CreateMap<ContainerToCreateDto, Container>();
      CreateMap<ContainerToUpdateDto, Container>()
      .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

      CreateMap<NodeToCreateDto, Node>();
      CreateMap<NodeToUpdateDto, Node>()
      .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

      CreateMap<ConnectionToCreateDto, Connection>();
      CreateMap<ConnectionToUpdateDto, Connection>()
      .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

      CreateMap<FieldToCreateDto, Field>();
      CreateMap<FieldToUpdateDto, Field>()
      .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

    }
  }
}