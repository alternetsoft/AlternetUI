using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Alternet.UI
{
    /// <summary>
    /// Provides utility methods for interacting with GitHub repositories,
    /// such as retrieving commit information.
    /// </summary>
    /// <remarks>This class includes methods that utilize the GitHub REST API to perform
    /// operations like fetching commit details. It is designed to handle common tasks
    /// related to GitHub repositories, facilitating
    /// easier integration with GitHub data.</remarks>
    public static class GitHubUtils
    {
        /// <summary>
        /// Retrieves commits from a GitHub repository within a specified time range.
        /// Handles pagination for repositories with many commits.
        /// </summary>
        /// <param name="owner">Repository owner.</param>
        /// <param name="repo">Repository name.</param>
        /// <param name="since">Start date (UTC).</param>
        /// <param name="until">End date (UTC). Defaults to current UTC time if null.</param>
        /// <param name="token">GitHub token for authenticated access.
        /// Optional for public repos.</param>
        /// <param name="branch">The branch name. If not specified, defaults to "master".</param>
        /// <returns>A collection of <see cref="CommitInfo"/> containing commit metadata.</returns>
        public static async Task<IEnumerable<CommitInfo>> GetCommitsAsync(
            string owner,
            string repo,
            DateTime since,
            DateTime? until = null,
            string? token = null,
            string? branch = null)
        {
            token ??= string.Empty;
            until ??= DateTime.UtcNow;

            using var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("CommitFetcher");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization
                    = new AuthenticationHeaderValue("Bearer", token);
            }

            var result = new List<CommitInfo>();
            int page = 1;
            const int perPage = 100;

            if (string.IsNullOrEmpty(branch))
                branch = "master";

            while (true)
            {
                string url = $"https://api.github.com/repos/{owner}/{repo}/commits" +
                             $"?sha={branch}&since={since:O}&until={until:O}&per_page={perPage}&page={page}";
                try
                {
                    var response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        AddError($"{response.StatusCode}: {errorContent}");
                        return result;
                    }

                    var json = await response.Content.ReadAsStringAsync();
                    var commits = JsonElement.Parse(json);

                    if (commits.GetArrayLength() == 0)
                        break;

                    foreach (var commit in commits.EnumerateArray())
                    {
                        result.Add(new CommitInfo(commit));
                    }

                    page++;
                }
                catch (HttpRequestException ex)
                {
                    AddError($"Request failed: {ex.Message}");
                }
                catch (Exception ex)
                {
                    AddError($"Unexpected error: {ex.Message}");
                }
            }

            return result;

            void AddError(string message)
            {
                result.Add(new CommitInfo { ErrorMessage = "[Error] " + message });
            }
        }

        /// <summary>
        /// Logs the commit history for the AlternetUI repository from the last 7 days.
        /// </summary>
        /// <remarks>This method retrieves and logs the SHA and message of each commit made
        /// to the AlternetUI repository within the past week.</remarks>
        public static void ShowCommitsForAlternetUI()
        {
            DialogFactory.AskByteAsync(
                "Days to look back",
                (days) =>
                {
                    DialogFactory.AskTextAsync(
                        "Alternet.UI branch (empty for master)",
                        async (branch) =>
                        {
                            await ShowCommitsForAlternetUI(days, branch);
                        });
                },
                7);
        }

        /// <summary>
        /// Displays a dialog showing the commits for the AlternetUI
        /// repository within the specified number of days.
        /// </summary>
        /// <remarks>This method retrieves commit data from the AlternetUI repository on GitHub and
        /// displays it in a dialog window. The dialog includes the
        /// commit details formatted as a string.</remarks>
        /// <param name="days">The number of days to look back from the
        /// current date to retrieve commits. Must be a positive integer.</param>
        /// <param name="branch">The name of the branch to filter commits by.
        /// If <see langword="null"/>, commits from the default branch are
        /// retrieved.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public static async Task ShowCommitsForAlternetUI(int days, string? branch = null)
        {
            var commits = await GetCommitsAsync(
                "alternetsoft",
                "AlternetUI",
                DateTime.UtcNow.AddDays(-days),
                token: null,
                branch: branch);

            var s = CommitsToString(commits);

            WindowWithMessageAndButton.ShowDialog(
                $"AlternetUI Commits in the Last {days} Days", s);
        }

        /// <summary>
        /// Retrieves a formatted string containing commit information
        /// for the AlternetUI repository from the past
        /// specified number of days.
        /// </summary>
        /// <param name="days">The number of days in the past to include commits.
        /// Must be a positive integer.</param>
        /// <param name="branch">The name of the branch to filter commits by.
        /// If null, the default branch is used.</param>
        /// <returns>A string containing the commit details for the specified
        /// time period and branch. The string will be empty if
        /// no commits are found.</returns>
        public static async Task<string> GetCommitsForAlternetUI(int days, string? branch = null)
        {
            var commits = await GetCommitsAsync(
                "alternetsoft",
                "AlternetUI",
                DateTime.UtcNow.AddDays(-days),
                token: null,
                branch: branch);

            var s = CommitsToString(commits);

            return s;
        }

        /// <summary>
        /// Saves the commit history for the AlternetUI repository from
        /// the past specified number of days to a
        /// timestamped text file in the current folder.
        /// </summary>
        /// <remarks>The file will be overwritten if a file with the same name already exists.</remarks>
        /// <param name="days">The number of days in the past from which to retrieve commit history.
        /// Must be a positive integer.</param>
        /// <param name="branch">The name of the branch to retrieve commits from.
        /// If null, the default branch is used.</param>
        /// <returns>The file path of the saved commit history text file.
        /// The file will be created in the current folder
        /// with a name in the format "AlternetUI_Commits_yyyyMMdd_HHmmss.txt".</returns>
        public static string SaveAlternetUICommitsToFile(int days, string? branch = null)
        {
            var s = GetCommitsForAlternetUI(days, branch).Result;
            var fileName = PathUtils.GetFilePathInCurrentFolder($"AlternetUI_Commits_{DateTime.UtcNow:yyyyMMdd_HHmmss}.txt");
            System.IO.File.WriteAllText(fileName, s);
            return fileName;
        }

        /// <summary>
        /// Converts a collection of <see cref="CommitInfo"/> to a formatted string.
        /// </summary>
        /// <param name="commits">The collection of commits.</param>
        /// <returns>A string representation of the commits.</returns>
        public static string CommitsToString(IEnumerable<CommitInfo> commits)
        {
            var sb = new StringBuilder();
            foreach (var commit in commits)
            {
                sb.AppendLine($"{commit.Message}");
                sb.AppendLine(LogUtils.SectionSeparator);
            }

            return sb.ToString();
        }

        /// <summary>
        /// Represents information about a commit in a version control system.
        /// </summary>
        /// <remarks>This class provides basic details about a commit, including its SHA identifier and
        /// commit message.</remarks>
        public class CommitInfo
        {
            /// <summary>
            /// Represents information about a commit, encapsulated in a JSON element.
            /// </summary>
            /// <param name="element">The JSON element containing commit information.
            /// Can be <see langword="null"/> if no data is available.</param>
            public CommitInfo(JsonElement? element)
            {
                Element = element;
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="CommitInfo"/> class.
            /// </summary>
            public CommitInfo()
            {
            }

            /// <summary>
            /// Gets the SHA-1 hash value.
            /// </summary>
            public string? Sha
            {
                get
                {
                    var sha = Element?.GetProperty("sha").GetString();
                    return sha;
                }
            }

            /// <summary>
            /// Gets the message associated with the commit.
            /// </summary>
            public string? Message
            {
                get
                {
                    var message = Element?.GetProperty("commit").GetProperty("message").GetString();
                    return message;
                }
            }

            /// <summary>
            /// Gets or sets the error message associated with the current operation or state.
            /// </summary>
            public string? ErrorMessage { get; set; }

            /// <summary>
            /// Gets or sets the JSON element associated with this instance.
            /// </summary>
            public JsonElement? Element { get; set; }

            /// <summary>
            /// Gets a value indicating whether the current state represents an error.
            /// </summary>
            public bool IsError => !string.IsNullOrEmpty(ErrorMessage);
        }
    }
}
