namespace Cdb.Application
{
    public interface ICdbCalculateService
    {
        CommandResultResponse<CdbCalculateResult> Calculate(CdbCalculateRequest request);
    }
}
