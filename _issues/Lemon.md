# Lemon: issues and pull requests

## Issue 1: در هر ریکوست اجرا میشود ؟

closed, opened by behroozbc on 2020-05-10

https://github.com/codehaks/Lemon/blob/1aacd7072ea4472a9facdf56e3c34d72c1df700d/src/Portal.Application/Common/CommitCommandPostProcessor.cs#L24
با سلام 
من در حال دیدن اموزش DDD شما هستم برای یه سوالی پیش اومدش 
این در هر ریکوستی که به MediatR داده میشود اجرا میشود ؟
مثال کوری های که فقط برای گرفتن اطلاعات از دیتابیس هستند هم اجرا میشود  

**codehaks, 2020-05-10:**

بله اجرا میشه 
برای حل این مشکل چند کار میشه انجام داد
اول تزریق وابستگی برای هر کامند جداگانه انجام بشه و فقط برای اونهایی که عملیات ذخیر دارن این رفتار اضافه بشه

دوم با استفاده از یک اینترفیس کامندهایی که قرار چیزی کامیت کنن رو مشخص کنیم و درون پست پروسسور چک کنیم که از همین روش کد تغییر کرد در برنچ 18 کامیت شد

## Issue 2: مکان پوشه Migrations

open, opened by behroozbc on 2020-05-11

سلام 
مکان پوشه Migrations بهتر نیست در Persistence باشه ؟
به صورت Persistence\Migrations

**codehaks, 2020-05-11:**

مکان پوشه رو میشه با استفاده از 
Add-migration
تنظیم کرد اما از نظر من این پوشه دور ریختنی هست و لازم نیست براش برنامه ریزی خاصی انجام داد


## Pull request 3: Bump AutoMapper from 9.0.0 to 16.1.1

closed, opened by dependabot[bot] on 2026-03-14

Updated [AutoMapper](https://github.com/LuckyPennySoftware/AutoMapper) from 9.0.0 to 16.1.1.

<details>
<summary>Release notes</summary>

_Sourced from [AutoMapper's releases](https://github.com/LuckyPennySoftware/AutoMapper/releases)._

## 16.1.1

## What's Changed
* Better async handling of license validation; fixes #​4612 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4613
* More artifacts for builds (test results and SBOM) by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4615
* Update Microsoft.Sbom.DotNetTool to 4.1.5 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4616

## Security

Fixed an issue where certain cyclic or self-referential object graphs could trigger uncontrolled recursion during mapping, potentially resulting in stack exhaustion and denial of service.

Applications that process untrusted or attacker-controlled object graphs through affected mapping paths may be impacted.

Users should upgrade to this release.

Security advisory: GHSA-rvv3-g6hj-g44x

Thanks to @​bluefossa for responsibly disclosing this issue.


**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v16.1.0...v16.1.1

## 16.1.0

## What's Changed
* Add Debug and Release build configurations to slnx by @​Copilot in https://github.com/LuckyPennySoftware/AutoMapper/pull/4590
* Migrating to slnx by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4589
* Allow disabling of polymorphic LINQ mapping by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4596
* Fix duplicate BOM in ServiceCollectionExtensions.cs by @​Copilot in https://github.com/LuckyPennySoftware/AutoMapper/pull/4600
* Fix review feedback: double semicolon, DI condition integration test, docs example by @​Copilot in https://github.com/LuckyPennySoftware/AutoMapper/pull/4601
* Adding DI-enabled conditions and pre-conditions; updated docs accordi… by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4599
* Adding support for DI-enabled destination factories. by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4603
* Correctly converting nullables for MapAtRuntime; fixes #​4597 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4604
* Correctly handling consecutive uppercase characters; fixes #​4593 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4605
* Wrapping the exception to provide better feedback to the user; fixes … by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4606
* Fixing bug around order of open generic registration by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4607
* Adding perpetual licensing by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4608

## New Contributors
* @​Copilot made their first contribution in https://github.com/LuckyPennySoftware/AutoMapper/pull/4590

**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v16.0.0...v16.1.0

## 16.0.0

## What's Changed
* Fix release pipelines by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4583
* Adding support for .NET 10 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4586


**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v15.1.0...v16.0.0

## 16.0.0-beta-1

## What's Changed
* Fix release pipelines by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4583
* Adding support for .NET 10 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4586

**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v15.1.0...v16.0.0-beta-1

This release is a beta release that introduces .NET 10 support and package signing. Signed packages means going forward packages can be validated against trusted authorities that the package has been published by Lucky Penny Software and not tampered with.

## 15.1.0

## What's Changed
* remove Microsoft.SourceLink.GitHub by @​SimonCropp in https://github.com/LuckyPennySoftware/AutoMapper/pull/4555
* Direct .NET 4.x support by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4569
* Bumping the JsonWebTokens because of GHSA-8g4q-xg66-9fp4; fixes #​4575 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4576
* Provide better exceptions for errors when building the mapping plan by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4577
* Adding docs for license configuration by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4581
* Updating refs to fix missing method issue by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4582

## New Contributors
* @​SimonCropp made their first contribution in https://github.com/LuckyPennySoftware/AutoMapper/pull/4555

**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v15.0.1...v15.1.0

## 15.0.1

## What's Changed
* Removing public signing; fixes #​4545 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4552
* Adding back missing overloads and reverting registering behavior by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4554


**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v15.0.0...v15.0.1

This release supersedes the 15.0.0 release, reverting behavior and overloads so that the `AddAutoMapper` overloads separate the "scanning for maps" from the "scanning for dependencies". Unfortunately it's not really possible to combine these two together.

This also fixes a critical bug in #​4545 that does not work with .NET 4.x applications (as intended).

Because of this, the 15.0.0 will be delisted because of the breaking changes there.

## 15.0.0

**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v14.0.0...v15.0.0

* Added support for .NET Standard 2.0
* Requiring license key
* Moving from MIT license to dual commercial/OSS license

To set your license key:

```csharp
services.AddAutoMapper(cfg => {
    cfg.LicenseKey = "<License key here>";
});
```

This also introduced a breaking change with `MapperConfiguration` requiring an `ILoggerFactory` for logging purposes:

```csharp
public MapperConfiguration(MapperConfigurationExpression configurationExpression, ILoggerFactory loggerFactory)
```

Registering AutoMapper with `services.AddAutoMapper` will automatically supply this parameter. Otherwise you'll need to supply the logger factory.

You can obtain your license key at [AutoMapper.io](https://automapper.io)

## 14.0.0

## What's Changed
* Reverted the nullable annotations by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4390
* Fix polymorphic mapping when some derived types have explicit mappings and others do not by @​kev-andrews in https://github.com/AutoMapper/AutoMapper/pull/4402
* The default naming conventions for a profile should come from the glo… by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4428
* Fix Issue #​4502 - Confusing exception when trying to map types with … by @​Biotronic in https://github.com/AutoMapper/AutoMapper/pull/4503
* Target .net 8 and seal more classes by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4474
* Target .Net 9 in tests by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4507
* Changed lock-threads parameters by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4516
* Don't throw and catch on validation by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4526

## New Contributors
* @​kev-andrews made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4402
* @​Biotronic made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4503

**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v13.0.1...v14.0.0

## 13.0.1

## What's Changed
* Updating to latest template from readthedocs.io by @​jbogard in https://github.com/AutoMapper/AutoMapper/pull/4380
* Remove Microsoft.CSharp nuget dependency by @​Romfos in https://github.com/AutoMapper/AutoMapper/pull/4381
* We build for .net 6 now by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4382
* Revert "nullable annotations for the runtime public API" by @​jbogard in https://github.com/AutoMapper/AutoMapper/pull/4388

## New Contributors
* @​Romfos made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4381

**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v13.0.0...v13.0.1

## 13.0.0

## What's Changed
* Emphasized the ProjectTo method call location by @​jbogard in https://github.com/AutoMapper/AutoMapper/pull/4105
* Target .NET 6 by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4202
* Add the DI code by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4278
* Support mapping of polymorphic collection with abstract parent type by @​kvpt in https://github.com/AutoMapper/AutoMapper/pull/4304
* Constructor mapping inheritance by @​rubengonzalezlodeiro in https://github.com/AutoMapper/AutoMapper/pull/4314
* Add integration test case by @​kvpt in https://github.com/AutoMapper/AutoMapper/pull/4320
* add options to disable and override ExplicitExpansion by @​Angelinsky7 in https://github.com/AutoMapper/AutoMapper/pull/4327
* ProjectTo runtime polymorphic mapping with Include/IncludeBase by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4280

## New Contributors
* @​kvpt made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4304
* @​rubengonzalezlodeiro made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4314
* @​Angelinsky7 made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4327

**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v12.0.1...v13.0.0

## 12.0.1

## What's Changed
* Don't mention a specific upgrade guide anymore by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4078
* Null source member should overwrite existing destination member by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4083
* Only consider explicitly included maps by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4097
* Only dotnet test is needed by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4197


**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v12.0.0...v12.0.1

## 12.0.0

## What's Changed
* Prefer derived interfaces by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/3887
* Converting integration tests to EF Core by @​jbogard in https://github.com/AutoMapper/AutoMapper/pull/3881
* Use TypePair.ContainsGenericParameters by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/3918
* allow building on Linux (and probably macOS) by @​adamralph in https://github.com/AutoMapper/AutoMapper/pull/3938
* Continue chaining after AsProxy by @​korser1 in https://github.com/AutoMapper/AutoMapper/pull/3895
* chore: Set permissions for GitHub actions by @​naveensrinivasan in https://github.com/AutoMapper/AutoMapper/pull/3987
* Suppress generic constraint exceptions in GetPublicNoArgExtensionMethods by @​stephentoub in https://github.com/AutoMapper/AutoMapper/pull/3999
* Default implementation for GetSubQueryMarker by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/3920
* install command from cli is added in README.md by @​nameson2672 in https://github.com/AutoMapper/AutoMapper/pull/3982
* Consider member value resolvers and value converters for source valid… by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4011
* Use Enum.Parse<TEnum> by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4032

## New Contributors
* @​naveensrinivasan made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/3987
* @​stephentoub made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/3999
* @​nameson2672 made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/3982

**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v11.0.1...v12.0.0
**Upgrade Guide**: https://docs.automapper.org/en/latest/12.0-Upgrade-Guide.html

## 11.0.1


As part of this release we had [10 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=41&state=closed) closed.


__Bugs__
- [__#​3870__](https://github.com/AutoMapper/AutoMapper/pull/3870) Handle identity lambda resolvers with ProjectTo subquery
- [__#​3869__](https://github.com/AutoMapper/AutoMapper/issues/3869) v11 InvalidOperationException: Stack Empty on mapping which used to generate a subquery
- [__#​3856__](https://github.com/AutoMapper/AutoMapper/pull/3856) Allow non-public Enumerator.Current
- [__#​3821__](https://github.com/AutoMapper/AutoMapper/pull/3821) Assign collections we can't handle 
- [__#​3820__](https://github.com/AutoMapper/AutoMapper/issues/3820) StackOverflowException when using JObject.Parse
- [__#​3818__](https://github.com/AutoMapper/AutoMapper/pull/3818) Return the first method we find
- [__#​3817__](https://github.com/AutoMapper/AutoMapper/issues/3817) Calling IMapper.Map with an OrderBy causes an AmbiguousMatchException to be thrown

__Improvements/Features__
- [__#​3874__](https://github.com/AutoMapper/AutoMapper/pull/3874) Fix EF6 relationships and Id initialization
- [__#​3839__](https://github.com/AutoMapper/AutoMapper/pull/3839) Add AsProxy property to AutoMapAttribute
- [__#​3830__](https://github.com/AutoMapper/AutoMapper/pull/3830) Adding information to exception message; Addresses #​3828

## Where to get it
You can download this release from [nuget](https://www.nuget.org/packages/automapper/)


## 11.0.0

[The upgrade guide](https://docs.automapper.org/en/latest/11.0-Upgrade-Guide.html).

As part of this release we had [17 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=39&state=closed) closed.


__Bugs__
- [__#​3676__](https://github.com/AutoMapper/AutoMapper/issues/3676) Error when using nullables with an implicit conversion operation.
- [__#​3595__](https://github.com/AutoMapper/AutoMapper/issues/3595) Open Generics with base generic
- [__#​3565__](https://github.com/AutoMapper/AutoMapper/pull/3565) Evaluate Conditional Expressions for projections with subqueries
- [__#​3563__](https://github.com/AutoMapper/AutoMapper/issues/3563) Query projection with subquery can generate non-compiling expression
- [__#​3523__](https://github.com/AutoMapper/AutoMapper/issues/3523) Multiple source matches for a destination property
- [__#​3516__](https://github.com/AutoMapper/AutoMapper/issues/3516) Static field requires null instance, non-static field requires non-null instance

__Improvements/Features__
- [__#​3723__](https://github.com/AutoMapper/AutoMapper/pull/3723) Inherited source operators support for ConversionOperatorMapper
- [__#​3613__](https://github.com/AutoMapper/AutoMapper/pull/3613) Map closed to ienumerable generic destination
- [__#​3605__](https://github.com/AutoMapper/AutoMapper/pull/3605) Generic destination value resolver
- [__#​3596__](https://github.com/AutoMapper/AutoMapper/pull/3596) 11.0 upgrade guide
- [__#​3593__](https://github.com/AutoMapper/AutoMapper/issues/3593) InvalidCastException with multi-dimensional arrays
- [__#​3537__](https://github.com/AutoMapper/AutoMapper/issues/3537) CreateProjection
- [__#​3532__](https://github.com/AutoMapper/AutoMapper/issues/3532) IncludeBase is ignored when ForAllOtherMembers are used
- [__#​3526__](https://github.com/AutoMapper/AutoMapper/issues/3526) Expression of type 'TInterface' cannot be used for parameter of type 'TConcrete' (Parameter 'arg1')
- [__#​3518__](https://github.com/AutoMapper/AutoMapper/pull/3518) Global pre and postfixes
- [__#​3510__](https://github.com/AutoMapper/AutoMapper/issues/3510) Unable to map byte[] or byte[]? (nullable byte[]) using AutoMapper ForCtorParam function
- [__#​3504__](https://github.com/AutoMapper/AutoMapper/pull/3504) Separate internal APIs

## Where to get it
You can download this release from [nuget](https://www.nuget.org/packages/automapper/)


## 10.1.1

As part of this release we had [3 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=40&state=closed) closed.


__Bugs__
- [__#​3520__](https://github.com/AutoMapper/AutoMapper/pull/3520) NonNullableToNullable
- [__#​3519__](https://github.com/AutoMapper/AutoMapper/issues/3519) InvalidProgramException with ProjectTo and nullable ints
- [__#​3517__](https://github.com/AutoMapper/AutoMapper/issues/3517) Operation could destabilize the runtime with ProjectTo and NHibernate


## 10.1.0

As part of this release we had [6 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=38&state=closed) closed.


__Bugs__
- [__#​3490__](https://github.com/AutoMapper/AutoMapper/pull/3490) Ignore static constructors
- [__#​3458__](https://github.com/AutoMapper/AutoMapper/pull/3458) Null destination value type with mapper
- [__#​3453__](https://github.com/AutoMapper/AutoMapper/pull/3453) Mapping with struct destination

__Improvements/Features__
- [__#​3509__](https://github.com/AutoMapper/AutoMapper/pull/3509) Update 10.0-Upgrade-Guide.md
- [__#​3487__](https://github.com/AutoMapper/AutoMapper/pull/3487) Trim keys when mapping from dictionaries
- [__#​3473__](https://github.com/AutoMapper/AutoMapper/pull/3473) Issue 3422 ExplicitExpansion

## Where to get it
You can download this release from [nuget](https://www.nuget.org/packages/automapper/)


## 10.0.0


https://docs.automapper.org/en/latest/10.0-Upgrade-Guide.html

As part of this release we had [30 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=37&state=closed) closed.


__Bugs__
- [__#​3413__](https://github.com/AutoMapper/AutoMapper/pull/3413) Enable ForAllMaps to work with ForCtorParam
- [__#​3334__](https://github.com/AutoMapper/AutoMapper/pull/3334) The source type must be assignable to the type of the transformation

__Improvements/Features__
- [__#​3451__](https://github.com/AutoMapper/AutoMapper/pull/3451) Update 10.0-Upgrade-Guide.md
- [__#​3448__](https://github.com/AutoMapper/AutoMapper/pull/3448) 10.0 upgrade guide and some refactorings
- [__#​3443__](https://github.com/AutoMapper/AutoMapper/pull/3443) Links to more ReadableExpressions resources
- [__#​3438__](https://github.com/AutoMapper/AutoMapper/pull/3438) Clean up Mapper and friends
- [__#​3437__](https://github.com/AutoMapper/AutoMapper/pull/3437) AllowNull overrides per member AllowNullDestinationValues/Collections
- [__#​3424__](https://github.com/AutoMapper/AutoMapper/pull/3424) Allow any expression with IncludeMembers
- [__#​3415__](https://github.com/AutoMapper/AutoMapper/pull/3415) Exclude some public members from api checks
- [__#​3411__](https://github.com/AutoMapper/AutoMapper/pull/3411) EF Core; generalize constructor mapping for ProjectTo
- [__#​3408__](https://github.com/AutoMapper/AutoMapper/pull/3408) Update Open-Generics.md
- [__#​3405__](https://github.com/AutoMapper/AutoMapper/pull/3405) Improve cycle detection with inheritance
- [__#​3403__](https://github.com/AutoMapper/AutoMapper/pull/3403) Example for setting up DI for Catel.IoC
- [__#​3401__](https://github.com/AutoMapper/AutoMapper/pull/3401) Matching source values should override constructor parameters default…
- [__#​3400__](https://github.com/AutoMapper/AutoMapper/pull/3400) ExactMatchNamingConvention
- [__#​3396__](https://github.com/AutoMapper/AutoMapper/pull/3396) Only check simple member expressions for source members
- [__#​3393__](https://github.com/AutoMapper/AutoMapper/pull/3393) Avoid collections with null values when reaching max depth
- [__#​3387__](https://github.com/AutoMapper/AutoMapper/pull/3387) Non generic member transformer
- [__#​3379__](https://github.com/AutoMapper/AutoMapper/pull/3379) ProjectTo does not load expanded child collections.
- [__#​3374__](https://github.com/AutoMapper/AutoMapper/pull/3374) Generic value resolvers
- [__#​3373__](https://github.com/AutoMapper/AutoMapper/pull/3373) String based MapFrom for constructors
- [__#​3368__](https://github.com/AutoMapper/AutoMapper/pull/3368) Map read-only collections by default
- [__#​3356__](https://github.com/AutoMapper/AutoMapper/pull/3356) Reverse naming conventions for reverse maps by default
- [__#​3349__](https://github.com/AutoMapper/AutoMapper/pull/3349) Allow recursive queries
- [__#​3347__](https://github.com/AutoMapper/AutoMapper/pull/3347) Add brief documentation for 8.1.1 upgrade
- [__#​3337__](https://github.com/AutoMapper/AutoMapper/pull/3337) Attribute-based reverse mapping with SourceMemberAttribute
- [__#​3336__](https://github.com/AutoMapper/AutoMapper/pull/3336) Reverse the string based MapFrom
- [__#​3319__](https://github.com/AutoMapper/AutoMapper/pull/3319) Update Expression-Translation-(UseAsDataSource).md
- [__#​3314__](https://github.com/AutoMapper/AutoMapper/pull/3314) Fix .NET standard link on docs homepage
- [__#​3306__](https://github.com/AutoMapper/AutoMapper/pull/3306) Update Flattening.md

## Where to get it
You can download this release from [nuget](https://www.nuget.org/packages/automapper/)


Commits viewable in [compare view](https://github.com/LuckyPennySoftware/AutoMapper/compare/v9.0.0...v16.1.1).
</details>

[![Dependabot compatibility score](https://dependabot-badges.githubapp.com/badges/compatibility_score?dependency-name=AutoMapper&package-manager=nuget&previous-version=9.0.0&new-version=16.1.1)](https://docs.github.com/en/github/managing-security-vulnerabilities/about-dependabot-security-updates#about-compatibility-scores)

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
- `@dependabot show <dependency name> ignore conditions` will show all of the ignore conditions of the specified dependency
- `@dependabot ignore this major version` will close this PR and stop Dependabot creating any more for this major version (unless you reopen the PR or upgrade to it yourself)
- `@dependabot ignore this minor version` will close this PR and stop Dependabot creating any more for this minor version (unless you reopen the PR or upgrade to it yourself)
- `@dependabot ignore this dependency` will close this PR and stop Dependabot creating any more for this dependency (unless you reopen the PR or upgrade to it yourself)
You can disable automated security fix PRs for this repo from the [Security Alerts page](https://github.com/codehaks/Lemon/network/alerts).

</details>

**dependabot[bot], 2026-03-16:**

Superseded by #4.

## Pull request 4: Bump AutoMapper from 9.0.0 to 15.1.1

open, opened by dependabot[bot] on 2026-03-16

Updated [AutoMapper](https://github.com/LuckyPennySoftware/AutoMapper) from 9.0.0 to 15.1.1.

<details>
<summary>Release notes</summary>

_Sourced from [AutoMapper's releases](https://github.com/LuckyPennySoftware/AutoMapper/releases)._

## 15.1.1

## What's Changed
* docs: Document duplicate license message behavior and fixes by @​Copilot in https://github.com/LuckyPennySoftware/AutoMapper/pull/4617

## Security

Fixed an issue where certain cyclic or self-referential object graphs could trigger uncontrolled recursion during mapping, potentially resulting in stack exhaustion and denial of service.

Applications that process untrusted or attacker-controlled object graphs through affected mapping paths may be impacted.

Users should upgrade to this release.

Security advisory: GHSA-rvv3-g6hj-g44x

Thanks to @​skdishansachin for responsibly disclosing this issue.

**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v16.1.1...v15.1.1

## 15.1.0

## What's Changed
* remove Microsoft.SourceLink.GitHub by @​SimonCropp in https://github.com/LuckyPennySoftware/AutoMapper/pull/4555
* Direct .NET 4.x support by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4569
* Bumping the JsonWebTokens because of GHSA-8g4q-xg66-9fp4; fixes #​4575 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4576
* Provide better exceptions for errors when building the mapping plan by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4577
* Adding docs for license configuration by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4581
* Updating refs to fix missing method issue by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4582

## New Contributors
* @​SimonCropp made their first contribution in https://github.com/LuckyPennySoftware/AutoMapper/pull/4555

**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v15.0.1...v15.1.0

## 15.0.1

## What's Changed
* Removing public signing; fixes #​4545 by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4552
* Adding back missing overloads and reverting registering behavior by @​jbogard in https://github.com/LuckyPennySoftware/AutoMapper/pull/4554


**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v15.0.0...v15.0.1

This release supersedes the 15.0.0 release, reverting behavior and overloads so that the `AddAutoMapper` overloads separate the "scanning for maps" from the "scanning for dependencies". Unfortunately it's not really possible to combine these two together.

This also fixes a critical bug in #​4545 that does not work with .NET 4.x applications (as intended).

Because of this, the 15.0.0 will be delisted because of the breaking changes there.

## 15.0.0

**Full Changelog**: https://github.com/LuckyPennySoftware/AutoMapper/compare/v14.0.0...v15.0.0

* Added support for .NET Standard 2.0
* Requiring license key
* Moving from MIT license to dual commercial/OSS license

To set your license key:

```csharp
services.AddAutoMapper(cfg => {
    cfg.LicenseKey = "<License key here>";
});
```

This also introduced a breaking change with `MapperConfiguration` requiring an `ILoggerFactory` for logging purposes:

```csharp
public MapperConfiguration(MapperConfigurationExpression configurationExpression, ILoggerFactory loggerFactory)
```

Registering AutoMapper with `services.AddAutoMapper` will automatically supply this parameter. Otherwise you'll need to supply the logger factory.

You can obtain your license key at [AutoMapper.io](https://automapper.io)

## 14.0.0

## What's Changed
* Reverted the nullable annotations by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4390
* Fix polymorphic mapping when some derived types have explicit mappings and others do not by @​kev-andrews in https://github.com/AutoMapper/AutoMapper/pull/4402
* The default naming conventions for a profile should come from the glo… by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4428
* Fix Issue #​4502 - Confusing exception when trying to map types with … by @​Biotronic in https://github.com/AutoMapper/AutoMapper/pull/4503
* Target .net 8 and seal more classes by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4474
* Target .Net 9 in tests by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4507
* Changed lock-threads parameters by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4516
* Don't throw and catch on validation by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4526

## New Contributors
* @​kev-andrews made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4402
* @​Biotronic made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4503

**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v13.0.1...v14.0.0

## 13.0.1

## What's Changed
* Updating to latest template from readthedocs.io by @​jbogard in https://github.com/AutoMapper/AutoMapper/pull/4380
* Remove Microsoft.CSharp nuget dependency by @​Romfos in https://github.com/AutoMapper/AutoMapper/pull/4381
* We build for .net 6 now by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4382
* Revert "nullable annotations for the runtime public API" by @​jbogard in https://github.com/AutoMapper/AutoMapper/pull/4388

## New Contributors
* @​Romfos made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4381

**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v13.0.0...v13.0.1

## 13.0.0

## What's Changed
* Emphasized the ProjectTo method call location by @​jbogard in https://github.com/AutoMapper/AutoMapper/pull/4105
* Target .NET 6 by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4202
* Add the DI code by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4278
* Support mapping of polymorphic collection with abstract parent type by @​kvpt in https://github.com/AutoMapper/AutoMapper/pull/4304
* Constructor mapping inheritance by @​rubengonzalezlodeiro in https://github.com/AutoMapper/AutoMapper/pull/4314
* Add integration test case by @​kvpt in https://github.com/AutoMapper/AutoMapper/pull/4320
* add options to disable and override ExplicitExpansion by @​Angelinsky7 in https://github.com/AutoMapper/AutoMapper/pull/4327
* ProjectTo runtime polymorphic mapping with Include/IncludeBase by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4280

## New Contributors
* @​kvpt made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4304
* @​rubengonzalezlodeiro made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4314
* @​Angelinsky7 made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/4327

**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v12.0.1...v13.0.0

## 12.0.1

## What's Changed
* Don't mention a specific upgrade guide anymore by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4078
* Null source member should overwrite existing destination member by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4083
* Only consider explicitly included maps by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4097
* Only dotnet test is needed by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4197


**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v12.0.0...v12.0.1

## 12.0.0

## What's Changed
* Prefer derived interfaces by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/3887
* Converting integration tests to EF Core by @​jbogard in https://github.com/AutoMapper/AutoMapper/pull/3881
* Use TypePair.ContainsGenericParameters by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/3918
* allow building on Linux (and probably macOS) by @​adamralph in https://github.com/AutoMapper/AutoMapper/pull/3938
* Continue chaining after AsProxy by @​korser1 in https://github.com/AutoMapper/AutoMapper/pull/3895
* chore: Set permissions for GitHub actions by @​naveensrinivasan in https://github.com/AutoMapper/AutoMapper/pull/3987
* Suppress generic constraint exceptions in GetPublicNoArgExtensionMethods by @​stephentoub in https://github.com/AutoMapper/AutoMapper/pull/3999
* Default implementation for GetSubQueryMarker by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/3920
* install command from cli is added in README.md by @​nameson2672 in https://github.com/AutoMapper/AutoMapper/pull/3982
* Consider member value resolvers and value converters for source valid… by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4011
* Use Enum.Parse<TEnum> by @​lbargaoanu in https://github.com/AutoMapper/AutoMapper/pull/4032

## New Contributors
* @​naveensrinivasan made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/3987
* @​stephentoub made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/3999
* @​nameson2672 made their first contribution in https://github.com/AutoMapper/AutoMapper/pull/3982

**Full Changelog**: https://github.com/AutoMapper/AutoMapper/compare/v11.0.1...v12.0.0
**Upgrade Guide**: https://docs.automapper.org/en/latest/12.0-Upgrade-Guide.html

## 11.0.1


As part of this release we had [10 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=41&state=closed) closed.


__Bugs__
- [__#​3870__](https://github.com/AutoMapper/AutoMapper/pull/3870) Handle identity lambda resolvers with ProjectTo subquery
- [__#​3869__](https://github.com/AutoMapper/AutoMapper/issues/3869) v11 InvalidOperationException: Stack Empty on mapping which used to generate a subquery
- [__#​3856__](https://github.com/AutoMapper/AutoMapper/pull/3856) Allow non-public Enumerator.Current
- [__#​3821__](https://github.com/AutoMapper/AutoMapper/pull/3821) Assign collections we can't handle 
- [__#​3820__](https://github.com/AutoMapper/AutoMapper/issues/3820) StackOverflowException when using JObject.Parse
- [__#​3818__](https://github.com/AutoMapper/AutoMapper/pull/3818) Return the first method we find
- [__#​3817__](https://github.com/AutoMapper/AutoMapper/issues/3817) Calling IMapper.Map with an OrderBy causes an AmbiguousMatchException to be thrown

__Improvements/Features__
- [__#​3874__](https://github.com/AutoMapper/AutoMapper/pull/3874) Fix EF6 relationships and Id initialization
- [__#​3839__](https://github.com/AutoMapper/AutoMapper/pull/3839) Add AsProxy property to AutoMapAttribute
- [__#​3830__](https://github.com/AutoMapper/AutoMapper/pull/3830) Adding information to exception message; Addresses #​3828

## Where to get it
You can download this release from [nuget](https://www.nuget.org/packages/automapper/)


## 11.0.0

[The upgrade guide](https://docs.automapper.org/en/latest/11.0-Upgrade-Guide.html).

As part of this release we had [17 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=39&state=closed) closed.


__Bugs__
- [__#​3676__](https://github.com/AutoMapper/AutoMapper/issues/3676) Error when using nullables with an implicit conversion operation.
- [__#​3595__](https://github.com/AutoMapper/AutoMapper/issues/3595) Open Generics with base generic
- [__#​3565__](https://github.com/AutoMapper/AutoMapper/pull/3565) Evaluate Conditional Expressions for projections with subqueries
- [__#​3563__](https://github.com/AutoMapper/AutoMapper/issues/3563) Query projection with subquery can generate non-compiling expression
- [__#​3523__](https://github.com/AutoMapper/AutoMapper/issues/3523) Multiple source matches for a destination property
- [__#​3516__](https://github.com/AutoMapper/AutoMapper/issues/3516) Static field requires null instance, non-static field requires non-null instance

__Improvements/Features__
- [__#​3723__](https://github.com/AutoMapper/AutoMapper/pull/3723) Inherited source operators support for ConversionOperatorMapper
- [__#​3613__](https://github.com/AutoMapper/AutoMapper/pull/3613) Map closed to ienumerable generic destination
- [__#​3605__](https://github.com/AutoMapper/AutoMapper/pull/3605) Generic destination value resolver
- [__#​3596__](https://github.com/AutoMapper/AutoMapper/pull/3596) 11.0 upgrade guide
- [__#​3593__](https://github.com/AutoMapper/AutoMapper/issues/3593) InvalidCastException with multi-dimensional arrays
- [__#​3537__](https://github.com/AutoMapper/AutoMapper/issues/3537) CreateProjection
- [__#​3532__](https://github.com/AutoMapper/AutoMapper/issues/3532) IncludeBase is ignored when ForAllOtherMembers are used
- [__#​3526__](https://github.com/AutoMapper/AutoMapper/issues/3526) Expression of type 'TInterface' cannot be used for parameter of type 'TConcrete' (Parameter 'arg1')
- [__#​3518__](https://github.com/AutoMapper/AutoMapper/pull/3518) Global pre and postfixes
- [__#​3510__](https://github.com/AutoMapper/AutoMapper/issues/3510) Unable to map byte[] or byte[]? (nullable byte[]) using AutoMapper ForCtorParam function
- [__#​3504__](https://github.com/AutoMapper/AutoMapper/pull/3504) Separate internal APIs

## Where to get it
You can download this release from [nuget](https://www.nuget.org/packages/automapper/)


## 10.1.1

As part of this release we had [3 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=40&state=closed) closed.


__Bugs__
- [__#​3520__](https://github.com/AutoMapper/AutoMapper/pull/3520) NonNullableToNullable
- [__#​3519__](https://github.com/AutoMapper/AutoMapper/issues/3519) InvalidProgramException with ProjectTo and nullable ints
- [__#​3517__](https://github.com/AutoMapper/AutoMapper/issues/3517) Operation could destabilize the runtime with ProjectTo and NHibernate


## 10.1.0

As part of this release we had [6 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=38&state=closed) closed.


__Bugs__
- [__#​3490__](https://github.com/AutoMapper/AutoMapper/pull/3490) Ignore static constructors
- [__#​3458__](https://github.com/AutoMapper/AutoMapper/pull/3458) Null destination value type with mapper
- [__#​3453__](https://github.com/AutoMapper/AutoMapper/pull/3453) Mapping with struct destination

__Improvements/Features__
- [__#​3509__](https://github.com/AutoMapper/AutoMapper/pull/3509) Update 10.0-Upgrade-Guide.md
- [__#​3487__](https://github.com/AutoMapper/AutoMapper/pull/3487) Trim keys when mapping from dictionaries
- [__#​3473__](https://github.com/AutoMapper/AutoMapper/pull/3473) Issue 3422 ExplicitExpansion

## Where to get it
You can download this release from [nuget](https://www.nuget.org/packages/automapper/)


## 10.0.0


https://docs.automapper.org/en/latest/10.0-Upgrade-Guide.html

As part of this release we had [30 issues](https://github.com/AutoMapper/AutoMapper/issues?milestone=37&state=closed) closed.


__Bugs__
- [__#​3413__](https://github.com/AutoMapper/AutoMapper/pull/3413) Enable ForAllMaps to work with ForCtorParam
- [__#​3334__](https://github.com/AutoMapper/AutoMapper/pull/3334) The source type must be assignable to the type of the transformation

__Improvements/Features__
- [__#​3451__](https://github.com/AutoMapper/AutoMapper/pull/3451) Update 10.0-Upgrade-Guide.md
- [__#​3448__](https://github.com/AutoMapper/AutoMapper/pull/3448) 10.0 upgrade guide and some refactorings
- [__#​3443__](https://github.com/AutoMapper/AutoMapper/pull/3443) Links to more ReadableExpressions resources
- [__#​3438__](https://github.com/AutoMapper/AutoMapper/pull/3438) Clean up Mapper and friends
- [__#​3437__](https://github.com/AutoMapper/AutoMapper/pull/3437) AllowNull overrides per member AllowNullDestinationValues/Collections
- [__#​3424__](https://github.com/AutoMapper/AutoMapper/pull/3424) Allow any expression with IncludeMembers
- [__#​3415__](https://github.com/AutoMapper/AutoMapper/pull/3415) Exclude some public members from api checks
- [__#​3411__](https://github.com/AutoMapper/AutoMapper/pull/3411) EF Core; generalize constructor mapping for ProjectTo
- [__#​3408__](https://github.com/AutoMapper/AutoMapper/pull/3408) Update Open-Generics.md
- [__#​3405__](https://github.com/AutoMapper/AutoMapper/pull/3405) Improve cycle detection with inheritance
- [__#​3403__](https://github.com/AutoMapper/AutoMapper/pull/3403) Example for setting up DI for Catel.IoC
- [__#​3401__](https://github.com/AutoMapper/AutoMapper/pull/3401) Matching source values should override constructor parameters default…
- [__#​3400__](https://github.com/AutoMapper/AutoMapper/pull/3400) ExactMatchNamingConvention
- [__#​3396__](https://github.com/AutoMapper/AutoMapper/pull/3396) Only check simple member expressions for source members
- [__#​3393__](https://github.com/AutoMapper/AutoMapper/pull/3393) Avoid collections with null values when reaching max depth
- [__#​3387__](https://github.com/AutoMapper/AutoMapper/pull/3387) Non generic member transformer
- [__#​3379__](https://github.com/AutoMapper/AutoMapper/pull/3379) ProjectTo does not load expanded child collections.
- [__#​3374__](https://github.com/AutoMapper/AutoMapper/pull/3374) Generic value resolvers
- [__#​3373__](https://github.com/AutoMapper/AutoMapper/pull/3373) String based MapFrom for constructors
- [__#​3368__](https://github.com/AutoMapper/AutoMapper/pull/3368) Map read-only collections by default
- [__#​3356__](https://github.com/AutoMapper/AutoMapper/pull/3356) Reverse naming conventions for reverse maps by default
- [__#​3349__](https://github.com/AutoMapper/AutoMapper/pull/3349) Allow recursive queries
- [__#​3347__](https://github.com/AutoMapper/AutoMapper/pull/3347) Add brief documentation for 8.1.1 upgrade
- [__#​3337__](https://github.com/AutoMapper/AutoMapper/pull/3337) Attribute-based reverse mapping with SourceMemberAttribute
- [__#​3336__](https://github.com/AutoMapper/AutoMapper/pull/3336) Reverse the string based MapFrom
- [__#​3319__](https://github.com/AutoMapper/AutoMapper/pull/3319) Update Expression-Translation-(UseAsDataSource).md
- [__#​3314__](https://github.com/AutoMapper/AutoMapper/pull/3314) Fix .NET standard link on docs homepage
- [__#​3306__](https://github.com/AutoMapper/AutoMapper/pull/3306) Update Flattening.md

## Where to get it
You can download this release from [nuget](https://www.nuget.org/packages/automapper/)


Commits viewable in [compare view](https://github.com/LuckyPennySoftware/AutoMapper/compare/v9.0.0...v15.1.1).
</details>

[![Dependabot compatibility score](https://dependabot-badges.githubapp.com/badges/compatibility_score?dependency-name=AutoMapper&package-manager=nuget&previous-version=9.0.0&new-version=15.1.1)](https://docs.github.com/en/github/managing-security-vulnerabilities/about-dependabot-security-updates#about-compatibility-scores)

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
- `@dependabot show <dependency name> ignore conditions` will show all of the ignore conditions of the specified dependency
- `@dependabot ignore this major version` will close this PR and stop Dependabot creating any more for this major version (unless you reopen the PR or upgrade to it yourself)
- `@dependabot ignore this minor version` will close this PR and stop Dependabot creating any more for this minor version (unless you reopen the PR or upgrade to it yourself)
- `@dependabot ignore this dependency` will close this PR and stop Dependabot creating any more for this dependency (unless you reopen the PR or upgrade to it yourself)
You can disable automated security fix PRs for this repo from the [Security Alerts page](https://github.com/codehaks/Lemon/network/alerts).

</details>
