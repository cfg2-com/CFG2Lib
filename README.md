# CFG2Lib

CFG2Lib is a collection of (DLL) libraries broken out to allow differnent use cases to be implemented without needing to include all of the libraries. 
The libraries are designed to be used in a modular fashion, allowing you to pick and choose which libraries you need for your application.

## NuGet Trusted Publishing

This repo is configured for NuGet trusted publishing via GitHub Actions using OIDC.

See trusted publishing policy on NuGet.org and Action Variables in GitHub repo

### Publishing a package

Publishing is tag-driven (per library). The workflow listens for these tags:

- `syslib-v<major.minor.patch>`
- `loglib-v<major.minor.patch>`
- `httplib-v<major.minor.patch>`
- `seclib-v<major.minor.patch>`
- `sqlitelib-v<major.minor.patch>`
- `applib-v<major.minor.patch>`

The tag version must match the corresponding version variable in `setRelease.bat`.

Use the helper script to create tags from `setRelease.bat`:

```bat
tagRelease.bat syslib
tagRelease.bat syslib push
```

Supported values are: `syslib`, `loglib`, `httplib`, `seclib`, `sqlitelib`, `applib`.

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