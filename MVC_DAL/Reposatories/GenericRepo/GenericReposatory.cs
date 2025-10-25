using MVC_DAL.Contexts;
using MVC_DAL.Models.Department;
using MVC_DAL.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_DAL.Reposatories.GenericRepo
{
    public class GenericReposatory<TEntity> : IGenericReposatory<TEntity> where TEntity : Base_Entity
    {
        private readonly ApplicationDbContext _context;

        public GenericReposatory(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<TEntity> GetAll(bool withTracking = false)
        {
            if (withTracking)
                return _context.Set<TEntity>();
            else
                return _context.Set<TEntity>().AsNoTracking();
        }

        public TEntity GetById(int id)
        {
            return _context.Set<TEntity>().Find(id);
        }

        public int Add(TEntity item)
        {
            _context.Set<TEntity>().Add(item);
            return _context.SaveChanges();
        }

        public int Update(TEntity item)
        {
            _context.Set<TEntity>().Update(item);
            return _context.SaveChanges();
        }

        public TEntity Delete(int id)
        {
            var item = _context.Set<TEntity>().Find(id);
            if (item != null)
            {
                _context.Set<TEntity>().Remove(item);
                _context.SaveChanges();
            }
            return item;
        }
    }
}
