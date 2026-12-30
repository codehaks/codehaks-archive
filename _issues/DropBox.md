# DropBox: issues and pull requests

## Issue 1: Upload Progress Bar doesn't work!

closed, opened by mrgrayhat on 2019-10-28

hi @codehaks ,
Upload Progress Bar And send Progress doesn't work(upload progress signalR).
I checked other branches, the percentage of upload progress does not change
Can you check this out?

https://github.com/codehaks/DropBox/blob/a0ff240b886423ffa78ff3e72d51b406e962e6e4/DropBox/Views/Home/Upload.cshtml#L42

With Regard.

**codehaks, 2019-10-29:**

Tested again, It works perfectly on chrome

## Pull request 2: Bump LiteDB from 4.1.4 to 5.0.13 in /DropBox

open, opened by dependabot[bot] on 2023-02-24

Bumps [LiteDB](https://github.com/mbdavid/LiteDB) from 4.1.4 to 5.0.13.
<details>
<summary>Release notes</summary>
<p><em>Sourced from <a href="https://github.com/mbdavid/LiteDB/releases">LiteDB's releases</a>.</em></p>
<blockquote>
<h2>v5.0.13</h2>
<ul>
<li>Fix security vulnerability in deserialize bad json in .NET 4.5</li>
</ul>
<h2>v5.0.12</h2>
<ul>
<li>Made DiskWriterQueue more reliable so that it can handle multiple back calls better</li>
<li>Fix missing _type when serializing a covariant collection</li>
<li>Fix reload last index node after some page defrag</li>
<li>Replace ToUpper to ToUpperInvariant</li>
<li>Fix monitor transaction leaking</li>
<li>Fix minor bugs</li>
</ul>
<h2>v5.0.11</h2>
<h1>Bugfixes</h1>
<ul>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1275">#1275</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1772">#1772</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1956">#1956</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/2021">#2021</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/2023">#2023</a></li>
</ul>
<h2>v5.0.10</h2>
<h1>Bugfixes</h1>
<ul>
<li>Fix invalid multi-page CString reader</li>
<li>Fixed issue when checkpoint soft limit not applied for manual transaction</li>
</ul>
<h1>ENSURE in Release mode</h1>
<ul>
<li>This new 5.0.10 contains an adicional test layer called ENSURE used in all storage/cache layer. Until now, this tests was executed only in DEBUG mode but now we add into RELEASE mode too. If any ENSURE are violated a system exception will be throwed (prefix message &quot;LiteDB ENSURE:&quot;). This will better for detect and prevent data corruption database and much better diagnostics and bugfixes. Complex tests (like check if a byffer is empty) still run in DEBUG mode only to avoid performance down.</li>
</ul>
<h2>v5.0.9</h2>
<h1>Changes</h1>
<ul>
<li>The <code>LiteDatabase</code> ctor that takes a <code>Stream</code> for its data storage now takes another <code>Stream</code> as log storage. LiteDB can now be used with custom storage solutions (as long as it implements <code>Stream</code>).</li>
<li>Custom serializers and deserializers can now be used even with basic BSON types. This is useful if you don't want to lose precision when storing <code>DateTime</code>.</li>
</ul>
<h1>Bug fixes</h1>
<ul>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1684">#1684</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1685">#1685</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1695">#1695</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1701">#1701</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1735">#1735</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1740">#1740</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1754">#1754</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1761">#1761</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1774">#1774</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1777">#1777</a></li>
</ul>
<h2>v5.0.8</h2>
<h1>Bug fixes</h1>
<ul>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1630">#1630</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1633">#1633</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1636">#1636</a></li>
<li><a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/1638">#1638</a></li>
</ul>
<!-- raw HTML omitted -->
</blockquote>
<p>... (truncated)</p>
</details>
<details>
<summary>Commits</summary>
<ul>
<li><a href="https://github.com/mbdavid/LiteDB/commit/94473353f372c725d8266f78a00588ec37121931"><code>9447335</code></a> Update nuget package for 5.0.13</li>
<li><a href="https://github.com/mbdavid/LiteDB/commit/3f2d26165eecfbe3d0f98bd48133e3d4b09ded3d"><code>3f2d261</code></a> Merge branch 'master' of github.com:mbdavid/LiteDB</li>
<li><a href="https://github.com/mbdavid/LiteDB/commit/32d9eb8e2ee9ae005a9cacf4528ad7d33a8d6439"><code>32d9eb8</code></a> Setting version to 5.0.13</li>
<li><a href="https://github.com/mbdavid/LiteDB/commit/60223bd6bf9a76f2143a3ab3ab4b790a810215ae"><code>60223bd</code></a> Merge pull request <a href="https://github-redirect.dependabot.com/mbdavid/LiteDB/issues/2188">#2188</a> from Alex-451/patch-1</li>
<li><a href="https://github.com/mbdavid/LiteDB/commit/4382ff4dd0dd8b8b16a4e37dfd29727c5f70f93f"><code>4382ff4</code></a> Adding testing for Process object deserializaion rule</li>
<li><a href="https://github.com/mbdavid/LiteDB/commit/d72c6774e6a13de2cfcd7d477d3575efeb75c8f2"><code>d72c677</code></a> Fix object deserialization when type is not assignable</li>
<li><a href="https://github.com/mbdavid/LiteDB/commit/6d9ac6237ff8cae104a3c57a8de4ec55b4506e87"><code>6d9ac62</code></a> Change version to 5.0.12</li>
<li><a href="https://github.com/mbdavid/LiteDB/commit/98bb5bd6dec3b33a6f5955ec10f949947306b8d5"><code>98bb5bd</code></a> Fixed typos in LiteDatabase.cs</li>
<li><a href="https://github.com/mbdavid/LiteDB/commit/1e014473976c779e94dccad7664266c748b4e945"><code>1e01447</code></a> * Fixed index size length calculation on CollectionIndex.GetLength()</li>
<li><a href="https://github.com/mbdavid/LiteDB/commit/9010d7773e491837945761d8640e37647ee29d19"><code>9010d77</code></a> Merge branch 'master' of <a href="https://github.com/mbdavid/LiteDB">https://github.com/mbdavid/LiteDB</a></li>
<li>Additional commits viewable in <a href="https://github.com/mbdavid/LiteDB/compare/v4.1.4...v5.0.13">compare view</a></li>
</ul>
</details>
<br />


[![Dependabot compatibility score](https://dependabot-badges.githubapp.com/badges/compatibility_score?dependency-name=LiteDB&package-manager=nuget&previous-version=4.1.4&new-version=5.0.13)](https://docs.github.com/en/github/managing-security-vulnerabilities/about-dependabot-security-updates#about-compatibility-scores)

Dependabot will resolve any conflicts with this PR as long as you don't alter it yourself. You can also trigger a rebase manually by commenting `@dependabot rebase`.

[//]: # (dependabot-automerge-start)
[//]: # (dependabot-automerge-end)

---

<details>
<summary>Dependabot commands and options</summary>
<br />

You can trigger Dependabot actions by commenting on this PR:
- `@dependabot rebase` will rebase this PR
- `@dependabot recreate` will recreate this PR, overwriting any edits that have been made to it
- `@dependabot merge` will merge this PR after your CI passes on it
- `@dependabot squash and merge` will squash and merge this PR after your CI passes on it
- `@dependabot cancel merge` will cancel a previously requested merge and block automerging
- `@dependabot reopen` will reopen this PR if it is closed
- `@dependabot close` will close this PR and stop Dependabot recreating it. You can achieve the same result by closing it manually
- `@dependabot ignore this major version` will close this PR and stop Dependabot creating any more for this major version (unless you reopen the PR or upgrade to it yourself)
- `@dependabot ignore this minor version` will close this PR and stop Dependabot creating any more for this minor version (unless you reopen the PR or upgrade to it yourself)
- `@dependabot ignore this dependency` will close this PR and stop Dependabot creating any more for this dependency (unless you reopen the PR or upgrade to it yourself)
- `@dependabot use these labels` will set the current labels as the default for future PRs for this repo and language
- `@dependabot use these reviewers` will set the current reviewers as the default for future PRs for this repo and language
- `@dependabot use these assignees` will set the current assignees as the default for future PRs for this repo and language
- `@dependabot use this milestone` will set the current milestone as the default for future PRs for this repo and language

You can disable automated security fix PRs for this repo from the [Security Alerts page](https://github.com/codehaks/DropBox/network/alerts).

</details>
