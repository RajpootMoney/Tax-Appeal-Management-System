using TaxAppealPlatform.Domain.Common;

namespace TaxAppealPlatform.Domain.Entities;

/// <summary>
/// Represents a document attached to a tax appeal.
/// Documents can be evidence, forms, photos, or other supporting materials.
/// 
/// Domain invariants:
/// - Document must be associated with an appeal
/// - Document must have a file name and type
/// - Document upload date is tracked for audit purposes
/// </summary>
public class AppealDocument : EntityBase
{
    public Guid AppealId { get; private set; }
    public string FileName { get; private set; }
    public string FileType { get; private set; } // MIME type or extension
    public long FileSizeBytes { get; private set; }
    public string StoragePath { get; private set; } // Path in file system or blob storage
    public string DocumentType { get; private set; } // Evidence, Form, Photo, etc.
    public string? Description { get; private set; }

    // Navigation property
    public TaxAppeal Appeal { get; private set; } = null!; // EF Core navigation

    // Private constructor for EF Core
    private AppealDocument() { }

    public AppealDocument(Guid appealId, string fileName, string fileType, long fileSizeBytes, string storagePath, string documentType, string? description = null)
    {
        if (appealId == Guid.Empty)
            throw new ArgumentException("Appeal ID is required.", nameof(appealId));
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.", nameof(fileName));
        if (string.IsNullOrWhiteSpace(fileType))
            throw new ArgumentException("File type is required.", nameof(fileType));
        if (fileSizeBytes <= 0)
            throw new ArgumentException("File size must be greater than zero.", nameof(fileSizeBytes));
        if (string.IsNullOrWhiteSpace(storagePath))
            throw new ArgumentException("Storage path is required.", nameof(storagePath));
        if (string.IsNullOrWhiteSpace(documentType))
            throw new ArgumentException("Document type is required.", nameof(documentType));

        AppealId = appealId;
        FileName = fileName;
        FileType = fileType;
        FileSizeBytes = fileSizeBytes;
        StoragePath = storagePath;
        DocumentType = documentType;
        Description = description;
    }

    /// <summary>
    /// Updates the document description.
    /// </summary>
    public void UpdateDescription(string? description)
    {
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }
}

