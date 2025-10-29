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
    public class FormBusiness : ABaseBusiness<Form>, IFormBusiness
    {
        private readonly DbContext _context;

        public FormBusiness(IData<Form> repository, ILogger<Form> logger, DbContext context)
            : base(repository, logger)
        {
            _context = context;
        }
    }
}
