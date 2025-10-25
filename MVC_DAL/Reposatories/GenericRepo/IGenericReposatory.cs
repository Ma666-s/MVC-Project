using MVC_DAL.Models.Employees;
using MVC_DAL.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_DAL.Reposatories.GenericRepo
{
    public interface IGenericReposatory<TEntity> where TEntity : Base_Entity
    {
        IQueryable<TEntity> GetAll(bool withTracking = false);
        TEntity GetById(int id);
        int Add(TEntity item);
        int Update(TEntity item);
        TEntity Delete(int id);
    }
}
