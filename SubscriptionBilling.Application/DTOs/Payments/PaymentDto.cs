using SubscriptionBilling.Domain.Enums;

namespace SubscriptionBilling.Application.DTOs.payments;
public record PaymentDto(int Id, decimal Amount, PaymentStatus Status, string? ProviderTransactionId, DateTime AttemptedAt, string? FailureReason);