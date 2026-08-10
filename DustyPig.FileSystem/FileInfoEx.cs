using System.IO.Hashing;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace System.IO;

/// <inheritdoc/>
public class FileInfoEx : FileSystemInfoEx
{
    public FileInfoEx(FileInfo fileInfo) : base(fileInfo) { }

    public FileInfoEx(string path) : base(new FileInfo(path)) { }

    public static implicit operator FileInfoEx(FileInfo val) => new(val);

    public static implicit operator FileInfo(FileInfoEx val) => val.InternalFileInfo;

    public FileInfo InternalFileInfo => (FileInfo)InternalFileSystemInfo;

    /// <inheritdoc cref="FileInfo.AppendText"/>
    public StreamWriter AppendText() => InternalFileInfo.AppendText();

    /// <inheritdoc cref="FileInfo.CopyTo(string)"/>
    public FileInfo CopyTo(string destFileName) => InternalFileInfo.CopyTo(destFileName);

    /// <inheritdoc cref="FileInfo.CopyTo(string, bool)"/>
    public FileInfo CopyTo(string destFileName, bool overwrite) => InternalFileInfo.CopyTo(destFileName, overwrite);

    /// <inheritdoc cref="FileInfo.Create()"/>
    public FileStream Create() => InternalFileInfo.Create();

    /// <summary>
    /// Creates a new file stream, ensuring it is created with the specified properties and security settings.
    /// </summary>
    /// <param name="mode">One of the enumeration values that specifies how the operating system should open a file</param>
    /// <param name="rights">One of the enumeration values that defines the access rights to use when creating access and audit rules</param>
    /// <param name="share">One of the enumeration values for controlling the kind of access other file stream objects can have to the same file</param>
    /// <param name="bufferSize">The number of bytes buffered for reads and writes to the file</param>
    /// <param name="options">One of the enumeration values that describes how to create or overwrite the file</param>
    /// <param name="fileSecurity">An object that determines the access control and audit security for the file</param>
    /// <returns>A file stream for the newly created file</returns>
    /// <exception cref="ArgumentException" />
    /// <exception cref="ArgumentNullException" />
    /// <exception cref="ArgumentOutOfRangeException" />
    /// <exception cref="DirectoryNotFoundException" />
    /// <exception cref="IOException" />
    /// <exception cref="UnauthorizedAccessException" />
    [SupportedOSPlatform("windows")]
    public FileStream Create(FileMode mode, Security.AccessControl.FileSystemRights rights, FileShare share, int bufferSize, FileOptions options, Security.AccessControl.FileSecurity? fileSecurity) =>
        InternalFileInfo.Create(mode, rights, share, bufferSize, options, fileSecurity);

    /// <inheritdoc cref="FileInfo.CreateText()"/>
    public StreamWriter CreateText() => InternalFileInfo.CreateText();

    /// <inheritdoc cref="FileInfo.Decrypt()"/>
    [SupportedOSPlatform("windows")]
    public void Decrypt() => InternalFileInfo.Decrypt();

    /// <inheritdoc cref="FileInfo.Directory"/>
    public DirectoryInfoEx? Directory => InternalFileInfo.Directory is null ? null : new(InternalFileInfo.Directory.FullName);

    /// <inheritdoc cref="FileInfo.Directory"/>
    public string? DirectoryName => InternalFileInfo.DirectoryName;

    /// <inheritdoc cref="FileInfo.Encrypt()"/>
    [SupportedOSPlatform("windows")]
    public void Encrypt() => InternalFileInfo.Encrypt();

    /// <summary>
    /// Gets the extension part of the file name, including the leading . even if it is the entire file name, or an empty string if no extension is present.
    /// </summary>
    /// <returns>A string containing the <see cref="FileSystemInfo"/> extension</returns>
    public string Extension => InternalFileInfo.Extension;

    /// <summary>
    /// Returns the security information of a file.
    /// </summary>
    /// <returns>The security descriptors of all access control sections of the file</returns>
    [SupportedOSPlatform("windows")]
    public Security.AccessControl.FileSecurity GetAccessControl() => InternalFileInfo.GetAccessControl();

    /// <summary>
    /// Returns the security information of a file.
    /// </summary>
    /// <param name="includeSections">The desired access control sections to retreive from the file</param>
    /// <returns>The security descriptors of all access control sections of the file</returns>
    [SupportedOSPlatform("windows")]
    public Security.AccessControl.FileSecurity GetAccessControl(Security.AccessControl.AccessControlSections includeSections) => InternalFileInfo.GetAccessControl(includeSections);

    /// <inheritdoc cref="FileInfo.IsReadOnly"/>
    public bool IsReadOnly
    {
        get => InternalFileInfo.IsReadOnly;
        set => InternalFileInfo.IsReadOnly = value;
    }

    /// <inheritdoc cref="FileInfo.Length"/>
    public long Length => InternalFileInfo.Length;

    /// <inheritdoc cref="FileInfo.MoveTo(string)"/>
    public void MoveTo(string destFileName) => InternalFileInfo.MoveTo(destFileName);

    /// <inheritdoc cref="FileInfo.MoveTo(string, bool)"/>
    public void MoveTo(string destFileName, bool overwrite) => InternalFileInfo.MoveTo(destFileName, overwrite);

    /// <inheritdoc cref="FileInfo.Open(FileMode)"/>
    public FileStream Open(FileMode mode) => InternalFileInfo.Open(mode);

    /// <inheritdoc cref="FileInfo.Open(FileMode, FileAccess)"/>
    public FileStream Open(FileMode mode, FileAccess access) => InternalFileInfo.Open(mode, access);

    /// <inheritdoc cref="FileInfo.Open(FileMode, FileAccess, FileShare)"/>
    public FileStream Open(FileMode mode, FileAccess access, FileShare share) => InternalFileInfo.Open(mode, access, share);

    /// <inheritdoc cref="FileInfo.Open(FileStreamOptions)"/>
    public FileStream Open(FileStreamOptions options) => InternalFileInfo.Open(options);

    /// <inheritdoc cref="FileInfo.OpenRead()"/>
    public FileStream OpenRead() => InternalFileInfo.OpenRead();

    /// <inheritdoc cref="FileInfo.OpenText()"/>
    public StreamReader OpenText() => InternalFileInfo.OpenText();

    /// <inheritdoc cref="FileInfo.OpenWrite()"/>
    public FileStream OpenWrite() => InternalFileInfo.OpenWrite();

    /// <inheritdoc cref="FileInfo.Replace(string, string?)"/>
    public FileInfo Replace(string destinationFileName, string? destinationBackupFileName) => InternalFileInfo.Replace(destinationFileName, destinationBackupFileName);

    /// <inheritdoc cref="FileInfo.Replace(string, string?, bool)"/>
    public FileInfo Replace(string destinationFileName, string? destinationBackupFileName, bool ignoreMetadataErrors) => InternalFileInfo.Replace(destinationFileName, destinationBackupFileName, ignoreMetadataErrors);

    /// <summary>
    /// Change the security attributes of an existing file.
    /// </summary>
    /// <param name="fileSecurity">The security information to apply tot he file</param>
    /// <exception cref="ArgumentNullException" />
    [SupportedOSPlatform("windows")]
    public void SetAccessControl(Security.AccessControl.FileSecurity fileSecurity) => InternalFileInfo.SetAccessControl(fileSecurity);

    /// <summary>
    /// Returns the original path that was passed to the System.IO.FileInfoEx constructor.
    /// Use the <see cref="FileSystemInfoEx.FullName"/> or <see cref="FileSystemInfoEx.Name"/> properties
    /// for the full path or file/directory name instead of this method.
    /// </summary>
    /// <returns>The original path that was passed by the user.</returns>
    public override string ToString()
    {
        return InternalFileInfo.ToString();
    }



    //--------------------------------------------------------------

    private static readonly Encoding DEFAULT_ENCODING = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
    private static readonly JsonSerializerOptions DEFAULT_SERIALIZER_OPTIONS = new() { WriteIndented = true };

#if NET9_0_OR_GREATER

    /// <summary>
    /// Appends the specified byte array to the end of the file.
    /// If the file doesn't exist, this method creates a new file.
    /// </summary>
    /// <param name="bytes">The bytes to append to the file.</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is null.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="bytes"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    public void AppendAllBytes(byte[] bytes)
    {
        InternalFileInfo.Directory?.Create();
        File.AppendAllBytes(InternalFileInfo.FullName, bytes);
    }

    /// <summary>
    /// Asynchronously appends the specified byte array to the end of the file at the given path.
    /// If the file doesn't exist, this method creates a new file. If the operation is canceled, the task will return in a canceled state.
    /// </summary>
    /// <param name="bytes">The bytes to append to the file.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
    /// <returns>A task that represents the asynchronous append operation.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is null.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="bytes"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public Task AppendAllBytesAsync(byte[] bytes, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.AppendAllBytesAsync(InternalFileInfo.FullName, bytes, cancellationToken);
    }


    /// <summary>
    /// Appends the specified byte array to the end of the file.
    /// If the file doesn't exist, this method creates a new file.
    /// </summary>
    /// <param name="bytes">The bytes to append to the file.</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    public void AppendAllBytes(ReadOnlySpan<byte> bytes)
    {
        InternalFileInfo.Directory?.Create();
        File.AppendAllBytes(InternalFileInfo.FullName, bytes);
    }

    /// <summary>
    /// Asynchronously appends the specified byte array to the end of the file.
    /// If the file doesn't exist, this method creates a new file. If the operation is canceled, the task will return in a canceled state.
    /// </summary>
    /// <param name="bytes">The bytes to append to the file.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
    /// <returns>A task that represents the asynchronous append operation.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public Task AppendAllBytesAsync(ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.AppendAllBytesAsync(InternalFileInfo.FullName, bytes, cancellationToken);
    }
#endif

    /// <summary>
    /// Appends lines to a file by using a specified encoding, and then closes the file. If the specified file does not exist, this method creates a file, writes the specified lines to the file, and then closes the file.
    /// </summary>
    /// <param name="contents">The lines to append to the file.</param>
    /// <param name="encoding">The character encoding to use. Defaults to UTF8</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    public void AppendAllLines(IEnumerable<string> contents, Encoding? encoding = null)
    {
        InternalFileInfo.Directory?.Create();
        File.AppendAllLines(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
    }

    /// <summary>
    /// Asynchronously appends lines to a file, and then closes the file. If the specified file does not exist, this method creates a file, writes the specified lines to the file, and then closes the file.
    /// </summary>
    /// <param name="contents">The lines to append to the file.</param>
    /// <param name="encoding">The character encoding to use. Defaults to UTF8</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="System.Threading.CancellationToken.None" />.</param>
    /// <returns><see cref="Task"/></returns>
    /// <remarks>This method stores in the task it returns all non-usage exceptions that the method's synchronous counterpart can throw. If an exception is stored into the returned task, that exception will be thrown when the task is awaited. Usage exceptions, such as <see cref="T:System.ArgumentException" />, are still thrown synchronously. For the stored exceptions, see the exceptions thrown by <see cref="System.IO.File.AppendAllLines(System.String,System.Collections.Generic.IEnumerable{System.String})" />.</remarks>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    /// <exception cref="System.OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public Task AppendAllLinesAsync(IEnumerable<string> contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.AppendAllLinesAsync(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken);
    }

    /// <summary>
    /// Appends the specified string to the file using the specified encoding, creating the file if it does not already exist.
    /// </summary>
    /// <param name="contents">The string to append to the file.</param>
    /// <param name="encoding">The character encoding to use. Default is UTF8</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    public void AppendAllText(string? contents, Encoding? encoding = null)
    {
        InternalFileInfo.Directory?.Create();
        File.AppendAllText(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
    }

    /// <summary>
    /// Asynchronously opens this file or creates the file if it does not already exist, appends the specified string to the file using the specified encoding, and then closes the file.
    /// </summary>
    /// <param name="contents">The string to append to the file.</param>
    /// <param name="encoding">The character encoding to use. Default is UTF8</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="System.Threading.CancellationToken.None" />.</param>
    /// <returns>A task that represents the asynchronous append operation.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    /// <exception cref="System.OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public Task AppendAllTextAsync(string? contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.AppendAllTextAsync(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken);
    }

#if NET9_0_OR_GREATER

    /// <summary>
    /// Appends the specified string to the file, creating the file if it does not already exist.
    /// </summary>
    /// <param name="contents">The characters to write to the file.</param>
    /// <param name="encoding">The encoding to apply to the string.</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="encoding"/> is <see langword="null"/>.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    /// <remarks>
    /// Given a string and a file path, this method opens the specified file, appends the string to the end of the file using the specified encoding,
    /// and then closes the file. The file handle is guaranteed to be closed by this method, even if exceptions are raised. The method creates the file
    /// if it doesn't exist, but it doesn't create new directories. Therefore, the value of the path parameter must contain existing directories.
    /// </remarks>
    public void AppendAllText(ReadOnlySpan<char> contents, Encoding? encoding = null)
    {
        InternalFileInfo.Directory?.Create();
        File.AppendAllText(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
    }

    /// <summary>
    /// Asynchronously opens a file or creates the file if it does not already exist, appends the specified string to the file using the specified encoding, and then closes the file.
    /// </summary>
    /// <param name="contents">The characters to append to the file.</param>
    /// <param name="encoding">The character encoding to use.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
    /// <returns>A task that represents the asynchronous append operation.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfoEx.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public Task AppendAllTextAsync(ReadOnlyMemory<char> contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.AppendAllTextAsync(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken);
    }
#endif

    /// <summary>
    /// Creates, or truncates and overwrites this file, specifying a buffer size
    /// </summary>
    /// <param name="bufferSize">The number of bytes buffered for reads and writes to the file</param>
    /// <returns>A <see cref="FileStream"/> with the specified buffer size that provides read/write access to the file</returns>
    /// <exception cref="UnauthorizedAccessException" />
    /// <exception cref="ArgumentException" />
    /// <exception cref="ArgumentNullException" />
    /// <exception cref="PathTooLongException" />
    /// <exception cref="DirectoryNotFoundException"/>
    /// <exception cref="IOException" />
    /// <exception cref="NotSupportedException" />
    public FileStream Create(int bufferSize)
    {
        InternalFileInfo.Directory?.Create();
        return File.Create(InternalFileInfo.FullName, bufferSize);
    }

    /// <summary>
    /// Creates or overwrites this file, specifying the buffer size and options that describe how to create or overwrite the file.
    /// </summary>
    /// <param name="bufferSize"></param>
    /// <param name="options"></param>
    /// <returns>A <see cref="FileStream"/> with the specified buffer size</returns>
    /// <exception cref="UnauthorizedAccessException" />
    /// <exception cref="ArgumentException" />
    /// <exception cref="ArgumentNullException" />
    /// <exception cref="PathTooLongException" />
    /// <exception cref="DirectoryNotFoundException"/>
    /// <exception cref="IOException" />
    /// <exception cref="NotSupportedException" />
    public FileStream Create(int bufferSize, FileOptions options)
    {
        InternalFileInfo.Directory?.Create();
        return File.Create(InternalFileInfo.FullName, bufferSize, options);
    }

    /// <summary>
    /// Tries to permanently delete a file
    /// </summary>
    /// <returns>Returns whether the operation was successful</returns>
    public bool TryDelete()
    {
        try
        {
            InternalFileInfo.Delete();
            return true;
        }
        catch { }
        return false;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Microsoft.Win32.SafeHandles.SafeFileHandle" /> class with the creation mode, read/write and sharing permission, the access other SafeFileHandles can have to the same file, additional file options and the allocation size
    /// </summary>
    /// <param name="mode">One of the enumeration values that determines how to open or create the file. The default value is <see cref="System.IO.FileMode.Open" /></param>
    /// <param name="access">A bitwise combination of the enumeration values that determines how the file can be accessed. The default value is <see cref="System.IO.FileAccess.Read" /></param>
    /// <param name="share">A bitwise combination of the enumeration values that determines how the file will be shared by processes. The default value is <see cref="System.IO.FileShare.Read" /></param>
    /// <param name="options">An object that describes optional <see cref="Microsoft.Win32.SafeHandles.SafeFileHandle" /> parameters to use.</param>
    /// <param name="preallocationSize">The initial allocation size in bytes for the file. A positive value is effective only when a regular file is being created, overwritten, or replaced.
    /// Negative values are not allowed. In other cases (including the default 0 value), it's ignored.</param>
    /// <returns>A <see cref="Microsoft.Win32.SafeHandles.SafeFileHandle" /> instance.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfoEx.FullName"/> is an empty string (""), contains only white space, or contains one or more invalid characters.
    /// -or- <see cref="FileSystemInfoEx.FullName"/> refers to a non-file device, such as <c>CON:</c>, <c>COM1:</c>, <c>LPT1:</c>, etc. in an NTFS environment.
    /// </exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> refers to a non-file device, such as <c>CON:</c>, <c>COM1:</c>, <c>LPT1:</c>, etc. in a non-NTFS environment.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="preallocationSize" /> is negative. 
    /// -or- <paramref name="mode" />, <paramref name="access" />, or <paramref name="share" /> contain an invalid value.</exception>
    /// <exception cref="FileNotFoundException">The file cannot be found, such as when <paramref name="mode" /> is <see cref="System.IO.FileMode.Truncate" /> or <see cref="System.IO.FileMode.Open" />, and the file specified by <see cref="FileSystemInfoEx.FullName"/> does not exist. The file must already exist in these modes.</exception>
    /// <exception cref="System.IO.IOException">An I/O error, such as specifying <see cref="System.IO.FileMode.CreateNew" /> when the file specified by <see cref="FileSystemInfoEx.FullName"/> already exists, occurr
    ///  -or- The disk was full (when <paramref name="preallocationSize" /> was provided and <see cref="FileSystemInfoEx.FullName"/> was pointing to a regular file).
    ///  -or- The file was too large (when <paramref name="preallocationSize" /> was provided and <see cref="FileSystemInfoEx.FullName"/> was pointing to a regular file).</exception>
    ///  <exception cref="System.Security.SecurityException">The caller does not have the required permission.</exception>
    ///  <exception cref="System.IO.DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
    ///  <exception cref="System.UnauthorizedAccessException">The <paramref name="access" /> requested is not permitted by the operating system for the specified <see cref="FileSystemInfoEx.FullName"/>, such as when <paramref name="access" />  is <see cref="System.IO.FileAccess.Write" /> or <see cref="System.IO.FileAccess.ReadWrite" /> and the file or directory is set for read-only access.
    /// -or- <see cref="System.IO.FileOptions.Encrypted" /> is specified for <paramref name="options" />, but file encryption is not supported on the current platform.</exception>
    /// <exception cref="System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    public Microsoft.Win32.SafeHandles.SafeFileHandle OpenHandle(FileMode mode = FileMode.Open, FileAccess access = FileAccess.Read, FileShare share = FileShare.Read, FileOptions options = FileOptions.None, long preallocationSize = 0)
    {

        if(mode == FileMode.Append || mode == FileMode.Create || mode == FileMode.CreateNew || mode == FileMode.OpenOrCreate)
            InternalFileInfo.Directory?.Create();
        return File.OpenHandle(InternalFileInfo.FullName, mode, access, share, options, preallocationSize);
    }

    /// <summary>
    /// Opens a binary file, reads the contents of the file into a byte array, and then closes the file.
    /// </summary>
    /// <returns>A byte array containing the contents of the file.</returns>
    /// <exception cref="System.ArgumentNullException"> <see cref="FileSystemInfoEx.FullName"/> is <see langword="null" />.</exception>
    /// <exception cref="System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. </exception>
    /// <exception cref="System.IO.DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="System.IO.IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="System.UnauthorizedAccessException">This operation is not supported on the current platform.
    /// 
    /// -or-
    /// 
    /// <see cref="FileSystemInfoEx.FullName"/> specified a directory.
    /// 
    /// -or-
    /// 
    /// The caller does not have the required permission.</exception>
    /// <exception cref="System.IO.FileNotFoundException">The file specified in <see cref="FileSystemInfoEx.FullName"/> was not found.</exception>
    /// <exception cref="System.NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    /// <exception cref="System.Security.SecurityException">The caller does not have the required permission.</exception>
    public byte[] ReadAllBytes() => File.ReadAllBytes(InternalFileInfo.FullName);

    /// <summary>
    /// Asynchronously opens a binary file, reads the contents of the file into a byte array, and then closes the file.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
    /// <returns>A task that represents the asynchronous read operation, which wraps the byte array containing the contents of the file.</returns>
    /// <remarks>This method stores in the task it returns all non-usage exceptions that the method's synchronous counterpart can throw. If an exception is stored into the returned task, that exception will be thrown when the task is awaited. Usage exceptions, such as <see cref="T:System.ArgumentException" />, are still thrown synchronously. For the stored exceptions, see the exceptions thrown by <see cref="M:System.IO.File.ReadAllBytes(System.String)" />.</remarks>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public Task<byte[]> ReadAllBytesAsync(CancellationToken cancellationToken = default) => File.ReadAllBytesAsync(InternalFileInfo.FullName, cancellationToken);

    /// <summary>
    /// Opens a file, reads all lines of the file with the specified encoding, and then closes the file.
    /// </summary>
    /// <param name="encoding">The encoding applied to the contents of the file.</param>
    /// <returns>A string array containing all lines of the file.</returns>
    /// <exception cref="System.ArgumentNullException"><see cref="FileSystemInfoEx.FullName"/> is <see langword="null" />.</exception>
    /// <exception cref="System.IO.PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. </exception>
    /// <exception cref="System.IO.DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="System.IO.IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="System.UnauthorizedAccessException">This operation is not supported on the current platform.
    /// 
    /// -or-
    /// 
    /// <see cref="FileSystemInfoEx.FullName"/> specified a directory.
    /// 
    /// -or-
    /// 
    /// The caller does not have the required permission.</exception>
    /// <exception cref="System.IO.FileNotFoundException">The file specified in <see cref="FileSystemInfoEx.FullName"/> was not found.</exception>
    /// <exception cref="System.NotSupportedException"><see cref="FileSystemInfoEx.FullName"/> is in an invalid format.</exception>
    /// <exception cref="System.Security.SecurityException">The caller does not have the required permission.</exception>
    public string[] ReadAllLines(Encoding? encoding = null) => File.ReadAllLines(InternalFileInfo.FullName, encoding ?? DEFAULT_ENCODING);

    /// <summary>
    /// Asynchronously opens a text file, reads all lines of the file with the specified encoding, and then closes the file.
    /// </summary>
    /// <param name="encoding">The encoding applied to the contents of the file.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
    /// <returns>A task that represents the asynchronous read operation, which wraps the byte array containing the contents of the file.</returns>
    /// <remarks>This method stores in the task it returns all non-usage exceptions that the method's synchronous counterpart can throw. If an exception is stored into the returned task, that exception will be thrown when the task is awaited. Usage exceptions, such as <see cref="T:System.ArgumentException" />, are still thrown synchronously. For the stored exceptions, see the exceptions thrown by <see cref="M:System.IO.File.ReadAllBytes(System.String)" />.</remarks>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public Task<string[]> ReadAllLinesAsync(Encoding? encoding = null, CancellationToken cancellationToken = default) => File.ReadAllLinesAsync(InternalFileInfo.FullName, encoding ?? DEFAULT_ENCODING, cancellationToken);

    public string ReadAllText(Encoding? encoding = null) => File.ReadAllText(InternalFileInfo.FullName, encoding ?? DEFAULT_ENCODING);

    public Task<string> ReadAllTextAsync(Encoding? encoding = null, CancellationToken cancellationToken = default) => File.ReadAllTextAsync(InternalFileInfo.FullName, encoding ?? DEFAULT_ENCODING, cancellationToken);

    public IEnumerable<string> ReadLines(Encoding? encoding = null) => File.ReadLines(InternalFileInfo.FullName, encoding ?? DEFAULT_ENCODING);

    public IAsyncEnumerable<string> ReadLinesAsync(Encoding? encoding = null, CancellationToken cancellationToken = default) =>
        File.ReadLinesAsync(InternalFileInfo.FullName, encoding ?? DEFAULT_ENCODING, cancellationToken);

    public void WriteAllBytes(byte[] bytes)
    {
        InternalFileInfo.Directory?.Create();
        File.WriteAllBytes(InternalFileInfo.FullName, bytes);
    }

    public Task WriteAllBytesAsync(byte[] bytes, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.WriteAllBytesAsync(InternalFileInfo.FullName, bytes, cancellationToken);
    }

#if NET9_0_OR_GREATER
    public void WriteAllBytes(ReadOnlySpan<byte> bytes)
    {
        InternalFileInfo.Directory?.Create();
        File.WriteAllBytes(InternalFileInfo.FullName, bytes);
    }

    public Task WriteAllBytes(ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.WriteAllBytesAsync(InternalFileInfo.FullName, bytes, cancellationToken);
    }
#endif

    public void WriteAllLines(IEnumerable<string> contents, Encoding? encoding = null)
    {
        InternalFileInfo.Directory?.Create();
        File.WriteAllLines(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
    }

    public Task WriteAllLinesAsync(IEnumerable<string> contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.WriteAllLinesAsync(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken);
    }

    public void WriteAllText(string? contents, Encoding? encoding = null)
    {
        InternalFileInfo.Directory?.Create();
        File.WriteAllText(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
    }

#if NET9_0_OR_GREATER
    public void WriteAllText(ReadOnlySpan<char> contents, Encoding? encoding = null)
    {
        InternalFileInfo.Directory?.Create();
        File.WriteAllText(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
    }

    public Task WriteAllTextAsync(ReadOnlyMemory<char> contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.WriteAllTextAsync(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken);
    }
#endif

    public Task WriteAllTextAsync(string? contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        return File.WriteAllTextAsync(InternalFileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken);
    }

    
    

    public T? ReadJson<T>(JsonSerializerOptions? options = null)
    {
        return JsonSerializer.Deserialize<T>(ReadAllText(), options ?? DEFAULT_SERIALIZER_OPTIONS);
    }

    public async ValueTask<T?> ReadJsonAsync<T>(JsonSerializerOptions? options = null, CancellationToken cancellationToken = default)
    {
        await using var stream = OpenRead();
        return await JsonSerializer.DeserializeAsync<T>(stream, options ?? DEFAULT_SERIALIZER_OPTIONS, cancellationToken).ConfigureAwait(false);
    }

    public void WriteJson(object value, JsonSerializerOptions? options = null)
    {
        WriteAllText(JsonSerializer.Serialize(value, options ?? DEFAULT_SERIALIZER_OPTIONS));
    }


    public async Task WriteJsonAsync(object value, JsonSerializerOptions? options = null, CancellationToken cancellationToken = default)
    {
        InternalFileInfo.Directory?.Create();
        await using var stream = OpenWrite();
        await JsonSerializer.SerializeAsync(stream, value, options ?? DEFAULT_SERIALIZER_OPTIONS, cancellationToken).ConfigureAwait(false);
    }


    public void Truncate()
    {
        InternalFileInfo.Directory?.Create();
        new FileStream(InternalFileInfo.FullName, FileMode.Create).Dispose();
    }


    public void Touch(DateTime? dt = null)
    {
        InternalFileInfo.Directory?.Create();
        InternalFileInfo.Refresh();
        if (!InternalFileInfo.Exists)
        {
            new FileStream(InternalFileInfo.FullName, FileMode.Create).Dispose();
            if (dt is null)
                return;
        }

        dt ??= DateTime.Now;
        InternalFileInfo.CreationTime = dt.Value;
        InternalFileInfo.LastWriteTime = dt.Value;
        InternalFileInfo.LastAccessTime = dt.Value;
    }


    public bool TryTouch(DateTime? dt = null)
    {
        try
        {
            Touch(dt);
            return true;
        }
        catch { }
        return false;
    }


    /// <summary>
    /// Returns a new <see cref="FileInfoEx"/> with the new <paramref name="newExtension"/>. This does NOT modify files on disk
    /// </summary>
    public FileInfoEx ChangeExtension(string newExtension) => new(Path.ChangeExtension(InternalFileInfo.FullName, newExtension));

    /// <summary>
    /// Returns a new <see cref="FileInfo"/> with the new <paramref name="newName"/>. This does NOT modify files on disk
    /// </summary>
    public FileInfoEx ChangeFilename(string newName)
    {
        if (InternalFileInfo.Directory is null)
            return new FileInfoEx(newName);
        return new(Path.Combine(InternalFileInfo.Directory!.FullName, newName));
    }

    public string GetFilenameWithoutExtension() => Path.GetFileNameWithoutExtension(InternalFileInfo.Name);

    public bool IsFileLocked()
    {
        InternalFileInfo.Refresh();
        if (!InternalFileInfo.Exists)
            return false;

        try
        {
            InternalFileInfo.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None).Dispose();
            return false;
        }
        catch
        {
            return true;
        }
    }


    public void CopyTo(FileInfoEx dest, bool overwrite)
    {
        dest.Directory?.Create();
        InternalFileInfo.CopyTo(dest.FullName, overwrite);
        dest.Refresh();
    }

    public void MoveTo(FileInfoEx dest, bool overwrite)
    {
        dest.Directory?.Create();
        InternalFileInfo.MoveTo(dest.FullName, overwrite);
        dest.Refresh();
    }




    public byte[] ComputeHash(HashAlgorithm hashAlgorithm)
    {
        var options = new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.Read,
            Options = FileOptions.SequentialScan
        };
        using var fs = new FileStream(InternalFileInfo.FullName, options);
        
        return hashAlgorithm.ComputeHash(fs);
    }

    public string ComputeHashString(HashAlgorithm hashAlgorithm)
    {
        var hash = ComputeHash(hashAlgorithm);
#if NET9_0_OR_GREATER
        return Convert.ToHexStringLower(hash);
#else
        return Convert.ToHexString(hash).ToLowerInvariant();
#endif
    }

    public async Task<byte[]> ComputeHashAsync(HashAlgorithm hashAlgorithm, CancellationToken cancellationToken = default)
    {
        var options = new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.Read,
            Options = FileOptions.SequentialScan | FileOptions.Asynchronous
        };

        var fs = new FileStream(InternalFileInfo.FullName, options);
        await using (fs.ConfigureAwait(false))
        {
            return await hashAlgorithm.ComputeHashAsync(fs, cancellationToken).ConfigureAwait(false);
        }
    }

    public async Task<string> ComputeHashStringAsync(HashAlgorithm hashAlgorithm, CancellationToken cancellationToken = default)
    {
        var hash = await ComputeHashAsync(hashAlgorithm, cancellationToken).ConfigureAwait(false);
#if NET9_0_OR_GREATER
        return Convert.ToHexStringLower(hash);
#else
        return Convert.ToHexString(hash).ToLowerInvariant();
#endif
    }

    public byte[] ComputeHash(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        var options = new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.Read,
            Options = FileOptions.SequentialScan
        };
        using var fs = new FileStream(InternalFileInfo.FullName, options);
        
        hashAlgorithm.Append(fs);
        return hashAlgorithm.GetCurrentHash();
    }

    public int ComputeHash(NonCryptographicHashAlgorithm hashAlgorithm, Span<byte> destination)
    {
        var options = new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.Read,
            Options = FileOptions.SequentialScan
        };
        using var fs = new FileStream(InternalFileInfo.FullName, options);
        
        hashAlgorithm.Append(fs);
        return hashAlgorithm.GetCurrentHash(destination);
    }

    public string ComputeHashString(NonCryptographicHashAlgorithm hashAlgorithm)
    {
        var hash = ComputeHash(hashAlgorithm);
#if NET9_0_OR_GREATER
        return Convert.ToHexStringLower(hash);
#else
        return Convert.ToHexString(hash).ToLowerInvariant();
#endif
    }

    public async Task<byte[]> ComputeHashAsync(NonCryptographicHashAlgorithm hashAlgorithm, CancellationToken cancellationToken = default)
    {
        var options = new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.Read,
            Options = FileOptions.SequentialScan | FileOptions.Asynchronous
        };
        var fs = new FileStream(InternalFileInfo.FullName, options);
        await using (fs.ConfigureAwait(false))
        {
            await hashAlgorithm.AppendAsync(fs, cancellationToken).ConfigureAwait(false);
            hashAlgorithm.Append(fs);
            return hashAlgorithm.GetCurrentHash();
        }
    }

    public async Task<string> ComputeHashStringAsync(NonCryptographicHashAlgorithm hashAlgorithm, CancellationToken cancellationToken = default)
    {
        var hash = await ComputeHashAsync(hashAlgorithm, cancellationToken).ConfigureAwait(false);
#if NET9_0_OR_GREATER
        return Convert.ToHexStringLower(hash);
#else
        return Convert.ToHexString(hash).ToLowerInvariant();
#endif
    }

    // Convenience

    public string ComputeMD5Hash()
    {
        using var alg = MD5.Create();
        return ComputeHashString(alg);
    }

    public async Task<string> ComputeMD5Async(CancellationToken cancellationToken = default)
    {
        using var alg = MD5.Create();
        return await ComputeHashStringAsync(alg, cancellationToken).ConfigureAwait(false);
    }

    public string ComputeSHA256Hash()
    {
        using var alg = SHA256.Create();
        return ComputeHashString(alg);
    }

    public async Task<string> ComputeSHA256HashAsync(CancellationToken cancellationToken = default)
    {
        using var alg = SHA256.Create();
        return await ComputeHashStringAsync(alg, cancellationToken).ConfigureAwait(false);
    }

    public string ComputeCrc32() => ComputeHashString(new Crc32());

    public Task<string> ComputeCrc32Async(CancellationToken cancellationToken = default)
        => ComputeHashStringAsync(new Crc32(), cancellationToken);







    public async Task CopyToAsync(FileInfoEx destFile, IProgress<AsyncCopyProgress>? progress = null, bool overwrite = false, CancellationToken cancellationToken = default)
    {
        bool deleteOnFail = false;
        try
        {
            DateTime started = DateTime.Now;

            //Ensure dest dir
            destFile.Directory?.Create();

            //open the source
            await using var srcStream = new FileStream(InternalFileInfo.FullName, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
        
            //create the destination file stream
            var options = new FileStreamOptions
            {
                Mode = overwrite ? FileMode.Create : FileMode.CreateNew,
                Access = FileAccess.Write,
                Options = FileOptions.Asynchronous | FileOptions.SequentialScan,
                BufferSize = 4096,
                PreallocationSize = InternalFileInfo.Length,
                Share = FileShare.None
            };
            await using var dstStream = new FileStream(destFile.FullName, options);
            deleteOnFail = true;

            //copy

            var buffer = new byte[4096];
            long totalRead = 0;
            long totalLength = InternalFileInfo.Length;
            while (true)
            {
                int read = await srcStream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
                if (read < 1)
                    break;

                await dstStream.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                totalRead += read;
                progress?.Report(new AsyncCopyProgress(totalRead, totalLength, started));
            }
        }
        catch
        {
            //delete if failed
            if (deleteOnFail)
                destFile.TryDelete();
            throw;
        }
        finally
        {
            destFile.Refresh();
        }
    }
}
