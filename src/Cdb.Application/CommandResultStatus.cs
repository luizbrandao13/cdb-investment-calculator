namespace Cdb.Application
{
    public enum CommandResultStatus
    {
        Unknown = 0,
        Ok = 1,
        AlreadyExists = 2,
        InvalidInput = 3,
        NotFound = 4,
        BusinessError = 5,
        Created = 6,
        Updated = 7,
        MethodNotAllowed = 8
    }
}
