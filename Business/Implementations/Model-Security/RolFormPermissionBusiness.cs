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
    public class RolFormPermissionBusiness : ABaseBusiness<RolFormPermission>, IRolFormPermissionBusiness
    {
        private readonly DbContext _context;

        public RolFormPermissionBusiness(IData<RolFormPermission> repository, ILogger<RolFormPermission> logger, DbContext context)
            : base(repository, logger)
        {
            _context = context;
        }
    
    }
}
