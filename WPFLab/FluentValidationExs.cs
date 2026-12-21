using FluentValidation;

namespace WPFLab {
    public static class FluentValidationExs {
        public static IRuleBuilderOptions<T, string> PhoneNumber<T>(this IRuleBuilder<T, string> ruleBuilder) => ruleBuilder.Matches(@"^[2-9]\d{2}-\d{3}-\d{4}$");
    }
}
