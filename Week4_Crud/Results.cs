record Result(bool Ok, string Message)
{
    public static Result Success(string message) => new(true, message);
    public static Result Fail(string message) => new(false, message);
}