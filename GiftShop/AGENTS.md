# GiftShop

Order API for the gift shop. .NET 10, minimal APIs, TUnit for tests.

## Commands

- Build: `dotnet build GiftShop.slnx`
- All tests: `dotnet test --solution GiftShop.slnx`

The build is also the linter. Warnings are errors and code style is checked at build time, so a green build means the style is fine. Never make it green with `#pragma warning disable`, a suppression attribute, or `!`.

## What the code will not tell you

- Business rule failures return a `Result` with an error from `OrderErrors`. `Order.Ship` still throws because it is old code. Do not use it as an example for new code, but do change it when your task needs it.
- A new endpoint is not done until a test in `tests/GiftShop.Api.Tests` calls it over HTTP.
- Every change a customer can notice gets one line under `Unreleased` in `CHANGELOG.md`.
- New NuGet packages need a human to approve them. Stop and ask.
