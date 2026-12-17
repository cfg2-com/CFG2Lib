# CFG2Lib

CFG2Lib is a collection of (DLL) libraries broken out to allow differnent use cases to be implemented without needing to include all of the libraries. 
The libraries are designed to be used in a modular fashion, allowing you to pick and choose which libraries you need for your application.

## NuGet Trusted Publishing

This repo is configured for NuGet trusted publishing via GitHub Actions using OIDC.

## Automatic releases

When a pull request is merged into `main` (or when code is pushed directly to `main`), the release workflow:

1. Checks whether files in `SysLib`, `LogLib`, `HttpLib`, `SecLib`, `SQLiteLib`, or `AppLib` changed.
2. Bumps only the changed library's version using the existing value in `Directory.Build.props`.
3. Defaults to a patch bump, such as `1.0.15` to `1.0.16`.
4. Uses `release-minor` for a minor bump or `release-major` for a major bump.
5. If you manually edit a library version in `Directory.Build.props`, that exact version is used (no extra auto-bump).
6. Commits the updated `Directory.Build.props` to `main`.
7. Creates the matching library tag before publishing.
8. Triggers tag-based publishing through the trusted publishing workflow.

Library versions are defined in [Directory.Build.props](C:/Users/mark/Dev/CFG2Lib/Directory.Build.props).

Before merging, add one of these labels to the PR:

- `release-minor` for a backward-compatible feature bump.
- `release-major` for a breaking-change bump.
- No release label for the default patch bump.

For direct pushes to `main`, use commit message markers for non-patch bumps:

- `[release-minor]`
- `[release-major]`

The release workflow uses an internal `[skip-release]` commit marker when it writes back `Directory.Build.props`.

Required repository configuration:

- Actions variable: `NUGET_USER` (your NuGet profile username)
- Actions secret: `RELEASE_BOT_TOKEN` (fine-grained PAT with repository `Contents: Read and write`)

### Publishing a package

Publishing is tag-driven (per library). The trusted publish workflow listens for these tags:

- `syslib-v<major.minor.patch>`
- `loglib-v<major.minor.patch>`
- `httplib-v<major.minor.patch>`
- `seclib-v<major.minor.patch>`
- `sqlitelib-v<major.minor.patch>`
- `applib-v<major.minor.patch>`

The tag version must match the corresponding version variable in `Directory.Build.props`.

In normal use, you do not create tags manually. The merge/push release workflow:

1. Detects changed libraries.
2. Bumps versions in `Directory.Build.props` (or uses manually edited versions).
3. Commits `Directory.Build.props`.
4. Creates and pushes matching tags.
5. Triggers trusted publishing for those tags.

Manual tag creation is only needed for exceptional maintenance scenarios.

## AppLib

A simple framework for implementing basic application functionality so you can focus on creating your app. 
This library does include most of the the other libraries.

[AppLib/README](/AppLib/README.md)

## HttpLib

Simple to use HTTP/web client library for .NET applications.

[HttpLib/README](/HttpLib/README.md)

## LogLib

Quick and easy logging.

[LogLib/README](/LogLib/README.md)


## SecLib

Security library for .NET applications.

[SecLib/README](/SecLib/README.md)


## SQLiteLib

SQLite library for .NET applications.

[SQLiteLib/README](/SQLiteLib/README.md)


## SysLib

Basic system level functions for .NET applications.

[SysLib/README](/SysLib/README.md)