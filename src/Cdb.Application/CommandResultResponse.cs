using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cdb.Domain;

namespace Cdb.Application
{
    public class CommandResultResponse<T>
    {
        [JsonPropertyName("success")]
        public bool Success { get; }

        [JsonPropertyName("errors")]
        public IReadOnlyList<ErrorMessage> Errors { get; }

        [JsonPropertyName("result")]
        public T? Result { get; }

        [JsonIgnore]
        public CommandResultStatus Status { get; }

        public CommandResultResponse(T result, CommandResultStatus status = CommandResultStatus.Ok)
        {
            Result = result;
            Success = true;
            Status = status;
            Errors = Array.Empty<ErrorMessage>();
        }

        public CommandResultResponse(ErrorMessage error, CommandResultStatus status)
        {
            Success = false;
            Errors = new[] { error };
            Status = status;
            Result = default;
        }

        public CommandResultResponse(IEnumerable<ErrorMessage> errors, CommandResultStatus status)
        {
            Success = false;
            Errors = errors?.ToList() ?? new List<ErrorMessage>();
            Status = status;
            Result = default;
        }
    }
}
