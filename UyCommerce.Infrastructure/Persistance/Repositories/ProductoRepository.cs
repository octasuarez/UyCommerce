using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using UyCommerce.Application.Common.Enums;
using UyCommerce.Application.Contracts.Persistance;
using UyCommerce.Application.DTOs.Productos;
using UyCommerce.Domain.Entities;

namespace UyCommerce.Infrastructure.Persistance.Repositories
{
    public class ProductoRepository : GenericRepository<Producto>, IProductoRepository
    {
        public ProductoRepository(ShopContext context) : base(context) { }

        public async Task<List<Producto>> GetFeaturedProductsAsync()
        {
            return await _context.Productos
            .Include(p => p.Reviews)
            .Include(p => p.Skus)!.ThenInclude(s => s.Imagenes)
            .Where(p => p.Featured == true)
            .ToListAsync();
        }

        public async Task<Producto?> GetProductoByNombreAsync(string nombre)
        {
            return await _context.Productos
                .FirstOrDefaultAsync(p => p.Nombre.ToLower().Equals(nombre.ToLower()));
        }

        public async Task<Producto?> GetProductoCompleteByIdAsync(int id)
        {
            return await GetQueryProductosComplete()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Producto?> GetProductoCompleteByIdNoTrackingAsync(int id)
        {
            return await GetQueryProductosComplete()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Sku>> GetProductosByQueryAsync(string query, ProductsOrderBy orderBy, int pag, int qty)
        {
            var items = GetQueryProductosComplete()
                .AsNoTracking()
                .Where(p => p.Nombre.ToLower().StartsWith(query.ToLower()))
                .SelectMany(p => p.Skus)
                .Include(s => s.Producto).ThenInclude(p => p.Reviews);

            switch (orderBy)
            {
                case (ProductsOrderBy.PriceDesc):
                    items.OrderByDescending(s => s.Precio);
                    break;
                case (ProductsOrderBy.PriceAsc):
                    items.OrderBy(s => s.Precio);
                    break;
                case (ProductsOrderBy.RatingDesc):
                    items.OrderByDescending(s => s.Producto!.GetPuntuacionPromedio());
                    break;
                default:
                    break;
            }
            return await items.Skip(pag * qty).Take(qty).ToListAsync();
        }

        public async Task<List<Producto>> GetProductosByQueryNameAsync(string query)
        {
            query = query.ToLower();
            return await _context.Productos
                .AsNoTracking()
                .Include(p => p.Imagenes)
                .Where(p => p.Nombre != null && p.Nombre.ToLower().Contains(query))
                .ToListAsync();
        }

        public async Task<List<Producto>> GetProductosCompleteAsync()
        {
            return await GetQueryProductosComplete()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task UpdateStock(List<ProductoOrden> productos)
        {
            var skusIds = productos.Select(p => p.SkuId);
            var skus = await _context.Skus.Include(s => s.Producto)
                .Where(s => skusIds.Any(skuId => skuId == s.Id)).ToListAsync();

            foreach (var s in skus)
            {
                s.Stock -= productos.First(p => p.SkuId == s.Id).Cantidad;
                s.Producto!.VecesComprado += 1;
            }
            _context.UpdateRange(skus);
        }

        private IQueryable<Producto> GetQueryProductosComplete()
        {
            return _context.Productos
                .Include(p => p.Imagenes)
                .Include(p => p.Categoria)
                .Include(p => p.Marca)
                .Include(p => p.Preguntas)
                .Include(p => p.Reviews)
                .Include(p => p.Atributos).ThenInclude(a => a.Valores)
                .Include(p => p.Skus)!.ThenInclude(s => s.Imagenes)
                .Include(p => p.Skus)!.ThenInclude(s => s.AtributosValores)!.ThenInclude(a => a.Atributo)
                .AsQueryable();
        }
    }
}
