using Microsoft.EntityFrameworkCore;
using PeopleManager.Dto.Extensions;
using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;
using PeopleManager.Model;
using PeopleManager.Repository;
using PeopleManager.Services.Extensions;
using Vives.Services.Model;
using Vives.Services.Model.Extensions;

namespace PeopleManager.Services
{
    public class FunctionService(PeopleManagerDbContext dbContext)
    {
        //Find (lijst)
        public async Task<IList<FunctionResult>> Find()
        {
            var functions = await dbContext.Functions
                .AsNoTracking()
                .ProjectToResults()
                .ToListAsync();

            return functions;
        }

        //Get (één)
        public async Task<FunctionResult?> Get(int id)
        {
            var function = await dbContext.Functions
                .AsNoTracking()
                .ProjectToResults()
                .FirstOrDefaultAsync(f => f.Id == id);

            return function;
        }

        //Create
        public async Task<ServiceResult<FunctionResult>> Create(FunctionRequest request)
        {
            var serviceResult = request.Validate();

            if (!serviceResult.IsSuccess)
            {
                return serviceResult;
            }

            var function = new Function
            {
                Name = request.Name
            };

            dbContext.Functions.Add(function);
            await dbContext.SaveChangesAsync();

            var functionResult = await Get(function.Id);

            return new ServiceResult<FunctionResult>
            {
                Data = functionResult
            };
        }

        //Update
        public async Task<ServiceResult<FunctionResult>> Update(int id, FunctionRequest request)
        {
            var serviceResult = request.Validate();

            if (!serviceResult.IsSuccess)
            {
                return serviceResult;
            }

            var existingFunction = await dbContext.Functions.FirstOrDefaultAsync(f => f.Id == id);
            if (existingFunction == null)
            {
                serviceResult.NotFound(nameof(Function));
                return serviceResult;
            }

            existingFunction.Name = request.Name;

            await dbContext.SaveChangesAsync();

            var functionResult = await Get(existingFunction.Id);

            return new ServiceResult<FunctionResult>
            {
                Data = functionResult
            };
        }

        //Delete
        public async Task<ServiceResult> Delete(int id)
        {
            var functions = await dbContext.Functions.FirstOrDefaultAsync(f => f.Id == id);

            if (functions == null)
            {
                return new ServiceResult().NotFound(nameof(Function));
            }

            dbContext.Functions.Remove(functions);
            await dbContext.SaveChangesAsync();

            return new ServiceResult();
        }
    }
}
