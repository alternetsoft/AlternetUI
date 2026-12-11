using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Win32;

namespace Alternet.UI
{
    /// <summary>
    /// Contains <see cref="Path"/> related static methods.
    /// </summary>
    public static class PathUtils
    {
        /// <summary>
        /// Gets or sets the override path for the temporary folder
        /// returned by <see cref="GetTempPath"/>.
        /// </summary>
        public static string? TempPathOverride { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the application should use a subfolder
        /// within the application folder as the temporary path.
        /// </summary>
        public static bool UseAppSubFolderAsTempPath { get; set; }

        private static ConcurrentStack<string>? pushedFolders;
        private static string? tempPathSubFolder;
        private static string? localApplicationDataPath;

        /// <summary>
        /// Flags used to specify options for generating a temporary file name.
        /// </summary>
        [Flags]
        public enum GenTempFileNameFlags
        {
            /// <summary>
            /// No special options are applied.
            /// </summary>
            None = 0,

            /// <summary>
            /// Deletes the file if it already exists.
            /// </summary>
            DeleteIfExists = 1,

            /// <summary>
            /// Creates an empty file with the generated name.
            /// </summary>
            CreateEmptyFile = 2,
        }

        private static bool UseWindowsDefaultTempPath
        {
            get
            {
                return App.IsWindowsOS && !UseAppSubFolderAsTempPath && TempPathOverride is null;
            }
        }

        /// <summary>
        /// Resets the temporary path configuration to use a unique subfolder for the current application.
        /// </summary>
        /// <remarks>Call this method to clear any previously set temporary path subfolder, ensuring that
        /// subsequent operations will generate a new unique subfolder
        /// for the application's temporary files. This can
        /// be useful when isolating temporary data after configuration changes.</remarks>
        public static void ResetTempPathUniquePerApp()
        {
            tempPathSubFolder = null;
        }

        /// <summary>
        /// Generates a unique temporary path for the application.
        /// </summary>
        /// <returns>
        /// A string containing the full path to a unique temporary directory
        /// for the application. The directory is created within the temporary
        /// folder returned by <see cref="GetTempPath"/>.
        /// </returns>
        public static string GetTempPathUniquePerApp(string? prefix = null)
        {
            var tempPath = GetTempPath();
            tempPathSubFolder ??= Guid.NewGuid().ToString("N");
            var result = Path.Combine(tempPath, $"{prefix}{tempPathSubFolder}");
            return result;
        }

        /// <summary>
        /// Combines the application's folder path with a specified relative file name to create a full file path.
        /// </summary>
        /// <remarks>Use this method to construct file paths for files stored within the application's
        /// designated folder. The returned path is platform-specific and depends on the application's folder
        /// location.</remarks>
        /// <param name="relativeFileName">The relative file name to append to the application's folder path.
        /// Cannot be null or contain invalid path
        /// characters.</param>
        /// <returns>A string containing the full file path that combines
        /// the application's folder and the specified relative
        /// file name.</returns>
        public static string GetFilePathInAppFolder(string relativeFileName)
        {
            string appFolder = GetAppFolder();
            string result = Path.Combine(appFolder, relativeFileName);
            return result;
        }

        /// <summary>
        /// Combines the current working directory with a specified relative
        /// file name to produce an absolute file path.
        /// </summary>
        /// <param name="relativeFileName">The name of the file, relative to the current working directory.
        /// Cannot be null or contain invalid path
        /// characters.</param>
        /// <returns>A string containing the absolute path to the specified file
        /// in the current working directory.</returns>
        public static string GetFilePathInCurrentFolder(string relativeFileName)
        {
            string currentFolder = Directory.GetCurrentDirectory();
            string result = Path.Combine(currentFolder, relativeFileName);
            return result;
        }

        /// <summary>
        /// Returns a subfolder path inside the system temporary directory.
        /// </summary>
        /// <param name="subFolder">
        /// Optional subfolder name to append to the temporary path.
        /// If <c>null</c>, the base temporary path is returned.
        /// </param>
        /// <returns>
        /// The full path to the specified subfolder within the temporary directory,
        /// or the base temporary path if no subfolder is provided.
        /// </returns>
        public static string GetTempPathSubFolder(string? subFolder = null)
        {
            var tempPath = GetTempPath();
            if (subFolder is null)
                return tempPath;
            var result = Path.Combine(tempPath, subFolder);
            return result;
        }

        /// <summary>
        /// Gets the full path to a temporary subdirectory named 'Alternet' within the system's temporary folder.
        /// </summary>
        /// <remarks>Use this method to obtain a dedicated temporary directory for storing files related
        /// to the Alternet application. The returned path is not guaranteed
        /// to exist; callers may need to create the
        /// directory before using it.</remarks>
        /// <returns>A string containing the full path to the 'Alternet' subdirectory
        /// inside the system's temporary directory.</returns>
        public static string GetTempPathWithAlternet()
        {
            var tempPath = GetTempPath();
            var result = Path.Combine(tempPath, "Alternet");
            return result;
        }

        /// <summary>
        /// Returns the path to the temporary folder.
        /// </summary>
        /// <returns>
        /// A string containing the path to the temporary folder.
        /// On Windows, it returns the path specified by the "TEMP" environment variable.
        /// On other operating systems, it returns a path within the application folder.
        /// </returns>
        public static string GetTempPath()
        {
            static string InternalGetTempPath()
            {
                if (TempPathOverride is not null)
                    return TempPathOverride;

                if (UseWindowsDefaultTempPath)
                {
                    var result = Environment.GetEnvironmentVariable("TEMP");

                    try
                    {
                        if (string.IsNullOrWhiteSpace(result) || !Directory.Exists(result))
                            result = Path.GetTempPath();

                        return result;
                    }
                    catch
                    {
                    }
                }

                if (App.IsMaui)
                {
                    var nullableResult = AssemblyUtils.MauiCacheDirectory.Value;
                    if (nullableResult is not null)
                        return nullableResult;
                }

                var tempPath = Path.Combine(GetAppFolder(), "Temp-2D0F8A068AEF46768911E8F58E6B424B");
                return tempPath;
            }

            try
            {
                var result = InternalGetTempPath();
                if (!Directory.Exists(result))
                    Directory.CreateDirectory(result);
                return result;
            }
            catch (Exception e)
            {
                BaseObject.Nop(e);
                return string.Empty;
            }
        }

        /// <summary>
        /// Generates a temporary file name in the temporary directory returned
        /// by <see cref="GetTempPath"/>.
        /// </summary>
        /// <returns>
        /// A string containing the full path of the temporary file name.
        /// The file is created as a zero-byte file on disk.
        /// </returns>
        public static string GetTempFileName()
        {
            if (UseWindowsDefaultTempPath)
            {
                return Path.GetTempFileName();
            }
            else
            {
                var path = GenTempFileName(
                    ".tmp",
                    GenTempFileNameFlags.DeleteIfExists | GenTempFileNameFlags.CreateEmptyFile);
                return path;
            }
        }

        /// <summary>
        /// Gets whether directory is empty (contains no files or sub-folders).
        /// </summary>
        /// <param name="path">Path to directory.</param>
        /// <returns></returns>
        public static bool DirectoryIsEmpty(string path) => !DirectoryHasEntries(path);

        /// <summary>
        /// Gets the path to the desktop directory for the current user.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> containing the full path to the desktop directory.
        /// </returns>
        public static string GetDesktopPath()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        }

        /// <summary>
        /// Gets the path to the user's Downloads folder.
        /// </summary>
        /// <returns>The full path to the Downloads folder as a string,
        /// or <see langword="null"/> if the path cannot be resolved.</returns>
        public static string GetDownloadsPath()
        {
            if (MswKnownFolders.TryResolvePath(MswKnownFolders.Downloads, out var path))
            {
                if (!string.IsNullOrEmpty(path))
                    return path;
            }

            string downloadsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads");

            return downloadsPath;
        }

        /// <summary>
        /// Gets the path to the user's Documents folder.
        /// </summary>
        /// <returns>The full path to the Documents folder as a string,
        /// or an empty string if the path cannot be resolved.</returns>
        public static string GetDocumentsPath()
        {
            if (MswKnownFolders.TryResolvePath(MswKnownFolders.Documents, out var path))
            {
                if (!string.IsNullOrEmpty(path))
                    return path;
            }

            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            return documentsPath;
        }

        /// <summary>
        /// Gets the path to the local application data directory for the current user.
        /// </summary>
        /// <remarks>By default, this property returns the path provided by the operating system for
        /// storing application data specific to the current user. Setting this property to a non-empty value overrides
        /// the default path. Setting it to null or an empty string resets the property to use the system
        /// default.</remarks>
        public static string LocalApplicationDataPath
        {
            get
            {
                return localApplicationDataPath
                    ??= Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                    localApplicationDataPath = value;
                localApplicationDataPath = null;
            }
        }

        /// <summary>
        /// Generates a unique filename in the user's Downloads folder based
        /// on the specified filename template.
        /// </summary>
        /// <remarks>This method ensures that the generated filename is unique by checking for conflicts
        /// in the Downloads folder. The filename template should be designed to allow for
        /// uniqueness, such as including
        /// placeholders for numbering.</remarks>
        /// <param name="fileNameTemplate">The template for the filename, which may include
        /// placeholders or a base name.  For example, "file_{0}.txt"
        /// can be used to generate filenames like "file_1.txt", "file_2.txt", etc.</param>
        /// <returns>A unique filename within the Downloads folder that does not conflict
        /// with existing files.</returns>
        public static string GenerateUniqueFilenameInDownloads(string fileNameTemplate)
        {
            var path = GetDownloadsPath();
            var result = GenerateUniqueFilename(path, fileNameTemplate);
            return result;
        }

        /// <summary>
        /// Generates a unique file name in the specified folder based on the provided
        /// file name template.
        /// </summary>
        /// <param name="pathToFolder">The path to the folder where the file will be created.</param>
        /// <param name="fileNameTemplate">The template for the file name,
        /// including extension.</param>
        /// <returns>
        /// A <see cref="string"/> containing a unique file name in the specified folder.
        /// </returns>
        public static string GenerateUniqueFilename(string pathToFolder, string fileNameTemplate)
        {
            string filePath = Path.Combine(pathToFolder, fileNameTemplate);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileNameTemplate);
            string fileExt = Path.GetExtension(fileNameTemplate);

            int counter = 1;
            while (File.Exists(filePath))
            {
                filePath = Path.Combine(pathToFolder, $"{fileNameWithoutExt}_{counter}{fileExt}");
                counter++;
            }

            return filePath;
        }

        /// <summary>
        /// Checks if the specified path has the given file extension.
        /// </summary>
        /// <param name="path">The path to check for the extension.</param>
        /// <param name="ext">The file extension to check for.</param>
        /// <param name="comparison">The StringComparison to use for the check.</param>
        /// <returns><c>true</c> if the path has the specified extension;
        /// otherwise, <c>false</c>.</returns>
        public static bool HasExtension(
            string? path,
            string ext,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(path))
                return false;
            var extension = Path.GetExtension(path);
            if (string.IsNullOrEmpty(extension))
                return false;
            return string.Equals(extension, ext, comparison);
        }

        /// <summary>
        /// Generates a file path on the desktop for the specified file name.
        /// </summary>
        /// <param name="fileNameWithoutPath">The name of the file without the path.</param>
        /// <param name="uniqueName">
        /// A boolean value indicating whether to generate a unique file name if
        /// a file with the same name already exists. Optional. Default is <c>false</c>.
        /// </param>
        /// <returns>
        /// A <see cref="string"/> containing the full file path on the desktop.
        /// </returns>
        public static string GenFilePathOnDesktop(string fileNameWithoutPath, bool uniqueName = false)
        {
            string result;

            if (uniqueName)
                result = GenerateUniqueFilename(GetDesktopPath(), fileNameWithoutPath);
            else
                result = Path.Combine(GetDesktopPath(), fileNameWithoutPath);

            return result;
        }

        /// <summary>
        /// Gets whether directory is not empty (contains files or sub-folders).
        /// </summary>
        /// <param name="path">Path to directory.</param>
        /// <returns></returns>
        public static bool DirectoryHasEntries(string path)
        {
            if (!Directory.Exists(path))
                return false;
            return Directory.EnumerateFileSystemEntries(path).Any();
        }

        /// <summary>
        /// Saves current directory path to memory and changes it to the specified path.
        /// Use <see cref="PopDirectory"/> to restore saved folder.
        /// This method does the same as console command "pushd".
        /// </summary>
        /// <param name="path">New current directory path.</param>
        public static void PushDirectory(string path)
        {
            pushedFolders ??= new();
            var current = Directory.GetCurrentDirectory();
            pushedFolders.Push(current);
            Directory.SetCurrentDirectory(path);
        }

        /// <summary>
        /// Restores current directory path previously saved with <see cref="PushDirectory"/>.
        /// This method does the same as console command "popd".
        /// </summary>
        public static void PopDirectory()
        {
            pushedFolders ??= new();
            if (pushedFolders.TryPop(out var path))
                Directory.SetCurrentDirectory(path);
            else
                throw new IOException("Invalid call to 'PopDirectory' without call to 'PushDirectory'");
        }

        /// <summary>
        /// Returns an absolute path from a relative path and a fully qualified base path.
        /// </summary>
        /// <param name="path">A relative path to concatenate to basePath.</param>
        /// <param name="basePath">The beginning of a fully qualified path. Path must exist.</param>
        /// <returns></returns>
        public static string GetFullPath(string path, string basePath)
        {
            var result = Path.GetFullPath(path, basePath);
            return result;
        }

        /// <summary>
        /// Returns the extension of a file path in the lower case without leading period.
        /// </summary>
        /// <param name="path">The file path from which to get the extension.</param>
        /// <returns>
        /// The extension of the specified path (without the period, "."), or
        /// an empty string if path does not have extension information.
        /// </returns>
        public static string GetExtensionLower(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            var result = System.IO.Path.GetExtension(path).Trim('.').ToLower();
            return result;
        }

        /// <summary>
        /// Returns directory separator char which is used in given path.
        /// </summary>
        /// <param name="path">Path in which directory separator
        /// char is searched.</param>
        /// <returns><see cref="Path.DirectorySeparatorChar"/> or
        /// <see cref="Path.AltDirectorySeparatorChar"/>.</returns>
        public static char ExtractDirectorySeparatorChar(string? path)
        {
            if (string.IsNullOrEmpty(path))
                return Path.DirectorySeparatorChar;

            if (path.Contains(Path.AltDirectorySeparatorChar))
                return Path.AltDirectorySeparatorChar;
            return Path.DirectorySeparatorChar;
        }

        /// <summary>
        /// Returns boolean value indicating whether path ends with
        /// directory separator char.
        /// </summary>
        /// <param name="path">Path which will be checked.</param>
        /// <returns><c>true</c> if path ends with directory separator char;
        /// <c>false</c> otherwise.</returns>
        public static bool EndsWithDirectorySeparator(string? path)
        {
            if (string.IsNullOrEmpty(path))
                return false;
            int index = path!.Length - 1;
            char c = path[index];
            if (c != Path.DirectorySeparatorChar)
                return c == Path.AltDirectorySeparatorChar;
            return true;
        }

        /// <summary>
        /// Gets sub-folder path in the application folder.
        /// </summary>
        /// <param name="subFolder">Name of the sub folder. If <c>null</c> or empty,
        /// the application folder is returned.</param>
        /// <param name="create">Specifies whether to create sub-folder if it doesn't exist.</param>
        /// <remarks>
        /// Application folder is combined with the <paramref name="subFolder"/>
        /// using <see cref="Path.Combine(string, string)"/>
        /// and converted to the full path using <see cref="Path.GetFullPath(string)"/>.
        /// If result path doesn't exist, an application folder is returned.
        /// </remarks>
        /// <returns></returns>
        public static string GetAppSubFolder(string? subFolder, bool create = false)
        {
            var appFolder = GetAppFolder();

            if (string.IsNullOrEmpty(subFolder))
                return appFolder;

            var result = Path.Combine(appFolder, subFolder);
            result = PathUtils.AddDirectorySeparatorChar(result);
            result = Path.GetFullPath(result);

            if (Directory.Exists(result))
                return result;
            else
            if (create)
            {
                Directory.CreateDirectory(result);
                return result;
            }

            return appFolder;
        }

        /// <summary>
        /// Gets path to the 'Temp' sub-folder of the application folder.
        /// </summary>
        /// <returns></returns>
        public static string GetTempAppSubFolder() => GetAppSubFolder("Temp", true);

        /// <summary>
        /// Returns path to the application folder.
        /// </summary>
        /// <returns><see cref="string"/> containing path to the application folder
        /// with directory separator char at the end.</returns>
        public static string GetAppFolder() => CommonUtils.GetAppFolder();

        /// <summary>
        /// Compares two specified paths by file name
        /// and returns an
        /// integer that indicates their relative position in the sort order.
        /// </summary>
        /// <param name="x">First item to compare.</param>
        /// <param name="y">Second item to compare.</param>
        /// <returns>
        /// A 32-bit signed integer that indicates the relationship between the two
        /// comparands. Result value less than 0 means that <paramref name="x"/> precedes
        /// <paramref name="y"/> in the sort order.
        /// Result value equal to 0 means <paramref name="x"/> occurs in the same
        /// position as <paramref name="y"/>
        /// in the sort order. Result value greater than 0 means that <paramref name="x"/> follows
        /// <paramref name="y"/> in the sort order.
        /// </returns>
        public static int CompareByFileName(string x, string y)
        {
            var xFileName = Path.GetFileName(x);
            var yFileName = Path.GetFileName(y);
            return string.Compare(xFileName, yFileName);
        }

        /// <summary>
        /// Creates file with the path and name of the executing assembly
        /// and with the specified extension.
        /// </summary>
        /// <param name="ext">Extension of the created file.</param>
        /// <param name="data">Created file data.</param>
        public static void CreateExecutingAssemblyWithNewExt(string ext, string data = "")
        {
            var s = GetExecutingAssemblyWithNewExt(ext);
            var streamWriter = File.CreateText(s);
            streamWriter.WriteLine(data);
            streamWriter.Close();
        }

        /// <summary>
        /// Gets file path and name of the executing assembly with the specified extension.
        /// </summary>
        /// <param name="ext">Extension to use.</param>
        /// <returns></returns>
        public static string GetExecutingAssemblyWithNewExt(string ext)
        {
            string sPath1 = App.ExecutingAssemblyLocation;
            string sPath2 = Path.ChangeExtension(sPath1, ext);
            return sPath2;
        }

        /// <summary>
        /// Removes file with path and name of the executing assembly with the specified extension.
        /// </summary>
        /// <param name="ext">Extension to use.</param>
        public static void RemoveExecutingAssemblyWithExt(string ext)
        {
            var s = GetExecutingAssemblyWithNewExt(ext);
            if (File.Exists(s))
                File.Delete(s);
        }

        /// <summary>
        /// Adds directory separator char to the path if it's needed. If path
        /// already has directory separator char at the end, no changes are
        /// performed.
        /// </summary>
        /// <param name="path">Path to which directory separator
        /// char will be added.</param>
        /// <returns><see cref="string"/> containing path with added
        /// directory separator char. </returns>
        /// <exception cref="ArgumentNullException">Path is null.</exception>
        public static string AddDirectorySeparatorChar(string? path)
        {
            if (path == null)
                throw new ArgumentNullException(nameof(path));
            path = path.TrimEnd();
            if (EndsWithDirectorySeparator(path))
                return path;
            return path + ExtractDirectorySeparatorChar(path);
        }

        /// <summary>
        /// Determines whether the specified URL has the given file name as its last segment,
        /// using the specified string comparison option.
        /// </summary>
        /// <remarks>If the URL does not contain a file name segment, the method returns false.</remarks>
        /// <param name="url">The URL to examine. Can be absolute or relative.</param>
        /// <param name="fileName">The file name to compare against the end of the URL. Cannot be null.</param>
        /// <param name="comparison">The string comparison option
        /// to use when comparing the file name. The default is
        /// StringComparison.OrdinalIgnoreCase.</param>
        /// <returns>true if the URL ends with the specified file name according to the comparison option;
        /// otherwise, false.</returns>
        public static bool UrlHasFileName(
            string url,
            string fileName,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            var ok = TryExtractFileNameFromUrl(url, out var extractedFileName);
            if (ok)
                return string.Equals(extractedFileName, fileName, comparison);
            return false;
        }

        /// <summary>
        /// Determines whether the last segment of the specified URL ends with the given file name,
        /// using the specified string comparison option.
        /// </summary>
        /// <remarks>If the URL does not contain a file name segment, the method returns false. The
        /// comparison is performed only on the file name portion of the URL, not the entire URL string.</remarks>
        /// <param name="url">The URL to examine. Can be absolute or relative.</param>
        /// <param name="fileName">The file name to compare against the end of the URL.
        /// Cannot be null or empty.</param>
        /// <param name="comparison">One of the enumeration values that specifies how
        /// the file name comparison is performed. The default is
        /// StringComparison.OrdinalIgnoreCase.</param>
        /// <returns>true if the URL ends with the specified file name according
        /// to the comparison option; otherwise, false.</returns>
        public static bool UrlEndsWithFileName(
            string? url,
            string fileName,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            var ok = TryExtractFileNameFromUrl(url, out var extractedFileName);
            if (ok)
                return extractedFileName.EndsWith(fileName, comparison);
            return false;
        }

        /// <summary>
        /// Tries to extract the file name from the given URL.
        /// The method returns <c>true</c> if the file name was successfully extracted;
        /// otherwise, it returns <c>false</c>.
        /// </summary>
        /// <param name="url">The URL from which to extract the file name.</param>
        /// <param name="fileName">When this method returns, contains the extracted file name if the
        /// extraction was successful; otherwise, an empty string.</param>
        /// <returns><c>true</c> if the file name was successfully extracted; otherwise, <c>false</c>.</returns>
        public static bool TryExtractFileNameFromUrl(string? url, out string fileName)
        {
            fileName = string.Empty;

            if (string.IsNullOrEmpty(url))
                return false;

            try
            {
                var uri = new Uri(url, UriKind.Absolute);

                string lastSegment = uri.Segments.Length > 0
                    ? uri.Segments[uri.Segments.Length - 1]
                    : uri.AbsolutePath;

                fileName = lastSegment.TrimEnd('/');
                return !string.IsNullOrEmpty(fileName);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Generates a temporary file name with the specified extension.
        /// </summary>
        /// <param name="extension">The file extension to use for the temporary file.</param>
        /// <param name="flags">Flags used to specify options for generating a temporary file name.</param>
        /// <returns>A string containing the full path of the generated temporary file name.</returns>
        public static string GenTempFileName(
            string extension = ".tmp",
            GenTempFileNameFlags flags = GenTempFileNameFlags.DeleteIfExists)
        {
            var tempPath = GetTempPath();
            var tempName = Guid.NewGuid().ToString("N");
            tempName = Path.ChangeExtension(tempName, extension);

            var result = Path.Combine(tempPath, tempName);

            if (flags.HasFlag(GenTempFileNameFlags.DeleteIfExists))
            {
                if (File.Exists(result))
                    File.Delete(result);
            }

            if (flags.HasFlag(GenTempFileNameFlags.CreateEmptyFile))
            {
                using FileStream fs = File.Create(result);
                fs.Flush();
                fs.Close();
            }

            return result;
        }

        /// <summary>
        /// Contains static methods that return common system folder paths and environment variables.
        /// </summary>
        public static class PathVariables
        {
            /// <summary>
            /// Gets the path to the user's profile directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the user's profile directory.</returns>
            public static string UserProfile(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            /// <summary>
            /// Gets the path to the user's desktop directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the user's desktop directory.</returns>
            public static string Desktop(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

            /// <summary>
            /// Gets the path to the user's documents directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the user's documents directory.</returns>
            public static string Documents(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            /// <summary>
            /// Gets the path to the user's application data directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the user's application data directory.</returns>
            public static string ApplicationData(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            /// <summary>
            /// Gets the path to the user's local application data directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the user's local application data directory.</returns>
            public static string LocalApplicationData(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            /// <summary>
            /// Gets the path to the user's common application data directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the user's common application data directory.</returns>
            public static string ProgramData(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

            /// <summary>
            /// Gets the path to the temporary directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the temporary directory.</returns>
            public static string Temp(object? context = null) =>
                Path.GetTempPath();

            /// <summary>
            /// Gets the path to the Windows directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the Windows directory.</returns>
            public static string Windows(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.Windows);

            /// <summary>
            /// Gets the path to the Program Files directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the Program Files directory.</returns>
            public static string ProgramFiles(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);

            /// <summary>
            /// Gets the path to the Program Files (x86) directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the Program Files (x86) directory.</returns>
            public static string ProgramFilesX86(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

            /// <summary>
            /// Gets the path to the Common Program Files directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the Common Program Files directory.</returns>
            public static string CommonProgramFiles(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles);

            /// <summary>
            /// Gets the path to the Common Program Files (x86) directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the Common Program Files (x86) directory.</returns>
            public static string CommonProgramFilesX86(object? context = null) =>
                Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFilesX86);

            /// <summary>
            /// Gets the path to the Public directory.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path to the Public directory.</returns>
            public static string Public(object? context = null) =>
                Environment.GetEnvironmentVariable("PUBLIC") ?? string.Empty;

            /// <summary>
            /// Gets the user name of the current user.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The user name of the current user.</returns>
            public static string UserName(object? context = null) =>
                Environment.UserName;

            /// <summary>
            /// Gets the computer name of the current machine.
            /// </summary>
            /// <param name="context">An optional context object.</param>
            /// <returns>The computer name of the current machine.</returns>
            public static string ComputerName(object? context = null) =>
                Environment.MachineName;

            /// <summary>
            /// Replaces variables in the specified path with their corresponding values
            /// from the <see cref="Variables"/> dictionary.
            /// </summary>
            /// <param name="path">The path containing variables to be replaced.</param>
            /// <param name="context">An optional context object.</param>
            /// <returns>The path with variables replaced by their corresponding values.</returns>
            public static string? Replace(string? path, object? context = null)
            {
                var result = StringUtils.MakeReplacements<object?>(path, Variables, context);
                return result;
            }

            /// <summary>
            /// Contains a dictionary of common path variables and their corresponding
            /// functions to retrieve their values.
            /// </summary>
            public static readonly BaseDictionary<string, Func<object?, string>?> Variables =
                new(StringComparer.OrdinalIgnoreCase)
                {
                    ["USERPROFILE"] = UserProfile,
                    ["DESKTOP"] = Desktop,
                    ["DOCUMENTS"] = Documents,
                    ["APPDATA"] = ApplicationData,
                    ["LOCALAPPDATA"] = LocalApplicationData,
                    ["PROGRAMDATA"] = ProgramData,
                    ["TEMP"] = Temp,
                    ["TMP"] = Temp,
                    ["WINDIR"] = Windows,
                    ["SYSTEMROOT"] = Windows,
                    ["PROGRAMFILES"] = ProgramFiles,
                    ["PROGRAMFILES(X86)"] = ProgramFilesX86,
                    ["COMMONPROGRAMFILES"] = CommonProgramFiles,
                    ["COMMONPROGRAMFILES(X86)"] = CommonProgramFilesX86,
                    ["PUBLIC"] = Public,
                    ["USERNAME"] = UserName,
                    ["COMPUTERNAME"] = ComputerName,
                };
        }
    }
}
