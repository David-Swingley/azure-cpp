using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace CPP.Data.Business.BillingTerms
{
    public class BillingTermRepo
    {
        private readonly DbContextOptions<DB.CPPContext> _options;

        public BillingTermRepo(DbContextOptions<DB.CPPContext> options)
        {
            _options = options;
        }

        public async Task<List<BillingTerm>> ListAsync()
        {
            await using var db = new DB.CPPContext(_options);

            return await db.BillingTerms
                .AsNoTracking()
                .OrderBy(x => x.Order)
                .Select(x => BillingTermMapper.Map(x))
                .ToListAsync();
        }

        public async Task<List<BillingTerm>> SearchAsync(Generic.SearchRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return new List<BillingTerm>();
            }

            await using var db = new DB.CPPContext(_options);

            return await db.BillingTerms
                .AsNoTracking()
                .Where(x => EF.Functions.Like(x.Name, "%" + request.Query.Replace(" ", "%") + "%"))
                .OrderBy(x => x.Order)
                .Select(x => BillingTermMapper.Map(x))
                .ToListAsync();
        }

        public async Task<BillingTerm> GetByIdAsync(int id)
        {
            await using var db = new DB.CPPContext(_options);

            return await db.BillingTerms
                .AsNoTracking()
                .Where(x => x.BillingTermId == id)
                .Select(x => BillingTermMapper.Map(x))
                .FirstOrDefaultAsync();
        }

        public async Task<bool> Update(int id, JsonPatchDocument patch)
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.BillingTerm term = await db.BillingTerms
                .Where(x => x.BillingTermId == id)
                .FirstOrDefaultAsync();
            if (term == null)
            {
                return false;
            }

            db.Update(term);
            patch.ApplyTo(term);

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<BillingTerm> Add(BillingTerm term)
        {
            await using var db = new DB.CPPContext(_options);

            DB.Entities.BillingTerm entity = BillingTermMapper.Map(term);

            db.Add(entity);
            await db.SaveChangesAsync();

            term.BillingTermId = entity.BillingTermId;

            return term;
        }
    }
}