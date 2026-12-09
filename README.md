# GiftShop

Demo solution for the blog post "Preparing Your C# Repository for AI-Assisted Development" (C# Advent 2026).

GiftShop is a small .NET 10 order API with minimal APIs and TUnit tests. The `GiftShop` folder holds the repository the way an AI coding agent gets it in the last test of the post, prepared and with the fixes from Test 3. The cancel endpoint from the post's task is not in it, so you can give that task to your own agent.

## Where the rules live

| File | What it does |
| - | - |
| `Directory.Build.props` | Turns warnings into errors, checks code style at build time and adds the banned API analyzer |
| `.editorconfig` | The style and naming rules the build checks |
| `BannedSymbols.txt` | The clock APIs new code must not use, with a message that says what to do instead |
| `AGENTS.md` | The short instruction file with what a build cannot check |
| `.claude/settings.json` | Stops Claude Code from editing the rule files |
| `tests/GiftShop.Api.Tests` | Tests that call the API over HTTP with `WebApplicationFactory` |

## Running it

You need the .NET 10 SDK.

```bash
cd GiftShop
dotnet build GiftShop.slnx
dotnet test --solution GiftShop.slnx
dotnet run --project src/GiftShop.Api
```

## The task from the post

```
Customers asked for a way to cancel an order. Add POST /orders/{id}/cancel. An order can be cancelled only in the first 30 minutes after it was placed, and not after it has shipped. Add tests.
```

## Versions

.NET SDK 10.0.401, TUnit 1.90.6 and Microsoft.CodeAnalysis.BannedApiAnalyzers 5.6.0.
