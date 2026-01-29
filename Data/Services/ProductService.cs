using Dapper;
using Data.DTOs;
using Data.Interfaces;
using Data.Models;
using Npgsql;
using Data.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Data.Services
{
    public class ProductService : IProductService
    {
        #region Connection
        private PostgreSQLConfiguration _postgreSQLConfiguration;

        public ProductService(PostgreSQLConfiguration postgreSQLConfiguration) => _postgreSQLConfiguration = postgreSQLConfiguration;

        protected NpgsqlConnection DbConnection() => new NpgsqlConnection(_postgreSQLConfiguration.ConnectionString);
        #endregion
        #region CreateProduct
        async public Task<ProductModel> CreateProduct(CreateProductDTO dto)
        {
            string sqlQuery = "select * from fun_agregar_producto(" +
                "p_nombre := @Nombre," +
                "p_precio := @Precio," +
                "p_categoria := @Categoria);";

            var response = (await ProductQueryAsync<ProductModel>(sqlQuery, dto)).FirstOrDefault();
            return response!;
        }
        #endregion
        #region DeleteProduct
        async public Task<ProductModel> DeleteProduct(DropProductDTO dto)
        {
            string sqlQuery = "select * from fun_eliminar_producto(" +
                "p_id := @Id);";
            var response = (await ProductQueryAsync<ProductModel>(sqlQuery,dto)).FirstOrDefault();
            return response!;
        }
        #endregion
        #region FindAll
        async public Task<IEnumerable<ProductModel>> FindAll()
        {
            string sqlQuery = "select * from fun_obtener_productos();";

            var response = await ProductQueryAsync<ProductModel>(sqlQuery);
            return response!;
        }
        #endregion
        #region FindOneById
        async public Task<ProductModel> FindOneById(FindProductByIdDTO dto)
        {
            string sqlQuery = "select * from fun_obtener_producto_por_id(" +
                "p_id := @Id);";

            var response = (await ProductQueryAsync<ProductModel>(sqlQuery,dto)).FirstOrDefault();
            return response!;
        }
        #endregion
        #region UpdateProduct
        async public Task<ProductModel> UpdateProduct(int id, UpdateProductDTO dto)
        {
            string sqlQuery = "select * from fun_editar_producto(" +
                "p_id := @Id," +
                "p_nombre := @Nombre," +
                "p_precio := @Precio," +
                "p_categoria := @Categoria);";

            UpdateProductWithIdDTO dtoId = new UpdateProductWithIdDTO()
            {
                Id = id,
                Nombre = dto.Nombre,
                Precio = dto.Precio,
                Categoria = dto.Categoria
            };

            var response = (await ProductQueryAsync<ProductModel>(sqlQuery,dtoId)).FirstOrDefault();
            return response!;
        }
        #endregion
        #region ProductQueryAsync
        public async Task<IEnumerable<T>> ProductQueryAsync<T>(string SqlQuery, object? parametros = null)
        {
            IEnumerable<T> items = [];

            using NpgsqlConnection database = DbConnection();

            try
            {
                await database.OpenAsync();

                var result = await database.QueryAsync<T>(
                    SqlQuery,
                    param: parametros
                    );
                items = result.Distinct();
                await database.CloseAsync();
            }
            catch (PostgresException ex)
            {
                if (ex.SqlState == DB_ERRORS.UNAUTHORIZED)
                    throw new HttpResponseException(StatusCodes.Status401Unauthorized, ex.MessageText);

                if (ex.SqlState == DB_ERRORS.CONFLICT)
                    throw new HttpResponseException(StatusCodes.Status409Conflict, ex.MessageText);

                if (ex.SqlState == DB_ERRORS.BAD_REQUEST)
                    throw new HttpResponseException(StatusCodes.Status400BadRequest, ex.MessageText);

                throw new HttpResponseException(StatusCodes.Status500InternalServerError, ex.MessageText);
            }
            catch (Exception ex)
            {
                throw new HttpResponseException(StatusCodes.Status500InternalServerError, ex.Message);
            }
            return items;
        }
        #endregion
    }
}
