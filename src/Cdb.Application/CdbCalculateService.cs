using Cdb.Domain;

namespace Cdb.Application
{
    public class CdbCalculateService : ICdbCalculateService
    {
        public CommandResultResponse<CdbCalculateResult> Calculate(CdbCalculateRequest request)
        {
            if (request.InitialValue <= 0)
                return new CommandResultResponse<CdbCalculateResult>(ErrorMessages.InvalidInitialValue, CommandResultStatus.InvalidInput);

            if (request.Months <= 1)
                return new CommandResultResponse<CdbCalculateResult>(ErrorMessages.InvalidMonths, CommandResultStatus.InvalidInput);

            if (request.Months > CdbConstants.MaxMonths)
                return new CommandResultResponse<CdbCalculateResult>(ErrorMessages.MonthsExceedsMaximum, CommandResultStatus.InvalidInput);

            var (gross, net, taxRate) = CdbCalculator.Calculate(request.InitialValue, request.Months);

            return new CommandResultResponse<CdbCalculateResult>(
                new CdbCalculateResult { GrossValue = gross, NetValue = net, TaxRate = taxRate });
        }
    }
}
