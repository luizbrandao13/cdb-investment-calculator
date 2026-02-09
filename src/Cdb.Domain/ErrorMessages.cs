namespace Cdb.Domain
{
    public static class ErrorMessages
    {
        public static BadRequestError InvalidInitialValue =>
            new BadRequestError("INVALID_INITIAL_VALUE", "O valor inicial deve ser positivo.");

        public static BadRequestError InvalidMonths =>
            new BadRequestError("INVALID_MONTHS", "O prazo em meses deve ser maior que 1.");

        public static BadRequestError MonthsExceedsMaximum =>
            new BadRequestError("MONTHS_EXCEEDS_MAXIMUM", "O prazo em meses não pode exceder 600.");

        public static ErrorMessage UnknownError =>
            new UnknownErrorMessage("UNKNOWN_ERROR", "Ocorreu um erro inesperado. Tente novamente mais tarde.");
    }
}
