using AutoMapper;
using Domain.DTO.Address;
using Domain.DTO;
using Domain.Entities;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.DTO.Buyer;
using Domain.DTO.ClassificationCode;
using Domain.DTO.Country;
using Domain.DTO.Currency;
using Domain.DTO.EInvoiceTypeDto;
using Domain.DTO.MSICCategory;
using Domain.DTO.Company;
using Domain.DTO.MSCICode;
using Domain.DTO.OrganizationDto;
using Domain.DTO.Permission;
using Domain.DTO.Menu;
using Domain.DTO.PaymentMode;
using Domain.DTO.Role;
using Domain.DTO.State;
using Domain.DTO.TaxType;
using Domain.DTO.UnitMeasurement;
using Domain.DTO.ApplicationUser;

namespace Domain.MapperProfile
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Address, AddressDto>();
            CreateMap<Buyer, BuyerDto>();
            CreateMap<Country,CountryDto>();
            CreateMap<CurrencyCode,CurrencyCodeDto>();
            CreateMap<EInvoiceType, EinvoiceTypeDto>();
            CreateMap<MSICCategory, MSICCategoryDto>();
            CreateMap<Company, CompanyDto>();
            CreateMap<MSICCode, MSCICodeDto>();
            CreateMap<ClassificationCode,ClassificationCodeDto>();
            CreateMap<Organization,OrganizatonDto>();
            CreateMap<Permission, PermissionDto>();
            CreateMap<Menu, MenuDto>();
            CreateMap<MenuRole, MenuRoleDto>();
            CreateMap<SubMenu, SubMenuDto>();
            CreateMap<PaymentMode,PaymentModeDto>();
            CreateMap<ApplicationRole, ApplicationRoleDto>();
            CreateMap<State, StateDto>();
            CreateMap<TaxType, TaxTypeDto>();
            CreateMap<UnitMeasurement, UnitMeasurementDto>();
            CreateMap<ApplicationUser,ApplicationUserDto>();
            CreateMap(typeof(PagedResult<>), typeof(PagedResult<>))
              .ConvertUsing(typeof(PagedResultConverter<,>));

        }
    }
    public class PagedResultConverter<TSource, TDestination> : ITypeConverter<PagedResult<TSource>, PagedResult<TDestination>>
    {
        public PagedResult<TDestination> Convert(PagedResult<TSource> source, PagedResult<TDestination> destination, ResolutionContext context)
        {
            var items = context.Mapper.Map<List<TDestination>>(source.Data);
            return new PagedResult<TDestination>(items, source.PageNumber, source.PageSize, source.TotalPages);
        }
    }
}
