namespace InvoiceProject.Application.Contracts.Analysis;
public record AnalysisResponse(decimal SubTotal, decimal TaxAmount, decimal DiscountAmount, decimal TotalAmount,int TotalCountOfCustomer,int CountOfPersons,int CountOfCompanies);

