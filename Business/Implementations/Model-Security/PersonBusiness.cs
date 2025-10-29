using Business.Base;
using Business.Interfaces.Model_Security;
using Data.Interfaces.DataBasic;
using Entity.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Implementations.Model_Security
{
    public class PersonBusiness : ABaseBusiness<Person>, IPersonBusiness
    {
        private readonly DbContext _context;

        public PersonBusiness(IData<Person> repository, ILogger<Person> logger, DbContext context)
            : base(repository, logger)
        {
            _context = context;
        }
    
    }
}
