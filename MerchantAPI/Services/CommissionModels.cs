using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace MerchantAPI.Services
{
    public class Commission
    {
        public int EntryId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        [StringLength(50)]
        public string Service { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }

        [Required]
        public double Fee { get; set; }

        [Required]
        [StringLength(50)]
        public string ServiceType { get; set; }

        public DateTime LastUpdated { get; set; }

        [Required]
        [StringLength(3)]
        public string CountryCode { get; set; }

        [Required]
        [StringLength(3)]
        public string Provider { get; set; }
    }


    public class CommissionOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int RowsAffected { get; set; }
        public int OperationType { get; set; }
        public int? ErrorNumber { get; set; }
        public int? ErrorSeverity { get; set; }
        public int? ErrorState { get; set; }
        public string ErrorProcedure { get; set; }
        public int? ErrorLine { get; set; }
    }
    public class Collection
    {
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        [StringLength(50)]
        public string Service { get; set; }

        public double Balance { get; set; }

        public DateTime LastUpdated { get; set; }

        [Required]
        [StringLength(3)]
        public string Provider { get; set; }
    }
}

// DTOs/CommissionDto.cs

public class PaginationRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Page number must be greater than 0")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 1000, ErrorMessage = "Page size must be between 1 and 1000")]
    public int PageSize { get; set; } = 10;

    [StringLength(50)]
    public string SortColumn { get; set; } = "LastUpdated";

    public SortDirection SortDirection { get; set; } = SortDirection.DESC;

    [StringLength(100)]
    public string SearchTerm { get; set; }
}

public class CommissionFilterDto : PaginationRequestDto
{
    public int? ClientId { get; set; }

    [StringLength(50)]
    public string ServiceType { get; set; }

    [StringLength(3)]
    public string CountryCode { get; set; }

    [StringLength(3)]
    public string Provider { get; set; }

    public DateTime? DateFrom { get; set; }

    public DateTime? DateTo { get; set; }
}

public class PaginatedResultDto<T>
{
    public List<T> Data { get; set; } = new List<T>();
    public PaginationMetadata Pagination { get; set; } = new PaginationMetadata();
}

public class PaginationMetadata
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrevious => CurrentPage > 1;
    public bool HasNext => CurrentPage < TotalPages;
    public int? PreviousPage => HasPrevious ? CurrentPage - 1 : null;
    public int? NextPage => HasNext ? CurrentPage + 1 : null;
}

public class CommissionGridDto
{
    public int EntryId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; }
    public string Service { get; set; }
    public string Type { get; set; }
    public double Fee { get; set; }
    public string ServiceType { get; set; }
    public DateTime LastUpdated { get; set; }
    public string CountryCode { get; set; }
    public string Provider { get; set; }

    // Computed properties for frontend display
    public string FormattedFee => Fee.ToString("N2");
    public string FormattedLastUpdated => LastUpdated.ToString("yyyy-MM-dd HH:mm");
    public string ServiceTypeBadge => ServiceType?.ToUpper();
}

public enum SortDirection
{
    ASC,
    DESC
}

public class CommissionSummaryDto
{
    public int TotalCommissions { get; set; }
    public double TotalFees { get; set; }
    public int ActiveClients { get; set; }
    public string TopServiceType { get; set; }
    public string TopProvider { get; set; }
    public DateTime LastUpdate { get; set; }
}
public class CommissionCreateDto
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        [StringLength(50)]
        public string Service { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public double Fee { get; set; }

        [Required]
        [StringLength(50)]
        public string ServiceType { get; set; }

        [Required]
        [StringLength(3)]
        public string CountryCode { get; set; }

        [Required]
        [StringLength(3)]
        public string Provider { get; set; }

        public DateTime? LastUpdated { get; set; }
    }

public class Response
{
    public string StatusCode { get; set; }

    public string Message { get; set; }

    public string TransactionId { get; set; }

    public string InvoiceNo { get; set; }

    public string OperatorType { get; set; }
}
public class CommissionUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public double Fee { get; set; }

        [Required]
        [StringLength(50)]
        public string ServiceType { get; set; }

        [StringLength(3)]
        public string Provider { get; set; }

        public DateTime? LastUpdated { get; set; }
    }

    public class CommissionResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int? ErrorNumber { get; set; }
        public int? ErrorSeverity { get; set; }
        public int? ErrorState { get; set; }
    }

    public enum CommissionOperationType
    {
        Insert = 1,
        UpdateWithoutProvider = 2,
        UpdateWithProvider = 3
    }


