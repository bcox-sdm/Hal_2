using Essentium3D.Framework.ModelLibrary.ErrorHandling;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.Errors;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services
{
    public class RecoveryErrorMessageService : IRecoveryErrorMessageService
    {
        private IRepository<RecoveryValuesToCheck> _repositoryValuesToCheck;
        private IRepository<RecoveryErrorFieldRule> _repositoryFieldRule;
        private IRepository<RecoveryError> _repositoryErrors;


        public RecoveryErrorMessageService(
            IRepository<RecoveryValuesToCheck> repositoryValuesToCheck,
            IRepository<RecoveryErrorFieldRule> repositoryFieldRule,
            IRepository<RecoveryError> repositoryErrors
            )
        {
            _repositoryValuesToCheck = repositoryValuesToCheck;
            _repositoryFieldRule = repositoryFieldRule;
            _repositoryErrors = repositoryErrors;

        }


        public async Task StoreSnapShot(List<CommonNet6.Models.Monitoring.ReportItem> fieldStatus)
        {
            try
            {
                await _repositoryValuesToCheck.TruncateTable();
                foreach (var field in fieldStatus)
                {
                    await _repositoryValuesToCheck.Add(new RecoveryValuesToCheck { Field = field.Name, Validation = field.Value });
                }
            }
            catch { }
        }

        public async Task<RecoveryError> GetError()
        {
            try
            {


                Guid? error = await GetErrorID();

                if (!(error is null))
                {
                    return await _repositoryErrors.All().Where(D => D.Id == error.Value).Include(D => D.Steps).FirstOrDefaultAsync();
                }

                return null;
            }
            catch (Exception Ex)
            {

            }
            return null;
        }

        private async Task<Guid> GetErrorID()
        {
            var CountRules = getCountRules();
            var validRulesCount = getCountRulesValid();

            return await (from countRule in CountRules
                          join valid in validRulesCount on countRule.ErrorID equals valid.ErrorID
                          where countRule.Count == valid.Count
                          select countRule.ErrorID
              ).FirstOrDefaultAsync();



        }

        private IQueryable<ErrorCount> getCountRules()
        {
            return (from fieldRule in _repositoryFieldRule.All() 
                    group fieldRule by fieldRule.ErrorID into fieldAccomplishRules
                    select new ErrorCount { ErrorID = fieldAccomplishRules.Key, Count = fieldAccomplishRules.Count() });
        }
        private IQueryable<ErrorCount> getCountRulesValid()
        {

            return (from fieldRule in _repositoryFieldRule.All() 
                    join valueToCheck in _repositoryValuesToCheck.All() on fieldRule.Field equals valueToCheck.Field
                    where (fieldRule.Contains && (fieldRule.Validation & valueToCheck.Validation) > 0)
                    || (!fieldRule.Contains && (fieldRule.Validation == valueToCheck.Validation))
                    group fieldRule by fieldRule.ErrorID into fieldAccomplishRules
                    select new ErrorCount { ErrorID = fieldAccomplishRules.Key, Count = fieldAccomplishRules.Count() });
        }
    }
}
