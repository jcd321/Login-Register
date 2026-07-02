using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using LoginRegisterSystem.Application.Common.Interfaces;
using LoginRegisterSystem.Application.Users.Dtos;
using LoginRegisterSystem.Domain.Common;
using LoginRegisterSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace LoginRegisterSystem.Application.Users.Queries.GetUsersPaged
{
    public record GetUsersPagedQuery : IRequest<PagedResult<UserDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchTerm { get; init; }
        public string? RoleFilter { get; init; }
        public string? SortBy { get; init; } = "CreatedOn";
        public string? SortOrder { get; init; } = "desc"; // "asc" o "desc"
    }

    public class GetUsersPagedQueryHandler : IRequestHandler<GetUsersPagedQuery, PagedResult<UserDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetUsersPagedQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResult<UserDto>> Handle(GetUsersPagedQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Users.AsNoTracking();

            // 1. Filtrado por Búsqueda (Username, Email, FullName)
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(u => u.Username.ToLower().Contains(search) 
                                      || u.Email.ToLower().Contains(search) 
                                      || u.FullName.ToLower().Contains(search));
            }

            // 2. Filtrado por Rol
            if (!string.IsNullOrWhiteSpace(request.RoleFilter))
            {
                query = query.Where(u => u.Role == request.RoleFilter);
            }

            // 3. Ordenamiento Dinámico
            query = ApplySorting(query, request.SortBy, request.SortOrder);

            // 4. Conteo Total
            var totalCount = await query.CountAsync(cancellationToken);

            // 5. Paginación y Obtención de Datos
            var pageIndex = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 10;

            var items = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            // Mapeo a DTO
            var dtos = _mapper.Map<List<UserDto>>(items);

            return new PagedResult<UserDto>(dtos, totalCount, pageIndex, pageSize);
        }

        private IQueryable<User> ApplySorting(IQueryable<User> query, string? sortBy, string? sortOrder)
        {
            var isDescending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

            return sortBy?.ToLower() switch
            {
                "username" => isDescending ? query.OrderByDescending(u => u.Username) : query.OrderBy(u => u.Username),
                "email" => isDescending ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
                "fullname" => isDescending ? query.OrderByDescending(u => u.FullName) : query.OrderBy(u => u.FullName),
                "role" => isDescending ? query.OrderByDescending(u => u.Role) : query.OrderBy(u => u.Role),
                "createdon" => isDescending ? query.OrderByDescending(u => u.CreatedOn) : query.OrderBy(u => u.CreatedOn),
                _ => isDescending ? query.OrderByDescending(u => u.CreatedOn) : query.OrderBy(u => u.CreatedOn)
            };
        }
    }
}
