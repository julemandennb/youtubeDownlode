using GithubCheck.Model;
using Octokit;
using System.Text.Json;

namespace GithubCheck
{
    public class CheckUpdate
    {
        private GitHubClient client;

        private string owner;

        private string repositoryName;

        public CheckUpdate(string name, string owner, string repositoryName)
        {
            client = new GitHubClient(new ProductHeaderValue(name));

            this.owner = owner;
            this.repositoryName = repositoryName;
        }

        public async Task<ReleaseObj> LastReleases()
        {

            IReadOnlyList<Release> releases = await GetReleases();
            var latest = releases[0];

            var json = JsonSerializer.Serialize(latest);

            ReleaseObj releasesobj = JsonSerializer.Deserialize<ReleaseObj>(json);

            return releasesobj;
        }

        public async Task<Release> FirstReleases(string owner, string repositoryName)
        {

            IReadOnlyList<Release> releases = await GetReleases();
            var latest = releases[releases.Count - 1];
            return latest;
        }

        private async Task<IReadOnlyList<Release>> GetReleases()
        {
            var releases = await this.client.Repository.Release.GetAll(this.owner, this.repositoryName);

            return releases;
        }
    }
}
