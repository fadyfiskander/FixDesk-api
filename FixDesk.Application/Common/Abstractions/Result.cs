using System;
using System.Collections.Generic;
using System.Text;

namespace FixDesk.Application.Common.Abstractions
{
    public class Result<T> where T : class
    {
        public RepoResultStatus Status { get; set; }
        public T? Data { get; set; }
        public string? Error { get; set; }

        private Result(RepoResultStatus status, T? data = default, string? error = null)
        {
            Status = status;
            Data = data;
            Error = error;
        }

        private Result(RepoResultStatus status, string? error = null)
        {
            Status = status;
            Error = error;
        }

        private Result(RepoResultStatus status)
        {
            Status = status;
        }

        public Result()
        {
        }

        public static Result<T> SuccessResult(T data)
            => new(RepoResultStatus.Success, data);

        public static Result<T> NotFoundResult(string error)
            => new(RepoResultStatus.NotFound, default, error);

        public static Result<T> ErrorResult(string error)
            => new(RepoResultStatus.Error, default, error);

        public static Result<T> CreatedResult(T data)
            => new(RepoResultStatus.Created, data);

        public static Result<T> UpdatedResult(T data)
            => new(RepoResultStatus.Updated, data);

        public static Result<T> DeletedResult()
            => new(RepoResultStatus.Deleted);

        public static Result<T> FailureResult(string error)
            => new(RepoResultStatus.Failure, error);
    }

    public enum RepoResultStatus
    {
        Success,
        NotFound,
        Error,
        Created,
        Updated,
        Deleted,
        ModelIsAlreadyExist,
        Failure
    }
}
